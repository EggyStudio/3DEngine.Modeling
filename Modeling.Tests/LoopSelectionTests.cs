using System.Numerics;
using Xunit;

namespace Modeling.Tests;

/// <summary>
/// The loop, ring, linked and sharp selections and the edge slide, on a box and a cylinder cut
/// round their middles, where what a walk should reach is known by counting and by position.
/// </summary>
/// <remarks>
/// A selection holds vertices, so a loop is counted by the vertices it selects and a ring by the
/// faces it selects. A slide moves vertices only, so every test keeps a closed mesh closed.
/// </remarks>
[Trait("Category", "Unit")]
public sealed class LoopSelectionTests
{
    private const float Close = 1e-4f;

    private static EditMesh CutCylinder(int sides = 8)
    {
        var mesh = new EditMesh();
        mesh.Cylinder(1, 2, sides);
        var (low, high) = Vertical(mesh);
        mesh.SelectEdges([(low, high)]);
        mesh.LoopCut(0.5f);
        mesh.SelectNone();
        return mesh;
    }

    // One side edge of a cylinder or box, the ends of a vertical edge.
    private static (int, int) Vertical(EditMesh mesh)
    {
        for (int a = 0; a < mesh.VertexCount; a++)
            for (int b = a + 1; b < mesh.VertexCount; b++)
            {
                var (p, q) = (mesh.Position(a), mesh.Position(b));
                if (MathF.Abs(p.X - q.X) < Close && MathF.Abs(p.Z - q.Z) < Close && MathF.Abs(p.Y - q.Y) > 0.5f && HasEdge(mesh, a, b)) return (a, b);
            }
        throw new InvalidOperationException("No vertical edge.");
    }

    private static bool HasEdge(EditMesh mesh, int a, int b)
    {
        for (int face = 0; face < mesh.FaceCount; face++)
        {
            var c = mesh.Corners(face);
            for (int k = 0; k < c.Length; k++)
                if (c[k] == a && c[(k + 1) % c.Length] == b || c[k] == b && c[(k + 1) % c.Length] == a) return true;
        }
        return false;
    }

    // An edge along the top rim of a cylinder.
    private static (int, int) Rim(EditMesh mesh)
    {
        var top = Enumerable.Range(0, mesh.VertexCount).Where(v => MathF.Abs(mesh.Position(v).Y - 2) < Close).ToArray();
        foreach (var a in top)
            foreach (var b in top)
                if (a < b && HasEdge(mesh, a, b)) return (a, b);
        throw new InvalidOperationException("No edge at the rim.");
    }

    // An edge of the cut ring at the middle, between two of its vertices.
    private static (int, int) Middle(EditMesh mesh, float height)
    {
        var ring = Enumerable.Range(0, mesh.VertexCount).Where(v => MathF.Abs(mesh.Position(v).Y - height) < Close).ToArray();
        foreach (var a in ring)
            foreach (var b in ring)
                if (a < b && HasEdge(mesh, a, b)) return (a, b);
        throw new InvalidOperationException("No edge at the middle.");
    }

    [Fact]
    public void A_Loop_Through_A_Cylinders_Cut_Ring_Selects_All_Its_Vertices_And_No_Others()
    {
        var mesh = CutCylinder();
        var (a, b) = Middle(mesh, 1);

        mesh.SelectLoop(a, b);

        Assert.Equal(8, mesh.SelectedVertexCount);
        Assert.All(Enumerable.Range(0, mesh.VertexCount).Where(v => mesh.IsVertexSelected(v)), v => Assert.Equal(1, mesh.Position(v).Y, Close));
        Assert.Equal(0, mesh.SelectedFaceCount);
    }

    [Fact]
    public void A_Loop_Stops_Where_Three_Edges_Meet_So_One_Through_A_Boxs_Edge_Holds_Its_Two_Ends()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(2));
        var (a, b) = Vertical(mesh);

        mesh.SelectLoop(a, b);

        Assert.Equal(2, mesh.SelectedVertexCount);
    }

    [Fact]
    public void A_Loop_Added_Keeps_What_Was_Selected_And_One_Removed_Takes_Its_Vertices_Away()
    {
        var mesh = CutCylinder();
        var (a, b) = Middle(mesh, 1);
        mesh.SelectAll();

        mesh.SelectLoop(a, b, SelectionMode.Remove);
        Assert.Equal(mesh.VertexCount - 8, mesh.SelectedVertexCount);

        mesh.SelectNone();
        mesh.SelectFaces([0]);
        var before = mesh.SelectedVertexCount;
        mesh.SelectLoop(a, b, SelectionMode.Add);
        Assert.True(mesh.SelectedVertexCount > before);
        Assert.Equal(1, mesh.SelectedFaceCount);
    }

    [Fact]
    public void A_Loop_On_Vertices_That_Share_No_Edge_Is_Refused()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(2));

        Assert.Throws<ArgumentException>(() => mesh.SelectLoop(0, 99));
    }

    [Fact]
    public void A_Ring_Through_A_Cylinders_Side_Edge_Selects_The_Faces_Round_It_Twice_Over_Once_Cut()
    {
        var mesh = CutCylinder();
        var (a, b) = Middle(mesh, 1);

        // The edge in the middle ring runs along the side, so the ring through it goes up the
        // faces on the one side, over the cap and down the other.
        mesh.SelectRing(a, b);

        Assert.True(mesh.SelectedFaceCount >= 2);
        Assert.All(Enumerable.Range(0, mesh.FaceCount).Where(mesh.IsFaceSelected), face => Assert.Equal(4, mesh.Corners(face).Length));
    }

    [Fact]
    public void A_Ring_Through_A_Boxs_Vertical_Edge_Is_The_Four_Faces_Round_Its_Sides()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(2));
        var (a, b) = Vertical(mesh);

        mesh.SelectRing(a, b);

        Assert.Equal(4, mesh.SelectedFaceCount);
        Assert.Equal(8, mesh.SelectedVertexCount);
    }

    [Fact]
    public void Linked_Reaches_The_Whole_Piece_From_One_Face_And_No_Other_Piece()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(2));
        mesh.Box(new Vector3(2), new Vector3(10, 0, 0));
        mesh.SelectFaces([0]);

        mesh.SelectLinked();

        Assert.Equal(6, mesh.SelectedFaceCount);
        Assert.Equal(8, mesh.SelectedVertexCount);
    }

    [Fact]
    public void Linked_From_Nothing_Selects_Nothing()
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(2));
        mesh.SelectNone();

        mesh.SelectLinked();

        Assert.Equal(0, mesh.SelectedFaceCount);
    }

    [Theory]
    [InlineData(45, 8)]
    [InlineData(89, 8)]
    [InlineData(91, 0)]
    public void Sharp_Picks_A_Boxs_Edges_Where_Its_Faces_Lean_Past_The_Angle(float degrees, int expected)
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(2));

        mesh.SelectSharp(degrees);

        Assert.Equal(expected, mesh.SelectedVertexCount);
    }

    [Fact]
    public void Sharp_On_A_Cylinder_Of_Twelve_Sides_Leaves_The_Side_Edges_Out_Past_Thirty_Degrees()
    {
        var round = new EditMesh();
        round.Cylinder(1, 2, 12);
        round.SelectSharp(20);
        Assert.Equal(24, round.SelectedVertexCount);

        // Past thirty and short of the caps' ninety only the caps' rims are picked, and every
        // vertex of this cylinder lies on one, so all are, which a cylinder cut at its middle
        // shows apart.
        var cut = CutCylinder(12);
        cut.SelectSharp(45);
        Assert.Equal(24, cut.SelectedVertexCount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(180)]
    public void Sharp_Refuses_An_Angle_Outside_Zero_To_Under_One_Eighty(float degrees)
    {
        var mesh = new EditMesh();
        mesh.Box(new Vector3(2));

        Assert.Throws<ArgumentOutOfRangeException>(() => mesh.SelectSharp(degrees));
    }

    [Fact]
    public void Slide_Moves_A_Loop_Along_The_Side_And_The_Opposite_Factor_Moves_It_The_Other_Way()
    {
        var up = CutCylinder();
        var down = CutCylinder();
        var (a, b) = Middle(up, 1);
        up.SelectLoop(a, b);
        down.SelectLoop(a, b);

        up.Slide(0.5f);
        down.Slide(-0.5f);

        var rows = Enumerable.Range(0, up.VertexCount).Where(v => up.IsVertexSelected(v)).ToArray();
        Assert.Equal(8, rows.Length);
        var ys = rows.Select(v => up.Position(v).Y).Concat(rows.Select(v => down.Position(v).Y)).ToArray();
        Assert.All(ys, y => Assert.True(MathF.Abs(y - 1) > 0.4f));
        Assert.Equal(0.5f, MathF.Min(up.Position(rows[0]).Y, down.Position(rows[0]).Y), Close);
        Assert.Equal(1.5f, MathF.Max(up.Position(rows[0]).Y, down.Position(rows[0]).Y), Close);
        Assert.True(Math.Abs(up.Position(rows[0]).Y - down.Position(rows[0]).Y) > 0.9f);
        Assert.True(MeshInfo.Of(up).IsClosed);
        Assert.Equal(MeshInfo.Of(CutCylinder()).Volume, MeshInfo.Of(up).Volume, 1e-3f);
    }

    [Fact]
    public void Slide_Keeps_The_Selection_And_Writes_A_Line_That_Builds_The_Same_Mesh()
    {
        var mesh = CutCylinder();
        var (a, b) = Middle(mesh, 1);
        mesh.SelectLoop(a, b);
        mesh.Slide(0.25f);

        Assert.Equal(8, mesh.SelectedVertexCount);
        var again = EditMesh.FromRecipe(mesh.RecipeText);
        Assert.Equal(mesh.VertexCount, again.VertexCount);
        for (int v = 0; v < mesh.VertexCount; v++) Assert.Equal(0, Vector3.Distance(mesh.Position(v), again.Position(v)), Close);
        Assert.Equal(8, again.SelectedVertexCount);
    }

    [Fact]
    public void Slide_Without_A_Selected_Edge_Or_With_A_Factor_Out_Of_Range_Is_Refused()
    {
        var mesh = CutCylinder();

        Assert.Throws<InvalidOperationException>(() => mesh.Slide(0.5f));
        mesh.SelectAll();
        Assert.Throws<ArgumentOutOfRangeException>(() => mesh.Slide(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => mesh.Slide(0));
    }

    [Fact]
    public void Slide_Of_Edges_That_Branch_Is_Refused_And_Moves_Nothing()
    {
        var mesh = CutCylinder();
        mesh.SelectAll();
        var before = Enumerable.Range(0, mesh.VertexCount).Select(mesh.Position).ToArray();

        Assert.Throws<InvalidOperationException>(() => mesh.Slide(0.5f));

        Assert.Equal(before, Enumerable.Range(0, mesh.VertexCount).Select(mesh.Position));
    }

    [Fact]
    public void A_Loop_Round_A_Cylinders_Cap_Follows_The_Rim_And_Not_The_Side()
    {
        var mesh = new EditMesh();
        mesh.Cylinder(1, 2, 8);
        var (a, b) = Rim(mesh);

        mesh.SelectLoop(a, b);

        Assert.Equal(8, mesh.SelectedVertexCount);
        Assert.All(Enumerable.Range(0, mesh.VertexCount).Where(mesh.IsVertexSelected), v => Assert.Equal(2, mesh.Position(v).Y, Close));
    }

    [Fact]
    public void A_Bevel_Of_One_Loop_On_A_Cylinder_Cuts_Only_That_Rim()
    {
        var mesh = new EditMesh();
        mesh.Cylinder(1, 2, 8);
        var before = MeshInfo.Of(mesh);
        var (a, b) = Rim(mesh);
        mesh.SelectLoop(a, b);

        mesh.Bevel(0.1f);

        var after = MeshInfo.Of(mesh);
        Assert.True(after.IsClosed);
        Assert.Equal(before.FaceCount + 8, after.FaceCount);
        Assert.True(after.Volume < before.Volume);
        Assert.Equal(2, Enumerable.Range(0, mesh.VertexCount).Max(v => mesh.Position(v).Y), Close);
    }

    [Fact]
    public void The_Recipe_Lines_Of_The_New_Selections_Read_Back_To_The_Same_Selection()
    {
        var mesh = CutCylinder();
        var (a, b) = Middle(mesh, 1);
        mesh.SelectLoop(a, b);
        mesh.SelectRing(a, b, SelectionMode.Add);
        mesh.SelectSharp(45, SelectionMode.Remove);

        var again = EditMesh.FromRecipe(mesh.RecipeText);

        Assert.Equal(mesh.SelectedVertexCount, again.SelectedVertexCount);
        Assert.Equal(mesh.SelectedFaceCount, again.SelectedFaceCount);
    }
}
