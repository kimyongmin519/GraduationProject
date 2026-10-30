VOXEL GOTHIC VAMPIRE CASTLE & VILLAGE PACK  -  v1.1
===================================================

Thank you for purchasing! This pack contains 30 hand-tuned, game-ready voxel
models for building a moonlit vampire domain: a modular gothic castle kit
with spires, a cathedral and a crypt, a crooked village, a haunted graveyard,
props and dead nature. All models share one 133-colour gothic palette and one
scale, so everything fits together out of the box (and matches the scale of
the "Voxel Medieval Castle & Village Pack").

NEW IN v1.1 (free update): 19 matching seamless terrain tiles (dead grass,
muddy roads, graveyard ground, swamp / bog, dark forest edges, a rocky cliff
plateau with a ramp) in the Terrain/ folder. See TERRAIN TILES below.


CONTENTS
--------
  VOX/        30 x .vox     MagicaVoxel source models (palette embedded)
  OBJ/        30 x .obj + .mtl, plus the shared textures:
                 palette.png            128x128 colour palette (albedo)
                 palette_emission.png   emission map: candle-lit windows,
                                        stained glass (red / purple / moonlight
                                        blue), candles, lanterns, ghostly green
                                        lights and red eyes; black elsewhere
  FBX/        30 x .fbx     palette texture embedded (Unity / Unreal / others)
  GLB/        30 x .glb     glTF 2.0 binary, textures + emission embedded,
                            nearest-neighbour sampler (Godot / Blender / web)
  Scenes/     3 x .vox      the example dioramas from the store page
                            (terrain included), open in MagicaVoxel
  Previews/   Assets/<name>.png   transparent 768x768 render of every asset
              contact_sheet.png   overview of all assets
              scene_*.png         1920x1080 night diorama renders
              cover_630x500.png
  Terrain/    NEW in v1.1: 19 seamless 8 x 8 m terrain tiles in the same
              format: VOX/, OBJ/, FBX/, GLB/ (19 each), Previews/ (tile renders,
              terrain_contact_sheet.png, terrain_screenshot_*.png), Scenes/
              (example map .vox) and asset_list.csv. See TERRAIN TILES below.
  asset_list.csv              sizes, triangle counts and descriptions
  README.txt / LICENSE.txt


ASSET LIST                 (W x D x H in metres, triangles per model)
----------
  CASTLE (9)
  castle_wall_straight  Gothic Wall (Straight)             8 x 4     x 7.25    5262
  castle_wall_corner    Corner Bastion                   4.5 x 4.5   x 11.25   4576
  castle_gatehouse      Spiked Gatehouse                   8 x 3.5   x 17.75  10360
  castle_tower_spire    Spire Tower                        5 x 5     x 26.75  10172
  castle_tower_ruined   Ruined Tower                       6 x 6.25  x 10      7034
  castle_keep           Main Keep                       14.5 x 12.5  x 33.25  38390
  cathedral             Gothic Cathedral                  12 x 17    x 26.25  33514
  crypt_mausoleum       Crypt / Mausoleum                  6 x 7.5   x 10      5346
  drawbridge            Drawbridge                       5.5 x 9.5   x 5.25    3564

  VILLAGE (6)
  house_crooked_tall    Crooked House (Tall)             5.5 x 5     x 14.75   4760
  house_crooked_wide    Crooked House (Wide)               9 x 5     x 11.25   5708
  inn_tavern            Inn / Tavern                       9 x 7.25  x 12.5    8038
  apothecary            Apothecary                      8.25 x 7     x 14.25   6970
  church_belltower      Church & Bell Tower              6.5 x 12.75 x 22.75  13054
  well                  Well                               4 x 3     x 6.25    1596

  GRAVEYARD (10)
  gravestone_cross      Gravestone (Ringed Cross)       1.75 x 1     x 2.75     352
  gravestone_headstone  Gravestone (Headstone & Grave)  1.75 x 2.75  x 1.75     302
  tomb_sarcophagus      Tomb (Sarcophagus)               2.5 x 3.25  x 1.75     766
  iron_fence            Iron Fence                         4 x 0.75  x 2.5      678
  coffin                Coffin (Open)                   2.75 x 2.25  x 0.75     398
  candelabra            Candelabra                      1.25 x 1.25  x 2.25     202
  gargoyle              Gargoyle Statue                    4 x 3     x 6.25    2178
  lantern_post          Lantern Post                       2 x 0.75  x 4.25     302
  hearse_cart           Hearse Cart                     3.25 x 6     x 3.5     1454
  pumpkins_barrels      Pumpkins & Barrels              4.25 x 3.25  x 3       1396

  NATURE (5)
  tree_dead             Dead Tree                          6 x 7.5   x 8       2960
  tree_twisted          Twisted Tree                       8 x 7.5   x 8       6806
  bush_dead             Dead Bush                       2.75 x 2.75  x 2        734
  rocks                 Mossy Rocks                     4.25 x 3.75  x 1.75    1122
  raven_perch           Raven & Bat Perch                  4 x 1.75  x 4.25     720


SCALE, ORIENTATION AND PIVOTS
-----------------------------
  * 1 voxel = 0.25 m (4 voxels = 1 m). Doors are about 2 m tall, a gothic
    wall is 7.25 m tall (wall walk at 6 m), the main keep is about 33 m.
  * Mesh units are metres. Import at scale 1.0.
  * Y is up in OBJ/GLB/FBX. The FRONT of each model (doors, signs and
    banners) faces +Z, which is the glTF convention. In Blender the front
    faces -Y, and in Unity it faces +Z.
  * Every model sits on the ground plane (lowest point at y = 0). The pivot
    is the centre of its footprint at ground level. The trees and the
    lantern post use the base of the trunk or post instead.
  * .vox files keep MagicaVoxel's native Z-up axes. MagicaVoxel centres
    models itself, so the pivots above apply to the mesh formats only.


MODULAR CASTLE KIT: SNAPPING RULES
---------------------------------
  The castle pieces snap on an 8 m grid:
  * castle_wall_straight and castle_gatehouse are exactly 8 m long. Place
    them on the grid EDGES (pivot = middle of the edge) and rotate them 90
    degrees for walls running the other way. Straight walls tile end to end.
  * castle_wall_corner (bastion) and castle_tower_spire go on the grid
    CORNERS (pivot = the corner point). They cover the joints between walls,
    so they work for straight runs, L-corners and T-junctions.
  * All straight walls share one wall-walk height (6 m), so runs line up
    seamlessly. Bastions, towers and the gatehouse rise above the walls.
  * drawbridge: place it directly in front of the gatehouse, with its
    chain-tower end (the back, -Z) against the gate. The deck spans 8.5 m
    at a height of 1-1.5 m, with a stone landing at the far end.
  * iron_fence is 4 m long and tiles end to end.
  Example: corners at (0,0) (8,0) (16,0), and walls centred at (4,0) and
  (12,0) give a 16 m wall with towers.


TERRAIN TILES  (free v1.1 update, folder Terrain/)
--------------------------------------------------
  19 seamless 8 x 8 m terrain tiles for a moonlit vampire domain: dead grass
  and mud, a muddy road set, graveyard ground with grave plots, a swamp /
  bog with banks, dark forest edges, and a rocky cliff plateau with a ramp
  for putting the castle up high. Same palette texture, scale and axes as
  the models, so tiles and models share one material.

  Tile list          (W x D x H in metres incl. the base slab, triangles)
  GROUND (3)
  dead_grass                   Dead Grass                         8 x 8 x 1.25    3052
  dead_grass_mud               Dead Grass & Mud                   8 x 8 x 1.25    2952
  dead_grass_rocks             Dead Grass (Rocks & Bones)         8 x 8 x 2.75    4030

  MUDDY ROADS (4)
  mud_road_straight            Muddy Road (Straight)              8 x 8 x 1.25    2852
  mud_road_corner              Muddy Road (Corner)                8 x 8 x 1.25    2930
  mud_road_t_junction          Muddy Road (T-Junction)            8 x 8 x 1.25    2856
  mud_road_crossroads          Muddy Road (Crossroads)            8 x 8 x 1.25    2798

  GRAVEYARD (2)
  graveyard_plots              Graveyard Plots                    8 x 8 x 1.25    3408
  graveyard_overgrown          Graveyard (Overgrown)              8 x 8 x 2.5     3670

  SWAMP & BOG (5)
  bog_straight                 Bog Channel (Straight)             8 x 8 x 1.5     3568
  bog_corner                   Bog Channel (Corner)               8 x 8 x 1.75    3588
  bog_bank_straight            Bog Bank (Straight)                8 x 8 x 1.75    3250
  bog_bank_corner_outer        Bog Bank (Outer Corner)            8 x 8 x 1.75    3194
  bog_bank_corner_inner        Bog Bank (Inner Corner)            8 x 8 x 1.5     3102

  DARK FOREST (3)
  dark_forest_edge_straight    Dark Forest Edge (Straight)        8 x 8 x 7.25    6776
  dark_forest_edge_corner_outer Dark Forest Edge (Outer Corner)    8 x 8 x 7       5476
  dark_forest_fill             Dark Forest (Fill)                 8 x 8 x 7.25    9092

  CLIFFS (2)
  rock_ramp                    Rocky Ramp (1.5 m)                 8 x 8 x 2.25    4124
  rock_plateau                 Rocky Cliff Plateau (+1.5 m)       8 x 8 x 4       5088

  Grid, heights and pivots
  * 1 voxel = 0.25 m. Every tile is exactly 8 x 8 m (32 x 32 voxels), the
    same 8 m grid as the castle kit (walls and gatehouse on the tile edges,
    towers on the corners).
  * Pivot = centre of the tile. Place tiles at multiples of 8 m on X and Z.
  * The walkable ground surface is at y = 0, so every model of this pack
    stands on the tiles at y = 0 with no offset. Each tile is a 0.75 m thick
    slab (y = -0.75 to 0). Exceptions: bog water is at y = -0.5, the
    rock_plateau surface is at y = +1.5 (place models on it at y = 1.5) and
    rock_ramp climbs from 0 to +1.5 in six 0.25 m steps.
  * graveyard_plots has two rows of four plots; the pack's headstones and
    crosses go at the back (-Z end) of each plot.

  Edge types (what can touch what)
  Every edge is built from a fixed profile in a 0.75 m wide seam band, and
  all random detail (puddles, bones, mushrooms, tree bases) stays out of
  that band, so matching edges meet without steps or gaps:
  * GROUND: flat dead grass at y = 0. Ground, graveyard and forest edges are
    all ground edges, so any of these tiles can sit next to each other.
  * PATH: a ground edge with a 3 m muddy-road strip in the middle.
  * STREAM (bog channel): 4.5 m of dark water in the middle of the edge, a
    0.5 m muddy step on each side. Connect stream edges to stream edges.
  * BANK (wide bog / pond): ground on one half of the edge, water on the
    other ("dual grid", the shoreline runs through the tile centres): 2 x 2
    outer corners make a round 8 x 8 m bog pool, two facing rows of straight
    banks make an 8 m wide swamp channel.
  * PLATEAU / RAMP: rock_plateau is 1.5 m higher; its sides (and the ramp's
    sides) are layered rock cliffs where they meet ground tiles. Put the
    ramp's low (+Z) edge against ground and its high (-Z) edge against a
    plateau. Plateau tiles tile with each other on all sides.

  Default orientation of each tile (glTF axes: +Z = front, +X = right;
  rotate around Y in 90-degree steps, all edge profiles still line up)
  * dead_grass ..................... ground on all four edges
  * dead_grass_mud ................. ground on all four edges
  * dead_grass_rocks ............... ground on all four edges
  * mud_road_straight .............. ground +Z/-Z, path +X/-X
  * mud_road_corner ................ path +Z/-X, ground -Z/+X
  * mud_road_t_junction ............ path +Z/+X/-X, ground -Z
  * mud_road_crossroads ............ path on all four edges
  * graveyard_plots ................ graveyard on all four edges
  * graveyard_overgrown ............ graveyard on all four edges
  * bog_straight ................... stream +Z/-Z, ground +X/-X
  * bog_corner ..................... stream +Z/-X, ground -Z/+X
  * bog_bank_straight .............. water +Z, ground -Z, bank +X/-X
  * bog_bank_corner_outer .......... bank +Z/-X, ground -Z/+X
  * bog_bank_corner_inner .......... water +Z/-X, bank -Z/+X
  * dark_forest_edge_straight ...... ground +Z, forest -Z, forest_edge +X/-X
  * dark_forest_edge_corner_outer .. ground +Z/-X, forest_corner -Z/+X
  * dark_forest_fill ............... forest on all four edges
  * rock_ramp ...................... ground +Z, plateau -Z, ramp +X/-X
  * rock_plateau ................... plateau on all four edges

  Example map
  The example map (Terrain/Scenes/example_map_night_village_on_terrain.vox
  and Terrain/Previews/terrain_screenshot_night_village_map.png) is 6 x 6
  tiles: the castle stands on a 3 x 2 cliff plateau with the gatehouse at the
  top of the ramp, the village lines the muddy road and the church, crypt and
  graves sit on the graveyard tiles, all unmodified pack models.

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
      Smoothness about 0, Metallic 0. For glowing windows, stained glass and
      candles, enable Emission, set the emission map to palette_emission.png
      and the colour to white (raise the intensity and add Bloom for night
      scenes). Assign it to all models.
   4. Scale Factor 1. The models already face +Z.
   (Optional: you can import the .glb files with the glTFast package.)

  GODOT 4
   1. Copy the GLB/ folder into your project. Godot imports .glb files
      automatically, with textures and emission embedded.
   2. If textures look blurry: Project Settings > Rendering > Textures >
      Default Texture Filter = Nearest, or set the material's
      Sampling > Filter to Nearest.
   3. For the night look, enable Glow in your WorldEnvironment and raise the
      material's emission energy.
   4. Instance the .glb scenes, or use "New Inherited Scene" to add
      collisions. Mesh > Create Trimesh / Convex collision works well.

  BLENDER
   * File > Import > glTF 2.0 (.glb), recommended because the materials come
     in ready to use (emission included), or File > Import > Wavefront (.obj)
     with Forward -Z and Up Y (the defaults).
   * In the material, set the Image Texture node's interpolation to
     "Closest" for crisp voxels.

  MAGICAVOXEL
   * Open any .vox file from VOX/ or Scenes/. The palette is embedded, so you
     can edit, recolour or kitbash the models and re-export them.

  UNREAL ENGINE
   * Import the FBX files (Import Uniform Scale 1.0). Use palette.png with
     Filter = Nearest and Mip Gen = NoMipmaps; plug palette_emission.png
     into Emissive Color (multiply it for brighter windows).


RECOLOURING
-----------
  Every mesh samples the same palette.png (16x16 swatches, 8x8 px each).
  Repaint a swatch to recolour that material across the whole pack, for
  example to turn all blood-red roofs green or the red stained glass blue.
  Keep the 8x8 swatch layout. Paint the same swatch in palette_emission.png
  to make something glow (or black to switch a glow off).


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
  * All designs are original. "Dracula"-style gothic horror is a public-domain
    genre; no third-party trademarks or designs are used.
  * Terrain tiles (v1.1): same mesh format and checks as the models. Every
    tile is a closed slab; faces where two tiles touch are hidden but still
    in the mesh (merge and weld in your DCC if you bake a map into one mesh).
    Every GLB passes the Khronos glTF Validator with 0 errors and 0
    warnings, the tiles were re-imported in Blender (GLB, OBJ, FBX), and
    every edge was compared voxel by voxel in example maps.


VERSION HISTORY
---------------
  v1.1 (October 2026)  Free update: 19 matching terrain tiles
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

Enjoy building your vampire's domain! If you make something with this pack,
I'd love to see it.
