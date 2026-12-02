using System.Numerics;

namespace Modeling;

/// <summary>
/// Cuts a face of any count into triangles, the way an edit mesh is built and triangulated.
/// </summary>
/// <remarks>
/// <para>
/// Ear clipping, which cuts a concave face right where a fan from one corner would lay triangles
/// outside it, as a fan of a staircase's side or an arch's front would. The face is laid flat
/// across the axis its normal is nearest and turned counterclockwise there, and an ear is a corner
/// whose two neighbors make a triangle that turns the same way and holds no other corner of what is
/// left, inside or on its sides.
/// </para>
/// <para>
/// The ear cut is the first in the order of the corners left, from the first, so the same face is
/// cut into the same triangles wherever it is cut, and a recipe that triangulates and then picks a
/// face by its index picks the same one each time it runs. A boolean asks for the ear with the
/// shortest diagonal instead, the first of those the same length, so a face of a hundred corners
/// is not cut into a fan of long thin triangles from one corner, whose crossings with a later cut
/// land off the lines they belong to by more than the join, as a wall of 200 m with windows cut
/// along it left open. A face left with no ear, which only one
/// whose corners double back on themselves is, is finished as a fan of what is left, so every face
/// of n corners gives n - 2 triangles.
/// </para>
/// <para>
/// A face of more than <see cref="Small"/> corners is cut by keeping what each corner is, an ear
/// or not and the corner that stopped it being one, and looking again only at the corners beside
/// the one cut and those that corner stopped, the ears kept in a queue ordered by the rule above
/// and the corners inside a triangle found through a grid over the face. It gives the triangles
/// the scan of every corner gives, a face of twenty thousand corners cut in a few tens of
/// milliseconds where the scan took minutes.
/// </para>
/// </remarks>
internal static class EarClipping
{
    /// <summary>
    /// The triangles of a face, three corners each, as positions in its loop, wound as it is.
    /// </summary>
    /// <param name="corners">The face's corners, in order round it.</param>
    /// <param name="normal">The way it faces, of any length.</param>
    /// <param name="shortest">
    /// Whether the ear cut is the one whose diagonal is shortest, and not the first.
    /// </param>
    public static int[] Cut(ReadOnlySpan<Vector3> corners, Vector3 normal, bool shortest = false)
    {
        var count = corners.Length;
        var triangles = new int[(count - 2) * 3];
        if (count == 3)
        {
            (triangles[0], triangles[1], triangles[2]) = (0, 1, 2);
            return triangles;
        }

        var flat = Flatten(corners, normal);
        return count <= Small ? CutSmall(flat, triangles, shortest) : CutLarge(flat, triangles, shortest);
    }

    /// <summary>
    /// The count of corners up to which a face is cut by looking at every corner each time, which
    /// is the cheaper of the two ways for the quads and small polygons nearly every face is.
    /// </summary>
    internal const int Small = 24;

    // Looks at every corner left each time round, a face of n corners costing n cubed where the
    // shortest diagonal is asked for, which a face of a few corners does not feel.
    private static int[] CutSmall(Vector2[] flat, int[] triangles, bool shortest)
    {
        var left = Enumerable.Range(0, flat.Length).ToList();
        var written = 0;
        while (left.Count > 3)
        {
            var cut = -1;
            var best = float.MaxValue;
            for (int i = 0; i < left.Count && (shortest || cut < 0); i++)
            {
                if (!IsEar(flat, left, i)) continue;
                var diagonal = (flat[left[(i + left.Count - 1) % left.Count]] - flat[left[(i + 1) % left.Count]]).LengthSquared();
                if (!shortest || diagonal < best) (cut, best) = (i, diagonal);
            }

            // Nothing turns the face's way with nothing inside it, so what is left doubles back on
            // itself, and a fan of it gives the count of triangles if not their shape.
            if (cut < 0) break;

            triangles[written++] = left[(cut + left.Count - 1) % left.Count];
            triangles[written++] = left[cut];
            triangles[written++] = left[(cut + 1) % left.Count];
            left.RemoveAt(cut);
        }

        for (int i = 1; i < left.Count - 1; i++)
        {
            triangles[written++] = left[0];
            triangles[written++] = left[i];
            triangles[written++] = left[i + 1];
        }
        return triangles;
    }

    // The same cut by the same rule, found without looking at every corner each time. Whether a
    // corner is an ear is a fact about its two neighbors and about what lies inside the triangle
    // they make, so it is worked out once and again only for the two corners beside one that is
    // cut, and for the corners that a cut corner was the one found inside, each kept in a queue by
    // its diagonal and its place in the loop. What lies inside a triangle is asked of a grid laid
    // over the corners, which only the cells the triangle's box covers are searched of, so a face
    // of twenty thousand corners costs about as many looks as it has corners, a few times over.
    private static int[] CutLarge(Vector2[] flat, int[] triangles, bool shortest)
    {
        var count = flat.Length;
        var grid = new Grid(flat);
        var before = new int[count];
        var after = new int[count];
        var alive = new bool[count];
        var stamp = new int[count];
        var blocker = new int[count];
        var blocked = new List<int>?[count];
        var queue = new PriorityQueue<(int Corner, int Stamp), (float Diagonal, int Corner)>();
        for (int i = 0; i < count; i++)
        {
            (before[i], after[i], alive[i]) = ((i + count - 1) % count, (i + 1) % count, true);
            blocker[i] = -1;
        }

        // Works out whether a corner is an ear now, and queues it where it is.
        void Settle(int at)
        {
            stamp[at]++;
            blocker[at] = -1;
            var (a, b, c) = (flat[before[at]], flat[at], flat[after[at]]);
            if (Turn(a, b, c) <= 0) return;

            var inside = grid.FindInside(flat, a, b, c);
            if (inside >= 0)
            {
                blocker[at] = inside;
                (blocked[inside] ??= []).Add(at);
                return;
            }

            queue.Enqueue((at, stamp[at]), (shortest ? (a - c).LengthSquared() : 0, at));
        }

        for (int i = 0; i < count; i++) Settle(i);

        var written = 0;
        var left = count;
        while (left > 3)
        {
            var cut = -1;
            while (queue.TryDequeue(out var found, out _))
            {
                if (!alive[found.Corner] || found.Stamp != stamp[found.Corner]) continue;
                cut = found.Corner;
                break;
            }

            // As the cut of a few corners, a face with no ear left is finished as a fan.
            if (cut < 0) break;

            var (previous, next) = (before[cut], after[cut]);
            triangles[written++] = previous;
            triangles[written++] = cut;
            triangles[written++] = next;
            alive[cut] = false;
            grid.Remove(flat[cut], cut);
            (after[previous], before[next]) = (next, previous);
            left--;
            if (left == 3) break;

            Settle(previous);
            Settle(next);
            if (blocked[cut] is { } waiting)
                foreach (var w in waiting)
                    if (alive[w] && blocker[w] == cut && w != previous && w != next) Settle(w);
        }

        var rest = Enumerable.Range(0, count).Where(corner => alive[corner]).ToArray();
        for (int i = 1; i < rest.Length - 1; i++)
        {
            triangles[written++] = rest[0];
            triangles[written++] = rest[i];
            triangles[written++] = rest[i + 1];
        }
        return triangles;
    }

    /// <summary>
    /// The face laid flat across the axis its normal is nearest, in the two other coordinates in
    /// the order that keeps it counterclockwise, so an ear is a corner that turns left.
    /// </summary>
    private static Vector2[] Flatten(ReadOnlySpan<Vector3> corners, Vector3 normal)
    {
        float x = MathF.Abs(normal.X), y = MathF.Abs(normal.Y), z = MathF.Abs(normal.Z);
        var flat = new Vector2[corners.Length];
        for (int i = 0; i < corners.Length; i++)
        {
            var point = corners[i];
            // Seen from the side the normal points to, (y, z) turns counterclockwise about +X, (z,
            // x) about +Y and (x, y) about +Z, and the pair swaps where the normal points the other
            // way.
            flat[i] = x >= y && x >= z ? (normal.X >= 0 ? new Vector2(point.Y, point.Z) : new Vector2(point.Z, point.Y))
                : y >= z ? (normal.Y >= 0 ? new Vector2(point.Z, point.X) : new Vector2(point.X, point.Z))
                : normal.Z >= 0 ? new Vector2(point.X, point.Y) : new Vector2(point.Y, point.X);
        }
        return flat;
    }

    private static bool IsEar(Vector2[] flat, List<int> left, int at)
    {
        var a = flat[left[(at + left.Count - 1) % left.Count]];
        var b = flat[left[at]];
        var c = flat[left[(at + 1) % left.Count]];

        // A corner that turns right, or not at all, is no ear, since the triangle it would cut lies
        // outside the face or has no area.
        if (Turn(a, b, c) <= 0) return false;

        for (int i = 0; i < left.Count; i++)
        {
            var point = flat[left[i]];
            if (i == at || point.Equals(a) || point.Equals(b) || point.Equals(c)) continue;
            if (Turn(a, b, point) >= 0 && Turn(b, c, point) >= 0 && Turn(c, a, point) >= 0) return false;
        }
        return true;
    }

    /// <summary>Twice the area of a triangle, positive where it turns counterclockwise.</summary>
    private static float Turn(Vector2 a, Vector2 b, Vector2 c) => (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);

    /// <summary>
    /// The corners of a face sorted into square cells over their box, so the corners inside a
    /// triangle are looked for in the cells its box covers and not among all of them.
    /// </summary>
    private sealed class Grid
    {
        private readonly float _left, _bottom, _width, _height;
        private readonly int _across;
        private readonly List<int>[] _cells;

        public Grid(Vector2[] flat)
        {
            var (low, high) = (flat[0], flat[0]);
            foreach (var point in flat)
            {
                low = Vector2.Min(low, point);
                high = Vector2.Max(high, point);
            }

            _across = Math.Max(1, (int)MathF.Sqrt(flat.Length));
            (_left, _bottom) = (low.X, low.Y);
            // A face with no extent one way, a row of corners along a line, is one cell that way.
            (_width, _height) = ((high.X - low.X) / _across, (high.Y - low.Y) / _across);
            _cells = new List<int>[_across * _across];
            for (int i = 0; i < flat.Length; i++)
            {
                var cell = CellOf(flat[i]);
                (_cells[cell] ??= []).Add(i);
            }
        }

        public void Remove(Vector2 point, int corner)
        {
            var cell = _cells[CellOf(point)];
            var at = cell.IndexOf(corner);
            (cell[at], cell[^1]) = (cell[^1], cell[at]);
            cell.RemoveAt(cell.Count - 1);
        }

        /// <summary>
        /// A corner inside the triangle or on its sides, one that is none of its own, or -1.
        /// </summary>
        public int FindInside(Vector2[] flat, Vector2 a, Vector2 b, Vector2 c)
        {
            var (low, high) = (Vector2.Min(a, Vector2.Min(b, c)), Vector2.Max(a, Vector2.Max(b, c)));
            var (first, last) = (Index(low.X, low.Y), Index(high.X, high.Y));
            for (int y = first.Y; y <= last.Y; y++)
            for (int x = first.X; x <= last.X; x++)
            {
                if (_cells[y * _across + x] is not { } cell) continue;
                foreach (var corner in cell)
                {
                    var point = flat[corner];
                    if (point.Equals(a) || point.Equals(b) || point.Equals(c)) continue;
                    if (Turn(a, b, point) >= 0 && Turn(b, c, point) >= 0 && Turn(c, a, point) >= 0) return corner;
                }
            }
            return -1;
        }

        private int CellOf(Vector2 point)
        {
            var (x, y) = Index(point.X, point.Y);
            return y * _across + x;
        }

        private (int X, int Y) Index(float x, float y) =>
            (Math.Clamp(_width > 0 ? (int)((x - _left) / _width) : 0, 0, _across - 1),
             Math.Clamp(_height > 0 ? (int)((y - _bottom) / _height) : 0, 0, _across - 1));
    }
}
