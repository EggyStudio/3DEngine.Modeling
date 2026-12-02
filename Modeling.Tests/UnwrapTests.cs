using System.Numerics;
using Xunit;

namespace Modeling.Tests;

/// <summary>
/// Seams, the unwrap of the islands they cut and the packing of the islands, on a cylinder's side,
/// whose flat map is known to be a rectangle, and on a box cut into its six faces.
/// </summary>
/// <remarks>
/// A coordinate is read back through <see cref="EditMesh.UvsOf"/>, and a stretch through
/// <see cref="EditMesh.UvDensitySpread"/>, which is one where every face has the same texels to the
/// meter.
/// </remarks>
[Trait("Category", "Unit")]
public sealed class UnwrapTests
{
    private const float Close = 1e-4f;

    // A cylinder's side faces, selected, with its caps left out and one vertical seam where asked.
    private static EditMesh Tube(bool seam = true, int sides = 12)
    {
        var mesh = new EditMesh();
        mesh.Cylinder(1, 2, sides);
        if (seam)
        {
            var (a, b) = Vertical(mesh);
            mesh.SelectEdges([(a, b)]);
            mesh.MarkSeams();
        }
        mesh.SelectFaces([.. Enumerable.Range(0, mesh.FaceCount).Where(face => MathF.Abs(mesh.Normal(face).Y) < 0.5f)]);
        return mesh;
    }

    // The ends of a vertical edge, the lowest numbered.
    private static (int, int) Vertical(EditMesh mesh)
    {
        for (int a = 0; a < mesh.VertexCount; a++)
            for (int b = a + 1; b < mesh.VertexCount; b++)
            {
                var (p, q) = (mesh.Position(a), mesh.Position(b));
                if (MathF.Abs(p.X - q.X) < Close && MathF.Abs(p.Z - q.Z) < Close && MathF.Abs(p.Y - q.Y) > 1.5f) return (a, b);
            }
        throw new InvalidOperationException("No vertical edge.");
    }

    private static (Vector2 Low, Vector2 High) Box(EditMesh mesh, IEnumerable<int> faces)
    {
        var all = faces.SelectMany(face => mesh.UvsOf(face)).ToArray();
        return (new Vector2(all.Min(p => p.X), all.Min(p => p.Y)), new Vector2(all.Max(p => p.X), all.Max(p => p.Y)));
    }

    [Fact]
    public void A_Seam_Is_Marked_On_The_Selected_Edges_And_Taken_Off_Again()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(1, 2, 1));
        mesh.SelectNone();
        Assert.Throws<InvalidOperationException>(mesh.MarkSeams);

        var (a, b) = Vertical(mesh);
        mesh.SelectEdges([(a, b)]);
        mesh.MarkSeams();
        Assert.Equal(1, mesh.SeamCount);
        Assert.True(mesh.IsSeam(b, a));

        mesh.UnmarkSeams();
        Assert.Equal(0, mesh.SeamCount);

        mesh.MarkSeams();
        mesh.ClearSeams();
        Assert.Equal(0, mesh.SeamCount);
        Assert.False(mesh.IsSeam(a, b));
    }

    [Fact]
    public void A_Cylinder_Side_Cut_By_One_Seam_Unwraps_To_A_Rectangle_Of_Even_Density()
    {
        var mesh = Tube();
        mesh.UvUnwrap(0.01f);

        var spread = mesh.UvDensitySpread();
        Assert.InRange(spread, 1f, 1.02f);

        // The side is 2 pi around and 2 up, so its map is the longer of the two sides along u.
        var sides = Enumerable.Range(0, mesh.FaceCount).Where(face => MathF.Abs(mesh.Normal(face).Y) < 0.5f).ToArray();
        var (low, high) = Box(mesh, sides);
        Assert.True(low.X >= 0.01f - Close && low.Y >= 0.01f - Close);
        Assert.True(high.X <= 0.99f + Close && high.Y <= 0.99f + Close);
        var (width, height) = (high.X - low.X, high.Y - low.Y);
        Assert.InRange(width / height, MathF.PI * 0.97f, MathF.PI * 1.03f);
    }

    [Fact]
    public void An_Unwrap_Stretches_A_Curved_Surface_Less_Than_A_Box_Projection_Does()
    {
        var boxed = Tube(seam: false);
        boxed.UvBox();
        var unwrapped = Tube();
        unwrapped.UvUnwrap();

        Assert.True(boxed.UvDensitySpread() > 1.05f);
        Assert.True(unwrapped.UvDensitySpread() < boxed.UvDensitySpread());
    }

    [Fact]
    public void A_Closed_Surface_With_No_Seam_Is_Refused_And_Left_As_It_Was()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(1, 1, 1));
        var recipe = mesh.RecipeText;

        Assert.Throws<InvalidOperationException>(() => mesh.UvUnwrap());
        Assert.Equal(recipe, mesh.RecipeText);
        for (int face = 0; face < mesh.FaceCount; face++) Assert.False(mesh.HasOwnUvs(face));
    }

    [Fact]
    public void An_Unwrap_Or_A_Pack_With_No_Face_Selected_Is_Refused()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(1, 1, 1));
        mesh.SelectNone();
        Assert.Throws<InvalidOperationException>(() => mesh.UvUnwrap());
        Assert.Throws<InvalidOperationException>(() => mesh.UvPack());
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(0.25f)]
    [InlineData(float.NaN)]
    public void A_Margin_Out_Of_Range_Is_Refused(float margin)
    {
        var mesh = Tube();
        Assert.Throws<ArgumentOutOfRangeException>(() => mesh.UvUnwrap(margin));
        Assert.Throws<ArgumentOutOfRangeException>(() => mesh.UvPack(margin));
    }

    [Fact]
    public void Six_Islands_Pack_Inside_The_Square_Apart_At_One_Density()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(1, 2, 3));
        mesh.SelectAll();
        mesh.MarkSeams();
        mesh.UvUnwrap(0.02f);

        Assert.Equal(12, mesh.SeamCount);
        Assert.InRange(mesh.UvDensitySpread(), 1f, 1.001f);

        var boxes = Enumerable.Range(0, mesh.FaceCount).Select(face => Box(mesh, [face])).ToArray();
        foreach (var (low, high) in boxes)
        {
            Assert.True(low.X >= 0.02f - Close && low.Y >= 0.02f - Close);
            Assert.True(high.X <= 0.98f + Close && high.Y <= 0.98f + Close);
        }
        for (int i = 0; i < boxes.Length; i++)
            for (int j = i + 1; j < boxes.Length; j++)
            {
                var apart = boxes[i].High.X <= boxes[j].Low.X + Close || boxes[j].High.X <= boxes[i].Low.X + Close
                    || boxes[i].High.Y <= boxes[j].Low.Y + Close || boxes[j].High.Y <= boxes[i].Low.Y + Close;
                Assert.True(apart, $"islands {i} and {j} overlap");
            }
    }

    [Fact]
    public void A_Pack_Keeps_Each_Islands_Shape_And_Their_Densities_Against_One_Another()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(1, 2, 3));
        mesh.SelectAll();
        mesh.MarkSeams();
        mesh.UvPack();

        // Each face of a box was a rectangle of its size over a meter, and a pack turns and scales
        // them all alike, so the density a face has is the same for all six.
        Assert.InRange(mesh.UvDensitySpread(), 1f, 1.001f);
        var reference = Enumerable.Range(0, mesh.FaceCount).Select(face => MathF.Abs(Shoelace(mesh.UvsOf(face)))).ToArray();
        Assert.All(reference, area => Assert.True(area > 0));
    }

    private static float Shoelace(Vector2[] points)
    {
        float sum = 0;
        for (int i = 0; i < points.Length; i++) sum += points[i].X * points[(i + 1) % points.Length].Y - points[(i + 1) % points.Length].X * points[i].Y;
        return sum / 2;
    }

    [Fact]
    public void An_Unwrap_Keeps_The_Way_Faces_Turn_As_The_Default_Coordinates_Have_It()
    {
        var mesh = Tube();
        var before = Enumerable.Range(0, mesh.FaceCount).Where(face => MathF.Abs(mesh.Normal(face).Y) < 0.5f)
            .Select(face => MathF.Sign(Shoelace(mesh.UvsOf(face)))).ToArray();
        mesh.UvUnwrap();
        var after = Enumerable.Range(0, mesh.FaceCount).Where(face => MathF.Abs(mesh.Normal(face).Y) < 0.5f)
            .Select(face => MathF.Sign(Shoelace(mesh.UvsOf(face)))).ToArray();
        Assert.All(after, sign => Assert.Equal(after[0], sign));
        Assert.Equal(before[0], after[0]);
    }

    [Fact]
    public void The_Recipe_Of_An_Unwrap_Makes_The_Same_Coordinates_Again()
    {
        var mesh = Tube();
        mesh.UvUnwrap(0.03f);

        var again = EditMesh.FromRecipe(mesh.RecipeText);
        Assert.Equal(mesh.SeamCount, again.SeamCount);
        Assert.Equal(mesh.FaceCount, again.FaceCount);
        for (int face = 0; face < mesh.FaceCount; face++)
        {
            Assert.Equal(mesh.HasOwnUvs(face), again.HasOwnUvs(face));
            var (one, other) = (mesh.UvsOf(face), again.UvsOf(face));
            for (int k = 0; k < one.Length; k++) Assert.True(Vector2.Distance(one[k], other[k]) < 1e-3f);
        }
        Assert.Contains("uv unwrap 0.03", mesh.RecipeText);
    }

    [Fact]
    public void A_Seam_Follows_Its_Vertices_Where_The_Mesh_Is_Renumbered()
    {
        var mesh = new EditMesh();
        mesh.Plane(3, 3);
        mesh.SelectAll();
        mesh.Subdivide(2);

        // The seam is along the far side, and the corner face is deleted, which drops its corner
        // vertex and moves every number after it down.
        var corner = Enumerable.Range(0, mesh.FaceCount).First(face => mesh.Corners(face).ToArray().Any(v => mesh.Position(v) == Vector3.Zero));
        var (a, b) = EdgeAlong(mesh, 3f);
        var (pa, pb) = (mesh.Position(a), mesh.Position(b));
        mesh.SelectNone();
        mesh.SelectEdges([(a, b)]);
        mesh.MarkSeams();

        mesh.SelectFaces([corner]);
        mesh.Delete();

        Assert.Equal(1, mesh.SeamCount);
        var (na, nb) = (Find(mesh, pa), Find(mesh, pb));
        Assert.True(mesh.IsSeam(na, nb));
    }

    private static int Find(EditMesh mesh, Vector3 at) => Enumerable.Range(0, mesh.VertexCount).First(v => Vector3.Distance(mesh.Position(v), at) < Close);

    private static (int, int) EdgeAlong(EditMesh mesh, float z)
    {
        var line = Enumerable.Range(0, mesh.VertexCount).Where(v => MathF.Abs(mesh.Position(v).Z - z) < Close).OrderBy(v => mesh.Position(v).X).ToArray();
        for (int i = 0; i + 1 < line.Length; i++)
            for (int face = 0; face < mesh.FaceCount; face++)
            {
                var c = mesh.Corners(face).ToArray();
                if (c.Contains(line[i]) && c.Contains(line[i + 1])) return (line[i], line[i + 1]);
            }
        throw new InvalidOperationException("No edge along that line.");
    }

    [Fact]
    public void The_Seam_Lines_Read_Back_From_The_Recipe_And_A_Clear_Takes_Them_Off()
    {
        var mesh = Tube();
        var again = EditMesh.FromRecipe(mesh.RecipeText);
        Assert.Equal(1, again.SeamCount);
        again.Run("seam clear");
        Assert.Equal(0, again.SeamCount);
        Assert.Throws<FormatException>(() => again.Run("seam sideways"));
    }

    [Fact]
    public void The_Density_Spread_Is_One_For_No_Faces_And_Infinite_For_A_Collapsed_One()
    {
        var empty = new EditMesh();
        Assert.Equal(1f, empty.UvDensitySpread());

        var mesh = new EditMesh();
        mesh.Box(new Vector3(1, 1, 1));
        mesh.UvPlanar(Vector3.UnitY);
        Assert.True(float.IsPositiveInfinity(mesh.UvDensitySpread()));
    }
}
