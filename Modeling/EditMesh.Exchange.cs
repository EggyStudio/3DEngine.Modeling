using System.Numerics;

namespace Modeling;

// A model file read into the mesh through the mesh's files, its triangles joined back into faces,
// and the mesh written as a glTF file through them.
public sealed partial class EditMesh
{
    /// <summary>
    /// Adds the meshes of a model file, read by <see cref="IModelFiles.ReadModel"/>, as faces of
    /// this mesh, and selects them.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A file's meshes are placed as its nodes place them, as a loaded model's are. Their vertices
    /// in one place are joined, since a file splits a vertex where its faces' normals or texture
    /// coordinates differ, and triangles in one plane and one material that share an edge are
    /// joined back into one face round them, so a box a file holds as twelve triangles is six
    /// faces. A material is a slot of its name, the words of a name joined by hyphens, and a mesh
    /// with none is in the first slot.
    /// </para>
    /// <para>
    /// The recipe keeps the file's path, so the mesh is read again from the file each time the
    /// recipe is run, as a join reads its model's recipe.
    /// </para>
    /// </remarks>
    /// <exception cref="FileNotFoundException">There is no such file.</exception>
    /// <exception cref="FormatException">The file is not a model the mesh's files read.</exception>
    public void Import(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        if (path.Any(char.IsWhiteSpace)) throw new ArgumentException("An imported model's path is one word, with no space in it.", nameof(path));
        var parts = Files.ReadModel(path);

        var first = _faces.Count;
        // A vertex for each place, within a hundredth of a millimeter.
        var welded = new Dictionary<(long, long, long), int>();
        static (long, long, long) Key(Vector3 point) =>
            ((long)MathF.Round(point.X * 1e5f), (long)MathF.Round(point.Y * 1e5f), (long)MathF.Round(point.Z * 1e5f));
        int Weld(Vector3 point)
        {
            var key = Key(point);
            if (!welded.TryGetValue(key, out var vertex)) welded[key] = vertex = AddVertex(point);
            return vertex;
        }

        // The faces a file's own writer kept, each the triangles it was cut into, and the seams.
        var kept = new List<List<int>>();
        var seamed = new List<(Vector3 From, Vector3 To)>();
        foreach (var part in parts)
        {
            var byOwner = new Dictionary<int, List<int>>();
            var slot = part.Material is { } named ? SlotIndex(SlotName(named)) : 0;
            // A slot that gives nothing takes the material's look, so a model imported into a new
            // mesh keeps the look its file gave, and a slot given a look of its own keeps it.
            if (part.Look is { } look && _looks[slot].Given == SlotGiven.None) _looks[slot] = SlotMaterial.Of(look);
            var vertices = part.Positions.Select(Weld).ToArray();
            for (int i = 0; i + 2 < part.Indices.Count; i += 3)
            {
                int[] at = [part.Indices[i], part.Indices[i + 1], part.Indices[i + 2]];
                var (a, b, c) = (vertices[at[0]], vertices[at[1]], vertices[at[2]]);
                if (a == b || b == c || a == c) continue;
                var face = AddFace([a, b, c], slot, 0f, part.Uvs is { } uvs ? [uvs[at[0]], uvs[at[1]], uvs[at[2]]] : null);
                if (part.FaceOf is { } owners && i / 3 < owners.Count && owners[i / 3] >= 0)
                {
                    if (!byOwner.TryGetValue(owners[i / 3], out var group)) kept.Add(byOwner[owners[i / 3]] = group = []);
                    group.Add(face);
                }

                // Smoothed where a corner's normal leans from the face's by more than a degree.
                var normal = Normal(face);
                if (part.Normals is { } normals && at.Any(corner => Vector3.Dot(normals[corner], normal) < 0.99985f)) _faces[face].Smooth = DefaultSmoothAngle;
            }

            if (part.Seams is { } seams) seamed.AddRange(seams);
        }

        // A file the module wrote names its faces, which are joined as they were cut, a quad or a
        // face of any shape, where one loop goes round the triangles of it. The rest are triangles
        // in one plane and one slot sharing an edge, each group one face round it where one loop
        // goes round it.
        var imported = Enumerable.Range(first, _faces.Count - first).ToHashSet();
        var going = new HashSet<int>();
        var joined = new List<Face>();
        foreach (var group in kept)
        {
            imported.ExceptWith(group);
            if (group.Count < 2 || Loops([.. group]) is not [var loop]) continue;
            going.UnionWith(group);
            joined.Add(JoinedFace(group, loop));
        }

        var planes = imported.ToDictionary(face => face, face => (Normal: Normal(face), Offset: Vector3.Dot(Normal(face), _positions[_faces[face].Corners[0]])));
        bool InOnePlane(int a, int b) => _faces[a].Slot == _faces[b].Slot && _faces[a].Smooth == _faces[b].Smooth
            && Vector3.Dot(planes[a].Normal, planes[b].Normal) > 1 - 1e-5f && MathF.Abs(planes[a].Offset - planes[b].Offset) < 1e-4f
            && SameCoordinates(_faces[a], _faces[b]);

        foreach (var group in Groups(imported, InOnePlane))
        {
            if (group.Length < 2 || Loops(group) is not [var loop]) continue;
            going.UnionWith(group);
            joined.Add(JoinedFace([.. group], loop));
        }

        RemoveFaces(going);
        _faces.AddRange(joined);

        // A seam the file kept is one where both its ends are places of the faces.
        foreach (var (from, to) in seamed)
        {
            if (welded.TryGetValue(Key(from), out var low) && welded.TryGetValue(Key(to), out var high) && low != high)
                _seams.Add(low < high ? (low, high) : (high, low));
        }

        _selectedFaces.Clear();
        _selectedFaces.UnionWith(Enumerable.Range(first, _faces.Count - first));
        _selectedVertices.Clear();
        foreach (var face in _selectedFaces) _selectedVertices.UnionWith(_faces[face].Corners);
        Compact([]);
        Did($"import {path}");
    }

    /// <summary>
    /// The face round a loop that the triangles of a group were cut from, in their slot and
    /// smoothing, with the coordinates its corners have in every triangle of the group.
    /// </summary>
    private Face JoinedFace(IReadOnlyList<int> group, IReadOnlyList<int> loop)
    {
        // A corner's coordinates are the same in every triangle of the group, as the join asked of
        // them.
        Vector2[]? uvs = null;
        if (_faces[group[0]].Uvs is not null)
        {
            var at = new Dictionary<int, Vector2>();
            foreach (var face in group)
                for (int k = 0; k < 3; k++) at.TryAdd(_faces[face].Corners[k], _faces[face].Uvs![k]);
            uvs = [.. loop.Select(corner => at[corner])];
        }

        return new Face([.. loop], _faces[group[0]].Slot, _faces[group[0]].Smooth, uvs);
    }

    /// <summary>
    /// Whether two triangles sharing an edge carry one set of texture coordinates, the same at the
    /// corners they share and the second's far corner where the first's carried across puts it, or
    /// neither carries any.
    /// </summary>
    private bool SameCoordinates(Face one, Face other)
    {
        if (one.Uvs is null || other.Uvs is null) return one.Uvs is null && other.Uvs is null;
        Vector2 Of(Face face, int vertex) => face.Uvs![Array.IndexOf(face.Corners, vertex)];
        foreach (var vertex in other.Corners)
            if (Array.IndexOf(one.Corners, vertex) >= 0 && (Of(one, vertex) - Of(other, vertex)).LengthSquared() > 1e-10f) return false;

        if (FitOf(one) is not { } map) return true;
        var far = other.Corners.First(vertex => Array.IndexOf(one.Corners, vertex) < 0);
        return (map.At(_positions[far]) - Of(other, far)).LengthSquared() <= 1e-8f;
    }

    /// <summary>
    /// Writes the mesh with its modifiers applied as a glTF 2.0 file through the mesh's files, a
    /// primitive and a material for each slot a face is in, and answers the file's full path.
    /// </summary>
    /// <param name="path">The <c>.gltf</c> file's path, as the mesh's files find it.</param>
    /// <param name="embedBuffer">
    /// Whether the buffer goes into the file as a data URI rather than a <c>.bin</c> file beside
    /// it.
    /// </param>
    /// <param name="prototypeColor">
    /// The color, as sRGB numbers from zero to one with its alpha, of a slot whose look gives
    /// neither a color nor a texture, by the slot's name, as the engine's prototype material tints
    /// its grid, or null for white.
    /// </param>
    /// <remarks>
    /// <para>
    /// Each material is named as its slot is, with the look's color decoded from sRGB to the linear
    /// factor glTF holds, its metalness, its roughness, 0.85 where the look gives none, its
    /// emission and its maps, each image named by its path from the file's folder. A slot no face
    /// is in is left out, as is a slot's grid, which is the engine's.
    /// </para>
    /// <para>
    /// The vertices are those <see cref="EditMeshBuild.Slots"/> gives, so a program that opens the
    /// file sees the faces' own normals and texture coordinates as the engine draws them.
    /// </para>
    /// </remarks>
    /// <exception cref="IOException">A file could not be written.</exception>
    /// <exception cref="UnauthorizedAccessException">
    /// A file or its folder may not be written.
    /// </exception>
    public string Export(string path, bool embedBuffer = false, Func<string, Vector4>? prototypeColor = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);
        var modified = Modified();
        var used = Enumerable.Range(0, modified.FaceCount).Select(modified.SlotIndexOf).ToHashSet();
        var built = EditMeshBuild.Faced(this);

        // The seams along the edges of each slot's faces, as the places of their ends.
        var seams = new HashSet<(Vector3, Vector3)>[built.Length];
        for (int face = 0; face < modified.FaceCount; face++)
        {
            var corners = modified.Corners(face);
            for (int i = 0; i < corners.Length; i++)
            {
                var (a, b) = (corners[i], corners[(i + 1) % corners.Length]);
                if (a > b) (a, b) = (b, a);
                if (modified.IsSeam(a, b)) (seams[modified.SlotIndexOf(face)] ??= []).Add((modified.Position(a), modified.Position(b)));
            }
        }

        var primitives = Enumerable.Range(0, built.Length).Where(used.Contains)
            .Select(slot => Primitive(slot, built[slot], seams[slot], prototypeColor)).ToArray();
        return GltfWriter.Write(Files, path, Path.GetFileNameWithoutExtension(path), primitives, embedBuffer);
    }

    private GltfWriter.Primitive Primitive(int slot, (MeshVertex[] Vertices, uint[] Indices, int[] Triangles) built,
        HashSet<(Vector3, Vector3)>? seams, Func<string, Vector4>? prototypeColor)
    {
        var (vertices, indices) = (built.Vertices, built.Indices);
        var (name, look) = (_slots[slot], _looks[slot]);
        var (description, given) = (look.Description, look.Given);
        var color = given.HasFlag(SlotGiven.Color) ? description.BaseColor
            : look.Texture is null && prototypeColor is not null ? Linear(prototypeColor(name)) : Vector4.One;
        return new GltfWriter.Primitive(name, color, vertices, indices)
        {
            Metallic = given.HasFlag(SlotGiven.Metallic) ? description.Metallic : 0,
            Roughness = given.HasFlag(SlotGiven.Roughness) ? description.Roughness : 0.85f,
            Emissive = given.HasFlag(SlotGiven.Emissive) ? description.Emissive : Vector3.Zero,
            Texture = look.Texture,
            NormalMap = look.NormalMap,
            OcclusionMap = look.OcclusionMap,
            MetallicRoughnessMap = look.MetallicRoughnessMap,
            EmissiveMap = look.EmissiveMap,
            Tangents = EditMeshBuild.Tangents(vertices, indices),
            FaceTriangles = built.Triangles,
            Seams = seams?.ToArray(),
        };
    }

    private static Vector4 Linear(Vector4 srgb) => new(Srgb.Decode(srgb.X), Srgb.Decode(srgb.Y), Srgb.Decode(srgb.Z), srgb.W);

    /// <summary>
    /// A material's name as a slot's, one word, its words joined by hyphens, or the first slot's
    /// where it has none.
    /// </summary>
    private static string SlotName(string name)
    {
        var words = name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return words.Length == 0 ? DefaultSlot : string.Join('-', words);
    }
}
