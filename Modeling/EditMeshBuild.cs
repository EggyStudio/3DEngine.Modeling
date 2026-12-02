using System.Numerics;

namespace Modeling;

/// <summary>
/// Builds an edit mesh into the vertices and triangles of one mesh for each material slot.
/// </summary>
/// <remarks>
/// <para>
/// Each face is cut into triangles by ear clipping, so a concave face is cut inside its outline,
/// and keeps corners of its own, so its normal and its texture coordinates are its own where faces
/// meet at an angle. A flat face's corners take its normal, and a smoothed one's take the mean of
/// the normals of the smoothed faces round each corner within its angle, each weighted by its area,
/// so a cylinder's sides are round and its ends flat.
/// </para>
/// <para>
/// A face's texture coordinates are its own where a <c>uv</c> operation gave it some, and otherwise
/// its corners' places in meters, seen along the axis its normal is nearest, so a texture of a
/// meter's grid shows a meter on every face and carries on across faces meeting along a line, and a
/// face moved shows the grid of the place it was moved to. The vertices carry no tangents, which an
/// engine works out from the texture coordinates as it draws or takes from <see cref="Tangents"/>.
/// </para>
/// </remarks>
public static class EditMeshBuild
{
    /// <summary>
    /// The vertices and triangles of each material slot, in the order of the mesh's slots.
    /// </summary>
    /// <remarks>
    /// A slot no face is in is one triangle with no area at a corner of the mesh's bounds, which
    /// draws nothing and keeps the slot's mesh for faces put in it later, and which the collider
    /// leaves out.
    /// </remarks>
    public static (MeshVertex[] Vertices, uint[] Indices)[] Slots(EditMesh mesh) =>
        [.. Faced(mesh).Select(slot => (slot.Vertices, slot.Indices))];

    /// <summary>
    /// What <see cref="Slots"/> builds, with the number of triangles each face of a slot was cut
    /// into, in the order the faces are in the slot's triangles, which a glTF file keeps so an
    /// import joins the triangles of a face back into it.
    /// </summary>
    internal static (MeshVertex[] Vertices, uint[] Indices, int[] Triangles)[] Faced(EditMesh mesh)
    {
        // What is built is the mesh with its modifiers applied, which leave it as it was shaped.
        mesh = mesh.Modified();
        var slots = mesh.Slots.Count;
        var vertices = new List<MeshVertex>[slots];
        var indices = new List<uint>[slots];
        var cuts = new List<int>[slots];
        for (int slot = 0; slot < slots; slot++) (vertices[slot], indices[slot], cuts[slot]) = ([], [], []);

        var areas = new Vector3[mesh.FaceCount];
        var around = new List<int>?[mesh.VertexCount];
        for (int face = 0; face < mesh.FaceCount; face++)
        {
            areas[face] = mesh.Area(face);
            foreach (var corner in mesh.Corners(face)) (around[corner] ??= []).Add(face);
        }

        for (int face = 0; face < mesh.FaceCount; face++)
        {
            var corners = mesh.Corners(face);
            var slot = mesh.SlotIndexOf(face);
            var normal = areas[face] == Vector3.Zero ? Vector3.Zero : Vector3.Normalize(areas[face]);
            var smooth = mesh.SmoothOf(face);
            var first = (uint)vertices[slot].Count;
            var uvs = mesh.UvsOf(face);

            var points = new Vector3[corners.Length];
            for (int i = 0; i < corners.Length; i++) points[i] = mesh.Position(corners[i]);
            for (int i = 0; i < corners.Length; i++)
            {
                var cornerNormal = smooth > 0 ? Smoothed(mesh, corners[i], normal, smooth, areas, around) : normal;
                vertices[slot].Add(new MeshVertex(points[i], cornerNormal, uvs[i]));
            }
            var cut = EarClipping.Cut(points, areas[face]);
            foreach (var index in cut) indices[slot].Add(first + (uint)index);
            cuts[slot].Add(cut.Length / 3);
        }

        var empty = new MeshVertex(mesh.Bounds.Min, Vector3.UnitY, Vector2.Zero);
        var built = new (MeshVertex[], uint[], int[])[slots];
        for (int slot = 0; slot < slots; slot++)
            built[slot] = indices[slot].Count > 0 ? ([.. vertices[slot]], [.. indices[slot]], [.. cuts[slot]]) : ([empty, empty, empty], [0, 1, 2], [1]);
        return built;
    }

    /// <summary>
    /// The two directions a face's texture coordinates are measured along, by the axis its normal
    /// is nearest, chosen so the texture reads the right way round seen from in front of the face,
    /// its top up on a wall.
    /// </summary>
    internal static (Vector3 U, Vector3 V) BoxAxes(Vector3 normal)
    {
        float x = MathF.Abs(normal.X), y = MathF.Abs(normal.Y), z = MathF.Abs(normal.Z);
        // A texture's second coordinate grows downward, so a wall's runs down the world's Y.
        if (y >= x && y >= z) return normal.Y >= 0 ? (Vector3.UnitX, Vector3.UnitZ) : (Vector3.UnitX, -Vector3.UnitZ);
        if (x >= z) return normal.X >= 0 ? (-Vector3.UnitZ, -Vector3.UnitY) : (Vector3.UnitZ, -Vector3.UnitY);
        return normal.Z >= 0 ? (Vector3.UnitX, -Vector3.UnitY) : (-Vector3.UnitX, -Vector3.UnitY);
    }

    /// <summary>
    /// The normal of a smoothed face's corner, the mean of the normals of the smoothed faces round
    /// the corner within the face's angle of it, each by its area.
    /// </summary>
    private static Vector3 Smoothed(EditMesh mesh, int corner, Vector3 normal, float degrees, Vector3[] areas, List<int>?[] around)
    {
        var least = MathF.Cos(float.DegreesToRadians(degrees)) - 1e-5f;
        var sum = Vector3.Zero;
        foreach (var other in around[corner]!)
        {
            if (mesh.SmoothOf(other) <= 0 || areas[other] == Vector3.Zero) continue;
            if (Vector3.Dot(Vector3.Normalize(areas[other]), normal) >= least) sum += areas[other];
        }
        return sum == Vector3.Zero ? normal : Vector3.Normalize(sum);
    }

    /// <summary>
    /// Each corner's tangent, the way its texture's u grows across its face at a length of one and
    /// square to its normal, with its hand in W, one where the way v grows lies to the normal's
    /// left
    /// of it and minus one where it lies to the right, for an engine that draws normal maps with a
    /// tangent buffer.
    /// </summary>
    /// <remarks>
    /// Each triangle's ways of growing u and v are worked out from its corners' places and
    /// coordinates and summed at its corners, weighted by the triangle's size in them, and each
    /// corner's sum is made square to its normal. A face mirrored, as a mirror's copy is, holds its
    /// coordinates turned the other way round, so its hand is the other. A corner whose triangles
    /// give no way, their coordinates all on a line, takes any way square to its normal and a hand
    /// of one. The bitangent is the hand times the cross product of the normal and the tangent.
    /// </remarks>
    /// <param name="vertices">The corners, as <see cref="Slots"/> gives them.</param>
    /// <param name="indices">Three corners a triangle, as <see cref="Slots"/> gives them.</param>
    public static Vector4[] Tangents(MeshVertex[] vertices, uint[] indices)
    {
        ArgumentNullException.ThrowIfNull(vertices);
        ArgumentNullException.ThrowIfNull(indices);
        var us = new Vector3[vertices.Length];
        var vs = new Vector3[vertices.Length];
        for (int i = 0; i + 2 < indices.Length; i += 3)
        {
            var (a, b, c) = (indices[i], indices[i + 1], indices[i + 2]);
            var (e1, e2) = (vertices[b].Position - vertices[a].Position, vertices[c].Position - vertices[a].Position);
            var (d1, d2) = (vertices[b].Uv - vertices[a].Uv, vertices[c].Uv - vertices[a].Uv);
            var area = d1.X * d2.Y - d2.X * d1.Y;
            if (MathF.Abs(area) < 1e-12f) continue;
            var u = (e1 * d2.Y - e2 * d1.Y) / area;
            var v = (e2 * d1.X - e1 * d2.X) / area;
            foreach (var corner in (uint[])[a, b, c])
            {
                us[corner] += u;
                vs[corner] += v;
            }
        }

        var tangents = new Vector4[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            var normal = vertices[i].Normal;
            var along = us[i] - normal * Vector3.Dot(normal, us[i]);
            if (along.LengthSquared() < 1e-20f)
            {
                along = Vector3.Cross(normal, MathF.Abs(normal.Y) < 0.9f ? Vector3.UnitY : Vector3.UnitX);
                tangents[i] = new Vector4(Vector3.Normalize(along), 1);
                continue;
            }
            along = Vector3.Normalize(along);
            tangents[i] = new Vector4(along, Vector3.Dot(Vector3.Cross(normal, along), vs[i]) < 0 ? -1 : 1);
        }
        return tangents;
    }
}
