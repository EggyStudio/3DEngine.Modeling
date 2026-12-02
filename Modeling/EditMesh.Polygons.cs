using System.Numerics;
using System.Text;

namespace Modeling;

// A face from corners a caller names, which the primitives and the tube do not make: a card, a
// strip or a fin whose places and texture coordinates come from the caller's own arithmetic.
public sealed partial class EditMesh
{
    // The vertex each corner of a face made by AddPolygon, or found among the faces' corners, has
    // by its place and its texture coordinates, kept between the calls so that adding a face costs
    // what it has corners and not what the mesh holds. It is valid only for the version, vertex
    // count and face count it was made at, which any other change to the mesh moves.
    private Dictionary<(long, long, long, long, long), int>? _polygonCorners;
    private (int Version, int Vertices, int Faces) _polygonCornersAt;

    private static (long, long, long, long, long) CornerKey(Vector3 place, Vector2 uv) =>
        ((long)MathF.Round(place.X * 1e5f), (long)MathF.Round(place.Y * 1e5f), (long)MathF.Round(place.Z * 1e5f),
         (long)MathF.Round(uv.X * 1e5f), (long)MathF.Round(uv.Y * 1e5f));

    /// <summary>
    /// Adds one face from its corners in order, each with its own texture coordinates, in a slot,
    /// and selects it.
    /// </summary>
    /// <param name="corners">
    /// The places of the face's corners in the mesh's space, three or more.
    /// </param>
    /// <param name="uvs">
    /// The texture coordinates of the corners, one for each, in their order.
    /// </param>
    /// <param name="slot">
    /// The slot the face is in, one word, made where the mesh has none of it.
    /// </param>
    /// <remarks>
    /// <para>
    /// A corner takes the vertex of an earlier corner where their places are within a hundredth of
    /// a millimeter and their texture coordinates are equal to the same, so a strip of quads that
    /// share their sides is one connected surface and a card that stands where another stands is
    /// not welded into it unless its corners are the same ones. A corner whose place is another's
    /// and whose coordinates are not is a vertex of its own, as a seam makes one. The faces looked
    /// through are those this method made and any the mesh read with its own coordinates, found
    /// through a table kept between calls, so thirty thousand cards add in the time of their
    /// corners. Another operation between two calls costs the table's being made again from the
    /// faces, once, at the next.
    /// </para>
    /// <para>
    /// The face is flat shaded and wound as the corners are given, counterclockwise seen from the
    /// side it faces. Its line in the recipe is <c>polygon SLOT X Y Z U V X Y Z U V</c> and on, a
    /// place and its coordinates for each corner.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// There are under three corners, the coordinates are not as many as the corners, a place or a
    /// coordinate is not a number, the slot is not one word, or two corners of the face have the
    /// same place and coordinates.
    /// </exception>
    public void AddPolygon(IReadOnlyList<Vector3> corners, IReadOnlyList<Vector2> uvs, string slot = DefaultSlot)
    {
        ArgumentNullException.ThrowIfNull(corners);
        ArgumentNullException.ThrowIfNull(uvs);
        OneWord(slot, nameof(slot));
        if (corners.Count < 3) throw new ArgumentException($"A face has three corners or more, and {corners.Count} were given.", nameof(corners));
        if (uvs.Count != corners.Count) throw new ArgumentException($"A face has a texture coordinate for each of its {corners.Count} corners, and {uvs.Count} were given.", nameof(uvs));

        var keys = new (long, long, long, long, long)[corners.Count];
        for (var i = 0; i < corners.Count; i++)
        {
            var (place, uv) = (corners[i], uvs[i]);
            if (!float.IsFinite(place.X) || !float.IsFinite(place.Y) || !float.IsFinite(place.Z)) throw new ArgumentException($"A face's corner {i} is at {V(place)}, which is not a place.", nameof(corners));
            if (!float.IsFinite(uv.X) || !float.IsFinite(uv.Y)) throw new ArgumentException($"A face's corner {i} has the texture coordinates {F(uv.X)} {F(uv.Y)}, which are not numbers.", nameof(uvs));
            keys[i] = CornerKey(place, uv);
            for (var before = 0; before < i; before++)
                if (keys[before] == keys[i]) throw new ArgumentException($"A face's corners {before} and {i} are at one place with one texture coordinate, which a face has no use for.", nameof(corners));
        }

        var known = PolygonCorners();
        var vertices = new int[corners.Count];
        var firstVertex = _positions.Count;
        for (var i = 0; i < corners.Count; i++)
        {
            if (!known.TryGetValue(keys[i], out var vertex)) known[keys[i]] = vertex = AddVertex(corners[i]);
            vertices[i] = vertex;
        }

        var face = AddFace(vertices, SlotIndex(slot), 0f, [.. uvs]);
        _selectedVertices.Clear();
        _selectedFaces.Clear();
        _selectedVertices.UnionWith(vertices);
        _selectedFaces.Add(face);
        Changed();
        _polygonCornersAt = (Version, _positions.Count, _faces.Count);

        var line = new StringBuilder("polygon ").Append(slot);
        for (var i = 0; i < corners.Count; i++) line.Append(' ').Append(V(corners[i])).Append(' ').Append(F(uvs[i].X)).Append(' ').Append(F(uvs[i].Y));
        Did(line.ToString());
    }

    /// <summary>
    /// The table of corners by place and coordinates, made again from the faces where the mesh has
    /// changed since it was kept.
    /// </summary>
    private Dictionary<(long, long, long, long, long), int> PolygonCorners()
    {
        if (_polygonCorners is { } table && _polygonCornersAt == (Version, _positions.Count, _faces.Count)) return table;

        table = [];
        foreach (var face in _faces)
        {
            if (face.Uvs is not { } uvs) continue;
            for (var i = 0; i < face.Corners.Length; i++) table.TryAdd(CornerKey(_positions[face.Corners[i]], uvs[i]), face.Corners[i]);
        }

        _polygonCorners = table;
        return table;
    }
}
