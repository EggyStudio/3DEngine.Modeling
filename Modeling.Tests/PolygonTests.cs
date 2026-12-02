using System.Diagnostics;
using System.Numerics;
using Xunit;

namespace Modeling.Tests;

/// <summary>
/// A face added from its corners with their texture coordinates and a slot, which keeps its
/// corners, coordinates and slot through the recipe and a written file, shares the corners that are
/// the same place with the same coordinates, and is added in the time of its corners.
/// </summary>
[Trait("Category", "Unit")]
public sealed class PolygonTests : IDisposable
{
    private const long Budget = 30_000;
    private readonly TestFolder _folder = new("modeling-polygon-");

    public void Dispose() => _folder.Dispose();

    private static readonly Vector3[] Card = [new(0, 0, 0), new(2, 0, 0), new(2, 3, 0), new(0, 3, 0)];
    private static readonly Vector2[] CardUvs = [new(0.25f, 0), new(0.75f, 0), new(0.75f, 1), new(0.25f, 1)];

    // A face's corners as places with their coordinates, which do not depend on which corner a
    // reader started the loop from.
    private static HashSet<(Vector3, Vector2)> Pairs(EditMesh mesh, int face) =>
        [.. mesh.Corners(face).ToArray().Zip(mesh.UvsOf(face), (corner, uv) => (mesh.Position(corner), uv))];

    [Fact]
    public void A_Quad_Added_Keeps_Its_Corners_Coordinates_And_Slot()
    {
        var mesh = _folder.Mesh();
        mesh.AddPolygon(Card, CardUvs, "leaf");

        Assert.Equal((4, 1), (mesh.VertexCount, mesh.FaceCount));
        Assert.Equal("leaf", mesh.SlotOf(0));
        Assert.Equal(Card, mesh.Corners(0).ToArray().Select(mesh.Position));
        Assert.Equal(CardUvs, mesh.UvsOf(0));
        Assert.True(mesh.HasOwnUvs(0));
        Assert.Equal((1, 4), (mesh.SelectedFaceCount, mesh.SelectedVertexCount));
    }

    [Fact]
    public void A_Quad_Written_And_Read_Keeps_Its_Corners_Coordinates_And_Slot()
    {
        var mesh = _folder.Mesh();
        mesh.AddPolygon(Card, CardUvs, "leaf");
        mesh.Export("card.gltf");

        var again = _folder.Mesh();
        again.Import("card.gltf");

        Assert.Equal((4, 1), (again.VertexCount, again.FaceCount));
        Assert.Equal("leaf", again.SlotOf(0));
        Assert.Equal(Pairs(mesh, 0), Pairs(again, 0));
    }

    [Fact]
    public void A_Quad_Comes_Back_From_Its_Recipe_And_Through_Undo()
    {
        var mesh = _folder.Mesh();
        mesh.Box(Vector3.One);
        mesh.AddPolygon(Card, CardUvs, "leaf");
        Assert.Contains("polygon leaf 0 0 0 0.25 0 2 0 0 0.75 0 2 3 0 0.75 1 0 3 0 0.25 1", mesh.RecipeText);

        var again = EditMesh.FromRecipe(mesh.RecipeText, files: _folder.Files);
        Assert.Equal((12, 7), (again.VertexCount, again.FaceCount));
        Assert.Equal(Pairs(mesh, 6), Pairs(again, 6));
        Assert.Equal("leaf", again.SlotOf(6));

        Assert.True(mesh.Undo());
        Assert.Equal((8, 6), (mesh.VertexCount, mesh.FaceCount));
    }

    [Fact]
    public void A_Corner_Is_Shared_Where_Its_Place_And_Coordinates_Are_Equal()
    {
        var mesh = _folder.Mesh();
        mesh.AddPolygon(Card, CardUvs, "leaf");

        // A second card beside the first shares its right side, the same places with the same
        // coordinates, and a third has the same places but its own coordinates, which are a seam.
        mesh.AddPolygon([new(2, 0, 0), new(4, 0, 0), new(4, 3, 0), new(2, 3, 0)], [new(0.75f, 0), new(1, 0), new(1, 1), new(0.75f, 1)], "leaf");
        Assert.Equal((6, 2), (mesh.VertexCount, mesh.FaceCount));
        Assert.Equal(7, mesh.EdgeCount);

        mesh.AddPolygon(Card, [new(0, 0), new(1, 0), new(1, 1), new(0, 1)], "leaf");
        Assert.Equal((10, 3), (mesh.VertexCount, mesh.FaceCount));
    }

    [Fact]
    public void A_Face_That_Is_Not_Made_Is_Refused_And_Leaves_The_Mesh_As_It_Was()
    {
        var mesh = _folder.Mesh();
        mesh.AddPolygon(Card, CardUvs);

        Assert.Throws<ArgumentException>(() => mesh.AddPolygon(Card[..2], CardUvs[..2]));
        Assert.Throws<ArgumentException>(() => mesh.AddPolygon(Card, CardUvs[..3]));
        Assert.Throws<ArgumentException>(() => mesh.AddPolygon([Card[0], Card[1], new(float.NaN, 0, 0)], CardUvs[..3]));
        Assert.Throws<ArgumentException>(() => mesh.AddPolygon(Card, [.. CardUvs[..3], new(float.PositiveInfinity, 0)]));
        Assert.Throws<ArgumentException>(() => mesh.AddPolygon(Card, CardUvs, "two words"));
        Assert.Throws<ArgumentException>(() => mesh.AddPolygon([Card[0], Card[1], Card[0]], [CardUvs[0], CardUvs[1], CardUvs[0]]));
        Assert.Equal((4, 1), (mesh.VertexCount, mesh.FaceCount));
        Assert.Equal(["default"], mesh.Slots);
    }

    [Fact]
    public void Thirty_Thousand_Quads_Are_Added_Within_Their_Budget()
    {
        var mesh = _folder.Mesh();
        var clock = Stopwatch.StartNew();
        for (var i = 0; i < 30_000; i++)
        {
            // A strip, each quad sharing its left side with the one before, so every add looks up
            // two corners it has and makes two it has not.
            var (left, right) = (i * 0.5f, (i + 1) * 0.5f);
            var (u, uNext) = (i / 30_000f, (i + 1) / 30_000f);
            mesh.AddPolygon([new(left, 0, 0), new(right, 0, 0), new(right, 1, 0), new(left, 1, 0)],
                [new(u, 0), new(uNext, 0), new(uNext, 1), new(u, 1)], "leaf");
        }
        clock.Stop();

        Assert.Equal(30_000, mesh.FaceCount);
        Assert.Equal(2 * 30_001, mesh.VertexCount);
        Assert.True(clock.ElapsedMilliseconds < Budget, $"the quads took {clock.ElapsedMilliseconds} ms");
    }
}
