VOXEL MEDIEVAL CASTLE & VILLAGE PACK  -  v1.1
=============================================

Thank you for purchasing! This pack contains 25 hand-tuned, game-ready voxel
models for building charming medieval castles and villages: a modular castle
kit, village buildings, nature and props. All models share one 111-colour
palette and one scale, so everything fits together out of the box.

NEW IN v1.1 (free update): 20 matching seamless terrain tiles (grass,
roads, plaza, river / moat with a Stone Bridge crossing, fields, forest
edges) in the Terrain/ folder. See TERRAIN TILES below.


CONTENTS
--------
  VOX/        25 x .vox     MagicaVoxel source models (palette embedded)
  OBJ/        25 x .obj + .mtl, plus the shared textures:
                 palette.png            128x128 colour palette (albedo)
                 palette_emission.png   emission map (glowing windows, forge
                                        fire, lanterns); black everywhere else
  FBX/        25 x .fbx     palette texture embedded (Unity / Unreal / others)
  GLB/        25 x .glb     glTF 2.0 binary, textures + emission embedded,
                            nearest-neighbour sampler (Godot / Blender / web)
  Scenes/     3 x .vox      the example dioramas from the store page
                            (terrain included), open in MagicaVoxel
  Previews/   Assets/<name>.png   transparent 768x768 render of every asset
              contact_sheet.png   overview of all assets
              scene_*.png         1920x1080 diorama renders
              cover_630x500.png
  Terrain/    NEW in v1.1: 20 seamless 8 x 8 m terrain tiles in the same
              format: VOX/, OBJ/, FBX/, GLB/ (20 each), Previews/ (tile renders,
              terrain_contact_sheet.png, terrain_screenshot_*.png), Scenes/
              (example map .vox) and asset_list.csv. See TERRAIN TILES below.
  asset_list.csv              sizes, triangle counts and descriptions
  README.txt / LICENSE.txt


ASSET LIST                 (W x D x H in metres, triangles per model)
----------
  castle_wall_straight   Wall (Straight)      Castle       8 x 2.5   x 6.75      3778
  castle_wall_corner     Wall Corner Bastion  Castle     3.5 x 3.5   x 8         2816
  castle_gatehouse       Gatehouse            Castle       8 x 4     x 10.5      7644
  castle_tower_round     Round Tower          Castle     5.5 x 5.5   x 18.75     8278
  castle_tower_square    Square Tower         Castle     4.5 x 4.5   x 16.75     5370
  castle_keep            Keep                 Castle    11.5 x 10.5  x 21.25    24216
  house_cottage          Cottage              Village    5.5 x 4.25  x 6.5       2558
  house_townhouse        Townhouse            Village    6.5 x 5.5   x 10.25     4168
  house_thatched         Thatched Farmhouse   Village    5.5 x 4.75  x 5.5       2480
  tavern                 Tavern               Village    8.5 x 7.25  x 10.75     6418
  blacksmith             Blacksmith           Village   8.75 x 6     x 8.25      3562
  well                   Well                 Village    3.5 x 2.5   x 4.75      1096
  market_stall           Market Stall         Village   4.75 x 3.75  x 4.25      2064
  windmill               Windmill             Village      9 x 5.25  x 14.5      5726
  fence                  Fence                Props        4 x 0.25  x 1.5        230
  bridge_stone           Stone Bridge         Props       11 x 3     x 2.75      2832
  tree_oak               Oak Tree             Nature     4.5 x 4.5   x 6.5       2610
  tree_pine              Pine Tree            Nature       4 x 4     x 8.25      3132
  tree_birch             Birch Tree           Nature     3.5 x 3     x 6.75      1320
  rocks                  Rocks                Nature       4 x 3     x 1.75       960
  barrel                 Barrel               Props     1.25 x 1.25  x 1.5        248
  crate                  Crate                Props     1.25 x 1.25  x 1.25       194
  cart_hay               Hay Cart             Props      2.5 x 4.5   x 2.25      1052
  banner_flag            Banner               Props        3 x 1.25  x 8.75       694
  lamp_post              Lamp Post            Props     1.25 x 1.25  x 4          232


SCALE, ORIENTATION AND PIVOTS
-----------------------------
  * 1 voxel = 0.25 m (4 voxels = 1 m). Doors are about 2 m tall, a castle
    wall is 6.75 m tall, the keep is about 21 m.
  * Mesh units are metres. Import at scale 1.0.
  * Y is up in OBJ/GLB/FBX. The FRONT of each model (doors, signs and
    banners) faces +Z, which is the glTF convention. In Blender the front
    faces -Y, and in Unity it faces +Z.
  * Every model sits on the ground plane (lowest point at y = 0). The pivot
    is the centre of its footprint at ground level.
  * .vox files keep MagicaVoxel's native Z-up axes. MagicaVoxel centres
    models itself, so the pivots above apply to the mesh formats only.


MODULAR CASTLE KIT: SNAPPING RULES
---------------------------------
  The castle pieces snap on an 8 m grid:
  * castle_wall_straight and castle_gatehouse are exactly 8 m long. Place
    them on the grid EDGES (pivot = middle of the edge) and rotate them 90
    degrees for walls running the other way. Straight walls tile end to end.
  * castle_tower_round, castle_tower_square and castle_wall_corner go on the
    grid CORNERS (pivot = the corner point). They cover the joints between
    walls, so they work for straight runs, L-corners and T-junctions.
  * Straight walls share one wall-walk height (5.75 m), so runs line up
    seamlessly. Towers, bastions and the gatehouse rise above the walls.
  * fence is 4 m long and tiles end to end.
  Example: corners at (0,0) (8,0) (16,0), and walls centred at (4,0) and
  (12,0) give a 16 m wall with towers.


TERRAIN TILES  (free v1.1 update, folder Terrain/)
--------------------------------------------------
  20 seamless 8 x 8 m terrain tiles that fit this pack's 8 m castle grid:
  grass ground, dirt roads, a cobble plaza, a river / moat with banks and a
  crossing made for the Stone Bridge, wheat and vegetable fields and forest
  edges. Same palette texture, scale and axes as the models, so tiles and
  models share one material.

  Tile list          (W x D x H in metres incl. the base slab, triangles)
  GROUND (3)
  grass_ground                 Grass Ground                       8 x 8 x 1.25    2896
  grass_ground_flowers         Grass Ground (Flowers)             8 x 8 x 1.25    3210
  grass_ground_rocks           Grass Ground (Rocks)               8 x 8 x 2       3224

  ROADS & PLAZA (5)
  road_straight                Dirt Road (Straight)               8 x 8 x 1.25    2794
  road_corner                  Dirt Road (Corner)                 8 x 8 x 1.25    2918
  road_t_junction              Dirt Road (T-Junction)             8 x 8 x 1.25    2836
  road_crossroads              Dirt Road (Crossroads)             8 x 8 x 1       2834
  cobble_plaza                 Cobble Plaza                       8 x 8 x 0.75    2812

  RIVER & MOAT (6)
  river_straight               River (Straight)                   8 x 8 x 1.5     3196
  river_corner                 River (Corner)                     8 x 8 x 1.75    3318
  river_bridge_crossing        River (Bridge Crossing)            8 x 8 x 1.25    3010
  river_bank_straight          River Bank (Straight)              8 x 8 x 1.75    2874
  river_bank_corner_outer      River Bank (Outer Corner)          8 x 8 x 1.75    2992
  river_bank_corner_inner      River Bank (Inner Corner)          8 x 8 x 1.5     2858

  FIELDS (2)
  field_wheat                  Wheat Field                        8 x 8 x 1.5     4582
  field_vegetables             Vegetable Field                    8 x 8 x 1.25    4066

  FOREST (4)
  forest_edge_straight         Forest Edge (Straight)             8 x 8 x 9       9366
  forest_edge_corner_outer     Forest Edge (Outer Corner)         8 x 8 x 9       7126
  forest_edge_corner_inner     Forest Edge (Inner Corner)         8 x 8 x 9      11986
  forest_fill                  Forest (Fill)                      8 x 8 x 9      13678

  Grid, heights and pivots
  * 1 voxel = 0.25 m. Every tile is exactly 8 x 8 m (32 x 32 voxels), the
    same 8 m grid as the castle kit (walls and gatehouse on the tile edges,
    towers on the corners).
  * Pivot = centre of the tile. Place tiles at multiples of 8 m on X and Z.
  * The walkable ground surface is at y = 0, so every model of this pack
    stands on the tiles at y = 0 with no offset. Each tile is a 0.75 m thick
    slab (y = -0.75 to 0) with earth and stone layers on its sides.
    Exception: river water is at y = -0.5 (0.5 m below the banks).
  * Stone Bridge: place bridge_stone at the centre of river_bridge_crossing,
    at y = 0, with no rotation (it spans X). Its abutments land on the
    dirt-road approaches; the river in the crossing tile is 4.5 m wide and
    the banks are 5.5 m apart, well inside the bridge's span.
  * A moat: lay river tiles around the castle walls (river_straight and
    river_corner), or use the bank tiles for a wider 8 m moat or a pond.

  Edge types (what can touch what)
  Every edge is built from a fixed profile in a 0.75 m wide seam band, and
  all random detail (flowers, rocks, crops, tree bases) stays out of that
  band, so matching edges meet without steps or gaps:
  * GROUND: flat grass at y = 0. Ground, field and forest edges are all
    ground edges, so any of these tiles can sit next to each other.
  * PATH: a ground edge with a 3 m dirt-road strip in the middle. PLAZA:
    cobbles all the way along the edge (same height).
  * STREAM (river): 4.5 m of water in the middle of the edge, a 0.5 m step
    down on each side, then grass. Connect stream edges to stream edges.
  * BANK (wide river / moat / pond): grass on one half of the edge, water
    on the other. These tiles work on a "dual grid" (the shoreline runs
    through the tile centres): 2 x 2 outer corners make a round 8 x 8 m
    pond, two facing rows of straight banks make an 8 m wide river, and the
    inner corner turns it inwards. Bank tiles do not connect to the narrow
    river tiles.

  Default orientation of each tile (glTF axes: +Z = front, +X = right;
  rotate around Y in 90-degree steps, all edge profiles still line up)
  * grass_ground .............. ground on all four edges
  * grass_ground_flowers ...... ground on all four edges
  * grass_ground_rocks ........ ground on all four edges
  * road_straight ............. ground +Z/-Z, path +X/-X
  * road_corner ............... path +Z/-X, ground -Z/+X
  * road_t_junction ........... path +Z/+X/-X, ground -Z
  * road_crossroads ........... path on all four edges
  * cobble_plaza .............. plaza on all four edges
  * river_straight ............ stream +Z/-Z, ground +X/-X
  * river_corner .............. stream +Z/-X, ground -Z/+X
  * river_bridge_crossing ..... stream +Z/-Z, path +X/-X
  * river_bank_straight ....... water +Z, ground -Z, bank +X/-X
  * river_bank_corner_outer ... bank +Z/-X, ground -Z/+X
  * river_bank_corner_inner ... water +Z/-X, bank -Z/+X
  * field_wheat ............... field on all four edges
  * field_vegetables .......... field on all four edges
  * forest_edge_straight ...... ground +Z, forest -Z, forest_edge +X/-X
  * forest_edge_corner_outer .. ground +Z/-X, forest_corner -Z/+X
  * forest_edge_corner_inner .. forest_corner +Z/-X, forest -Z/+X
  * forest_fill ............... forest on all four edges

  Example map
  The example map (Terrain/Scenes/example_map_village_on_terrain.vox and
  Terrain/Previews/terrain_screenshot_village_map.png) is 6 x 5 tiles with
  the castle, village, market and the Stone Bridge placed on top, all
  unmodified pack models at y = 0.

  Using the tiles in an engine: they import exactly like the models (same
  palette texture, same material, scale 1.0, nearest-neighbour filtering).
  * Unity: snap with a grid of 8 units (Edit > Grid and Snap), rotate in
    90-degree steps around Y.
  * Godot 4: GridMap with a MeshLibrary, Cell Size 8 x 1 x 8, centre X/Z
    on. Collisions: Mesh > Create Trimesh Static Body.
  * Blender: snap with Increment 8 m. Unreal: grid snapping 800 units.
  * MagicaVoxel: each tile in Terrain/VOX is a 32 x 32 model; line them up
    on a 32-voxel grid. Raise the pack's models by 3 voxels to stand on
    the surface (MagicaVoxel puts the tile base at its floor).


IMPORTING
---------
  Voxel art looks best with nearest-neighbour ("point") texture filtering.
  Every model uses one tiny shared palette texture, so the whole pack can
  share ONE material and batch well.

  UNITY (Built-in, URP or HDRP)
   1. Drag the FBX/ folder (or OBJ/ folder) into your Assets.
   2. Select palette.png (and palette_emission.png): Filter Mode = Point
      (no filter), Compression = None. Generate Mip Maps can stay on.
   3. Create one material (Standard / URP Lit): Base Map = palette.png,
      Smoothness about 0, Metallic 0. For glowing windows, enable Emission,
      set the emission map to palette_emission.png and the colour to white
      (raise the intensity for night scenes). Assign it to all models.
   4. Scale Factor 1. The models already face +Z.
   (Optional: you can import the .glb files with the glTFast package.)

  GODOT 4
   1. Copy the GLB/ folder into your project. Godot imports .glb files
      automatically, with textures and emission embedded.
   2. If textures look blurry: Project Settings > Rendering > Textures >
      Default Texture Filter = Nearest, or set the material's
      Sampling > Filter to Nearest.
   3. Instance the .glb scenes, or use "New Inherited Scene" to add
      collisions. Mesh > Create Trimesh / Convex collision works well.

  BLENDER
   * File > Import > glTF 2.0 (.glb), recommended because the materials come
     in ready to use, or File > Import > Wavefront (.obj) with Forward -Z
     and Up Y (the defaults).
   * In the material, set the Image Texture node's interpolation to
     "Closest" for crisp voxels.

  MAGICAVOXEL
   * Open any .vox file from VOX/ or Scenes/. The palette is embedded, so you
     can edit, recolour or kitbash the models and re-export them.

  UNREAL ENGINE
   * Import the FBX files (Import Uniform Scale 1.0). Use palette.png with
     Filter = Nearest and Mip Gen = NoMipmaps.


RECOLOURING
-----------
  Every mesh samples the same palette.png (16x16 swatches, 8x8 px each).
  Repaint a swatch to recolour that material across the whole pack, for
  example to change all red roofs to green. Keep the 8x8 swatch layout.


TECHNICAL NOTES
---------------
  * Greedy-meshed, with hidden faces removed. All faces are quads made of
    two triangles, with flat normals and counter-clockwise winding (outward
    facing).
  * Every mesh is closed: its signed volume matches the voxel volume
    exactly. Coplanar quads are not vertex-welded, so they contain
    T-junctions, which is standard for greedy voxel meshes. Weld vertices in
    your DCC if a tool needs strictly manifold geometry.
  * All files were checked before release. The .vox files were re-parsed
    and the meshes were reloaded (trimesh + Blender). Triangle counts,
    volumes, normals and UVs were verified, and every GLB passes the Khronos
    glTF Validator with 0 errors and 0 warnings.
  * Terrain tiles (v1.1): same mesh format and checks as the models. Every
    tile is a closed slab; faces where two tiles touch are hidden but still
    in the mesh (merge and weld in your DCC if you bake a map into one mesh).
    Every GLB passes the Khronos glTF Validator with 0 errors and 0
    warnings, the tiles were re-imported in Blender (GLB, OBJ, FBX), and
    every edge was compared voxel by voxel in example maps.


VERSION HISTORY
---------------
  v1.1 (October 2026)  Free update: 20 matching terrain tiles
                       added in the Terrain/ folder.
                       The models themselves are unchanged.
  v1.0                 First release.


LICENSE (summary - see LICENSE.txt)
-----------------------------------
  Royalty-free. You may use the assets in unlimited commercial and
  non-commercial games and projects, and you may modify them. You may NOT
  resell, share or redistribute the assets themselves, original or
  modified, as assets.
  The v1.1 update does not change the license: the terrain tiles are
  covered by the same LICENSE.txt as the models.

Enjoy building! If you make something with this pack, I'd love to see it.
