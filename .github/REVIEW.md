# Review

Reviewed up to `6fb25bb`, item 2, pushed at 12:31 on 2026-10-31 with `a7da906`, item 1, after the
owner's first commit, its run green at 12:35 on the three systems in about three minutes, the first
of this repository. After it `883d624`, item 5, pushed at 12:15 on 2026-11-01, its run green at
12:17, the two texture sets as Textures/fleck-carpet and Textures/chevron-wallpaper, each an albedo
in BC7 sRGB, a normal in BC5 and a surface in BC7 with the roughness in green, with textures.json
giving the recipes, sizes, error, mean color and surface, build/textures.py carried from
BevyCSharp's with the leaf and bark parts dropped, a README section with the channel and set tables,
TexturesTests and three captioned readings; the carpet's albedo 1024 square and the wallpaper's 512
by 1024, 3.0 MB together, the levels kept without zstd so the engine's reader takes them; the
wallpaper built from one scan's half-drop repeat since none of its three files tiles at its edges,
the tile 0.1768 by 0.2643 m at the file's 600 dpi; the carried BC7 encoder mended for opaque blocks
whose shared bit went to the color; the carpet's roughness 0.95 and the paper's 0.8 with a flat
normal, no source holding a roughness map; 4 of 4 tests, two builds byte for byte the same. Both
commits keep the form, the three-mark subject, one sentence, the owner's identity as author and
committer, no trailer (N 7.2 and N 7.6 kept at the first commit); the library references no engine
(N 2.1). The documents are the engines' with the engine's name replaced and the engine-only lines
dropped, COMMITS.md the game's with N 7.1's pointer rule in place of the legacy branch line,
.gitignore with the dump folder, .claude and .ref; AGENTS.md's devlog row carries no link until
DEVLOG.md exists and its table of areas gains the rows item 2 adds. The skeleton sets
ImportDirectoryBuildTargets false, since a submodule under modules/ would inherit an engine's
Directory.Build.targets, makes a missing summary an error, loads the assembly by name in its one
test, and build/version.sh prints 0.1.0; the strict build 0 warnings and 0 errors, the test passing.
After it `c72ae9c`, the norm and the review's head alone, pushed at 14:51 on 2026-11-03, with no run
since the build passes over the review's files; it keeps the form. Before it `8dece28`, the owner's
first commit alone. After it `2abb761`, the build folder's row in AGENTS.md naming textures.py,
pushed at 12:18, its run green at 12:20.

## Now

The order the owner set on 2026-10-31 for the six modules, this one holding the edit mesh shaped by
operations through a selection, its recipes and the `model.*` commands. The documents first, then
the rest as the other projects have it, then the engines taking the module. Items 1 and 2 are the
game's session's, being free while the game waits on the engine's package; item 3 is the session's
that owns the code today; item 4 is each engine's session's. Among the six this module comes second,
after Tools, since it needs no renderer and the levels and the landscape build on it.

1. **The documents, one commit.** AGENTS.md on the game's shape (one paragraph saying what the
    module is and that no engine is referenced, N 2.1; the documents table with STYLE, COMMITS,
    REVIEW, NORM and DEVLOG; building and testing; Where things are with a row a folder; the
    conventions, the commit form among them), README.md (what the module is, how an engine takes it
    as a submodule, `dotnet build` and `dotnet test`), `.github/STYLE.md`, `COMMITS.md` and
    `CODE_OF_CONDUCT.md` as the engines' with the engine's name replaced, `.gitignore` of the
    engines' shape with `/.github/dump/` in it, `.gitattributes`. The game's AGENTS.md and the
    engines' documents are the models; nothing is written that the module does not have yet. This
    commit is the first test of the commit form here, N 7.2 and N 7.6, read by the reviewing session
    before it is pushed. Done at `a7da906`.

2. **The skeleton, one commit after item 1.** `Modeling.slnx`, `Modeling/Modeling.csproj` as a class
    library on net10.0 with `Nullable` and `ImplicitUsings` in `Directory.Build.props`,
    `Modeling.Tests/` on xunit with one test that the library loads, `build/version.txt` at `0.1`
    and `build/version.sh` as the engines', and `.github/workflows/build.yml` on a push, `test (os)`
    on ubuntu-24.04, windows-latest and macos-15 with `dotnet build Modeling.slnx -warnaserror` and
    `dotnet test Modeling.Tests --no-build`, a time limit on every job with its reason,
    `permissions` read and the engines' concurrency group. Green on the three systems before item 3.
    Done at `6fb25bb`.

3. **The code's move.** The source is both engines hold it under their Modeling folders in
near-identical form; 3DEngine's is the source, read side by side with BevyCSharp's first and the
differences folded in, so that each engine's own Modeling folder becomes a binding of this one. One
commit a part, the tests coming with the code, the strict build and the suite green, a Shared line
in the engines' REVIEW.md when a part lands. Items written by the reviewing session when item 2 is
green and the owning session is free.

4. **The engines take the module.** Each engine adds this repository as a git submodule under
`modules/` and references its project, its workflows checking submodules out, its own folder for
this code becoming the binding of the module's interfaces (N 2.1) and the rest deleted; a change
used by an engine is committed here first and pushed before the engine's commit that moves the
pointer. One commit an engine, after item 3's first part.

5. **Interior textures in the module's bounded collection.** The owner put two free texture sets
   under BevyCSharp's reference folder on 2026-11-01, a carpet scan of eight JPEG files and a
   chevron wallpaper scan of three PNG files, and chose at 11:52 that textures live with the module
   whose work they serve, these with the modeling as the tree and grass sets live with the
   vegetation (Decision 8). They go into this repository as a bounded collection on BevyCSharp's
   shape, a recipe a set naming the source files and what each channel is, the built files at 1K as
   albedo, normal and roughness in the collection's format with their sizes and count said in the
   README, the README's table naming each set's maker, Rohner for the carpet and RegularlyBlue for
   the wallpaper, and nothing more said of the sets' terms anywhere, in no file and no commit, the
   owner's word of 2026-11-01, and a test that each set loads with its channels; the recipe script
   is BevyCSharp's build/textures.py read for a model, carried here until Tools holds it. The game's
   session takes it, being free. One commit, no engine referenced. Done at `883d624`, read at 12:15,
   as the head records; the build folder's row in AGENTS.md names textures.py in a commit after, a
   row's words for the folder's contents being N 1.5's.

6. **Materials' material import taken, one commit.** Written on 2026-11-30 from Materials' Reply on
    `MaterialImport.FromGltf`. The submodule at `modules/Materials` moves to Materials' head
    a9c8476; the glTF reader drops its `Look` and the `Image` inside it and calls
    `MaterialImport.FromGltf` with its root, the material's index and the file's path, keeping its
    `Joined` for its buffers. The three things that change for this module's files stand as
    Materials reads them, a factor out of glTF's range refused where the reader clamped it, an alpha
    mode glTF does not name refused where the reader took it as opaque, and an image whose path
    holds a space keeping its picture. The reader's tests that read a material move to reading the
    import's descriptions, the deleted copy's tests go with it, and the texture sets are rebuilt by
    the encoder's commands in Materials' Reply on the BC7 start vector where this module still holds
    a set made by its own. The strict build and the suite green on the three systems, CHEATSHEET.md
    regenerated, no engine named. Done at 51fcbc5 on 2026-11-30, pushed at 17:30 and green on the
    three systems before 18:25; the reader had taken the import in an earlier commit, so the commit
    moves the pin to a9c8476 and records the import and the sets standing byte for byte, 188 tests
    and 1 skipped.

7. **The long wall's drift closed, one commit after item 6.** The Replies hold the drift across cuts
    in four steps and a test skipped by name, a front face 200 m long reaching round the windows
    through slits drifting by 1.5e-4 m. The item closes it one way or the other. Either the fifth
    step brings the drift under the bound the skipped test names, on the three systems, and the test
    runs by name again; or the reading shows the remaining drift to be the float's own at that
    length, with the figure and the bound it would need, and the test is removed with its reason in
    the Reply, a bounded test at the length the mesh holds exactly taking its place. Nothing else
    moves in the commit. Ruled on 2026-11-30 from the reading in the Replies, neither way holding.
    The crossings lie off their lines by up to 3e-3 m because the front face, one polygon of over a
    hundred corners, is cut into long triangles, so the fix is the cut. A face is partitioned so
    that no crossing of a later cut lies off the line it was made on by more than the join, by
    shorter triangles or by the join following a corner to its line, whichever the reading shows
    holds at 256 m, in one commit with the test running by name again. The pinned meshes of other
    tests are re-recorded in that commit, each shown in the Reply unchanged in its vertex set within
    1e-6 m, its area, its volume and its closedness, so the pins move by the cut alone. A change of
    the module's design is not asked, so the step is this review's, not a choice above it. Done at
    b14015c on 2026-11-30, pushed at 18:44. The boolean cuts each face by the ear with the shortest
    diagonal, the long wall test runs by name again at 60, 150, 200 and 256 m with every cut closed,
    no pinned mesh moved, 192 tests and none skipped; halving long triangles and welding onto the
    cutter's corner were tried and left out.

8. **Loop, ring and sharp selection with the edge slide, item 3's next part.** Chosen on 2026-12-02
    from the session's read of the tree against the README. Selection is faces, edges, facing,
    inside and slot alone, so a bevel or an inset cannot be aimed at one loop; loop, ring, linked
    and sharp selection and an edge slide, read against a bevel of one loop on a cylinder captured.
    One commit.

9. **UV unwrapping, item 3's part after 8.** Chosen on 2026-12-02 from the session's read of the
    tree against the README. Only projections exist, so an organic or booleaned mesh stretches;
    seams, an unwrap of the islands they cut and a packing, read against a checker capture and the
    texel density's spread. One commit.

10. **The glTF round trip, item 3's part after 9.** Chosen on 2026-12-02 from the session's read of
    the tree against the README. Import gives placed triangles, so a mesh written and read loses its
    quads and seams, and vertex colors and tangents are not written; the round trip keeps them, read
    by export, import, face count and volume. One commit.

11. **Primitives and recipes a building needs, item 3's part after 10.** Chosen on 2026-12-02 from
    the session's read of the tree against the README. Room, ramp, stairs and arch are the whole
    set; sphere, torus, capsule, roof, column and railing, read against a captured street of houses
    built from recipes alone. One commit.

12. **Scale, item 3's last part.** Chosen on 2026-12-02 from the session's read of the tree against
    the README. The ear cut is cubic in a face's corners and the boolean is a tree per triangle,
    both unmeasured past a few hundred; timings at a thousand, five thousand and twenty thousand,
    and the mend where one is worse than the count times its log. One commit.

13. **The boolean closes a cylinder's cap at any count of sides.** Chosen on 2026-12-02 from item
    12's reading. A cylinder of more than a thousand sides cut by a box leaves open edges at its
    cap, as it did before item 12; the cause is read on a cylinder of 1,024 and 4,096 sides, whether
    the cap's polygon is split by the tree's planes into pieces the join loses or the mend's
    tolerance lets slip at the cap's rim, and the mend holds the result closed, read by a test that
    every edge of the result has two faces at 1,000, 5,000 and 20,000 sides and a capture of the cut
    at 5,000. The convex-solid tree's quadratic chain stays as recorded under item 12 until a host
    needs more than about twenty thousand faces in one operand. One commit.

14. **A sphere cut by a box closes as a cylinder does.** Chosen on 2026-12-02 from item 13's
    reading. The sphere of about thirty-seven thousand faces cut by a box left three open edges
    where the cylinder left none, read before item 13's mend and not since; the reading says whether
    the mend closes it, and where it does not, the cause at those three edges (a face the join
    loses, a tolerance at a pole, a sliver the mend makes) and the mend, held by a test that every
    edge of the result has two faces at the sphere's three sizes and a capture of the cut. One
    commit.

15. **A face from its corners.** Chosen on 2026-12-02 for Vegetation's item 9. The edit mesh's faces
    come from the primitives and the tube, and nothing public adds a face from given corner places
    with their texture coordinates; one method adds a face from its corners in order with each
    corner's uv and a slot, sharing a corner with an existing one where the place and uv are equal,
    with its recipe line and a test that a quad added, written and read keeps its corners, uvs and
    slot, and that thirty thousand quads add in linear time. Vegetation's leaf cards and frond
    strips take it. One commit.

16. **A mannequin from its measures.** Noted on 2026-12-23 and parked: no one starts it until it is
    asked for. `EditMesh.Mannequin` makes a standing figure as `Sphere` makes a sphere: from
    numbers, with no file loaded. The form is a wooden artist's mannequin, with
    https://blendswap.com/blend/27747 (CC0 1.0 by its page) as the reference for its look and its
    default proportions alone. None of its vertices, textures or files come into the repository.

    The measures are a record with a default for each, so the call alone gives an adult 1.8 m tall.
    The height is in meters and every other length is a share of it, so a change of height alone
    scales the whole figure: the head, the neck, the torso, the widths of shoulders, chest, waist
    and hips, the upper arm, the forearm, the hand, the foot, and the knee's place along the leg.
    The legs take what head, neck and torso leave, so the figure is always as tall as asked. Three
    more numbers: the girth, which thickens limbs and torso without moving a joint; the arms' angle
    from the body, 0 hanging and 90 straight out; and the head's roundness. A second named set gives
    a child, with its larger head and shorter legs. The detail is `rings` and `sides` as on
    `Sphere`, the default under 3,000 triangles.

    The parts are the head as an egg, the neck, chest, waist and hips, and on each side the upper
    arm, forearm, hand, thigh, shin and foot, with a ball at every joint between them. There are no
    fingers and no face. Each part is a closed form made by the lathe that `Sphere` and `Capsule`
    use, flattened along one axis where the body is flat. The balls take a slot of their own, so a
    host can color them apart. The figure stands on the ground with `at` between its feet, facing
    along +Z.

    The call gives back its joints too, each with a name, a parent, a place and the faces that move
    with it. Every part follows one joint whole, as wood does, so a host poses the figure or binds a
    skeleton without blended weights. A recipe line `mannequin` names the measures that differ from
    their defaults.

    Tests: the figure is as tall as asked at 0.5, 1.8 and 4 m with its feet at zero; every part is
    closed; the left mirrors the right; each measure moves the extent it names; no gap opens at a
    joint with every measure at half and at twice its default; a measure not above zero, or a head,
    neck and torso that leave the legs nothing, is refused as `Sphere` refuses a radius; the recipe
    written and read gives the same mesh. A sheet shows the default, the child, a tall thin figure,
    a broad one, one with the arms out and the least detail. The README gains the call. One commit.

## Verdicts

None yet.

## Decisions

1. **The repository's birth.** The owner made this repository on 2026-10-31 at 12:02 among six,
Vegetation, Levels, Landscape, RadianceCascades, Tools beside it, after the ideas recorded as
3DEngine's Decision 78 and BevyCSharp's Decision 71, to hold the edit mesh shaped by operations
through a selection, its recipes and the `model.*` commands as one library both engines use rather
than one implementation an engine. The owner set the order the same day, the documents first, then
the rest as the other projects have it, then the engines taking the module, and said the modules may
be tried at once beside the engine's global illumination work (3DEngine Decision 79).

2. **A git submodule, not a package.** The owner chose on 2026-10-31 that the engines take the
module as a git submodule built as a project of their own, since a package's upload, wait, test and
pack is slower to iterate than a commit. A change is committed here first; the reviewing session
pushes this repository before the engine's commit that moves its pointer; the workflows check
submodules out. The game keeps using the engine through the engine's package.

3. **The module knows no engine.** N 2.1. The module references no engine, package or bridge; what
it needs of a renderer, a world, a scheduler or a file system it takes through interfaces it
declares, which each engine implements where it binds the module. A type of an engine's in this
repository is a fault.

4. **The repository's terms are the owner's.** The repository was made by the owner with its terms
   file in place, which stands as the owner set it and is spoken of nowhere else.

5. **Who writes here.** The game's session writes items 1 and 2 for the six modules, being free
while the game waits on the engine's package; the session that owns the code today moves it (item
3), BevyCSharp's for Vegetation and Levels, 3DEngine's for Modeling and the cascades, the reviewing
session's scripts going into Tools; each engine's session binds the module (item 4). Every session
reads REVIEW.md's head, its items and the Replies before a batch, as N 7.7 says, and the reviewing
session pushes.

8. **Textures live with the module whose work they serve.** The owner wrote on 2026-11-01 that free
   carpet and wallpaper textures put under the reference folder may be converted and used in the
   asset library being built, and asked whether they need a repository of their own or belong with
   the modeling as the tree and grass textures belong with the vegetation, thinking the latter best;
   so it is, interior and architectural sets here, plants in Vegetation, and a Materials repository
   only if the library grows past what a module's folder should hold.

9. **The module is worked by a session of its own.** Decided at 16:43 on 2026-11-18 for the seven
    modules at once. From its first commit the module's session alone writes the module's source,
    tests and documents, and the engines' sessions write here no longer; an engine's coder that
    needs something of the module asks the module's session in a message and takes the commit by
    moving its submodule's pointer. Every open item above that names an engine's or the game's
    session as its worker is the module's session's, apart from the binding inside an engine, which
    stays that engine's. The session's first Reply reads this file against the tree and says what is
    done, what is open and the order it proposes; the review answers, and that order stands. The
    rules are NORM.md's as before, among them no engine referenced (N 2.1), tests that need no
    window and no GPU, the commit's form, a failing test before a mend, a picture on a white ground
    where a thing is seen, and any GPU program through the lock of N 7.9 with a waiting file. The
    session reports each checked commit to the reviewing session, which reads it, pushes it and
    reads its run; it does not push.

10. **The module is agnostic enough that a stranger binds it in an engine of their own from its
    README alone (2026-11-18 17:28).** It asks a README section, Binding it in your engine, with
    every interface the module declares, the conventions it stands on and the smallest binding that
    works, a small host in the tests that implements those interfaces with no engine and that the
    section's steps are run against, a test that fails where the library references an engine, a
    window or a graphics API, the form in the Tools module's ReferenceTests.cs, and no engine's name
    in a public member or its summary. The two engines appear in the README as examples. A public
    shape that fits the two engines alone is named in a Reply before it changes.

11. **The package id and the assembly are 3DEngine.Modeling and the namespace stays Modeling
    (2026-11-18 17:28).** The prefix gives a unique name. A package is published when the time is
    right and on the owner's word, for a reader who takes the module alone. The engines keep taking
    the module as a git submodule, compiled with them and carried inside each engine's one package.
    Folders and project file names stay.

## Replies

The module's session's first Reply, Decision 9, reading this file against the tree at `163b218`.
Items 1, 2 and 5 are in the tree as the head records them, the documents at `a7da906`, the skeleton
at `6fb25bb` and the two texture sets at `883d624` with the build folder's row at `2abb761`; the
strict build has no warning and the 4 tests pass (dotnet build Modeling.slnx -warnaserror, dotnet
test Modeling.Tests).

Item 3, the code's move, is open and this session's by Decision 9, and BevyCSharp's item 96 and
Vegetation's leaves wait on it for their meshes. Item 4 stays the engines', each binding the module
inside its own tree. 3DEngine's Modeling folder holds 5,358 lines of C# (cat 3DEngine/Modeling/*.cs
| wc -l). Compiled alone it misses three of the engine's types, ModelVertex in the build and the
glTF writer, BoundingBox in the mesh's bounds and MaterialMapIndex in a slot's maps, and reaches the
engine's files in four places, a recipe's file read and written, a joined model's recipe, an
imported model file and a texture's width; its flat API and its 56 `model.*` commands lie outside
it, under Api. BevyCSharp's holds 8,458, the same kernel on its own Vec3 with the commands, the
registry, the materials, the prototypes and the window inside it, and its recipe reads three
operations 3DEngine's does not, the tube primitive, the selection of edges and the boolean modifier.
Their tests number 121 and 116, counted by their Fact and Theory attributes.

The module holds the edit mesh, its recipe, its build into triangles and its exchange as data on
System.Numerics, and the `model.*` commands. An engine binds it through three things. `IModelFiles`
reads and writes a mesh's files, the text of a recipe, a model file's meshes as triangles placed by
the file's nodes, and an image's width, which each engine implements with its own lookup of a
program's files and its own model reader, the module's `ModelFolder` reading a folder for the tests
and the tools. The build gives each slot's vertices, a place, a normal and texture coordinates, and
its triangles as uint indices, which the engine copies into its own vertex. A slot's look names its
maps by the module's `MaterialMap`, and the engine loads them.

The order proposed for item 3, one commit a part, each with its tests, the strict build and the
suite green:

1. The edit mesh, 3DEngine's EditMeshData with its operations, selection, slots, modifiers, recipe
   and build, with EarClipping, FaceMerge, Csg, SelectionMode and SlotLook, as `EditMesh` in the
   namespace Modeling, with `IModelFiles`, `ModelFolder`, `Bounds`, `MaterialMap` and the vertex.
   The build comes in this part since the modifier tests read it. The tests that need no window or
   engine material come with it, each passing, the recipes they write the same to the line as the
   engine's head; those that load an engine's material or model stay in the engine.
2. BevyCSharp's differences folded in, the three operations above and whatever else the reading
   side by side finds, each said in the Reply as folded in or left with its reason, with
   BevyCSharp's tests that cover them.
3. The glTF exchange, 3DEngine's writer and BevyCSharp's reader, so `ModelFolder` imports a glTF,
   with their tests.
4. The `model.*` commands over a store of models by name, declared through an interface the module
   holds and each engine's console implements (N 2.1), its shape proposed in a few lines when part 3
   lands.

The flat API's handle, the ECS registry, the materials and prototypes that load an engine's assets
and the window stay in the engines as their bindings, with the tests that draw, and an engine can
bind from part 1 on. Item 3 asks for a Shared line in the engines' REVIEW.md as a part lands; by
Decision 9 and N 7.3 this session writes here alone, so the line goes to each engine's session and
to the reviewing session by message unless the review says otherwise.

Item 3's first part, the edit mesh, in the commit carrying this line. 3DEngine's EditMeshData moves
as `EditMesh` in the namespace Modeling, with its operations, selection, slots, modifiers, recipe
and build, and with EarClipping, FaceMerge, Csg, SelectionMode, SlotLook and EditMeshBuild. The
engine's ModelVertex, BoundingBox and MaterialMapIndex become the module's MeshVertex, Bounds and
MaterialMap, plain data, the map's Metalness and Roughness one member, MetallicRoughness, as a slot
keeps them in one file. A mesh holds an `IModelFiles` for the four places the kernel reached the
engine's files, a recipe's text read and written, a joined recipe, a model file read as placed
triangles for an import, and a texture's width. `ModelFolder` reads a folder, the width from a PNG's
or a KTX2's header, and refuses a model file until part 3 brings the glTF reader. The public methods
take the flat API's defaults. The kernel gives 3DEngine's head's results to the bit on 4,004
recipes, the three recipe files of the engines and the game and 4,000 drawn at random from the lines
the tests write, the same recipe, vertices, faces, texture coordinates and built triangles with and
without modifiers, or the same refusal for 1,955 of them, by a harness in the session's scratch that
compiles 3DEngine's Modeling folder beside the module. 96 of the 103 test methods of 3DEngine's ten
modeling files come with it on xunit's Assert, as the other modules have, each passing; five stay in
the engine, two that build an engine model or drop a ball on one, two of an engine material and one
of the flat API's unloaded handle, and two come with parts 3 and 4, a glTF file's materials and the
console's commands. SourceTests holds comment lines to 100 columns (N 4.11) and failed on 289 lines
before they were wrapped. The README's table names what the module holds, and AGENTS.md's devlog row
is a link. The strict build is clean and the tests pass, 133 where there were 4 (dotnet test
Modeling.Tests).

Item 3's second part, BevyCSharp's differences, in the commit carrying this line. A harness in the
session's scratch compiles BevyCSharp's Modeling kernel beside the module and runs 2,112 recipes,
each base primitive with each line the moved tests write, with the top selected and without, and
230 of BevyCSharp's own test lines after a box. These are folded in:

- the tube primitive, `tube SIDES X Y Z RADIUS` and on, with BevyCSharp's four tests of it;
- the selection of edges by their ends, `select edge A B` and on;
- the boolean modifier, `modifier boolean` with a kind, a model's path or a solid's line and an
  `at`, a solid's line run and a model read once as it is added, so a missing one is refused there;
- `modifier add` before a modifier's line, BevyCSharp's form, read as the line alone, the module
  writing its own;
- `smooth F N`, a smooth of N passes, its line naming the count where it is more than one;
- IsClosed, CanUndo, CanRedo and LookOf by a slot's name, which BevyCSharp's binding reads;
- a selected face lying in a mirror's plane taken away, so a half closed there mirrored is closed,
  a mend whose test turns 3DEngine's assertion of the face kept inside and failed on 11 faces
  against 10 before it. It changes 46 of part 1's 4,004 recipes, each one mirroring a face in the
  plane, and the rest still give 3DEngine's results to the bit.

These are left, each with its reason:

- the chained returns and BevyCSharp's names, AddModifier, SlotTexture and the rest, which its
  binding maps onto the module's;
- a refusal joined by a colon, since STYLE.md has the comma;
- the selection BevyCSharp keeps or widens after a dissolve, a knife, a mirror and a spin, since
  the module selects what an operation made;
- the fill and the loop cut BevyCSharp refuses where nothing in the selection fits them, so every
  recipe 3DEngine saved reads and builds as it did;
- the bevel's corners where three beveled edges meet, a face spun, which the module sweeps closed
  and BevyCSharp leaves open, and the subdivision of a face of more than four corners, each a
  design of its own that the module keeps with 3DEngine's tests;
- a bevel of one segment written `bevel W 1`, the module reading BevyCSharp's `bevel W` as the
  same mesh;
- the knife's plane where no point is given, through the origin here and through the selection's
  middle in BevyCSharp, one line meaning two planes. No recipe file of the engines or the game holds
  a knife, so the module keeps 3DEngine's and BevyCSharp's binding writes the point where it means
  the middle;
- the last bits of a rotation's and a planar projection's numbers.

The budget's comment in ModifierTests says what the bound catches and the time it is measured
against. The strict build is clean and the tests pass, 141 where there were 133 (dotnet test
Modeling.Tests).

The commit carrying this line holds part 2's reading, 2026-11-18-item-3-mirror.webp, a closed half
mirrored before the mend and after it. The budget's comment in ModifierTests says what the bound
guards, and the figure it stands on is the stack's first build in a process, 135 to 151 ms over
three runs, timed round EditMeshBuild.Slots in a Debug build, the bound of 1,500 ms ten times that.
`.gitignore` holds Python's `__pycache__/`, which a run of build/textures.py leaves.

Decision 10's first two asks, in `2d259bf` and the commit carrying this line. The README's section
Binding it in your engine names `IModelFiles`, the one interface the module declares, how a mesh is
made with an engine's files and what the binding reads of the build and the looks, and the
conventions, meters, Y up and right-handed, counterclockwise triangles, the texture coordinates'
second running down a wall, degrees, a slot's color in sRGB and its emissive linear, paths of one
word, and a knife's, a mirror's or a spin's plane or center through the origin where a line names no
`at`, so BevyCSharp's binding writes the point. Its block is Modeling.Tests/BindingHost.cs between
Tools' two marker lines, an engine whose files are in memory, and BindingTests runs a recipe that
joins, imports, textures, saves and loads through it into meshes of its own a slot.

Tools' shared checks in the commit carrying this line, as Tools' README section A module's checks
gives them. The submodule stands at `modules/Tools` pinned at `f92df1c`, the tests' project
references it with the NeedsTools target, ModuleTests holds the four facts with Library
`3DEngine.Modeling`, Root and Host `Modeling.Tests/BindingHost.cs`, and the workflow's checkout takes
`submodules: true`. On the first run all four passed, the library taking no engine, window or
graphics API, no public name or its documentation naming an engine, every public type named in the
README and the README's block standing in the host word for word, so they found no fault. The module
held no copy of those four to remove; SourceTests stays, since Tools holds the comment's width as a
script and not as one of the facts. The library's deps.json names nothing of Tools'. The strict
build is clean and the tests pass, 147 where there were 143 (dotnet test Modeling.Tests).

The devlog in the commit carrying this line, written by `python3 -I modules/Tools/scripts/devlog.py
. Modeling` from the Tools submodule at `f92df1c`, holds 3 days, 2026-10-31, 2026-11-01 and
2026-11-18, with 4 pictures and 3 items done, the mirror's reading of 2026-11-18 the entry it gains.
The README's first line links it, and AGENTS.md's row names the command and when it runs.

The two albedos rebuilt in the commit carrying this line by Materials' encoder at `4f5f060`, which
holds the mend of `7e69a59`, with `python3 -I -B ../Materials/scripts/textures.py
Modeling/Textures/textures.json`. The carpet's albedo differs in 622 bytes and the wallpaper's in
3,306 (cmp -l), at 45.3 and 46.2 dB, and no other file changed, the normals, the surfaces and the
manifest the same byte for byte.

Item 3's third part, the glTF exchange, in the commit carrying this line. 3DEngine's GltfWriter
moves as the module's, writing through the mesh's files, and `EditMesh.Export` takes the flat API's
export, a primitive and a material a slot a face is in, the look's sRGB color decoded to glTF's
linear factor, with the engine's prototype color by a slot's name as a parameter, since the two
engines' palettes differ, white where none is given. `IModelFiles` gains `WriteBytes`, a file of
bytes written whole, which the glTF's buffer beside it needs and the host and ModelFolder implement.
BevyCSharp's GltfReader moves as the module's, reading a `.gltf` with its buffers inside or beside it
or a `.glb` into a part a material, placed by the scene's nodes, so ModelFolder imports a glTF with
no engine. 3DEngine's ExchangeTests come with it, the engine's model reader's reading of the written
box taken by the module's reader, with `two-pieces.gltf`, and SlotTests' glTF test, with one more of
the prototype color. The strict build is clean and the tests pass, 155 where there were 147 (dotnet
test Modeling.Tests).

One difference with BevyCSharp found here and left until it is answered. BevyCSharp's import keeps
each material's look as a slot's, each face's own texture coordinates, and the smoothing its
normals give, where the module's keeps the material's name alone. Taking it widens `ModelPart` with
a look, texture coordinates and normals, a public shape both engines' readers fill, so it is
proposed here as a part of its own before part 4.

The cheatsheet in the commit carrying this line, as Tools' README section A module's cheatsheet
gives it, Tools pinned at `3720852`. ModuleTests holds the fifth fact beside the four, and
CHEATSHEET.md, written by `CHEATSHEET_WRITE=1 dotnet test Modeling.Tests` under a short opening
written by hand, lists 10 types and 180 members. The README's top row links it beside the devlog,
and AGENTS.md's documents table names it with its command. The first page held six members with no
summary, ModelFolder's five that took the interface's by `inheritdoc`, which the writer does not
follow, and SlotLook's constructor, which the compiler made; each has a summary of its own in the
source. The four primary constructors of MeshVertex, Bounds, ModelPart and ModelFolder carry no
comment on their lines, since the writer leaves out a summary that repeats its type's. The tests
pass, 156 where there were 155 (dotnet test Modeling.Tests).

The import's looks, texture coordinates and smoothing, the part agreed after part 3, in the commit
carrying this line. Its test, a cylinder exported with a slot's color, two maps, metalness,
roughness and an emission, its sides smoothed and its top's coordinates turned, and read back
through ModelFolder, failed before the change on the look's color the import left out.

`ModelPart` is widened once, with `Normals`, `Uvs` and `Look`, each null where a file holds none,
and the look is Materials' `MaterialDescription`, so no second material type is made. The library
takes Materials sibling first, `../../Materials` where it stands and the submodule
`modules/Materials` at `635dcf3` where none does, with a target that names the command where
neither is there; ModuleTests' reference fact allows `3DEngine.Materials`, and the README and
AGENTS.md say so by place. The module's glTF reader fills all three, a material's factors with
glTF's defaults, its emission times its strength, its alpha mode, cutoff and sides, and its
pictures by their paths from the file's folder in Materials' layouts. The import keeps a corner's
coordinates as its face's own, smooths a face whose corners' normals lean from its own by more
than a degree, joins two triangles only where their smoothing and their coordinates agree along
and across the edge, and gives a slot of the material's name the look where the slot gives none,
the color encoded back to sRGB to five places.

What an engine's own reader fills for its parts to import as these do: each part's positions in
the scene's space with three indices a triangle counterclockwise, the material's name, each
vertex's normal and texture coordinates where its file has them, the second coordinate running down
the picture, and the material as a `MaterialDescription`, its base color linear, its emission as
glTF's factor times its strength, and each picture's path as its `IModelFiles` finds it. A part it
leaves without them imports as before, its faces flat, with world-aligned coordinates and the
slot's own look. Materials names no unit for glTF's emission, which glTF holds unitless, so the
module carries it as it is into `Emissive`, which Materials gives in candelas a square meter; an
engine whose emissive light has those units scales it once.

The README's link row takes the full addresses. The strict build is clean and the tests pass, 157
where there were 156 (dotnet test Modeling.Tests).

The sweep for the rule that a module names no engine, in the commit carrying this line. `git grep -n
-P "BevyCSharp|\bBevy\b|3DEngine(?!\.[A-Z])" -- . ':!modules' ':!.github/REVIEW.md'
':!.github/NORM.md'` found 10 lines before it, in AGENTS.md's and the README's opening sentence, the
README's binding paragraph and texture section, ExchangeTests' fixture remark and three comments of
build/textures.py, and finds none after it. The binding paragraph's sentence on an engine of
entities and one of a flat API of handles is taken out, as a description of two engines' forms, and
its line on ModelFolder says it reads glTF. The texture sets' formats are named as the Vegetation
module's collection's. No sheet or caption named an engine. DEVLOG.md and CHEATSHEET.md were written
again and are the same, 3 days, 4 pictures and 3 items done, and 10 types. The tests pass, 157.

The cheatsheet written as one word, in the commit carrying this line, Tools pinned at `75d77f2`.
ModuleTests holds Tools' seven facts in the form its README gives, the fault given to
`Assert.True` whole, the two it adds among them, that no tracked text names an engine and that the
README opens with its link row, and both pass. `git grep -n -i "cheat sheet"` finds none, the page's
title, kept by hand, taking the one word, and CHEATSHEET.md is written again. The import's commit
carries `[Cheatsheet]` in the link row from the start, remade with the sweep's after it. The tests
pass, 159 where there were 157 (dotnet test Modeling.Tests).

The emission's unit in the commit carrying this line, Materials pinned at `79eb411`, which holds
`68a0a93`. The glTF reader writes a material's emission as glTF's factor times its strength with
`EmissiveUnit.Unitless`, and the import's test reads it so, which failed on `Luminance` before the
line was added. The README's conventions say the emission is unitless. The tests pass, 159.

Item 3's fourth part, the model commands, its first commit in the commit carrying this line.
`ModelCommands` runs a line over a `ModelStore` and an `IModelScene`, its `All` holding a
`ModelCommand` for each operation of the recipe and those that make, name, read, write, show and
forget a model, each with its name, a summary, its usage and what runs it, answering a
`CommandAnswer`, its text and a `CommandFailure` with its code where it refused. A line is split at
spaces and tabs with no quoting and its numbers read in the invariant culture, as the class's
remarks say. A usage is written in a grammar the class gives, and CommandUsageTests holds each to
its parser, every command's examples matching its usage and done on a fresh model, every word a
usage names taken by one of them, and a line a usage does not read refused by its command too.
ModelCommandsTests runs the house, a save and a load, every refusal by its code, a program's mesh
by its name, a model shown and forgotten through a scene that keeps what it was told, a density read
from its slot's texture and an export through the store's files. A line a command refuses makes no
model, and the modifier's refusal names `add` and `boolean`. The README's table names the six types
and CHEATSHEET.md is written again. The tests pass, 168 where there were 159 (dotnet test
Modeling.Tests).

Item 3's fourth part, its second commit in the commit carrying this line. The README's section
Binding it in your engine names `IModelScene` after `IModelFiles`, says how an engine's console
takes `ModelCommands.All`, gives the line's rule and the usage's grammar, and says the count of
commands by what the module holds, 57, 11 of the store and one for each of the recipe's 46
operations, which ModelCommandsTests holds to `ModelCommands.All` and to the recipe's operations.
The host gains a scene that draws a shown model again as its version moves and a console that takes
every command by its name and usage, which the binding block shows and BindingTests runs. With it
item 3 holds its four parts and the import's. The tests pass, 170 where there were 168 (dotnet test
Modeling.Tests).

The documentation's elements one a line, in the commit carrying this line. The rewrap of part 1 had
joined a summary, a parameter or an exception onto the line of the element before it in 15 blocks
of 11 files, and broken a `<see>` across two lines in a few. The compiler read most of them alike,
but Bounds' parameter for `Max` held a `///` within it, which the cheatsheet showed as "The corner
with the /// highest X, Y and Z". Each element stands whole on a line where it fits in 100 columns,
else between its tags on lines of their own, and no line breaks inside a tag, and CHEATSHEET.md is
written again with that line mended. No other word changed. The tests pass, 170.

The recipe's lines in the README, in the commit carrying this line, the first of the three items
agreed after item 3. Its test, that the README gives every operation's line as its command reads it,
failed before on all 46. The section A recipe's lines says what a recipe's file is, its header,
comments and blank lines, how a line's words and numbers are read and what a line acts on, with a
recipe of a room and its door, which a test builds, and lists each operation's line in the
commands' usage grammar with what it does, each line its command's usage without the command's name
and the model's. `select`'s summary says what it selects by, and a `<side>` is named. JoinDepthTests comes with it
as the guard of the rule that a join's depth is counted on each thread for itself, written to show
a shared count and passing before any mend, since the count is `[ThreadStatic]`. The tests pass,
174 where there were 170 (dotnet test Modeling.Tests).

The two albedos rebuilt in the commit carrying this line by Materials' encoder at `ac9652d`, which
writes BC7's mode 1 where a block's colors leave one line, pinned there, with `python3 -I -B
../Materials/scripts/textures.py Modeling/Textures/textures.json`. The carpet's albedo differs in
179,620 bytes and reads 46.4 dB where it read 45.3, the wallpaper's in 76,910 and reads 49.4 where
it read 46.2 (cmp -l), and the manifest's figures for the two follow, each albedo's error and its
mean color, the carpet's from 0.573, 0.4408 and 0.3787 to 0.5754, 0.4445 and 0.3829 and the
wallpaper's from 0.9229, 0.8693 and 0.831 to 0.9261, 0.8722 and 0.834. No other file of the sets
changed. TexturesTests decoded BC7's mode 6 alone and failed on the first mode 1 block, so it
decodes each set's top levels by Materials' `Ktx2` in place of its own BC7 and BC5 decoders, its
check of the files' layout kept. The tests pass, 174.

Tools pinned at `4e922ea` in the commit carrying this line, by Tools' `pin.py` run from the Tools
checkout beside this one, which printed that Tools moved from `75d77f2` by 11 commits, that one
fact changed, `The_Cheatsheet_Is_What_The_Built_Library_Writes` by `5bf6255` and `460a481`, and
that CHEATSHEET.md and DEVLOG.md were written again. The fact keeps the form ModuleTests holds. Three
lines of the cheatsheet change, each a tuple given with its elements' names, `SelectEdges`' edges,
`EditMeshBuild.Slots`' vertices and indices and `ModelStore.All`'s names and meshes. The devlog it
wrote is left out of the commit, since it quotes `d20dbc5`'s sentence, pushed before the cheatsheet
was one word, with the word in two, which the commit check fails. The tests pass, 174.

The tube's wrap in the commit carrying this line, the third of the three items agreed after item 3.
Its test, a tube of 2 m wrapped twice round and every half meter along, its coordinates running
from 0 to 2 round it and to 4 along it, its line read back and a tube with no wrap keeping its line,
failed before on there being no `TubeWrap`. `EditMesh.Tube` takes a `TubeWrap`, how many times its
picture goes round and how many meters one repeat runs along, and its line `tube SIDES wrap AROUND
ALONG` and on names it where given, so every line saved before reads as it did. A wrap of no count
or no length is refused. The command's usage, the README's line and its table follow, and
CHEATSHEET.md is written again. A tube's caller states the density its picture was made for, its
own manifest's repeat in meters, which the module holds nothing of. The tests pass, 175 where there
were 174 (dotnet test Modeling.Tests).

Tools pinned at `1e1ec63` in the commit carrying this line by `pin.py`, which printed that Tools
moved from `4e922ea` by 2 commits, that no fact is new or changed, that CHEATSHEET.md was written
again the same as it stood and DEVLOG.md again by the new pin's devlog.py. The devlog carries each
day's commits and leaves out `d20dbc5`'s sentence, which holds the cheatsheet in two words. The
tests pass, 175.

The taper in the commit carrying this line, the first of the three items agreed after the wrap.
Its test, every segment's repeat round over its repeat along on a stem of 3 m from 0.3 m to 0.05 m
equal to the first's, failed before on there being no `FollowsRadius`. `TubeWrap` takes
`FollowsRadius`, a repeat along as much shorter as a segment's mean radius is than the first
ring's, and its line `wrap AROUND ALONG radius` names it, the default keeping the line as it was.
Measured a segment at a time from the coordinates the module lays, the ratio falls from 1.011 to
0.211 up that stem wrapped three times round and every 0.6 m along, and holds at 1.047 where the wrap
follows the radius, the reading 2026-11-18-taper.webp showing both. The README says in two
sentences how a caller picks a branch's count round and repeat along at a joint and the jump whole
counts leave, 1.33 times for a branch of 0.1 m on a parent of 0.225 m. DEVLOG.md is written again
with `--commits`, which AGENTS.md's row names. The tests pass, 176 where there were 175 (dotnet test
Modeling.Tests).

The glTF reader's materials by Materials' import, in the commit carrying this line, Materials pinned
at `70679ed`. GltfReader asks `MaterialImport.FromGltf` for each material in place of its own look,
which goes with the image lookup inside it, 55 lines, the reader 359 where it was 414, and its
buffers beside the file are found by the reader's `Joined` as the pictures were. Three things change
and a test says each, which failed before on the first: a factor out of glTF's range is refused
where the reader clamped it, an alpha mode glTF does not name is refused where it was read as
opaque, and a picture whose path holds a space keeps it where it was left out. The tests pass, 177
where there were 176 (dotnet test Modeling.Tests).

The cuts' fragmentation, in the commit carrying this line, measured before the mend. Twenty-five
windows cut along a wall's front left a wall of 200 m with 15,165 faces and open, of 60 m open with
7 edges, and of 30 m closed with 113. The partition left two kinds of piece that every later cut
split again: a flap, two faces over the same corners facing opposite ways along a window's head,
and slivers thinner than the join's distance. A boolean leaves both out, a face and its flipped twin
a mesh held before among the flaps, since a boolean is made of solids. Its test, 25 windows in a
wall of 60 m closed with at most 10 and 8 a window faces and the wall's volume less the openings,
failed before on the 7 open edges. After it the wall of 200 m holds 127 faces, 8 on its front, and
the readings 2026-11-18-windows-before.webp and -after.webp show its front after 5, 15 and 25 cuts.
Every mesh the tests pin keeps its counts, and of part 1's 4,004 recipes 57 differ from 3DEngine
where 46 did, the 11 more each open under 3DEngine as well, so no closed mesh changes. The tests
pass, 178 where there were 177 (dotnet test Modeling.Tests).

Open: the wall of 200 m keeps 7 open edges. A corner 22 m along it, worked out through the plane of
a front face 200 m long that reaches round the windows through slits, drifts by 1.5e-4 m, past the
join's 1e-4, and meets its neighbor's corner taken from the window itself no longer. A join's
distance grown with the meshes' extent made it worse, 38 open edges, and a snap of new points to old
vertices broke a door's cut, so both are left out. It wants the partition kept off a long face's
far part, or a face's slits cut otherwise than by ear clipping.

Handoff. Item 3 stands whole, with the import's looks, the recipe's lines, the tube's wrap and its
taper after it. In order next: the drift above, then tangents from the build
(`EditMeshBuild.Tangents`, each corner's tangent and handedness from the texture coordinates, a
failing test first on a box's faces and a mirrored copy), then undo's snapshots only if an undo on a
long recipe is still slow once the cuts no longer fragment. A fresh session reads AGENTS.md, then
this file's head, Decisions 9 to 11 and the Replies from the import's on, then NORM.md's N 4.9 to
N 4.11, N 7.7 and N 7.9. It builds and tests with node reuse and the compiler server off, taking no lock,
since a build or test that opens no device needs none (N 7.9's gate is `modules/Tools/scripts/gpu.py`), and commits after `python3 -I modules/Tools/scripts/commitcheck.py
. --staged --message=<file>`. Tools is pinned by its `pin.py`, the devlog written with `--commits`.

The drift, one bounded attempt, an open reading in the commit carrying this line. Its test, the
wall of 200 m with 25 windows closed with its volume, failed first on 7 open edges and stands
skipped by name with its reason. Within a cut the partition's arithmetic is in doubles already, so
the attempt made each crossing come out the same on both sides of an edge, worked out from the
edge's lesser end, and the wall kept its 7 open edges, so the change is left out. The drift enters
between cuts: the mesh keeps its points as floats, each cut starts from them rounded, and the
front's face, which reaches round the windows through slits, is cut into triangles thin enough that
a crossing on one lands 1.5e-4 m from the window's own corner, past the join's 1e-4. Closing it
wants the mesh's points kept in doubles across cuts, or a face's slits cut by something other than
ear clipping, either a change to the mesh's storage or to its cut beyond one attempt. Tangents come
next. The tests pass, 178 with this one skipped.

Tangents from the build, in the commit carrying this line. Its test, on a box whose top takes planar
coordinates and is mirrored, each corner's tangent of unit length, square to its normal, running the
way its u grows and its hand the side the way v grows lies on, and the top and its copy of opposite
hands, failed before on there being no `EditMeshBuild.Tangents`. It sums each triangle's ways of
growing u and v at its corners and makes each square to the corner's normal, giving a hand of one
and any square way where a corner's coordinates give none. MeshVertex's and EditMeshBuild's remarks
name it, the README's row says it, and CHEATSHEET.md is written again. The tests pass, 179 with the
long wall skipped (dotnet test Modeling.Tests).

Handoff. The three items agreed after the wrap are done, the taper, the cuts' fragmentation and
tangents, and undo's snapshots are dropped while an undo is quick once the cuts keep their faces.
Open: the long wall's drift, its test skipped by name with the reading above it, which wants the
mesh's points in doubles across cuts or slit faces cut otherwise. No item is proposed. A fresh
session reads AGENTS.md, this file's head, Decisions 9 to 11 and the Replies from the import's on,
then NORM.md's N 4.9 to N 4.11, N 7.7 and N 7.9, builds and tests without the lock, which a run that opens no device does not need, and commits after
`python3 -I modules/Tools/scripts/commitcheck.py . --staged --message=<file>`.

The drift across cuts, its first step, a reading in the commit carrying this line,
2026-11-18-drift-floats.md. The mesh keeps every point in one list of floats used 155 times in 14
files, and a cut makes the partition's points floats again once at its end; the partition and the
join work in doubles. The steps after it are the uses put behind two accessors, the list made one of
doubles behind them, the cut storing its points as they are, and the skipped test turned on.

The drift across cuts, its second step, in the commit carrying this line. The mesh's points are an
internal `Points`, read and written as floats through its indexer with the list's `Count`, `Add`,
`AddRange` and `Clear`, backed by the same list of floats, so every one of the 155 uses compiles as
it stood and the next step changes what lies behind the indexer in one file. Nothing behaves
otherwise: the tests pass, 179 with the long wall skipped, and part 1's 4,004 recipes differ from
3DEngine in the same 57.

The drift across cuts, its third step, in the commit carrying this line. `Points` keeps the mesh's
points in doubles, the partition's own `Csg.Point`, its indexer still reading and writing floats, so
a point written as a float is held exactly and read back the same, and it gains `Exact` and
`AddExact`, which the cut takes next to store and read its points as they are. Nothing behaves
otherwise: the tests pass, 179 with the long wall skipped, and part 1's recipes differ from 3DEngine
in the same 57.

The drift across cuts, its fourth step, in the commit carrying this line, and the long wall still
open. A cut reads a face's corners as the mesh keeps them, in doubles, the floats choosing its
triangles alone, and stores the partition's points as it worked them out, so no point is rounded
to a float between two cuts. The wall of 200 m with 25 windows keeps its 7 open edges, so its test
stays skipped with its reason. The drift is not the floats' between cuts: the front's face, which
reaches round the windows through slits, is cut by ear clipping into triangles so thin that a
crossing on one lands 1.5e-4 m from the window's own corner however exactly its points are kept.
Closing it wants a slit face cut otherwise, as convex pieces round each window or by triangles no
thinner than the join allows. Nothing else behaves otherwise: the tests pass, 179 with the long wall
skipped, and part 1's recipes differ from 3DEngine in the same 57.

The drift, a reading in the commit carrying this line, 2026-11-19-slit-triangles.md. The wall of
200 m's front meets its 25th cut as 9 faces, one of 120 corners reaching round the windows through
slits, which ear clipping cuts into 186 triangles, 31 thinner than the join's 1e-4 m and the
thinnest 1.5e-8 m across 178.6 m, triangles along a slit that the partition keeps since it skips one
by its area alone. The smaller mend is a bound, the partition's polygons leaving out a triangle
thinner than the boolean's epsilon.

The drift, the bound, in the commit carrying this line, and the long wall still open. A cut's
partition leaves out a triangle thinner than the boolean's epsilon, its area over its longest side,
the triangles along a slit, which takes the wall of 200 m with 25 windows from 7 open edges to 3,
so its test stays skipped with that count; a bound of ten epsilons left 6 and is not kept. Part 1's
recipes differ from 3DEngine in 59 where they did in 57, the 2 more one open under 3DEngine and one
closed under both with the same volume and faces, its points moved. The tests pass, 179 with the
long wall skipped.

The repositories' new names, in the commit carrying this line. Tools is pinned at `13ca744` by
`pin.py`, which printed that Tools moved from `1e1ec63` by 15 commits, that one fact changed,
`No_Tracked_Text_Names_An_Engine` by `70543a2`, its form the one ModuleTests holds, and that
CHEATSHEET.md and DEVLOG.md were written again. `.gitmodules` gives the submodules as
`3DEngine.Tools` and `3DEngine.Materials`, synced, and the README's link row and its submodule line
name `3DEngine.Modeling`, so no address of a module's repository by its old name stands outside the
review's files. The tests pass, 179 with the long wall skipped.

The pin at `be1b6ab`, in the commit carrying this line, with NORM.md's N 7.9 sentence that
`modules/Tools/scripts/gpu.py` is the one gate for the GPU lock. `pin.py` named no changed fact and
wrote the cheatsheet the same as it stood. This module's build and tests open no device, so they
take no lock and run as `dotnet build` and `dotnet test` with node reuse and the compiler server
off, and the two sentences of the handoff that named `flock` and the lock now say so.

`SlotLook` removed, in the commit carrying this line, with the Materials submodule at its head,
`8760ae8`. A slot holds a Materials `MaterialDescription` and a `SlotGiven`, the flags of the
fields a recipe gave, so `slot color` stays apart from the default white and the recipe's words
and their round trips read as they did. An imported material is held whole, so the seven values
the old type lost, the reflectance, the normal scale, the occlusion strength, the diffuse
transmission, the alpha mode and cutoff, the double-sided flag and the emissive unit, are read back
as the file gave them, the test for it written first and failing on them. A color is held as
linear light, as the description holds it, and the sRGB form a recipe writes is a function of it,
rounded to five places, not a second value. What a binding that used `SlotLook` writes in its
place, from `var look = mesh.LookAt(slot)`: `look.Color ?? Vector4.One` is `look.BaseColor`, now
linear light where it was the sRGB numbers the recipe gave, `look.Texture` is
`look.PictureOf(PictureRole.BaseColor)?.Picture.Path`, `look.NormalMap` is the same with
`PictureRole.NormalX`, `look.Emissive ?? Vector3.Zero` is `look.Emissive`, and
`look.IsPrototype` is `mesh.GivenAt(slot) == SlotGiven.None`, where the engine draws the prototype
material of the slot's name. The tests pass, 180 with the long wall skipped.

The color's five places, in the commit carrying this line. A slot holds a color as linear light, and
`model.info` writes it back as sRGB's numbers to five places, so every color of n over 255 at five
places comes back the same through a save and a load, and a color given to seven places reads back
at five, both held by tests in ModelCommandsTests and said in the README's recipe section. The
recipe's own line keeps a color as it was given, so a save and a load lose nothing there, and the
five places are what the model's slot says of it. The tests pass, 182 with the long wall skipped.

The long wall's open edges, located in the commit carrying this line. After the 25th cut the 3 open
edges close one triangle on the front face, along the top line of a window, of height 7e-5 m over a
side of 0.877 m, so under the join's distance of 1e-4 m with an area far over the partition's 1e-12.
The wall is open after the 11th, 14th, 20th, 21st, 22nd and 25th cuts and closed after the other
19, which the reading `2026-11-25-long-wall-open-edges.md` lists. No code changed, so the tests
pass as before, 188 with the long wall skipped.

Item 6, in the commit carrying this line. The glTF reader took Materials' import in `2f9af55`, so
it holds no `Look` or `Image` of its own, calls `MaterialImport.FromGltf` with the root, the
material's index and the file's path, keeps `Joined` for its buffers, and its three changes stand
there, with the tests of the import's descriptions beside them. What this commit adds is the
submodule at `modules/Materials` moved from `8760ae8` to `a9c8476`, whose changes are documents
alone. The carpet's and the wallpaper's six files built again by `scripts/textures.py` from the
sources under `.ref` come out the same bytes as those held (`cmp`), so no set is rebuilt, and the
cheatsheet written again changes nothing. The strict build is clean and the suite passes, 188 with
the long wall skipped.


Item 7, in the commit carrying this line. The ruling stands and the fix is the cut. A boolean's
faces are cut into triangles for the partition by the ear with the shortest diagonal, the first of
those the same length, and not the first ear, which cut the front of a wall with many windows into
a fan of long thin triangles from one corner, whose crossings with a later cut lay off the line
they were made on by up to 3e-3 m, and left edges used twice. Cutting 25 windows one after another
into a box 3 m high and 0.2 m deep, the cuts left open of 25 were 0 at 30 m, 1 at 60 m, 0 at 80,
100 and 120 m, 21 at 150 m, 6 at 200 m and 9 at 256 m, and are 0 at every one of them now, the
volume at 256 m within 6e-6 of the wall's less the windows. Tried and left out: welding a piece's
point onto the second solid's corner (closed 200 m and 256 m, not 60 m or 150 m, and not needed
once the cut is shorter), and halving any triangle with a side over 16 m or 32 m, which left
13 to 22 cuts of 25 open. The test runs by name again, now at 60, 150, 200 and 256 m and after
each cut. No pinned mesh moved: the suite passes, 192 with none skipped, with no test edited
but this one, so no vertex set, area, volume or closedness differs from what it was.

Item 8, loop, ring, linked and sharp selection and the edge slide, in one commit. Loop, ring and
sharp take the vertices they reach, since the selection holds vertices and an edge is selected where
both its ends are, so `select edge` selects through the same path and a loop is its vertices and
the edges between them. A loop walks straight through a vertex of four edges, follows a border where
two border edges meet, and goes on round the rim of a face of more than four corners where three
meet, so the top rim of a cylinder is one loop of 12 vertices; at any other vertex it
ends. A ring selects faces and not edges, the band of four-cornered faces a loop cut would split,
because the edges a ring crosses cannot be picked without the edges joining them, which are the
band's own sides; this is the reading to rule on if a ring of edges was meant. Linked adds the faces
reached through shared vertices, and sharp picks the edges of two faces whose normals lean past an
angle from 0 up to under 180, measured as the bevel modifier measures it. Slide moves each vertex of
a selected loop or chain a fraction of the way along the edge leaving it across the face to its
left, the chain read from its lower-numbered end, negative to the right, refusing a selection of
none, branching edges, or a vertex with no four-cornered face to its left. On a cylinder of 12 sides
and 1 by 2 m, the loop of the top rim beveled by 0.15 in two segments leaves 50 faces, closed, holding
5.96 of the 6 cubic meters, and a ring cut at 1 m slid by 0.5 lies at 1.5 m with the volume still 6.
The commands are `select (loop | ring | sharp | linked)` and `slide`, the README's counts 58 and 47,
the suite 213 with none skipped and the strict build clean, the capture in `.github/assets/readings`.

Item 9, UV unwrapping, in one commit. Seams are a set of edges the mesh keeps, marked by `seam` on
the selected edges, with `seam remove` and `seam clear`, carried through compaction, joins and
copies. `uv unwrap [<margin>]` takes the selected faces, cuts them along the seams into islands,
flattens each by least squares conformal mapping solved by conjugate gradients in double precision,
scales each to its area in space and packs them in the unit square, each turned to the least
rectangle that holds it and placed on shelves at one common scale with the margin between them.
`uv pack` packs the islands as they stand. A closed island, which no seam opens, is refused and the
mesh left as it was, as is a margin outside 0 up to under 0.5. `UvDensitySpread` reads the largest
over the smallest texel density across the faces, 1 for none. A cylinder of 12 sides with one seam
unwraps to a rectangle of aspect pi at a spread of 1.00, where the box projection reads 1.07, and a
box with its 12 edges seamed packs six islands apart at one density. A conformal map keeps angles
and not areas, so a tapering bent horn, which cannot be flattened without stretching, reads 1.80
unwrapped against 17.71 for one projection from the front; the box projection of the same horn
reads 1.24, lower because its faces are cut apart and the spread does not see the cuts, which the
checker does. The capture is in `.github/assets/readings`. The commands are 59 and 48 in the
README, the suite 228 with none skipped and the strict build clean.

Item 10, the glTF round trip, in one commit, with one part disputed. A primitive written carries in
its `extras` the count of triangles of each face in index order and the seams as the places of their
ends, and a `TANGENT` accessor, which the build already gave, so that a file read by another reader
loses nothing it understood. Import joins the triangles a file names back into the face they were
cut from, a quad or any shape, where one loop goes round them, and welds the seams back by place;
a file without the names, or whose counts do not add to its triangles, is joined by plane as
before. Tangents follow from the texture coordinates that are read, so they need no reading. A room
of 6 by 3 by 5 m with two windows and four seams exports and imports as 22 faces, 4 seams and the
same 22.45 cubic meters, where the plane join gave 35 faces and no seams, and a quad with one
corner moved off its plane stays one face. Vertex colors are the disputed part: the mesh holds
none, a slot's color and look already come back through the material, and a color at each corner
would be a new field of a face that every operation carries, as the coordinates are, so I have left
it for a ruling and not added it. Two things change that you may meet: a mirror modifier's copy
reads back as its own faces, so a box mirrored is the ten faces it was written as and no longer six
joined across the plane, and the modifier's copy of the faces does not mark its seams, as before.
The README's counts stay 59 and 48, the suite is 236 with none skipped and the strict build clean,
the capture in `.github/assets/readings`.

Item 11, the primitives a building needs, in one commit. Room, ramp, stairs and arch were already
there, so the six that were missing are added: sphere, torus, capsule, column, roof and railing,
each a recipe word, a `model.*` command and a solid the boolean takes as an operand. The three
round ones and the column are turned by one private helper from a profile, with the poles as single
vertices and the bands beside them as triangles, so a sphere of 8 rings and 12 sides is 86
vertices and 96 faces and the counts of each are held to their formulas in the tests. The roof is a
gable with its ridge along Z and an overhang, and the railing is one comb outline of posts hung
from a top rail, pushed along Z, so neither needs a new operation. Volumes are exact where the
shape allows it, a column, roof and railing to the cubic meter by their parts, and for the three
turned ones against the sum of frustums the polygon makes, which is smaller than the round solid by
a margin the tests state and do not hide. A sphere, torus or capsule whose measures close on
themselves, a tube as wide as its ring or a capsule no taller than its two caps, is refused with
the reason. The capture is a street of three houses, a cottage, a townhouse and a tower, built from
38 recipe lines and nothing else, 647 faces, with windows and doors cut through walls, roofs set on
top and railings on the balconies. It is in `.github/assets/readings`. The commands are 65 and 54
in the README, the suite is 251 with none skipped and the strict build clean.

Item 12, the scale timings, in one commit. Measured in a release build on a thread of one megabyte
of stack, the cylinder is a box cut through a cylinder of that many sides, a face of that many
corners at each cap, and the sphere is a box cut through one of about that many faces. Before, a
cylinder of 1,000 sides took 5.5 s, most of it the ear cut, which is cubic in a face's corners, and
a sphere of 90,000 faces took 255 s. After, the cylinder of 1,000 sides takes 0.4 s, of 5,000 0.6 s
and of 20,000 2.7 s, triangulating one takes 0.06, 0.24 and 1.0 s, and the sphere of about 1,000,
5,000 and 20,000 faces takes 0.05, 0.16 and 1.8 s. Four parts were worse than the count times its
log. The ear cut keeps each corner's state, an ear or not and the corner that stopped it, looks
again only at the corners beside a cut and those it stopped, holds the ears in a queue by the same
rule and finds the points inside a triangle through a grid, which on 6,000 random, star-shaped and
degenerate polygons gives the same triangles as the old cut. The mend that puts a point onto an edge
it lies along looked at every point for every edge, and looks in a grid of cells round the edge. The
grouping of pieces by plane compared each with every group made, and compares it with the groups in
the cells beside its own. The join restarted its search and rebuilt its table after every join, and
keeps the table and goes on. The boolean's tree is the part left worse than linear: a convex solid's
tree is a chain as long as it has triangles, so it takes the square of them, 0.16 s at 5,000 faces
and 1.8 s at 20,000, and the sphere of 90,000 faces takes 90 s where it took 255 s. It also recursed
as deep as the chain, which overflowed a thread of 256 KB at 10,000 faces and one of a megabyte at
20,000, the smallest a platform gives; each walk of the tree keeps its own stack. The faces,
volumes and open edges come out the same as before for cylinders up to 1,000 sides and spheres up to
90,000 faces, and at 2,000 sides they differ for the better. Not changed and worth a ruling: a
cylinder of more than 1,000 sides is left with open edges at its cap by the boolean, 4 at 1,000, 788
before and 319 after at 2,000 and 3,933 at 5,000, and a sphere of 37,000 faces has 3, so the new
tests hold the volume and not the closing for the cylinder. The tests are `ScaleTests`, a
triangulation, a cylinder and a sphere on a small stack, with budgets of 30 s that the old code did
not meet and, for the stack, did not survive.

Item 13, the cylinder's cap, in one commit. The cause was read on cylinders of 1,000, 2,000 and
5,000 sides, and it is neither the tree splitting the cap nor the tolerance of the mend alone, but
the cut before the tree. Each cap was ear-cut into triangles before the boolean, and the cut of a
convex polygon of n corners by the shortest diagonal halves it again and again, so its long
triangles have a chord spanning many sides, whose middle lies nearer the chord than the join's
distance of 0.0001 once the sides are short enough. The mend then put the rim's own corners into
those chords, which made loops that go out along a chord and back along the rim, and the join left
slivers with a vertex twice whose edges have no partner, 40 of them at 2,000 sides. Open edges were
0 at 500 sides, 4 at 1,000 and 319 at 2,000. A face that is already one convex polygon in one plane
goes to the tree whole, with its plane taken from the sum of its edges and not from its first
three corners, which for a cap of thousands of sides lie nearly on one line. A face that turns
back, has a corner out of its plane or is thinner than the epsilon is cut as before. After, the
result has 0 open edges at 500, 1,000, 2,000, 5,000 and 20,000 sides, and the cap of the cut at
5,000 is 2 faces where it was thousands of pieces. The test at 20,000 sides takes 12 s in a debug
build, against the budget of 30 s. The suite of 254 had no result move, so no pinned mesh changed in its vertices, faces or
volume, and the strict build is clean. The tests are one theory, `ScaleTests`, at 1,000, 5,000 and
20,000 sides, holding 0 open edges, the volume and the budget, and the capture of the cut at 5,000
is in `.github/assets/readings`. The sphere of 37,000 faces that item 12's Reply says has 3 open
edges was not measured again. The quadratic chain of a convex solid's tree stays as item 12's
Reply records it.

Item 14, the sphere's open edges, in one commit. Item 13's mend does not close them: it changed
the cut before the tree for a face that is one convex polygon, and the sphere's faces are quads and
triangles that were never cut that way. The sphere of 37,000 faces, 136 rings of 272 sides, is
closed after this item, 36,992 faces to 30,612 and 0 open edges, but the cause was not in the join
or at a pole's tolerance. Spheres of 31, 74, 94, 118, 134, 141 and 190 sides were cut through both
poles by a box, and those of an odd count of rings left 12 open edges, 47 by 94 and 70 by 141
among them. At each pole the box's wall meets the ring of triangles round the pole, and the cut
leaves 2 triangles at each, 0.0004 m long and 0.0001 m wide, whose area over their longest side is
8.7e-5, which is under the join's 1e-4. The filter that drops faces thinner than the join, kept
for the slivers a partition leaves along a line, dropped those 4, and each took with it the
partner of 3 edges, 12 in all. The filter drops a thin face only where every edge of it has a
face across it that is thin too, again and again until none changes, so a sliver of a line, whose
neighbors are slivers, goes as before and a small triangle between two solid faces stays. No
vertex, face or volume of the suite's meshes moved and the 256 tests that stood are the same; with
the old filter the two larger of the new tests fail on open edges. The test is a theory in
`ScaleTests` at 27 by 54, 47 by 94 and 70 by 141, 1,300, 4,400 and 9,900 faces, holding 0 open
edges, the volume and the budget, and the 18,000 faces of 95 by 190 closed in a release run but
took 36 s in a debug build against the budget of 30 s, so it is not in the theory. The cylinders
at 1,000 and 5,000 sides are still closed. The capture is in `.github/assets/readings`, the sphere
cut and a pole with one of the thin faces. The 37,000 faces take 28 s in a release build, which is
the chain of the tree item 12's Reply records and not changed here.

Item 15, a face from its corners, in one commit. `EditMesh.AddPolygon(corners, uvs, slot)` adds
one face from its corner places in order with a texture coordinate for each and a slot, selects it,
and writes `polygon SLOT X Y Z U V X Y Z U V` and on, which the recipe reads back and `model.polygon`
runs. It is not called `Face` because the edit mesh has a private class of that name. A corner
takes the vertex of an earlier one where the place is within the join's hundredth of a millimeter
and the coordinates are equal, so the quads of a strip share their sides and a card at the place
of another with other coordinates is a vertex of its own, as a seam makes one, where welding by
place alone would have joined unrelated cards at an edge. The lookup is a table by place and
coordinates kept between calls and made again from the faces when any other operation has moved
the mesh's version, so a run of adds costs its corners, and one interleaved with other operations
costs the mesh's faces at each turn, which is said in the method's remarks. Thirty thousand quads
in a strip add in 0.2 s in a debug build against the budget of 30 s, with 60,002 vertices. The
tests, in `PolygonTests`, hold that a quad added keeps its corners, coordinates and slot, that the
same quad written as glTF and read back has them, that it comes back from its recipe and through
undo, that corners are shared and split as above, and that a refused face leaves the mesh as it
was. The suite of 265 passes, the strict build is clean, the README's count of commands is 66 and
the cheatsheet is written again. No capture is made, since the item has no picture to show.
