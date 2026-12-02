namespace Modeling;

/// <summary>
/// Makes the convex pieces a boolean leaves into faces again, the vertices welded, the pieces in
/// one plane, one slot and one face's texture coordinates joined along the edges they share, and
/// the corners that only lie along a straight edge taken away, so a window cut from a wall is a few
/// faces and not a hundred pieces.
/// </summary>
/// <remarks>
/// <para>
/// The partition splits a polygon where a plane crosses it, so a piece's edge often runs past a
/// corner of the piece beside it, a T-junction, where the two share no whole edge. Each edge is cut
/// at every welded vertex lying along it first, so neighbors share their edges whole, which lets
/// them be joined and leaves the mesh closed with every edge shared by two faces.
/// </para>
/// <para>
/// Two pieces are joined along an edge they share where the face that makes is one loop with no
/// vertex twice, so a face round a hole, which a face of one loop cannot be, stays two or more. A
/// corner that lies between its two neighbors on a straight line in every face it is a corner of is
/// taken away from all of them at once, which keeps the edges shared, so two boxes joined into one
/// are a box of eight vertices again.
/// </para>
/// </remarks>
internal static class FaceMerge
{
    /// <summary>
    /// A face made, its corners as indices of the welded points, and what it came from.
    /// </summary>
    internal readonly record struct Made(int[] Corners, Csg.Source Source);

    /// <summary>
    /// Welds the points, cuts the edges at their T-junctions, and joins and tidies the pieces into
    /// faces.
    /// </summary>
    /// <param name="pieces">The convex pieces a boolean left.</param>
    /// <param name="weld">
    /// How near two points are to be one, and a point an edge to lie on it.
    /// </param>
    public static (List<Csg.Point> Points, List<Made> Faces) Faces(List<Csg.Polygon> pieces, double weld)
    {
        var points = new List<Csg.Point>();
        var cells = new Dictionary<(long, long, long), List<int>>();
        var loops = new List<(List<int> Corners, Csg.Source Source)>();

        foreach (var piece in pieces)
        {
            var corners = new List<int>(piece.Points.Length);
            foreach (var point in piece.Points)
            {
                var index = Weld(point, points, cells, weld);
                if (corners.Count == 0 || corners[^1] != index) corners.Add(index);
            }

            if (corners.Count > 1 && corners[0] == corners[^1]) corners.RemoveAt(corners.Count - 1);
            if (corners.Count >= 3) loops.Add((corners, piece.Source));
        }

        Mend(loops, points, weld);

        // Joined within each group of pieces in one plane and one slot, smoothed alike. A group is
        // found by the plane its pieces lie in, sorted into cells of the plane's normal and offset,
        // so a piece is compared with the groups in the cells beside its own and not with every
        // group made.
        var groups = new List<(Csg.Point Normal, double Offset, Csg.Source Source, List<List<int>> Loops, List<bool> Second)>();
        var planes = new Dictionary<(int, int, int, long), List<int>>();
        foreach (var (corners, source) in loops)
        {
            var normal = Newell(corners, points);
            if (normal.Length < 1e-12) continue;
            normal = normal.Unit;
            var offset = Csg.Point.Dot(normal, points[corners[0]]);

            // Two normals within a millionth of a turn's cosine of each other are within 1.5 mrad,
            // which a cell of 4 mrad has beside it.
            var cell = ((int)Math.Floor(normal.X / 4e-3), (int)Math.Floor(normal.Y / 4e-3), (int)Math.Floor(normal.Z / 4e-3), (long)Math.Floor(offset / weld));
            var group = -1;
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            for (int dz = -1; dz <= 1; dz++)
            for (int dw = -1; dw <= 1; dw++)
            {
                if (!planes.TryGetValue((cell.Item1 + dx, cell.Item2 + dy, cell.Item3 + dz, cell.Item4 + dw), out var known)) continue;
                foreach (var candidate in known)
                {
                    var other = groups[candidate];
                    if (other.Source.Slot == source.Slot && other.Source.Smooth == source.Smooth && other.Source.Uvs == source.Uvs
                        && Csg.Point.Dot(other.Normal, normal) > 1 - 1e-6 && Math.Abs(other.Offset - offset) < weld
                        && (group < 0 || candidate < group)) group = candidate;
                }
            }

            if (group < 0)
            {
                groups.Add((normal, offset, source, [], []));
                group = groups.Count - 1;
                if (!planes.TryGetValue(cell, out var here)) planes[cell] = here = [];
                here.Add(group);
            }

            groups[group].Loops.Add(corners);
            groups[group].Second.Add(source.Second);
        }

        var faces = new List<(List<int> Corners, Csg.Source Source)>();
        foreach (var (_, _, source, members, second) in groups)
        {
            var joined = Join(members, second);
            foreach (var (corners, fromSecond) in joined) faces.Add((corners, source with { Second = fromSecond }));
        }

        Tidy(faces, points, weld);
        return (points, faces.Where(face => face.Corners.Count >= 3).Select(face => new Made([.. face.Corners], face.Source)).ToList());
    }

    /// <summary>
    /// The index of a point kept before within the weld of this one, or of this one kept new.
    /// </summary>
    private static int Weld(Csg.Point point, List<Csg.Point> points, Dictionary<(long, long, long), List<int>> cells, double weld)
    {
        var (cx, cy, cz) = ((long)Math.Floor(point.X / weld), (long)Math.Floor(point.Y / weld), (long)Math.Floor(point.Z / weld));
        for (int dx = -1; dx <= 1; dx++)
        for (int dy = -1; dy <= 1; dy++)
        for (int dz = -1; dz <= 1; dz++)
        {
            if (!cells.TryGetValue((cx + dx, cy + dy, cz + dz), out var near)) continue;
            foreach (var index in near)
            {
                if ((points[index] - point).Length <= weld) return index;
            }
        }

        points.Add(point);
        if (!cells.TryGetValue((cx, cy, cz), out var here)) cells[(cx, cy, cz)] = here = [];
        here.Add(points.Count - 1);
        return points.Count - 1;
    }

    /// <summary>
    /// Cuts each edge at every point lying along it, so pieces beside one another share their edges
    /// whole.
    /// </summary>
    private static void Mend(List<(List<int> Corners, Csg.Source Source)> loops, List<Csg.Point> points, double weld)
    {
        var near = new Nearby(points, weld);
        foreach (var (corners, _) in loops)
        {
            for (int i = 0; i < corners.Count; i++)
            {
                var (from, to) = (points[corners[i]], points[corners[(i + 1) % corners.Count]]);
                var along = to - from;
                var length = along.Length;
                if (length < weld) continue;
                var direction = along * (1.0 / length);

                var on = new List<(double At, int Index)>();
                foreach (var index in near.Around(from, to))
                {
                    if (index == corners[i] || index == corners[(i + 1) % corners.Count]) continue;

                    var offset = points[index] - from;
                    var at = Csg.Point.Dot(offset, direction);
                    if (at <= weld || at >= length - weld) continue;
                    if ((offset - direction * at).Length <= weld) on.Add((at, index));
                }

                if (on.Count == 0) continue;
                on.Sort((x, y) => x.At != y.At ? x.At.CompareTo(y.At) : x.Index.CompareTo(y.Index));
                corners.InsertRange(i + 1, on.Select(found => found.Index));
                i += on.Count;
            }
        }
    }

    /// <summary>
    /// The welded points sorted into cubic cells, so the points that might lie along an edge are
    /// those in the cells it passes through and not all of them.
    /// </summary>
    /// <remarks>
    /// A cell is as wide as the points are spread, a point to each cell where they fill space, a
    /// plane or a line, and never less than twice the weld, so a point within the weld of an edge
    /// is in a cell beside one the edge passes through.
    /// </remarks>
    private sealed class Nearby
    {
        private readonly Dictionary<(int, int, int), List<int>> _cells = [];
        private readonly Csg.Point _origin;
        private readonly double _size;
        private readonly int[] _seen;
        private int _visit;

        public Nearby(List<Csg.Point> points, double weld)
        {
            var (low, high) = (points[0], points[0]);
            foreach (var point in points)
            {
                low = new Csg.Point(Math.Min(low.X, point.X), Math.Min(low.Y, point.Y), Math.Min(low.Z, point.Z));
                high = new Csg.Point(Math.Max(high.X, point.X), Math.Max(high.Y, point.Y), Math.Max(high.Z, point.Z));
            }

            double[] extents = [high.X - low.X, high.Y - low.Y, high.Z - low.Z];
            var spread = extents.Where(extent => extent > 2 * weld).ToArray();
            var size = spread.Length == 0 ? 2 * weld : Math.Pow(spread.Aggregate(1.0, (all, extent) => all * extent) / points.Count, 1.0 / spread.Length);
            (_origin, _size, _seen) = (low, Math.Max(size, 2 * weld), new int[points.Count]);
            for (int i = 0; i < points.Count; i++)
            {
                var cell = CellOf(points[i]);
                if (!_cells.TryGetValue(cell, out var list)) _cells[cell] = list = [];
                list.Add(i);
            }
        }

        /// <summary>
        /// The points in the cells beside any the edge from one place to another passes through,
        /// each once.
        /// </summary>
        public IEnumerable<int> Around(Csg.Point from, Csg.Point to)
        {
            _visit++;
            var (a, b) = (CellOf(from), CellOf(to));
            var (low, high) = ((Math.Min(a.Item1, b.Item1) - 1, Math.Min(a.Item2, b.Item2) - 1, Math.Min(a.Item3, b.Item3) - 1),
                (Math.Max(a.Item1, b.Item1) + 1, Math.Max(a.Item2, b.Item2) + 1, Math.Max(a.Item3, b.Item3) + 1));
            var box = (high.Item1 - low.Item1 + 1L) * (high.Item2 - low.Item2 + 1) * (high.Item3 - low.Item3 + 1);
            var steps = (int)Math.Min(int.MaxValue / 64.0, Math.Ceiling((to - from).Length / (_size / 2))) + 1;

            // A short edge, or one running along an axis, has few cells in its box. One across the
            // space has fewer where it is walked, a step of half a cell at a time with the cells
            // round each step taken.
            if (box <= 27L * steps)
            {
                for (int x = low.Item1; x <= high.Item1; x++)
                for (int y = low.Item2; y <= high.Item2; y++)
                for (int z = low.Item3; z <= high.Item3; z++)
                    foreach (var index in In((x, y, z))) yield return index;
                yield break;
            }

            for (int step = 0; step <= steps; step++)
            {
                var at = CellOf(from + (to - from) * (Math.Min(1.0, (double)step / steps)));
                for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                    foreach (var index in In((at.Item1 + x, at.Item2 + y, at.Item3 + z))) yield return index;
            }
        }

        private IEnumerable<int> In((int, int, int) cell)
        {
            if (!_cells.TryGetValue(cell, out var list)) yield break;
            foreach (var index in list)
            {
                if (_seen[index] == _visit) continue;
                _seen[index] = _visit;
                yield return index;
            }
        }

        private (int, int, int) CellOf(Csg.Point point) =>
            ((int)Math.Floor((point.X - _origin.X) / _size), (int)Math.Floor((point.Y - _origin.Y) / _size), (int)Math.Floor((point.Z - _origin.Z) / _size));
    }

    /// <summary>
    /// Joins loops of one group along the edges they share, while the face made is one loop with no
    /// vertex twice, and says for each face made whether any piece of it was the second solid's.
    /// </summary>
    /// <remarks>
    /// Each loop in turn is joined to the first loop it can be, then looked at again from its
    /// start, the edges loops hold kept in a table that a join changes only for the two loops it
    /// joins, so the work is that of the joins and not of the joins times the loops. A pass over
    /// all of them is made again while one joined anything, since the loop a join makes can share
    /// an edge with a loop that an earlier one did not.
    /// </remarks>
    private static List<(List<int> Corners, bool Second)> Join(List<List<int>> members, List<bool> second)
    {
        var loops = members.Select((corners, i) => (Corners: corners, Second: second[i], Alive: true)).ToList();
        var refused = new HashSet<(int, int)>();
        var owner = new Dictionary<(int, int), int>();

        void Own(int loop)
        {
            var corners = loops[loop].Corners;
            for (int c = 0; c < corners.Count; c++) owner.TryAdd((corners[c], corners[(c + 1) % corners.Count]), loop);
        }

        void Disown(int loop)
        {
            var corners = loops[loop].Corners;
            for (int c = 0; c < corners.Count; c++)
            {
                var edge = (corners[c], corners[(c + 1) % corners.Count]);
                if (owner.TryGetValue(edge, out var holder) && holder == loop) owner.Remove(edge);
            }
        }

        for (int i = 0; i < loops.Count; i++) Own(i);

        var joined = true;
        while (joined)
        {
            joined = false;
            for (int i = 0; i < loops.Count; i++)
            {
                if (!loops[i].Alive) continue;
                for (int c = 0; c < loops[i].Corners.Count;)
                {
                    var corners = loops[i].Corners;
                    var (a, b) = (corners[c], corners[(c + 1) % corners.Count]);
                    if (!owner.TryGetValue((b, a), out var j) || j == i || !loops[j].Alive || refused.Contains((Math.Min(i, j), Math.Max(i, j))))
                    {
                        c++;
                        continue;
                    }

                    if (Joined(corners, loops[j].Corners, a, b) is { } together)
                    {
                        Disown(i);
                        Disown(j);
                        loops[i] = (together, loops[i].Second || loops[j].Second, true);
                        loops[j] = (loops[j].Corners, loops[j].Second, false);
                        Own(i);
                        (joined, c) = (true, 0);
                    }
                    else
                    {
                        refused.Add((Math.Min(i, j), Math.Max(i, j)));
                        c++;
                    }
                }
            }
        }

        return loops.Where(loop => loop.Alive).Select(loop => (loop.Corners, loop.Second)).ToList();
    }

    /// <summary>
    /// The loop two loops make joined along the edge one runs from a to b and the other back, the
    /// spikes left where they shared more than one edge folded away, or nothing where it holds a
    /// vertex twice and so is no face.
    /// </summary>
    private static List<int>? Joined(List<int> first, List<int> second, int a, int b)
    {
        var loop = new List<int>(first.Count + second.Count);
        var start = first.IndexOf(b);
        for (int k = 0; k < first.Count - 1; k++) loop.Add(first[(start + k) % first.Count]);
        start = second.IndexOf(a);
        for (int k = 0; k < second.Count - 1; k++) loop.Add(second[(start + k) % second.Count]);

        // An edge out and straight back, where the two shared a run of edges, folded away.
        var folded = true;
        while (folded && loop.Count >= 3)
        {
            folded = false;
            for (int i = 0; i < loop.Count; i++)
            {
                var before = loop[(i + loop.Count - 1) % loop.Count];
                var after = loop[(i + 1) % loop.Count];
                if (before != after) continue;

                loop.RemoveAt(i);
                loop.RemoveAt(i % loop.Count);
                folded = true;
                break;
            }
        }

        return loop.Count >= 3 && loop.Distinct().Count() == loop.Count ? loop : null;
    }

    /// <summary>
    /// Takes away each corner that lies between its neighbors on a straight line in every face it
    /// is a corner of.
    /// </summary>
    private static void Tidy(List<(List<int> Corners, Csg.Source Source)> faces, List<Csg.Point> points, double weld)
    {
        var taken = true;
        while (taken)
        {
            taken = false;
            var places = new Dictionary<int, List<int>>();
            for (int f = 0; f < faces.Count; f++)
            {
                foreach (var corner in faces[f].Corners)
                {
                    if (!places.TryGetValue(corner, out var list)) places[corner] = list = [];
                    list.Add(f);
                }
            }

            foreach (var (corner, inFaces) in places)
            {
                var straight = inFaces.All(f =>
                {
                    var corners = faces[f].Corners;
                    if (corners.Count <= 3) return false;
                    var at = corners.IndexOf(corner);
                    var (before, here, after) = (points[corners[(at + corners.Count - 1) % corners.Count]], points[corner], points[corners[(at + 1) % corners.Count]]);
                    var run = after - before;
                    return run.Length > weld
                        && Csg.Point.Cross(here - before, run).Length <= weld * run.Length
                        && Csg.Point.Dot(here - before, after - here) > 0;
                });

                if (!straight) continue;
                foreach (var f in inFaces) faces[f].Corners.Remove(corner);
                taken = true;
            }
        }
    }

    private static Csg.Point Newell(List<int> corners, List<Csg.Point> points)
    {
        double x = 0, y = 0, z = 0;
        for (int i = 0; i < corners.Count; i++)
        {
            var (a, b) = (points[corners[i]], points[corners[(i + 1) % corners.Count]]);
            x += (a.Y - b.Y) * (a.Z + b.Z);
            y += (a.Z - b.Z) * (a.X + b.X);
            z += (a.X - b.X) * (a.Y + b.Y);
        }

        return new Csg.Point(x, y, z);
    }
}
