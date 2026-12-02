using System.Numerics;

namespace Modeling;

// Seams marked on edges, the islands of faces they cut the mesh into, each flattened by a least
// squares conformal map and the islands packed into the unit square at one density, each a line of
// the recipe, so a saved model's coordinates are made again with its shape.
public sealed partial class EditMesh
{
    // The edges marked as seams, as vertex pairs with the lower first. A pair no face has any
    // longer is kept until a numbering drops it and is read as no seam.
    private readonly HashSet<(int Low, int High)> _seams = [];

    /// <summary>How many of the mesh's edges are marked as seams.</summary>
    public int SeamCount => _seams.Count(edge => EdgeUses().ContainsKey(edge));

    /// <summary>Whether the edge between two vertices is marked as a seam.</summary>
    /// <param name="a">One end of the edge.</param>
    /// <param name="b">The other end.</param>
    public bool IsSeam(int a, int b)
    {
        var edge = a < b ? (a, b) : (b, a);
        return _seams.Contains(edge) && EdgeUses().ContainsKey(edge);
    }

    /// <summary>Marks the selected edges as seams, which an unwrap does not carry a face
    /// across.</summary>
    /// <remarks>
    /// An edge is selected where both its ends are, as everywhere in the selection. A seam stays
    /// where it is marked as the mesh is moved, and goes where an operation takes its edge away,
    /// so a cut that splits an edge leaves its halves unmarked.
    /// </remarks>
    /// <exception cref="InvalidOperationException">No edge is selected.</exception>
    public void MarkSeams()
    {
        _seams.UnionWith(SelectedEdgeKeys());
        Changed();
        Did("seam");
    }

    /// <summary>Takes the seams off the selected edges.</summary>
    /// <exception cref="InvalidOperationException">No edge is selected.</exception>
    public void UnmarkSeams()
    {
        _seams.ExceptWith(SelectedEdgeKeys());
        Changed();
        Did("seam remove");
    }

    /// <summary>Takes every seam off the mesh.</summary>
    public void ClearSeams()
    {
        _seams.Clear();
        Changed();
        Did("seam clear");
    }

    private List<(int Low, int High)> SelectedEdgeKeys()
    {
        var edges = EdgeUses().Keys.Where(edge => _selectedVertices.Contains(edge.Low) && _selectedVertices.Contains(edge.High)).Order().ToList();
        return edges.Count > 0 ? edges : throw new InvalidOperationException("No edge is selected, so there is none to mark or unmark as a seam.");
    }

    /// <summary>
    /// How much the selected faces' coordinates stretch against one another, the most texels a
    /// meter a face has over the fewest, one where they are even.
    /// </summary>
    /// <remarks>
    /// A face's density is the square root of the area its coordinates cover over the area it
    /// covers in square meters, so a face squeezed to half its width in one direction has the
    /// square root of a half, and a face whose coordinates collapse to a line has none, which makes
    /// the spread infinite. Every face is measured where none is selected. Faces of no area are
    /// left out, and none left gives one.
    /// </remarks>
    public float UvDensitySpread()
    {
        double low = double.MaxValue, high = 0;
        var faces = _selectedFaces.Count > 0 ? _selectedFaces.Order().ToArray() : Enumerable.Range(0, _faces.Count).ToArray();
        foreach (var index in faces)
        {
            var area = Newell(_faces[index].Corners).Length() / 2.0;
            if (area < 1e-12) continue;
            var density = Math.Sqrt(Math.Abs(Shoelace(UvsOf(index))) / area);
            (low, high) = (Math.Min(low, density), Math.Max(high, density));
        }
        if (high == 0 && low == double.MaxValue) return 1f;
        return low <= 0 ? float.PositiveInfinity : (float)(high / low);
    }

    /// <summary>
    /// Flattens each island of the selected faces the seams cut, and packs the islands into the
    /// unit square.
    /// </summary>
    /// <param name="margin">
    /// The gap kept between islands and from the square's sides, as a fraction of the square, from
    /// zero up to under a quarter.
    /// </param>
    /// <remarks>
    /// An island is a set of faces that meet along edges no seam lies on, and the border of the
    /// selection cuts as a seam does. Each is flattened by the least squares conformal map of Lévy
    /// and others, which keeps angles as near as an island that does not lie flat allows, with two
    /// far apart border vertices fixed to take away the scale, the turn and the shift. A vertex a
    /// seam passes takes a place for each side of it. Every island is then scaled to cover the area
    /// it has in square meters, so they have one density, turned to the narrowest box it fits in
    /// and packed in rows by one factor, as large as lets them all in.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// No face is selected, an island has no border to fix, since a closed surface with no seam has
    /// nowhere to open, or an island's faces have no area.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">The margin is out of range.</exception>
    public void UvUnwrap(float margin = DefaultMargin)
    {
        CheckMargin(margin);
        var islands = IslandsOfSelection();
        var flat = islands.Select(Flatten).ToList();
        Pack(flat, margin);
        Place(flat);
        Did($"uv unwrap {F(margin)}");
    }

    /// <summary>
    /// Packs the islands of the selected faces, as their coordinates are, into the unit square.
    /// </summary>
    /// <param name="margin">The gap kept, as <see cref="UvUnwrap"/> takes it.</param>
    /// <remarks>
    /// The islands are those <see cref="UvUnwrap"/> finds, each turned to the narrowest box it fits
    /// in, and one factor scales them all, so the densities they have against one another are kept.
    /// </remarks>
    /// <exception cref="InvalidOperationException">No face is selected.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The margin is out of range.</exception>
    public void UvPack(float margin = DefaultMargin)
    {
        CheckMargin(margin);
        var flat = IslandsOfSelection().Select(island => new Flat(island.Faces, island.Faces.Select(face => UvsOf(face)).ToArray())).ToList();
        Pack(flat, margin);
        Place(flat);
        Did($"uv pack {F(margin)}");
    }

    /// <summary>The margin an unwrap and a pack keep by default, a hundredth of the
    /// square.</summary>
    public const float DefaultMargin = 0.01f;

    private static void CheckMargin(float margin)
    {
        if (!(margin >= 0f && margin < 0.25f))
            throw new ArgumentOutOfRangeException(nameof(margin), margin, "A margin is a fraction of the square, from zero up to under a quarter.");
    }

    /// <summary>A set of faces that meet across edges no seam lies on, with the corners that
    /// meet.</summary>
    private sealed class Island(int[] faces, int[] corners, int[] unknowns, bool[] border)
    {
        /// <summary>The faces, in order of their number.</summary>
        public readonly int[] Faces = faces;

        /// <summary>For each face, where its first corner is among all the island's
        /// corners.</summary>
        public readonly int[] Corners = corners;

        /// <summary>For each corner of the island, which vertex of the flattened island it
        /// is.</summary>
        public readonly int[] Unknowns = unknowns;

        /// <summary>For each corner of the island, whether an edge it starts or ends is on the
        /// border.</summary>
        public readonly bool[] Border = border;
    }

    /// <summary>An island's faces and the coordinates of their corners.</summary>
    private sealed class Flat(int[] faces, Vector2[][] uvs)
    {
        public readonly int[] Faces = faces;
        public readonly Vector2[][] Uvs = uvs;
    }

    private List<Island> IslandsOfSelection()
    {
        if (_selectedFaces.Count == 0) throw new InvalidOperationException("No face is selected, so there is nothing to unwrap or pack.");

        var faces = _selectedFaces.Order().ToArray();
        var offset = new int[faces.Length + 1];
        for (int i = 0; i < faces.Length; i++) offset[i + 1] = offset[i] + _faces[faces[i]].Corners.Length;

        var (face, corner) = (new Joined(faces.Length), new Joined(offset[^1]));
        var onEdge = new Dictionary<(int Low, int High), List<(int Face, int Corner)>>();
        for (int i = 0; i < faces.Length; i++)
        {
            var corners = _faces[faces[i]].Corners;
            for (int k = 0; k < corners.Length; k++)
            {
                var (a, b) = (corners[k], corners[(k + 1) % corners.Length]);
                var key = a < b ? (a, b) : (b, a);
                if (!onEdge.TryGetValue(key, out var uses)) onEdge[key] = uses = [];
                uses.Add((i, k));
            }
        }

        var border = new bool[offset[^1]];
        foreach (var (key, uses) in onEdge)
        {
            if (uses.Count == 2 && !_seams.Contains(key))
            {
                var ((one, at), (other, to)) = (uses[0], uses[1]);
                var (oneCorners, otherCorners) = (_faces[faces[one]].Corners, _faces[faces[other]].Corners);
                face.Union(one, other);
                var (start, end) = ((at, (at + 1) % oneCorners.Length), (to, (to + 1) % otherCorners.Length));
                var same = oneCorners[start.Item1] == otherCorners[end.Item1] ? (end.Item1, end.Item2) : (end.Item2, end.Item1);
                corner.Union(offset[one] + start.Item1, offset[other] + same.Item1);
                corner.Union(offset[one] + start.Item2, offset[other] + same.Item2);
                continue;
            }
            foreach (var (member, at) in uses)
            {
                border[offset[member] + at] = true;
                border[offset[member] + (at + 1) % _faces[faces[member]].Corners.Length] = true;
            }
        }

        var islands = new List<Island>();
        var number = new Dictionary<int, int>();
        var members = new List<List<int>>();
        for (int i = 0; i < faces.Length; i++)
        {
            var root = face.Find(i);
            if (!number.TryGetValue(root, out var which))
            {
                number[root] = which = members.Count;
                members.Add([]);
            }
            members[which].Add(i);
        }

        foreach (var member in members)
        {
            var (ids, starts) = (new Dictionary<int, int>(), new int[member.Count]);
            var (unknowns, edge, count) = (new List<int>(), new List<bool>(), 0);
            for (int i = 0; i < member.Count; i++)
            {
                starts[i] = count;
                for (int k = 0; k < _faces[faces[member[i]]].Corners.Length; k++)
                {
                    var node = offset[member[i]] + k;
                    var root = corner.Find(node);
                    if (!ids.TryGetValue(root, out var id)) ids[root] = id = ids.Count;
                    unknowns.Add(id);
                    edge.Add(border[node]);
                    count++;
                }
            }
            islands.Add(new Island([.. member.Select(i => faces[i])], starts, [.. unknowns], [.. edge]));
        }
        return islands;
    }

    /// <summary>A union-find over numbers from zero.</summary>
    private sealed class Joined(int count)
    {
        private readonly int[] _parent = Enumerable.Range(0, count).ToArray();

        public int Find(int node)
        {
            while (_parent[node] != node) node = _parent[node] = _parent[_parent[node]];
            return node;
        }

        public void Union(int a, int b)
        {
            (a, b) = (Find(a), Find(b));
            if (a != b) _parent[Math.Max(a, b)] = Math.Min(a, b);
        }
    }

    /// <summary>
    /// Flattens an island by the least squares conformal map, scaled to the area it has in square
    /// meters, and laid in the way the world-aligned default lays a face with the same winding.
    /// </summary>
    private Flat Flatten(Island island)
    {
        var unknowns = island.Unknowns.Max() + 1;
        var places = new Vector3[unknowns];
        var corner = 0;
        foreach (var index in island.Faces)
            foreach (var vertex in _faces[index].Corners) places[island.Unknowns[corner++]] = _positions[vertex];

        var pinned = PinsOf(island, places);

        var rows = new List<(int[] Columns, double[] Values)>();
        double area = 0;
        for (int i = 0; i < island.Faces.Length; i++)
        {
            var face = _faces[island.Faces[i]];
            var triangles = EarClipping.Cut([.. face.Corners.Select(vertex => _positions[vertex])], Newell(face.Corners));
            for (int t = 0; t < triangles.Length; t += 3)
            {
                var ids = new int[3];
                for (int j = 0; j < 3; j++) ids[j] = island.Unknowns[island.Corners[i] + triangles[t + j]];
                area += AddRows(rows, unknowns, places[ids[0]], places[ids[1]], places[ids[2]], ids);
            }
        }
        if (area < 1e-12) throw new InvalidOperationException("An island's faces have no area to flatten.");

        // The first pin is the origin and the second lies along u at its distance in meters, which
        // the zeros the array starts with already give the first.
        var x = new double[2 * unknowns];
        x[pinned.Second] = (places[pinned.First] - places[pinned.Second]).Length();
        var fixedAt = new bool[2 * unknowns];
        foreach (var pin in new[] { pinned.First, pinned.Second })
        {
            fixedAt[pin] = true;
            fixedAt[unknowns + pin] = true;
        }
        Solve(rows, fixedAt, x);

        var uvs = new Vector2[island.Faces.Length][];
        double covered = 0, absolute = 0;
        for (int i = 0; i < island.Faces.Length; i++)
        {
            var count = _faces[island.Faces[i]].Corners.Length;
            uvs[i] = new Vector2[count];
            for (int k = 0; k < count; k++)
            {
                var id = island.Unknowns[island.Corners[i] + k];
                uvs[i][k] = new((float)x[id], (float)x[unknowns + id]);
            }
            covered += Shoelace(uvs[i]);
            absolute += Math.Abs(Shoelace(uvs[i]));
        }
        if (absolute < 1e-12) throw new InvalidOperationException("An island's flattening has no area, so it cannot be scaled to meters.");

        // The map keeps angles and so turns faces the way the surface does, which the default's
        // coordinates may lay the other way, and the picture would read in a mirror.
        var reference = Shoelace(DefaultUvs(_faces[island.Faces[0]]));
        var mirror = reference != 0 && (reference < 0) != (covered < 0);
        var scale = (float)Math.Sqrt(area / absolute);
        foreach (var face in uvs)
            for (int k = 0; k < face.Length; k++) face[k] = new(face[k].X * scale, (mirror ? -face[k].Y : face[k].Y) * scale);
        return new Flat(island.Faces, uvs);
    }

    /// <summary>
    /// Two border vertices far apart, found as the farthest border vertex from the first and the
    /// farthest from that, which the flattening fixes.
    /// </summary>
    private static (int First, int Second) PinsOf(Island island, Vector3[] places)
    {
        var border = new List<int>();
        var seen = new HashSet<int>();
        for (int corner = 0; corner < island.Border.Length; corner++)
            if (island.Border[corner] && seen.Add(island.Unknowns[corner])) border.Add(island.Unknowns[corner]);
        if (border.Count == 0)
            throw new InvalidOperationException("An island has no border to fix it by, so a closed surface with no seam is not unwrapped, and a seam opens it.");

        int Farthest(int from) => border.MaxBy(id => (places[id] - places[from]).LengthSquared());
        var near = Farthest(border[0]);
        var far = Farthest(near);
        return (near, far) is var pins && (places[pins.near] - places[pins.far]).LengthSquared() > 1e-12
            ? pins
            : throw new InvalidOperationException("An island's border lies at one point, which gives it no scale to flatten by.");
    }

    /// <summary>
    /// Adds the two rows a triangle gives, which say that its coordinates' gradients are a quarter
    /// turn apart as a conformal map's are, and returns its area.
    /// </summary>
    private static double AddRows(List<(int[] Columns, double[] Values)> rows, int unknowns, Vector3 a, Vector3 b, Vector3 c, int[] ids)
    {
        var edge = b - a;
        var cross = Vector3.Cross(edge, c - a);
        var length = edge.Length();
        var normal = cross.Length();
        if (length < 1e-9f || normal < 1e-9f) return 0;

        var across = Vector3.Normalize(edge);
        var up = Vector3.Cross(cross / normal, across);
        var local = new (double X, double Y)[]
        {
            (0, 0), (length, 0), (Vector3.Dot(c - a, across), Vector3.Dot(c - a, up)),
        };
        var twice = local[0].X * (local[1].Y - local[2].Y) + local[1].X * (local[2].Y - local[0].Y) + local[2].X * (local[0].Y - local[1].Y);
        var weight = 1.0 / Math.Sqrt(twice);
        var columns = new int[6];
        var real = new double[6];
        var imaginary = new double[6];
        for (int j = 0; j < 3; j++)
        {
            var (next, last) = (local[(j + 1) % 3], local[(j + 2) % 3]);
            var (wr, wi) = ((last.X - next.X) * weight, (last.Y - next.Y) * weight);
            (columns[j], columns[j + 3]) = (ids[j], unknowns + ids[j]);
            (real[j], real[j + 3]) = (wr, -wi);
            (imaginary[j], imaginary[j + 3]) = (wi, wr);
        }
        rows.Add((columns, real));
        rows.Add(((int[])columns.Clone(), imaginary));
        return twice / 2;
    }

    /// <summary>
    /// Finds the free coordinates that make the rows least, by the conjugate gradient method on the
    /// least squares problem, which needs no matrix made.
    /// </summary>
    private static void Solve(List<(int[] Columns, double[] Values)> rows, bool[] fixedAt, double[] x)
    {
        double[] Times(double[] vector)
        {
            var product = new double[rows.Count];
            for (int r = 0; r < rows.Count; r++)
            {
                var (columns, values) = rows[r];
                double sum = 0;
                for (int k = 0; k < columns.Length; k++) sum += values[k] * vector[columns[k]];
                product[r] = sum;
            }
            return product;
        }

        double[] TransposeTimes(double[] residual)
        {
            var product = new double[x.Length];
            for (int r = 0; r < rows.Count; r++)
            {
                var (columns, values) = rows[r];
                for (int k = 0; k < columns.Length; k++)
                    if (!fixedAt[columns[k]]) product[columns[k]] -= values[k] * residual[r];
            }
            return product;
        }

        var residual = Times(x);
        var gradient = TransposeTimes(residual);
        var direction = (double[])gradient.Clone();
        var gamma = gradient.Sum(g => g * g);
        var first = gamma;
        for (int step = 0; step < 20000 && gamma > 1e-22 * Math.Max(first, 1e-300) && gamma > 0; step++)
        {
            var moved = Times(direction);
            var along = moved.Sum(m => m * m);
            if (along <= 0) break;

            var alpha = gamma / along;
            for (int i = 0; i < x.Length; i++) x[i] += alpha * direction[i];
            for (int r = 0; r < residual.Length; r++) residual[r] += alpha * moved[r];

            gradient = TransposeTimes(residual);
            var next = gradient.Sum(g => g * g);
            var beta = next / gamma;
            gamma = next;
            for (int i = 0; i < direction.Length; i++) direction[i] = gradient[i] + beta * direction[i];
        }
    }

    /// <summary>
    /// Turns each island to the narrowest box it fits in and lays the islands in rows in the unit
    /// square, all scaled by one factor, the largest that lets them in.
    /// </summary>
    private static void Pack(List<Flat> islands, float margin)
    {
        var sizes = new (float Width, float Height)[islands.Count];
        for (int i = 0; i < islands.Count; i++) sizes[i] = Straighten(islands[i]);

        var order = Enumerable.Range(0, islands.Count).OrderByDescending(i => sizes[i].Height).ThenBy(i => i).ToArray();
        var spot = new Vector2[islands.Count];

        bool Fits(float factor, bool keep)
        {
            float x = margin, y = margin, row = 0;
            foreach (var i in order)
            {
                var (width, height) = (sizes[i].Width * factor, sizes[i].Height * factor);
                if (width + 2 * margin > 1f || height + 2 * margin > 1f) return false;
                if (x + width + margin > 1f)
                {
                    (x, y, row) = (margin, y + row + margin, 0);
                }
                if (y + height + margin > 1f) return false;
                spot[i] = new(x, y);
                x += width + margin;
                row = Math.Max(row, height);
            }
            return true;
        }

        float low = 0, high = (1f - 2 * margin) / Math.Max(sizes.Max(s => s.Width), 1e-9f);
        for (int step = 0; step < 48; step++)
        {
            var middle = (low + high) / 2;
            if (Fits(middle, false)) low = middle;
            else high = middle;
        }
        Fits(low, true);

        for (int i = 0; i < islands.Count; i++)
            foreach (var face in islands[i].Uvs)
                for (int k = 0; k < face.Length; k++) face[k] = face[k] * low + spot[i];
    }

    /// <summary>
    /// Turns an island to the box of the least area its coordinates fit in, longer than it is high,
    /// and moves it to the origin, returning the box's size.
    /// </summary>
    private static (float Width, float Height) Straighten(Flat island)
    {
        var points = island.Uvs.SelectMany(face => face).Distinct().ToList();
        var hull = Hull(points);
        double best = double.MaxValue, turn = 0;
        for (int i = 0; i < hull.Count && hull.Count > 2; i++)
        {
            var side = hull[(i + 1) % hull.Count] - hull[i];
            var angle = Math.Atan2(side.Y, side.X);
            var area = BoxOf(hull, angle) is var (w, h) ? (double)w * h : double.MaxValue;
            if (area < best - 1e-12)
                (best, turn) = (area, angle);
        }

        var (width, height) = BoxOf(hull.Count > 0 ? hull : points, turn);
        if (height > width)
        {
            turn += Math.PI / 2;
            (width, height) = BoxOf(hull.Count > 0 ? hull : points, turn);
        }

        var (sin, cos) = Math.SinCos(-turn);
        Vector2 Turned(Vector2 p) => new((float)(p.X * cos - p.Y * sin), (float)(p.X * sin + p.Y * cos));
        var low = new Vector2(float.MaxValue);
        foreach (var face in island.Uvs)
            for (int k = 0; k < face.Length; k++)
            {
                face[k] = Turned(face[k]);
                low = Vector2.Min(low, face[k]);
            }
        foreach (var face in island.Uvs)
            for (int k = 0; k < face.Length; k++) face[k] -= low;
        return (width, height);
    }

    private static (float Width, float Height) BoxOf(List<Vector2> points, double turn)
    {
        var (sin, cos) = Math.SinCos(-turn);
        double lowX = double.MaxValue, lowY = double.MaxValue, highX = double.MinValue, highY = double.MinValue;
        foreach (var p in points)
        {
            var (x, y) = (p.X * cos - p.Y * sin, p.X * sin + p.Y * cos);
            (lowX, highX) = (Math.Min(lowX, x), Math.Max(highX, x));
            (lowY, highY) = (Math.Min(lowY, y), Math.Max(highY, y));
        }
        return ((float)(highX - lowX), (float)(highY - lowY));
    }

    /// <summary>The convex hull of points, counterclockwise, by Andrew's monotone chain.</summary>
    private static List<Vector2> Hull(List<Vector2> points)
    {
        var sorted = points.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();
        if (sorted.Count < 3) return sorted;

        static float Turn(Vector2 o, Vector2 a, Vector2 b) => (a.X - o.X) * (b.Y - o.Y) - (a.Y - o.Y) * (b.X - o.X);
        var hull = new List<Vector2>();
        foreach (var p in sorted)
        {
            while (hull.Count >= 2 && Turn(hull[^2], hull[^1], p) <= 0) hull.RemoveAt(hull.Count - 1);
            hull.Add(p);
        }
        var lower = hull.Count + 1;
        for (int i = sorted.Count - 2; i >= 0; i--)
        {
            while (hull.Count >= lower && Turn(hull[^2], hull[^1], sorted[i]) <= 0) hull.RemoveAt(hull.Count - 1);
            hull.Add(sorted[i]);
        }
        hull.RemoveAt(hull.Count - 1);
        return hull;
    }

    private void Place(List<Flat> islands)
    {
        foreach (var island in islands)
            for (int i = 0; i < island.Faces.Length; i++) _faces[island.Faces[i]].Uvs = island.Uvs[i];
        Changed();
    }
}
