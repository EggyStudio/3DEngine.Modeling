using System.Numerics;
using System.Text.Json;
using Xunit;

namespace Modeling.Tests;

/// <summary>
/// An edit mesh written as glTF and read back by the module's reader and into an edit mesh, the
/// file held to the fields the glTF schema requires, and a known glTF read into an edit mesh and
/// counted.
/// </summary>
/// <remarks>
/// <c>two-pieces.gltf</c> holds a cube of a unit in the material "Stone Wall" and a square in
/// "Grass" on a node moved and scaled, so its counts are known.
/// </remarks>
[Trait("Category", "Unit")]
public sealed class ExchangeTests : IDisposable
{
    private const float Close = 1e-4f;
    private readonly TestFolder _folder = new("modeling-exchange-");

    public void Dispose() => _folder.Dispose();

    private static (int, int, int) Counts(EditMesh mesh) => (mesh.VertexCount, mesh.EdgeCount, mesh.FaceCount);

    // The fixture beside the tests' sources, found from the folder the tests run in.
    private static string TwoPieces
    {
        get
        {
            var at = new DirectoryInfo(AppContext.BaseDirectory);
            while (at is not null && !File.Exists(Path.Combine(at.FullName, "Modeling.slnx"))) at = at.Parent;
            return Path.Combine(at?.FullName ?? throw new DirectoryNotFoundException("No Modeling.slnx above the tests."), "Modeling.Tests", "two-pieces.gltf");
        }
    }

    [Fact]
    public void A_Box_Written_As_GlTF_Reads_Back_With_The_Same_Counts()
    {
        var box = _folder.Mesh();
        box.Box(new Vector3(2, 3, 4));
        Assert.Equal(_folder.File("box.gltf"), box.Export("box.gltf"));

        Assert.True(File.Exists(_folder.File("box.bin")));
        Assert.Empty(Directory.GetFiles(_folder.Path, "*.part"));

        // The reader finds the box's twelve triangles in one material, between its corners.
        var part = Assert.Single(_folder.Files.ReadModel("box.gltf"));
        Assert.Equal(36, part.Indices.Count);
        Assert.Equal("default", part.Material);
        Assert.Equal((Vector3.Zero, new Vector3(2, 3, 4)), (part.Positions.Aggregate(Vector3.Min), part.Positions.Aggregate(Vector3.Max)));

        // Read into an edit mesh, it is the box's eight vertices and six faces again.
        var again = _folder.Mesh();
        again.Import("box.gltf");
        Assert.Equal((8, 12, 6), Counts(again));
        Assert.True(again.IsClosed);
        Assert.Equal(24, again.Volume, Close);
    }

    [Fact]
    public void A_Written_File_Has_Every_Field_The_GlTF_Schema_Requires()
    {
        var mesh = _folder.Mesh();
        mesh.Box(new Vector3(2, 3, 4));
        mesh.SelectFacing(Vector3.UnitY);
        mesh.Material("roof");
        mesh.Material("unused");
        mesh.SelectFacing(Vector3.UnitY);
        mesh.Material("roof");
        mesh.Export("house.gltf");

        using var document = JsonDocument.Parse(File.ReadAllText(_folder.File("house.gltf")));
        var gltf = document.RootElement;
        Assert.Equal("2.0", gltf.GetProperty("asset").GetProperty("version").GetString());

        var buffers = gltf.GetProperty("buffers").EnumerateArray().ToArray();
        var bytes = File.ReadAllBytes(_folder.File(buffers.Single().GetProperty("uri").GetString()!));
        Assert.Equal(bytes.Length, buffers.Single().GetProperty("byteLength").GetInt32());

        var views = gltf.GetProperty("bufferViews").EnumerateArray().ToArray();
        Assert.All(views, view => Assert.True(view.GetProperty("buffer").GetInt32() == 0
            && view.GetProperty("byteOffset").GetInt32() % 4 == 0
            && view.GetProperty("byteOffset").GetInt32() + view.GetProperty("byteLength").GetInt32() <= bytes.Length));

        var accessors = gltf.GetProperty("accessors").EnumerateArray().ToArray();
        foreach (var accessor in accessors)
        {
            Assert.True(accessor.GetProperty("bufferView").GetInt32() < views.Length);
            Assert.Contains(accessor.GetProperty("componentType").GetInt32(), new[] { 5125, 5126 });
            Assert.True(accessor.GetProperty("count").GetInt32() > 0);
            Assert.Contains(accessor.GetProperty("type").GetString(), new[] { "SCALAR", "VEC2", "VEC3", "VEC4" });
        }

        // A slot with no faces has no primitive, so the house has two, each with its material.
        var materials = gltf.GetProperty("materials").EnumerateArray().Select(material => material.GetProperty("name").GetString()).ToArray();
        Assert.Equal(new[] { "default", "roof" }, materials);
        var primitives = gltf.GetProperty("meshes").EnumerateArray().Single().GetProperty("primitives").EnumerateArray().ToArray();
        Assert.Equal(2, primitives.Length);
        foreach (var primitive in primitives)
        {
            var position = accessors[primitive.GetProperty("attributes").GetProperty("POSITION").GetInt32()];
            // a position accessor carries its bounds
            Assert.Equal(3, position.GetProperty("min").GetArrayLength());
            Assert.Equal(3, position.GetProperty("max").GetArrayLength());
            var indices = accessors[primitive.GetProperty("indices").GetInt32()].GetProperty("count").GetInt32();
            Assert.True(indices > 0 && indices % 3 == 0);
            Assert.True(primitive.GetProperty("material").GetInt32() < materials.Length);
        }
        Assert.Equal(0, gltf.GetProperty("scenes")[0].GetProperty("nodes")[0].GetInt32());
        Assert.Equal(0, gltf.GetProperty("nodes")[0].GetProperty("mesh").GetInt32());
    }

    [Fact]
    public void A_Buffer_Embedded_Leaves_No_File_Beside_And_Reads_Back()
    {
        var mesh = _folder.Mesh();
        mesh.Cylinder(1, 2, 8);
        mesh.Export("pillar.gltf", embedBuffer: true);

        Assert.False(File.Exists(_folder.File("pillar.bin")));
        Assert.Contains("data:application/octet-stream;base64,", File.ReadAllText(_folder.File("pillar.gltf")));
        var again = _folder.Mesh();
        again.Import("pillar.gltf");
        Assert.Equal((16, 24, 10), Counts(again));
    }

    [Fact]
    public void What_Is_Written_Is_The_Mesh_With_Its_Modifiers()
    {
        var half = _folder.Mesh();
        half.Box(new Vector3(1, 2, 2));
        half.SelectFacing(-Vector3.UnitX);
        half.Delete();
        half.ModifierMirror("x");
        half.Export("whole.gltf");

        var whole = _folder.Mesh();
        whole.Import("whole.gltf");
        // The file names the faces of the mesh with its modifiers, a half's face and its copy two,
        // so the box is the ten faces it was written as, closed round the plane between them.
        Assert.Equal(10, whole.FaceCount);
        Assert.True(whole.IsClosed);
        Assert.Equal(8, whole.Volume, Close);
    }

    [Fact]
    public void A_Known_GlTF_Is_Read_Into_Faces_With_Its_Materials_As_Slots()
    {
        var mesh = new EditMesh();
        mesh.Import(TwoPieces);

        // The cube's eight vertices and six faces, and the square's four and one, its edges open.
        Assert.Equal((12, 16, 7), Counts(mesh));
        Assert.Equal(4, mesh.OpenEdges);
        Assert.Equal(1, mesh.Volume, Close);
        Assert.Equal(new Bounds(Vector3.Zero, new Vector3(5, 1, 2)), mesh.Bounds);
        Assert.Equal(new[] { "default", "Stone-Wall", "Grass" }, mesh.Slots);
        Assert.Equal(7, mesh.SelectedFaceCount);

        // Its line runs again from the file.
        Assert.Equal($"model 1\nimport {TwoPieces}\n", mesh.RecipeText);
        Assert.Equal((12, 16, 7), Counts(EditMesh.FromRecipe(mesh.RecipeText)));
    }

    [Fact]
    public void A_File_That_Is_Missing_Or_Not_A_Model_Is_Refused_And_Leaves_The_Mesh()
    {
        var mesh = _folder.Mesh();
        Assert.Throws<FileNotFoundException>(() => mesh.Import("none.gltf"));

        var bytes = new byte[512];
        new Random(7).NextBytes(bytes);
        File.WriteAllBytes(_folder.File("noise.gltf"), bytes);
        Assert.Throws<FormatException>(() => mesh.Import("noise.gltf"));
        Assert.Equal((0, 0, 0), Counts(mesh));

        // A recipe's line is refused with the line named, as any line that fails is.
        var read = Assert.Throws<FormatException>(() => EditMesh.FromRecipe("import noise.gltf", files: _folder.Files));
        Assert.StartsWith("Line 1 of the recipe", read.Message);
    }

    [Fact]
    public void A_Models_Material_Looks_Texture_Coordinates_And_Smoothing_Survive_Its_Import()
    {
        var made = _folder.Mesh();
        made.Cylinder(1, 2, 16);
        made.Shade(true);
        made.Material("stone");
        made.SlotColor("stone", new Vector4(0.8f, 0.6f, 0.4f, 1));
        made.SlotMap("stone", MaterialMap.Albedo, "textures/stone.png");
        made.SlotMap("stone", MaterialMap.Normal, "textures/stone_n.png");
        made.SlotMetallic("stone", 0.25f);
        made.SlotRoughness("stone", 0.5f);
        made.SlotEmissive("stone", new Vector3(3, 1.5f, 0));
        made.SelectFacing(Vector3.UnitY);
        made.UvRotate(30);
        made.Export("models/pillar.gltf");

        // glTF's emission is its factor times its strength, which carries no unit.
        var read = _folder.Files.ReadModel("models/pillar.gltf").Single(part => part.Material == "stone").Look!;
        Assert.Equal((new Vector3(3, 1.5f, 0), Materials.EmissiveUnit.Unitless), (read.Emissive, read.EmissiveUnit));

        var mesh = _folder.Mesh();
        mesh.Import("models/pillar.gltf");

        // the slot's look, its color through glTF's linear factor and back to five places
        var look = mesh.LookOf("stone");
        Assert.Equal(new Vector4(0.6038274f, 0.31854683f, 0.13286833f, 1), look.BaseColor, new Vector4Close(1e-4f));
        Assert.Equal(("textures/stone.png", "textures/stone_n.png"), (look.PictureOf(Materials.PictureRole.BaseColor)?.Picture.Path, look.PictureOf(Materials.PictureRole.NormalX)?.Picture.Path));
        Assert.Equal((0.25f, 0.5f), (look.Metallic, look.Roughness));
        Assert.Equal(new Vector3(3, 1.5f, 0), look.Emissive);

        // The cylinder's sixteen sides are smoothed into one another and its ends flat, and the top
        // keeps the coordinates turned on it.
        var top = Enumerable.Range(0, mesh.FaceCount).Single(face => mesh.Normal(face).Y > 0.99f);
        var side = Enumerable.Range(0, mesh.FaceCount).First(face => MathF.Abs(mesh.Normal(face).Y) < 0.01f);
        Assert.Equal((0f, EditMesh.DefaultSmoothAngle), (mesh.SmoothOf(top), mesh.SmoothOf(side)));
        var source = Enumerable.Range(0, made.FaceCount).Single(face => made.Normal(face).Y > 0.99f);
        Assert.Equal(Sorted(made, source), Sorted(mesh, top));
        Assert.Equal(18, mesh.FaceCount);
    }

    // A face's corners' places with their texture coordinates, in an order of their own, so two
    // faces of one outline compare whichever corner each starts from.
    private static (Vector3, Vector2)[] Sorted(EditMesh mesh, int face) =>
        [.. mesh.Corners(face).ToArray().Zip(mesh.UvsOf(face)).Select(pair => (Round(mesh.Position(pair.First)), Round(pair.Second)))
            .OrderBy(corner => (corner.Item1.X, corner.Item1.Y, corner.Item1.Z))];

    private static Vector3 Round(Vector3 value) => new(MathF.Round(value.X, 4), MathF.Round(value.Y, 4), MathF.Round(value.Z, 4));

    private static Vector2 Round(Vector2 value) => new(MathF.Round(value.X, 4), MathF.Round(value.Y, 4));

    private sealed class Vector4Close(float tolerance) : IEqualityComparer<Vector4>
    {
        public bool Equals(Vector4 a, Vector4 b) => Vector4.Distance(a, b) <= tolerance;

        public int GetHashCode(Vector4 value) => 0;
    }

    // A box exported with a texture, its material then edited in the file's JSON.
    private string Edited(string name, Action<System.Text.Json.Nodes.JsonObject> edit)
    {
        var box = _folder.Mesh();
        box.Box(Vector3.One);
        box.SlotMap("default", MaterialMap.Albedo, "textures/plain.png");
        box.Export($"models/{name}.gltf", embedBuffer: true);
        var path = _folder.File($"models/{name}.gltf");
        var root = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        edit(root["materials"]![0]!.AsObject());
        File.WriteAllText(path, root.ToJsonString());
        return $"models/{name}.gltf";
    }

    [Fact]
    public void An_Imported_Slot_Holds_Every_Value_Of_The_Description_Its_File_Gave()
    {
        // a material with what glTF's core and extensions give beyond a color and a few factors
        var path = Edited("rich", material =>
        {
            material["alphaMode"] = "MASK";
            material["alphaCutoff"] = 0.3;
            material["doubleSided"] = true;
            material["emissiveFactor"] = new System.Text.Json.Nodes.JsonArray(1.0, 0.5, 0.0);
            material["normalTexture"] = new System.Text.Json.Nodes.JsonObject { ["index"] = 0, ["scale"] = 0.7 };
            material["occlusionTexture"] = new System.Text.Json.Nodes.JsonObject { ["index"] = 0, ["strength"] = 0.4 };
            var root = material.Parent!.Parent!.AsObject();
            root["extensionsUsed"] = new System.Text.Json.Nodes.JsonArray("KHR_materials_ior", "KHR_materials_emissive_strength", "KHR_materials_diffuse_transmission");
            material["extensions"] = new System.Text.Json.Nodes.JsonObject
            {
                ["KHR_materials_ior"] = new System.Text.Json.Nodes.JsonObject { ["ior"] = 1.7 },
                ["KHR_materials_emissive_strength"] = new System.Text.Json.Nodes.JsonObject { ["emissiveStrength"] = 2.0 },
                ["KHR_materials_diffuse_transmission"] = new System.Text.Json.Nodes.JsonObject { ["diffuseTransmissionFactor"] = 0.3 },
            };
        });
        var given = Assert.Single(_folder.Files.ReadModel(path)).Look!;
        Assert.Equal((0.7f, 0.4f, 0.3f, 0.3f, Materials.AlphaMode.Mask, true), (given.NormalScale, given.OcclusionStrength, given.DiffuseTransmission, given.AlphaCutoff, given.AlphaMode, given.DoubleSided));
        Assert.Equal(Materials.EmissiveUnit.Unitless, given.EmissiveUnit);

        var mesh = _folder.Mesh();
        mesh.Import(path);

        // the slot reads back the whole of it, the seven values a color, a texture and a few
        // factors did not hold among them
        Assert.Equal(given, mesh.LookAt(0));
    }

    [Fact]
    public void A_Material_Is_Read_By_Materials_Rules_Refusing_What_GlTF_Does_Not_Allow()
    {
        // a roughness past one is refused, where it was clamped
        var rough = Edited("rough", material => material["pbrMetallicRoughness"]!["roughnessFactor"] = 1.5);
        Assert.Throws<FormatException>(() => _folder.Files.ReadModel(rough));

        // an alpha mode glTF does not name is refused, where it was read as opaque
        var alpha = Edited("alpha", material => material["alphaMode"] = "CUTOUT");
        Assert.Throws<FormatException>(() => _folder.Files.ReadModel(alpha));

        // a picture whose path holds a space keeps it, where it was left out
        var spaced = Edited("spaced", material =>
        {
            var root = material.Parent!.Parent!.AsObject();
            root["images"]![0]!["uri"] = "../textures/old%20stone.png";
        });
        var look = Assert.Single(_folder.Files.ReadModel(spaced)).Look!;
        Assert.Equal("textures/old stone.png", look.PictureOf(Materials.PictureRole.BaseColor)?.Picture.Path);
    }

    // The vertex at a place, which a model read back numbers in an order of its own.
    private static int VertexAt(EditMesh mesh, Vector3 point) =>
        Enumerable.Range(0, mesh.VertexCount).Single(vertex => (mesh.Position(vertex) - point).Length() < 1e-4f);

    // Every edge marked a seam, as the pair of its ends' places, in an order of its own.
    private static string[] SeamPlaces(EditMesh mesh) =>
        [.. Enumerable.Range(0, mesh.VertexCount).SelectMany(a => Enumerable.Range(a + 1, mesh.VertexCount - a - 1)
            .Where(b => mesh.IsSeam(a, b)).Select(b => string.Join(' ', new[] { Round(mesh.Position(a)), Round(mesh.Position(b)) }
                .OrderBy(point => (point.X, point.Y, point.Z)).Select(point => $"{point.X} {point.Y} {point.Z}")))).Order()];

    [Fact]
    public void The_Quads_Of_A_Mesh_Written_And_Read_Stay_Quads_With_The_Volume_They_Had()
    {
        var room = _folder.Mesh();
        room.Room(new Vector3(4, 3, 5), 0.2f);
        room.Export("room.gltf");

        // a file this module wrote names its faces, so they are read as they were drawn
        var part = Assert.Single(_folder.Files.ReadModel("room.gltf"));
        Assert.NotNull(part.FaceOf);

        var again = _folder.Mesh();
        again.Import("room.gltf");
        Assert.Equal(Counts(room), Counts(again));
        Assert.Equal(room.Volume, again.Volume, Close);
    }

    [Fact]
    public void A_Face_That_Is_Not_Flat_Is_Read_Back_As_The_One_Face_It_Was()
    {
        var bent = _folder.Mesh();
        bent.Box(Vector3.One);
        bent.SelectInside(Vector3.One - new Vector3(0.01f), Vector3.One + new Vector3(0.01f));
        bent.Move(new Vector3(0, 0.3f, 0));
        bent.Export("bent.gltf");

        // the planes of its triangles differ, so only the names hold it together
        var again = _folder.Mesh();
        again.Import("bent.gltf");
        Assert.Equal(6, again.FaceCount);
        Assert.True(again.IsClosed);

        // the same file with the names taken out has the bent top still two triangles, the five
        // flat faces joined by their planes
        var stripped = RewriteExtras("bent", extras => extras.Remove("modeling"));
        var bare = _folder.Mesh();
        bare.Import(stripped);
        Assert.Equal(7, bare.FaceCount);
    }

    [Fact]
    public void Seams_Marked_On_A_Mesh_Are_Marked_On_The_Mesh_Read_From_Its_File()
    {
        var box = _folder.Mesh();
        box.Box(new Vector3(2, 1, 1));
        var low = VertexAt(box, new Vector3(2, 0, 0));
        var high = VertexAt(box, new Vector3(2, 0, 1));
        var top = VertexAt(box, new Vector3(2, 1, 1));
        box.SelectEdges([(low, high), (high, top)]);
        box.MarkSeams();
        box.Export("seamed.gltf");

        var again = _folder.Mesh();
        again.Import("seamed.gltf");
        Assert.Equal(2, again.SeamCount);
        Assert.Equal(SeamPlaces(box), SeamPlaces(again));

        // an edge that was not marked is not
        Assert.False(again.IsSeam(VertexAt(again, Vector3.Zero), VertexAt(again, new Vector3(0, 1, 0))));
    }

    [Fact]
    public void A_Seam_Reaches_The_File_Through_The_Modifiers_Applied_To_The_Mesh()
    {
        var box = _folder.Mesh();
        box.Box(Vector3.One);
        box.SelectEdges([(VertexAt(box, new Vector3(1, 0, 0)), VertexAt(box, new Vector3(1, 0, 1)))]);
        box.MarkSeams();
        box.ModifierMirror("y", new Vector3(0, 1, 0));
        box.Export("mirrored.gltf");

        // the edge of the box, which the modifier's copy of the faces does not mark again
        var again = _folder.Mesh();
        again.Import("mirrored.gltf");
        Assert.Equal(1, again.SeamCount);
        Assert.Equal(10, again.FaceCount);
    }

    [Fact]
    public void Every_Primitive_Carries_Tangents_The_Triangles_Give_Its_Corners()
    {
        var made = _folder.Mesh();
        made.Cylinder(1, 2, 12);
        made.Export("tube.gltf");

        var path = _folder.File("tube.gltf");
        var root = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        var primitive = root["meshes"]![0]!["primitives"]![0]!.AsObject();
        var accessor = root["accessors"]![primitive["attributes"]!["TANGENT"]!.GetValue<int>()]!.AsObject();
        Assert.Equal(("VEC4", 5126), (accessor["type"]!.GetValue<string>(), accessor["componentType"]!.GetValue<int>()));

        var built = EditMeshBuild.Slots(made).Single();
        Assert.Equal(built.Vertices.Length, accessor["count"]!.GetValue<int>());

        // read from the buffer, they are the ones the build gives, a unit way and a hand of one
        var view = root["bufferViews"]![accessor["bufferView"]!.GetValue<int>()]!;
        var bytes = File.ReadAllBytes(_folder.File("tube.bin"));
        var offset = view["byteOffset"]?.GetValue<int>() ?? 0;
        var expected = EditMeshBuild.Tangents(built.Vertices, built.Indices);
        for (int i = 0; i < expected.Length; i++)
        {
            var at = offset + i * 16;
            var read = new Vector4(BitConverter.ToSingle(bytes, at), BitConverter.ToSingle(bytes, at + 4), BitConverter.ToSingle(bytes, at + 8), BitConverter.ToSingle(bytes, at + 12));
            Assert.Equal(expected[i], read);
            Assert.Equal(1f, new Vector3(read.X, read.Y, read.Z).Length(), Close);
            Assert.Equal(1f, MathF.Abs(read.W));
        }
    }

    [Fact]
    public void A_Face_Read_Back_Has_The_Tangents_Its_Coordinates_Gave_It()
    {
        var made = _folder.Mesh();
        made.Box(new Vector3(2, 1, 1));
        made.SelectFacing(Vector3.UnitY);
        made.UvRotate(30);
        made.Export("turned.gltf");

        var again = _folder.Mesh();
        again.Import("turned.gltf");

        // a corner's tangent follows from its place, normal and coordinates, which all came back
        var before = EditMeshBuild.Slots(made).Single();
        var after = EditMeshBuild.Slots(again).Single();
        var found = Tangents(before);
        foreach (var (key, tangent) in Tangents(after)) Assert.Equal(found[key], tangent, new Vector4Close(1e-3f));
    }

    // Each corner's tangent by its place and normal, which a corner of a box has one of each for.
    private static Dictionary<(Vector3, Vector3, Vector2), Vector4> Tangents((MeshVertex[] Vertices, uint[] Indices) built)
    {
        var tangents = EditMeshBuild.Tangents(built.Vertices, built.Indices);
        return built.Vertices.Select((vertex, i) => (Key: (Round(vertex.Position), Round(vertex.Normal), Round(vertex.Uv)), Tangent: tangents[i]))
            .GroupBy(pair => pair.Key).ToDictionary(group => group.Key, group => group.First().Tangent);
    }

    [Fact]
    public void A_Count_Of_Triangles_That_Does_Not_Add_Up_Is_Left_Unread_And_The_File_Joins_By_Plane()
    {
        var box = _folder.Mesh();
        box.Box(Vector3.One);
        box.Export("wrong.gltf");
        var wrong = RewriteExtras("wrong", extras => extras["modeling"]!["faceTriangles"] = new System.Text.Json.Nodes.JsonArray(2, 2, 2, 2, 2, 3));

        Assert.Null(Assert.Single(_folder.Files.ReadModel(wrong)).FaceOf);
        var again = _folder.Mesh();
        again.Import(wrong);
        Assert.Equal(6, again.FaceCount);
    }

    [Fact]
    public void A_File_Of_Another_Writer_Has_No_Names_And_Is_Joined_By_Plane()
    {
        var part = _folder.Files.ReadModel(TwoPieces).First();
        Assert.Null(part.FaceOf);
        Assert.Null(part.Seams);
    }

    // The file of a mesh already written, its first primitive's extras edited and written again
    // beside it, with the name of the new file.
    private string RewriteExtras(string name, Action<System.Text.Json.Nodes.JsonObject> edit)
    {
        var root = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(_folder.File($"{name}.gltf")))!.AsObject();
        edit(root["meshes"]![0]!["primitives"]![0]!["extras"]!.AsObject());
        File.WriteAllText(_folder.File($"{name}-edited.gltf"), root.ToJsonString());
        return $"{name}-edited.gltf";
    }
}
