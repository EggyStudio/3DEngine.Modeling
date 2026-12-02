using System.Numerics;

namespace Modeling;

// The selections that follow the mesh's own structure, an edge's loop and ring, what is linked to
// the selection and the edges that are sharp, and the slide that moves a selected loop along the
// faces beside it. Each reads the mesh as it stands and keeps to meshes whose faces meet two at an
// edge, and where the structure gives out, at a vertex that is not four edges meeting or a face
// that is not four corners, the walk stops rather than guessing a way on.
public sealed partial class EditMesh
{
    /// <summary>
    /// Selects the loop of edges that runs on from an edge straight through each vertex where four
    /// edges meet, both ways, until it comes round to the edge or can go no further.
    /// </summary>
    /// <param name="a">One end of the edge the loop passes through.</param> <param name="b">The
    /// other end.</param> <param name="mode">Whether the loop is all that is selected, is added, or
    /// is taken away.</param>
    /// <remarks>
    /// <para>
    /// At a vertex inside the mesh with four edges the loop leaves by the edge that shares no face
    /// with the one it came by, which is straight across, so a cylinder's rim is one loop and the
    /// ring of a box cut round its middle is another. Along the mesh's border the loop follows the
    /// border from vertex to vertex where two border edges meet, and where three edges meet along
    /// the rim of a face of more than four corners, as at a cylinder's cap, it goes on round that
    /// face. At any other vertex, three edges or five, the loop ends.
    /// </para>
    /// <para>
    /// The loop's vertices are selected, and so are the edges between them, which on a loop are
    /// the loop's own unless two of its vertices are joined by an edge that is not part of it, as
    /// across a face of four corners cut on its diagonal. Nothing but vertices is selected, so the
    /// faces on either side stay as they were.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">The two vertices are not the ends of an
    /// edge.</exception>
    public void SelectLoop(int a, int b, SelectionMode mode = SelectionMode.Replace)
    {
        var sides = FacesByEdge();
        var key = a < b ? (a, b) : (b, a);
        if (!sides.ContainsKey(key)) throw new ArgumentException($"No face runs from vertex {a} to vertex {b}, so they are no edge.", nameof(b));

        var neighbors = NeighborsOf(sides);
        var loop = new HashSet<int> { a, b };
        foreach (var (from, to) in new[] { (a, b), (b, a) })
        {
            var (before, at) = (from, to);
            while (Straight(sides, neighbors, before, at) is var next and >= 0 && loop.Add(next)) (before, at) = (at, next);
        }

        PickVertices(loop, mode);
        Did($"select {Mode(mode)}loop {a} {b}");
    }

    /// <summary>
    /// Selects the faces of the ring that runs through an edge, each four-cornered face from the
    /// edge to the one across it and on through the face beyond, both ways, with their corners.
    /// </summary>
    /// <param name="a">One end of the edge the ring passes through.</param> <param name="b">The
    /// other end.</param> <param name="mode">Whether the ring is all that is selected, is added, or
    /// is taken away.</param>
    /// <remarks>
    /// <para>
    /// This is the ring <see cref="LoopCut"/> cuts, the band of faces it would split, which stops
    /// where a face has not four corners or an edge has no face beyond it, and comes round to
    /// itself on a cylinder's side. Faces are what a ring selects and not its edges, since the
    /// selection holds vertices and an edge is selected where both its ends are, so the edges a
    /// ring crosses cannot be picked without the edges that join them, which are the band's own
    /// sides. What a ring is for, an inset or an extrusion of the band, a slot for it, or a cut
    /// along it, takes faces.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentException">The two vertices are not the ends of an
    /// edge.</exception>
    public void SelectRing(int a, int b, SelectionMode mode = SelectionMode.Replace)
    {
        var sides = FacesByEdge();
        var key = a < b ? (a, b) : (b, a);
        if (!sides.TryGetValue(key, out var beside)) throw new ArgumentException($"No face runs from vertex {a} to vertex {b}, so they are no edge.", nameof(b));

        var ring = new HashSet<int>();
        foreach (var first in beside)
        {
            var (edge, face) = (key, first);
            while (_faces[face].Corners.Length == 4 && ring.Add(face))
            {
                var c = _faces[face].Corners;
                var k = Enumerable.Range(0, 4).First(i => Same(c[i], c[(i + 1) % 4], edge));
                var (p, q) = (c[(k + 2) % 4], c[(k + 3) % 4]);
                edge = p < q ? (p, q) : (q, p);
                if (sides[edge] is not { Count: 2 } across) break;
                face = across[0] == face ? across[1] : across[0];
            }
        }

        PickFaces([.. ring], mode);
        Did($"select {Mode(mode)}ring {a} {b}");
    }

    /// <summary>
    /// Adds to the selection every face that joins it, through a vertex it holds or a vertex of a
    /// face already added, so a piece of the mesh is selected whole from one face or one vertex.
    /// </summary>
    /// <remarks>
    /// A model of several pieces, as a join or an import leaves it, is told apart this way, since
    /// pieces share no vertex. Vertices selected alone count as much as faces, and a vertex that
    /// no face uses stays as it was. Nothing is taken away, so an empty selection stays empty.
    /// </remarks>
    public void SelectLinked()
    {
        var through = new Dictionary<int, List<int>>();
        for (int face = 0; face < _faces.Count; face++)
            foreach (var corner in _faces[face].Corners)
            {
                if (!through.TryGetValue(corner, out var list)) through[corner] = list = [];
                list.Add(face);
            }

        var reached = new HashSet<int>();
        var waiting = new Stack<int>(_selectedVertices);
        var seen = new HashSet<int>(_selectedVertices);
        while (waiting.Count > 0)
        {
            if (!through.TryGetValue(waiting.Pop(), out var faces)) continue;
            foreach (var face in faces)
            {
                if (!reached.Add(face)) continue;
                foreach (var corner in _faces[face].Corners)
                    if (seen.Add(corner)) waiting.Push(corner);
            }
        }

        PickFaces([.. reached], SelectionMode.Add);
        Did("select linked");
    }

    /// <summary>
    /// Selects the vertices of each edge two faces run along whose normals lean from one another
    /// by more than an angle.
    /// </summary>
    /// <param name="degrees">
    /// The angle, from zero to under 180, between two faces' normals that makes the edge between
    /// them sharp, forty-five picking a box's edges and not a cylinder of twelve sides'.
    /// </param>
    /// <param name="mode">Whether they are all that is selected, are added, or are taken
    /// away.</param>
    /// <remarks>
    /// Measured as <see cref="ModifierBevel"/> measures its angle, so the edges this picks are
    /// those the modifier would bevel, a face's normal being Newell's. Edges of one face, with no
    /// face beyond, and edges more than two faces share, are not sharp. As with every edge
    /// selection the vertices are what is selected, so an edge between two sharp edges' ends that
    /// is not sharp itself is selected with them.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The angle is not from zero to under
    /// 180.</exception>
    public void SelectSharp(float degrees, SelectionMode mode = SelectionMode.Replace)
    {
        if (!(degrees >= 0 && degrees < 180)) throw new ArgumentOutOfRangeException(nameof(degrees), degrees, "A sharp edge's angle is from zero to under 180 degrees.");

        var least = MathF.Cos(float.DegreesToRadians(degrees));
        var ends = new HashSet<int>();
        foreach (var ((low, high), faces) in FacesByEdge())
        {
            if (faces.Count != 2) continue;
            var (first, second) = (Unit(Newell(_faces[faces[0]].Corners)), Unit(Newell(_faces[faces[1]].Corners)));
            if (first == Vector3.Zero || second == Vector3.Zero) continue;
            if (Vector3.Dot(first, second) < least - 1e-6f) ends.UnionWith([low, high]);
        }

        PickVertices(ends, mode);
        Did($"select {Mode(mode)}sharp {F(degrees)}");
    }

    /// <summary>
    /// Slides each selected loop or chain of edges along the faces beside it, each vertex a
    /// fraction of the way along the edge that leaves it across the faces, toward one side for a
    /// positive factor and the other for a negative.
    /// </summary>
    /// <param name="factor">
    /// How far each vertex goes toward the next vertex along its way, as a part of that edge's
    /// length, above zero and under one in size, so a loop cut at a half and slid by 0.2 lies at
    /// three tenths of the way across its band.
    /// </param>
    /// <remarks>
    /// <para>
    /// A chain is read from its lower-numbered end, or from its lowest-numbered vertex toward that
    /// vertex's lower-numbered neighbor where it closes on itself, and a positive factor slides it
    /// toward the faces that run along its edges in that direction, which seen from the side the
    /// faces face is to its left. A negative factor slides it to the right. Each vertex's way is
    /// the one edge between the faces on that side, which a vertex where the faces are not
    /// four-cornered quads has none of or two, and the slide is refused there. All move from where
    /// they stood, so a loop's vertices keep their order, and the selection is as it was.
    /// </para>
    /// <para>
    /// The faces' own texture coordinates stay with their corners and are not slid, as
    /// <see cref="Move"/> leaves them, so a face with its own coordinates shows its picture
    /// stretched to follow its corners.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The factor is not above zero and under one in
    /// size.</exception>
    /// <exception cref="InvalidOperationException">
    /// No edge is selected, the selected edges branch, or a vertex has no single way across the
    /// faces beside it.
    /// </exception>
    public void Slide(float factor)
    {
        if (!(MathF.Abs(factor) > 0 && MathF.Abs(factor) < 1)) throw new ArgumentOutOfRangeException(nameof(factor), factor, "A slide's factor is above zero and under one in size, a negative one sliding the other way.");

        var sides = FacesByEdge();
        var chains = Chains(sides.Keys.Where(edge => _selectedVertices.Contains(edge.Item1) && _selectedVertices.Contains(edge.Item2)).ToArray());
        var moved = new Dictionary<int, Vector3>();
        foreach (var (chain, closed) in chains)
        {
            var order = factor < 0 ? [.. chain.AsEnumerable().Reverse()] : chain;
            for (int i = 0; i < order.Count; i++)
            {
                // The way across is read from the edge going on, or from the one coming for the
                // last.
                var (from, to) = i < order.Count - 1 ? (order[i], order[i + 1])
                    : closed ? (order[i], order[0]) : (order[i - 1], order[i]);
                var way = Across(sides, order[i], from, to);
                moved[order[i]] = Vector3.Lerp(_positions[order[i]], _positions[way], MathF.Abs(factor));
            }
        }

        foreach (var (vertex, place) in moved) _positions[vertex] = place;
        Changed();
        Did($"slide {F(factor)}");
    }

    // The faces each edge has, by the edge's two ends lower first.
    private Dictionary<(int, int), List<int>> FacesByEdge()
    {
        var sides = new Dictionary<(int, int), List<int>>();
        for (int face = 0; face < _faces.Count; face++)
        {
            var c = _faces[face].Corners;
            for (int k = 0; k < c.Length; k++)
            {
                var (from, to) = (c[k], c[(k + 1) % c.Length]);
                var key = from < to ? (from, to) : (to, from);
                if (!sides.TryGetValue(key, out var list)) sides[key] = list = [];
                list.Add(face);
            }
        }
        return sides;
    }

    private static Dictionary<int, List<int>> NeighborsOf(Dictionary<(int, int), List<int>> sides)
    {
        var neighbors = new Dictionary<int, List<int>>();
        foreach (var (low, high) in sides.Keys)
        {
            if (!neighbors.TryGetValue(low, out var lows)) neighbors[low] = lows = [];
            if (!neighbors.TryGetValue(high, out var highs)) neighbors[high] = highs = [];
            lows.Add(high);
            highs.Add(low);
        }
        return neighbors;
    }

    // Where the loop on goes from a vertex it came to by an edge, or -1 where it ends.
    private int Straight(Dictionary<(int, int), List<int>> sides, Dictionary<int, List<int>> neighbors, int before, int at)
    {
        var around = neighbors[at];
        var edge = before < at ? (before, at) : (at, before);
        var beside = sides[edge];

        // On the border, the one other border edge there is.
        if (beside.Count == 1)
        {
            var border = around.Where(n => n != before && sides[at < n ? (at, n) : (n, at)].Count == 1).ToArray();
            return border.Length == 1 ? border[0] : -1;
        }

        // Where three edges meet along the rim of a face of more than four corners, as at a
        // cylinder's cap, the rim goes on round that face.
        if (beside.Count == 2 && around.Count == 3 && beside.FirstOrDefault(face => _faces[face].Corners.Length > 4, -1) is var rim and >= 0)
        {
            var c = _faces[rim].Corners;
            var k = Array.IndexOf(c, at);
            var (one, other) = (c[(k + 1) % c.Length], c[(k + c.Length - 1) % c.Length]);
            return one == before ? other : one;
        }

        // Inside the mesh, the edge of four that shares no face with the one it came by.
        if (beside.Count != 2 || around.Count != 4 || around.Any(n => sides[at < n ? (at, n) : (n, at)].Count != 2)) return -1;
        var left = around.Where(n => n != before).ToHashSet();
        foreach (var face in beside)
        {
            var c = _faces[face].Corners;
            var k = Array.IndexOf(c, at);
            left.Remove(c[(k + 1) % c.Length]);
            left.Remove(c[(k + c.Length - 1) % c.Length]);
        }
        return left.Count == 1 ? left.First() : -1;
    }

    private static bool Same(int a, int b, (int, int) edge) => a < b ? (a, b) == edge : (b, a) == edge;

    // Where a selected vertex slides to, the other neighbor it has in the face on the left of the
    // edge from one vertex to the next, whichever of the two the vertex is.
    private int Across(Dictionary<(int, int), List<int>> sides, int vertex, int from, int to)
    {
        var key = from < to ? (from, to) : (to, from);
        foreach (var face in sides[key])
        {
            var c = _faces[face].Corners;
            var k = Array.IndexOf(c, from);
            if (c.Length != 4 || c[(k + 1) % 4] != to) continue;
            return vertex == from ? c[(k + 3) % 4] : c[(k + 2) % 4];
        }
        throw new InvalidOperationException($"No four-cornered face lies to the left of the edge from vertex {from} to vertex {to}, so vertex {vertex} has no way to slide.");
    }

    // The chains of vertices the edges make, each from its lower-numbered end or, where it closes,
    // from its lowest vertex toward that vertex's lower neighbor, with whether it closes.
    private static List<(List<int>, bool)> Chains((int, int)[] edges)
    {
        var next = new Dictionary<int, List<int>>();
        foreach (var (a, b) in edges)
        {
            if (!next.TryGetValue(a, out var ofA)) next[a] = ofA = [];
            if (!next.TryGetValue(b, out var ofB)) next[b] = ofB = [];
            ofA.Add(b);
            ofB.Add(a);
        }
        if (next.Count == 0) throw new InvalidOperationException("A slide takes selected edges, and none is selected.");
        if (next.Values.Any(list => list.Count > 2)) throw new InvalidOperationException("A slide takes loops and chains of selected edges, and the selected edges branch.");

        var chains = new List<(List<int>, bool)>();
        var done = new HashSet<int>();
        foreach (var start in next.Keys.Order())
        {
            if (done.Contains(start)) continue;
            var found = new HashSet<int> { start };
            var stack = new Stack<int>([start]);
            while (stack.Count > 0)
                foreach (var n in next[stack.Pop()])
                    if (found.Add(n)) stack.Push(n);
            done.UnionWith(found);

            var ends = found.Where(v => next[v].Count == 1).ToArray();
            var first = ends.Length > 0 ? ends.Min() : found.Min();
            var piece = new List<int>();
            var (previous, at) = (-1, first);
            while (true)
            {
                piece.Add(at);
                var onward = next[at].Where(n => n != previous).OrderBy(n => n).ToArray();
                if (onward.Length == 0 || onward[0] == first) break;
                (previous, at) = (at, onward[0]);
            }
            chains.Add((piece, ends.Length == 0));
        }
        return chains;
    }
}
