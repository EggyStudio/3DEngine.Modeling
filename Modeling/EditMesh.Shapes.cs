using System.Numerics;

namespace Modeling;

// The primitives a building is made of beyond the boxes, the round and the pitched: the sphere,
// the torus, the capsule, the column, the roof and the railing. The round ones are turned about
// Y from a profile, and the roof and the railing are prisms pushed out from an outline, so every
// one is placed the way the first primitives are.
public sealed partial class EditMesh
{
    /// <summary>
    /// Adds a sphere standing on Y, a ring of sides at each of its rings and a point at each
    /// pole, its faces smoothed into one another.
    /// </summary>
    /// <remarks>
    /// <paramref name="rings"/> bands run from the bottom pole to the top, so a ring of
    /// <paramref name="sides"/> vertices stands at each of the <c>rings - 1</c> latitudes between
    /// them, and the poles are one vertex each, the bands at them triangles. Its texture
    /// coordinates run once round it and from pole to pole.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The radius is not above zero, the rings are under two or the sides are under three.
    /// </exception>
    public void Sphere(float radius, int rings, int sides, Vector3 at = default, bool centered = false)
    {
        Positive(radius, nameof(radius));
        ArgumentOutOfRangeException.ThrowIfLessThan(rings, 2);
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 3);

        var profile = new Vector2[rings + 1];
        for (int ring = 0; ring <= rings; ring++)
        {
            var angle = MathF.PI * ring / rings;
            profile[ring] = new Vector2(ring == 0 || ring == rings ? 0f : radius * MathF.Sin(angle), -radius * MathF.Cos(angle));
        }

        var (first, firstFace) = Lathe(profile, sides, loop: false, smooth: 180f);
        Placed(first, firstFace, at, centered);
        Did($"sphere {F(radius)} {rings} {sides}{Placement(at, centered)}");
    }

    /// <summary>
    /// Adds a torus lying flat about Y, a ring of a tube's circle turned once round, its faces
    /// smoothed into one another.
    /// </summary>
    /// <param name="radius">How far the middle of its tube runs from its axis.</param>
    /// <param name="tube">The tube's own radius, under <paramref name="radius"/>.</param>
    /// <param name="sides">How many sides it has going round its axis, three or more.</param>
    /// <param name="tubeSides">How many sides its tube has, three or more.</param>
    /// <param name="at">
    /// Where its lowest corner goes, or its middle where <paramref name="centered"/> is set.
    /// </param>
    /// <param name="centered">
    /// Whether <paramref name="at"/> is its middle rather than its lowest corner.
    /// </param>
    /// <remarks>
    /// A tube not narrower than the distance it runs from the axis would pass through the axis
    /// and fold into itself, which is why it is held under it. It has no end to close, so its
    /// vertices and faces are both <c>sides * tubeSides</c> and its edges twice that.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A measure is not above zero, the tube is not under the radius, or a count is under three.
    /// </exception>
    public void Torus(float radius, float tube, int sides, int tubeSides, Vector3 at = default, bool centered = false)
    {
        Positive(radius, nameof(radius));
        Positive(tube, nameof(tube));
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(tube, radius);
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 3);
        ArgumentOutOfRangeException.ThrowIfLessThan(tubeSides, 3);

        // The tube's circle counterclockwise in its radius and height, which keeps its outside on
        // the profile's right as every turned profile has it.
        var profile = Enumerable.Range(0, tubeSides)
            .Select(i => new Vector2(radius + tube * MathF.Cos(MathF.Tau * i / tubeSides), tube * MathF.Sin(MathF.Tau * i / tubeSides)))
            .ToArray();

        var (first, firstFace) = Lathe(profile, sides, loop: true, smooth: 180f);
        Placed(first, firstFace, at, centered);
        Did($"torus {F(radius)} {F(tube)} {sides} {tubeSides}{Placement(at, centered)}");
    }

    /// <summary>
    /// Adds a capsule standing on Y, a cylinder's round side with a half sphere on each end, its
    /// faces smoothed into one another.
    /// </summary>
    /// <param name="radius">The radius of its side and of its ends.</param>
    /// <param name="height">How tall it is from one pole to the other, over twice the
    /// radius.</param> <param name="sides">How many sides it has going round, three or
    /// more.</param> <param name="rings">How many bands each end's half sphere has, one or
    /// more.</param>
    /// <param name="at">
    /// Where its lowest corner goes, or its middle where <paramref name="centered"/> is set.
    /// </param>
    /// <param name="centered">
    /// Whether <paramref name="at"/> is its middle rather than its lowest corner.
    /// </param>
    /// <remarks>
    /// Its side runs straight between the ends' last rings, so a height of twice the radius would
    /// leave it no side and is not one. Each end has <paramref name="rings"/> bands, so it has
    /// <c>2 * rings</c> rings of vertices and a point at each pole.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A measure is not above zero, the height is not over twice the radius, the sides are under
    /// three or the rings are under one.
    /// </exception>
    public void Capsule(float radius, float height, int sides, int rings, Vector3 at = default, bool centered = false)
    {
        Positive(radius, nameof(radius));
        Positive(height, nameof(height));
        if (!(height > 2 * radius)) throw new ArgumentOutOfRangeException(nameof(height), height, "A capsule is taller than twice its radius, or it has no side between its ends.");
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 3);
        ArgumentOutOfRangeException.ThrowIfLessThan(rings, 1);

        var profile = new List<Vector2>(2 * rings + 2) { new(0, 0) };
        for (int ring = 1; ring <= rings; ring++)
        {
            var angle = MathF.PI / 2 * ring / rings;
            profile.Add(new Vector2(radius * MathF.Sin(angle), radius - radius * MathF.Cos(angle)));
        }
        for (int ring = 0; ring < rings; ring++)
        {
            var angle = MathF.PI / 2 * ring / rings;
            profile.Add(new Vector2(radius * MathF.Cos(angle), height - radius + radius * MathF.Sin(angle)));
        }
        profile.Add(new Vector2(0, height));

        var (first, firstFace) = Lathe([.. profile], sides, loop: false, smooth: 180f);
        Placed(first, firstFace, at, centered);
        Did($"capsule {F(radius)} {F(height)} {sides} {rings}{Placement(at, centered)}");
    }

    /// <summary>
    /// Adds a column standing on Y, a round shaft between a wider foot and a wider head, each a
    /// twentieth of its height, flat at both ends.
    /// </summary>
    /// <remarks>
    /// The foot and the head are two fifths wider than the shaft, which keeps what rests on it
    /// from standing on a width no wider than the shaft's. Its faces are smoothed across angles
    /// under sixty degrees, so the shaft is round and the steps from it to the foot and the head
    /// stay edges.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The radius or the height is not above zero, or the sides are under three.
    /// </exception>
    public void Column(float radius, float height, int sides, Vector3 at = default, bool centered = false)
    {
        Positive(radius, nameof(radius));
        Positive(height, nameof(height));
        ArgumentOutOfRangeException.ThrowIfLessThan(sides, 3);

        var (wide, step) = (radius * 1.4f, height * 0.05f);
        Vector2[] profile = [new(wide, 0), new(wide, step), new(radius, step), new(radius, height - step), new(wide, height - step), new(wide, height)];

        var (first, firstFace) = Lathe(profile, sides, loop: false, smooth: 60f);
        Placed(first, firstFace, at, centered);
        Did($"column {F(radius)} {F(height)} {sides}{Placement(at, centered)}");
    }

    /// <summary>
    /// Adds a gable roof, two slopes meeting at a ridge along Z over a closed triangle at each
    /// end, hanging over a building's walls by an overhang on every side.
    /// </summary>
    /// <param name="width">The width of what it covers along X, without its overhang.</param>
    /// <param name="depth">The depth of what it covers along Z, without its overhang.</param>
    /// <param name="rise">How far its ridge stands over its eaves.</param>
    /// <param name="overhang">
    /// How far it hangs past what it covers on all four sides, zero or more.
    /// </param>
    /// <param name="at">
    /// Where its lowest corner goes, or its middle where <paramref name="centered"/> is set.
    /// </param>
    /// <param name="centered">
    /// Whether <paramref name="at"/> is its middle rather than its lowest corner.
    /// </param>
    /// <remarks>
    /// Its lowest corner or its middle is placed by the bounds with the overhang in them, so a
    /// roof of overhang <c>o</c> over a room is placed <c>o</c> less than the room's corner along
    /// X and Z. It is a solid of six vertices and five faces, which a boolean joins to the walls
    /// under it.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A measure is not above zero or the overhang is below zero.
    /// </exception>
    public void Roof(float width, float depth, float rise, float overhang, Vector3 at = default, bool centered = false)
    {
        Positive(width, nameof(width));
        Positive(depth, nameof(depth));
        Positive(rise, nameof(rise));
        if (!(overhang >= 0) || !float.IsFinite(overhang)) throw new ArgumentOutOfRangeException(nameof(overhang), overhang, "A roof's overhang is a finite number, zero or more.");

        var across = width + 2 * overhang;
        Prism([new(0, 0), new(across, 0), new(across / 2, rise)], Axis.Z, depth + 2 * overhang, at, centered);
        Did($"roof {F(width)} {F(depth)} {F(rise)} {F(overhang)}{Placement(at, centered)}");
    }

    /// <summary>
    /// Adds a railing along X, square posts holding a rail of the same section along their tops,
    /// all one solid.
    /// </summary>
    /// <param name="length">How long it is along X, from the outside of its first post to the
    /// outside of its last.</param> <param name="height">How tall the posts and the rail are
    /// together.</param> <param name="posts">How many posts there are, two or more, an end of the
    /// rail on each of the first and last.</param> <param name="thickness">How wide a post is along
    /// X and Z, and how deep the rail is.</param>
    /// <param name="at">
    /// Where its lowest corner goes, or its middle where <paramref name="centered"/> is set.
    /// </param>
    /// <param name="centered">
    /// Whether <paramref name="at"/> is its middle rather than its lowest corner.
    /// </param>
    /// <remarks>
    /// One outline of the posts and the rail, pushed out along Z by the thickness, so the railing
    /// is a single closed shell whatever the count of its posts, and a post joins the rail with no
    /// seam between them. Its posts are spaced evenly and a gap between two is wider than a post,
    /// or the railing would be a wall.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A measure is not above zero, there are under two posts, the thickness is not under the
    /// height, or the gaps between the posts are not wider than a post.
    /// </exception>
    public void Railing(float length, float height, int posts, float thickness, Vector3 at = default, bool centered = false)
    {
        Positive(length, nameof(length));
        Positive(height, nameof(height));
        Positive(thickness, nameof(thickness));
        ArgumentOutOfRangeException.ThrowIfLessThan(posts, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(thickness, height);
        var pitch = (length - thickness) / (posts - 1);
        if (!(pitch > thickness)) throw new ArgumentOutOfRangeException(nameof(posts), posts, "A railing's posts stand farther apart than a post is wide, or it is a wall.");

        // Along the foot of each post and up the underside of the rail between them, then back
        // along the top, which runs the outline counterclockwise about Z.
        var outline = new List<Vector2>(4 * posts + 2);
        for (int post = 0; post < posts; post++)
        {
            var left = post * pitch;
            outline.Add(new Vector2(left, 0));
            outline.Add(new Vector2(left + thickness, 0));
            if (post < posts - 1)
            {
                outline.Add(new Vector2(left + thickness, height - thickness));
                outline.Add(new Vector2(left + pitch, height - thickness));
            }
        }
        outline.Add(new Vector2(length, height));
        outline.Add(new Vector2(0, height));

        Prism([.. outline], Axis.Z, thickness, at, centered);
        Did($"railing {F(length)} {F(height)} {posts} {F(thickness)}{Placement(at, centered)}");
    }

    /// <summary>
    /// Adds the solid a profile makes turned once about Y, a ring of vertices at each point of it
    /// and a point where it touches the axis, and says its first vertex and its first face.
    /// </summary>
    /// <param name="profile">
    /// Points in radius and height, in the order that puts the solid's outside on the right of the
    /// way it runs, which is up on the side that is farthest from the axis. A point at radius zero
    /// is a pole, one vertex.
    /// </param>
    /// <param name="sides">How many sides it has going round.</param>
    /// <param name="loop">
    /// Whether the last point runs back to the first, as a torus's circle does, rather than
    /// ending, where a point off the axis is closed with a flat face.
    /// </param>
    /// <param name="smooth">The angle its side faces are smoothed across.</param>
    private (int FirstVertex, int FirstFace) Lathe(Vector2[] profile, int sides, bool loop, float smooth)
    {
        var first = _positions.Count;
        var firstFace = _faces.Count;
        var count = profile.Length;

        // Where each point's ring starts, or its one vertex where it is a pole. A turn of angle
        // runs from +X to -Z, which with a profile going up on the outside faces the sides out.
        var starts = new int[count];
        for (int k = 0; k < count; k++)
        {
            starts[k] = _positions.Count;
            if (profile[k].X <= 0)
            {
                AddVertex(new Vector3(0, profile[k].Y, 0));
                continue;
            }
            for (int i = 0; i < sides; i++)
            {
                var (sin, cos) = MathF.SinCos(MathF.Tau * i / sides);
                AddVertex(new Vector3(profile[k].X * cos, profile[k].Y, -profile[k].X * sin));
            }
        }

        // How far along the profile each point is, as a share of its whole, which the texture's
        // height follows.
        var along = new float[count + 1];
        for (int k = 1; k <= count; k++) along[k] = along[k - 1] + (profile[k % count] - profile[k - 1]).Length();
        var total = along[loop ? count : count - 1];

        for (int k = 0; k < (loop ? count : count - 1); k++)
        {
            var next = (k + 1) % count;
            var (near, far) = (profile[k].X <= 0, profile[next].X <= 0);
            var (v, vNext) = (along[k] / total, along[k + 1] / total);
            for (int i = 0; i < sides; i++)
            {
                var after = (i + 1) % sides;
                var (u, uNext) = ((float)i / sides, (float)(i + 1) / sides);
                if (near)
                    AddFace([starts[k], starts[next] + after, starts[next] + i], smooth: smooth, uvs: [new((u + uNext) / 2, v), new(uNext, vNext), new(u, vNext)]);
                else if (far)
                    AddFace([starts[k] + i, starts[k] + after, starts[next]], smooth: smooth, uvs: [new(u, v), new(uNext, v), new((u + uNext) / 2, vNext)]);
                else
                    AddFace([starts[k] + i, starts[k] + after, starts[next] + after, starts[next] + i], smooth: smooth, uvs: [new(u, v), new(uNext, v), new(uNext, vNext), new(u, vNext)]);
            }
        }

        // An end off the axis is closed with one flat face, the bottom's corners the way round
        // that faces it down and the top's the way that faces it up.
        if (!loop)
        {
            if (profile[0].X > 0) AddFace(Enumerable.Range(0, sides).Select(i => starts[0] + sides - 1 - i).ToArray());
            if (profile[^1].X > 0) AddFace(Enumerable.Range(0, sides).Select(i => starts[^1] + i).ToArray());
        }
        return (first, firstFace);
    }
}
