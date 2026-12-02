using System.Diagnostics;
using System.Numerics;
using Xunit;

namespace Modeling.Tests;

/// <summary>
/// The edit mesh's triangulation and booleans on faces of thousands of corners and solids of
/// thousands of faces, each closed and holding the volume it should, within a budget a cut that
/// grows with the cube of a face's corners, or a merge that looks at every point for each edge,
/// would pass in minutes.
/// </summary>
/// <remarks>
/// The budgets are many times what a build takes, so a slow machine does not fail them, and far
/// below what a cut that grows with the cube of a face's corners would take at these counts.
/// </remarks>
[Trait("Category", "Unit")]
public sealed class ScaleTests
{
    private const float Close = 1e-2f;
    private const long Budget = 30_000;

    [Fact]
    public void A_Face_Of_Five_Thousand_Corners_Is_Cut_Into_Triangles_Within_Its_Budget()
    {
        var mesh = new EditMesh();
        mesh.Cylinder(1, 1, 5000);
        var volume = mesh.Volume;

        var clock = Stopwatch.StartNew();
        mesh.Triangulate();
        clock.Stop();

        // Each cap of n corners gives n - 2 triangles and each of the n sides two.
        Assert.Equal(4 * 5000 - 4, mesh.FaceCount);
        Assert.Equal(volume, mesh.Volume, Close);
        Assert.True(MeshInfo.Of(mesh).IsClosed);
        Assert.True(clock.ElapsedMilliseconds < Budget, $"the cut took {clock.ElapsedMilliseconds} ms");
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(5000)]
    [InlineData(20000)]
    public void A_Box_Cut_Through_A_Cylinder_Leaves_Every_Edge_With_Two_Faces_Within_Its_Budget(int sides)
    {
        var mesh = new EditMesh();
        mesh.Cylinder(1, 1, sides);
        var volume = mesh.Volume;

        var clock = Stopwatch.StartNew();
        mesh.Subtract("box 0.4 3 0.4 at 0.8 -1 0.8");
        clock.Stop();

        // The box takes its 0.4 by 0.4 from the whole of the cylinder's height of one, and each
        // edge of what is left, the cap's rim among them, has one face on each side.
        Assert.Equal(0, mesh.OpenEdges);
        Assert.Equal(volume - 0.16f, mesh.Volume, Close);
        Assert.True(clock.ElapsedMilliseconds < Budget, $"the boolean took {clock.ElapsedMilliseconds} ms");
    }

    [Theory]
    [InlineData(27, 54)]
    [InlineData(47, 94)]
    [InlineData(70, 141)]
    public void A_Box_Cut_Through_A_Sphere_Leaves_Every_Edge_With_Two_Faces_Within_Its_Budget(int rings, int sides)
    {
        var mesh = new EditMesh();
        mesh.Sphere(1, rings, sides);
        var volume = mesh.Volume;

        var clock = Stopwatch.StartNew();
        mesh.Subtract("box 0.5 3 0.5 at 0.75 -1 0.75");
        clock.Stop();

        // The box goes through both poles, where the walls of the cut meet the sphere's ring of
        // triangles in triangles thinner than the join, which each have a face of the cut across
        // their edges and so stay, or the edges of their neighbors are left with one face.
        Assert.Equal(0, mesh.OpenEdges);
        Assert.InRange(volume - mesh.Volume, 0.4f, 0.6f);
        Assert.True(clock.ElapsedMilliseconds < Budget, $"the boolean took {clock.ElapsedMilliseconds} ms");
    }

    [Fact]
    public void A_Box_Cut_Through_A_Sphere_Of_Five_Thousand_Faces_Is_Done_Within_Its_Budget_On_A_Small_Stack()
    {
        // A convex solid's tree is a chain as long as it has triangles, which ten thousand of
        // overflowed an eighth of a megabyte of stack when each step of the walk down it was a
        // call, and a megabyte is what a thread has on Windows.
        var (closed, change, took) = (false, 0f, 0L);
        Exception? thrown = null;
        var thread = new Thread(() =>
        {
            try
            {
                var mesh = new EditMesh();
                mesh.Sphere(1, 50, 100);
                var volume = mesh.Volume;

                var clock = Stopwatch.StartNew();
                mesh.Subtract("box 0.5 3 0.5 at 0.75 -1 0.75");
                took = clock.ElapsedMilliseconds;
                (closed, change) = (MeshInfo.Of(mesh).IsClosed, volume - mesh.Volume);
            }
            catch (Exception exception)
            {
                thrown = exception;
            }
        }, 128 * 1024);
        thread.Start();
        thread.Join();

        Assert.Null(thrown);
        Assert.True(closed);
        Assert.InRange(change, 0.4f, 0.6f);
        Assert.True(took < Budget, $"the boolean took {took} ms");
    }
}
