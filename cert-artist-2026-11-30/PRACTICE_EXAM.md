# Practice exam — Unity Certified User: Artist (self-written)

**This is not a real Unity or Certiport exam, not a brain-dump, and not official practice-test content.** All 43 questions were written by CAGE on Monday, Nov 30, 2026, for James Mills to study against the official objective-domain PDF. They will not predict a pass. The official exam is a different, proctored test.

- **Format (modelled on the official timed length, not on official items):** 43 questions, **50 minutes**. Official Artist length is 37–43 questions in 50 minutes ([Certiport exam lengths](https://certiport.pearsonvue.com/Educator-resources/Exam-details/Exam-lengths?ot=collapseUnity)). This packet uses the top of that range.
- **Scoring here:** 1 point per question, raw score out of 43. The official exam uses a **1–1000 scaled score with a passing value of 700** ([Certiport scoring policy](https://certiport.pearsonvue.com/Educator-resources/Exam-policies/Scoring.aspx)). Do not treat 30/43 or any raw cut as a pass.
- **Weighting:** chosen by CAGE to cover all 13 official objectives, with one extra question on the gap/partial drills (1.1, 1.3, 2.3, 3.1). **This weighting is not official.** Certiport does not publish per-objective weights in the public OD PDF.

| Objective | Questions | Count |
|---|---|---|
| 1.1 Import FBX/OBJ and textures | Q1–Q4 | 4 |
| 1.2 Asset Store import and configure | Q5–Q7 | 3 |
| 1.3 Sprite Editor and 9-slicing | Q8–Q11 | 4 |
| 1.4 Mesh vertices, faces, edges | Q12–Q14 | 3 |
| 1.5 Animation window / Curve Editor tangents | Q15–Q17 | 3 |
| 1.6 Prefabs | Q18–Q20 | 3 |
| 2.1 Transform tools and component | Q21–Q23 | 3 |
| 2.2 Greybox / white box | Q24–Q26 | 3 |
| 2.3 Terrain layers, mask maps, painting | Q27–Q30 | 4 |
| 3.1 Standard Shader vs URP/Lit | Q31–Q34 | 4 |
| 3.2 Lighting shapes and shadows | Q35–Q37 | 3 |
| 3.3 Single camera setup | Q38–Q40 | 3 |
| 3.4 Render pipeline choice | Q41–Q43 | 3 |
| **Total** | | **43** |

How to sit it: set a 50-minute timer, answer on paper or in a scratch file, then check the answer key at the end. No Unity AI. Official sources for the facts behind these questions are cited in `STUDY_NOTES_GAPS.md` and `STUDY_PACKET.md`.

---

## Questions

**Q1.** `[1.1]` An imported FBX character is about 100 times too tall, and Unity's physics feels wrong. Which Model Importer setting is the first place to look, given that Unity physics expects 1 unit to be 1 metre?

- A. The Camera near clip plane
- B. Scale Factor and Convert Units on the Model tab
- C. The Terrain tile size
- D. The Sprite Editor border

**Q2.** `[1.1]` A mesh looks correct in color but its normal map does not catch the light. The importer's Tangents setting is None. What is the problem?

- A. Prefab variants cannot use normal maps
- B. A mesh with no tangents does not work with normal-mapped shaders; import or calculate tangents (Mikktspace is the usual calculate option)
- C. The camera is orthographic
- D. The albedo alpha is acting as a Terrain mask map

**Q3.** `[1.1]` You want the color maps that are embedded inside an FBX to become Texture2D assets you can assign and share. Which Materials-tab action does that?

- A. Extract Textures
- B. Generate Lightmap UVs
- C. Set Draw Mode to Sliced
- D. Enable GPU Resident Drawer

**Q4.** `[1.1]` The Manual's recommended Material Creation Mode when you want a more accurate mapping from FBX material data (including a wider set of source material types) is:

- A. None (always use Unity's default diffuse)
- B. Import via MaterialDescription
- C. Sprite (2D and UI)
- D. Fade rendering mode

**Q5.** `[1.2]` In a current Unity 6 Editor, where do you download and import a `.unitypackage` you already acquired from the Asset Store?

- A. Window > Package Manager, context My Assets, then Download / Import to project
- B. The Terrain Paint Texture menu only
- C. The Animation window Curve Editor
- D. Certiport's Test Drive site

**Q6.** `[1.2]` After import, every material from an Asset Store character pack is magenta. What should you check first?

- A. Whether the package was authored for a different render pipeline than this project
- B. Whether the Camera culling mask includes Water
- C. Whether the Animation clip frame rate is 60
- D. Whether 9-slice borders are 16 pixels

**Q7.** `[1.2]` A complete-project Asset Store package warns that it includes project settings. What are the two official choices in that dialog?

- A. Paint Texture or Create Layer
- B. Import (into this project, with possible setting overrides) or Switch Project (a temporary project to inspect it)
- C. Metallic or Specular, with no other meaning
- D. Sliced or Tiled Draw Mode

**Q8.** `[1.3]` Before 9-slicing a sprite, the official setup page tells you to set Mesh Type to:

- A. Tight, so the mesh hugs the pixels
- B. Full Rect, because Tight may break 9-slicing
- C. HDRP/Lit
- D. Read/Write Enabled

**Q9.** `[1.3]` In the Sprite Editor, the 9-slice borders are which four values, shown as a green outline?

- A. FOV, near clip, far clip, and culling mask
- B. L, R, T, and B in pixels (left, right, top, bottom)
- C. Metallic, AO, Height, and Smoothness
- D. Auto, Linear, Free, and Clamped tangents

**Q10.** `[1.3]` A Sprite Renderer is in Draw Mode Simple, and stretching the Transform makes the painted corners smear. What change applies 9-slicing, and how should you change the size?

- A. Set Draw Mode to Sliced (or Tiled) and change the Sprite Renderer Size (or use the Rect tool), not Transform scale
- B. Set the Standard Shader to Fade and scale the Transform
- C. Set the Terrain Draw Instanced checkbox
- D. Set Tangents to None

**Q11.** `[1.3]` You 9-slice a UI panel. Which Image Type uses the sprite borders so corners stay sharp, and which collider option should be on if a BoxCollider2D must follow the new size?

- A. Image Type Filled; disable Auto Tiling
- B. Image Type Sliced (or Tiled); enable Auto Tiling on BoxCollider2D or PolygonCollider2D
- C. Image Type Simple; add a MeshCollider
- D. Image Type Filled; extract textures

**Q12.** `[1.4]` In a Unity mesh, triangle faces are stored as:

- A. Terrain alphamap weights
- B. An index list; face count is the number of indices divided by 3
- C. Camera culling bits
- D. Sprite border pixels

**Q13.** `[1.4]` A closed mesh made only of triangles has 12 faces, and every edge is shared by exactly two faces. How many unique edges are there?

- A. 12
- B. 18
- C. 24
- D. 36

**Q14.** `[1.4]` Two visually connected triangles in a hard-edged crate have more vertices than you would expect from unique corners. Why might the vertex count be higher?

- A. The Camera is isometric
- B. Vertices were split because of hard edges, UV seams, or different normals / vertex colors
- C. Prefabs cannot share a mesh
- D. The Standard Shader Fade mode duplicates geometry

**Q15.** `[1.5]` You want to edit keyframes and tangent handles on a Transform property. Which Unity window is the one named in the official objective?

- A. The Terrain Inspector Paint Texture list
- B. The Animation window, using its Curve Editor
- C. Package Manager My Assets
- D. The Sprite Editor Slice overlay only

**Q16.** `[1.5]` A key should arrive along a straight line and leave along a straight line. Which Curve Editor tangent idea is that?

- A. Linear
- B. Culling mask
- C. Full Rect
- D. Convert Units

**Q17.** `[1.5]` A key needs a steep incoming slope and a shallow outgoing slope. Which tangent idea allows the two sides to differ?

- A. Auto, which keeps both sides the same smooth slope
- B. Broken or Free tangents, so the in-tangent and out-tangent can be set separately
- C. Mesh Compression High
- D. Surface Type Opaque

**Q18.** `[1.6]` You need twenty identical crates in a level. What is the usual Prefab workflow?

- A. Duplicate twenty unique meshes with no shared asset
- B. Create a Prefab and instantiate it; edit the prefab asset so instances stay linked
- C. 9-slice the crate in the Terrain tool
- D. Set each crate's Camera to Overlay

**Q19.** `[1.6]` You want a tall crate with a child point light that still inherits mesh and material changes from a base crate prefab. What is the right structure?

- A. A Prefab Variant of the base, with scale and the light as overrides
- B. A new Terrain Layer named Crate
- C. Break the prefab link on every instance
- D. Import the crate as a Sprite Mode Multiple sheet

**Q20.** `[1.6]` You moved a cube in Play mode and the change vanished when you stopped. What should you remember when modifying prefabs and scene objects?

- A. Play-mode Inspector edits are temporary unless you apply or save them outside Play
- B. Terrain mask maps store Play-mode positions
- C. Prefabs cannot be edited in Edit mode
- D. URP/Lit ignores Transform

**Q21.** `[2.1]` The Scene view W, E, and R tools edit the same data as which Inspector component?

- A. The Audio Listener only
- B. The Transform component (position, rotation, scale)
- C. The Model Importer Tangents list
- D. The Volume profile Bloom override

**Q22.** `[2.1]` A child's Inspector Position barely changes, but the object travels a long way in the Scene. What is happening?

- A. The Inspector shows local position; a moving parent is changing world position
- B. The Sprite border is too large
- C. Scale Factor is 100
- D. The light type is Area

**Q23.** `[2.1]` You scaled a 9-sliced Sprite Renderer with the Transform tool and the corners smeared. This matches which official 9-slice rule?

- A. Transform scale scales the sprite without applying 9-slicing; use Size or the Rect tool when Draw Mode is Sliced
- B. Transform scale always applies 9-slicing
- C. Only cameras can 9-slice
- D. Prefabs forbid the Rect tool

**Q24.** `[2.2]` A team needs to test a level path this afternoon with no finished art. What do you do first?

- A. Grey-box (white-box) the space with primitives or cheap low-poly meshes and play it
- B. Sculpt final Terrain foliage and buy a cinematic pack
- C. Switch to HDRP in the middle of the session for no other reason
- D. Slice a spritesheet of the finished building

**Q25.** `[2.2]` Which built-in Unity objects are the usual greybox building blocks?

- A. Only HDRP hair shaders
- B. Unity primitives (Cube, Plane, Cylinder, and so on) or stand-in low-poly meshes
- C. Certiport vouchers
- D. Timeline Playable Directors only

**Q26.** `[2.2]` When should you replace greybox volumes with finished meshes?

- A. Immediately, before anyone walks the path
- B. After the layout and path have been played and accepted
- C. Only after deleting the camera
- D. Never; greybox is the shipping art

**Q27.** `[2.3]` The first Terrain Layer you add to a Terrain does what?

- A. It only affects the camera background
- B. It becomes the base layer and spreads over the whole landscape
- C. It 9-slices the heightmap
- D. It disables shadows on directional lights

**Q28.** `[2.3]` You want grass in the valleys and dirt on the peaks. Which tool paints those layer weights?

- A. Paint Texture (the alphamap / splatmap), using two Terrain Layers
- B. The Animation window tangent handles
- C. Package Manager's Updates list
- D. Camera Clear Flags

**Q29.** `[2.3]` On a URP or HDRP TerrainLit layer, a Mask Map is assigned. Per the Unity 6 Manual Terrain Layers table, which channel is Ambient Occlusion and which is Height?

- A. R is AO and G is Height
- B. G is Ambient Occlusion and B is Height (R metallic, A smoothness)
- C. A is Height and B is the Camera FOV
- D. The mask map is painted directly by the Paint Texture brush (it is not a layer texture)

**Q30.** `[2.3]` Where do you assign a Terrain Layer's Mask Map, and does the Paint Texture brush write into that map?

- A. On the Terrain Layer asset Inspector; Paint Texture paints alphamap weights, not the mask map
- B. On the Camera component; the brush overwrites the mask map's R channel only
- C. In the Sprite Editor border fields
- D. On the Animator Controller

**Q31.** `[3.1]` In the Built-in Standard Shader, which property is the base color (and usually the colour texture)?

- A. Albedo
- B. The culling mask
- C. Convert Units
- D. Tile Mode Adaptive

**Q32.** `[3.1]` You need realistic glass that stays see-through but keeps clear reflections and highlights, using the Built-in Standard Shader. Which Rendering Mode is the official fit, as opposed to Fade?

- A. Fade, because it also fades highlights
- B. Transparent, which uses albedo alpha but keeps reflections and highlights at full clarity
- C. Opaque
- D. Cutout, which has no semi-transparent areas

**Q33.** `[3.1]` Creative Core used URP/Lit. The exam names the Standard Shader. What is the URP/Lit name for Albedo, and what happens if you leave a Standard material in a URP project?

- A. Albedo stays named Albedo; nothing happens
- B. Base Map / Base Color; the Standard material typically turns magenta because the shader is missing
- C. Mask Map R channel; the material becomes a Terrain
- D. Draw Mode Tiled; the material becomes a sprite

**Q34.** `[3.1]` Standard Rendering Mode Cutout is closest to which URP/Lit option, and Standard Fade (which also fades highlights) is not the same as which Standard mode that keeps highlights?

- A. Cutout ≈ Alpha Clipping; Fade is not the same as Transparent
- B. Cutout ≈ Workflow Mode Specular; Fade is the same as Opaque
- C. Cutout ≈ Convert Units; Fade is the same as Metallic = 1
- D. Cutout ≈ Prefab Variant; Fade is the same as Sliced

**Q35.** `[3.2]` Which light type has only a direction (no useful local range), and usually provides the scene's main sun or moon shadows?

- A. Point
- B. Spot
- C. Directional
- D. A Screen Space Overlay canvas

**Q36.** `[3.2]` A flashlight or stage lamp needs a cone, an angle, a range, and a direction. Which type is that?

- A. Directional
- B. Spot
- C. An unlit UI Image
- D. A Terrain Layer

**Q37.** `[3.2]` A rectangle softbox hanging over a product shot is which exam light shape, and in current Unity what type name is often used for it?

- A. Area (a Rectangle or Disc in current Unity)
- B. Directional only
- C. Sprite Mesh Type Tight
- D. Orthographic size

**Q38.** `[3.3]` An isometric strategy camera should avoid perspective foreshortening. What is the usual Camera setup?

- A. Perspective, FOV 90, no rotation
- B. Orthographic projection, a rotation such as 30° on X and 45° on Y, framed with orthographic size rather than FOV
- C. A culling mask of Nothing and a 0 near clip
- D. Fade rendering mode on the camera

**Q39.** `[3.3]` Props very close to the camera disappear, and a character on the Enemy layer never draws in this view. Which two Camera fields do you check first?

- A. Albedo and specular
- B. Near clipping plane, and the culling mask
- C. Terrain mask map A and Sprite border L
- D. Mesh Compression and Prefab overrides

**Q40.** `[3.3]` A single gameplay camera should show a solid dusk color where nothing is drawn. Which Camera settings are involved?

- A. Clear Flags (for example Solid Color) and Background color
- B. Model Importer Generate Colliders
- C. Package Manager In Project list
- D. Animator Speed

**Q41.** `[3.4]` A student mobile and 2D project wants a current Unity Learn-friendly pipeline and Lit materials. Which pipeline do you choose?

- A. URP (Universal Render Pipeline)
- B. HDRP only, for all mobile 2D work
- C. No camera and no pipeline
- D. The Sprite Editor only

**Q42.** `[3.4]` A high-end desktop cinematic project already uses HDRP-only lighting features. A teammate wants to paste Creative Core URP/Lit Inspector values into it. What should you do?

- A. Keep HDRP and translate materials and volumes into HDRP equivalents; do not paste URP values unchanged
- B. Switch to Built-in every morning and back again
- C. Delete the Main Camera
- D. Convert the scene to a spritesheet

**Q43.** `[3.4]` You open an older Asset Store pack in a URP project and the materials use the Built-in Standard Shader. What is the right pipeline decision for this project, and what must happen to the materials?

- A. Stay on URP if that is the project choice, and convert or reassign materials to URP/Lit (Standard will be magenta)
- B. Ignore the magenta; Standard always works in URP
- C. Only change the Camera FOV
- D. Add eight extra HDRP Terrain Layers so the pack renders

---

## Answer key (self-written; not official)

| Q | Obj | Answer | Why (short) |
|---|---|---|---|
| 1 | 1.1 | B | Model tab Scale Factor / Convert Units; 1 unit = 1 m. |
| 2 | 1.1 | B | Tangents are required for normal maps; Mikktspace is the usual calculate path. |
| 3 | 1.1 | A | Materials tab Extract Textures. |
| 4 | 1.1 | B | Import via MaterialDescription is the Manual's more accurate mode. |
| 5 | 1.2 | A | Package Manager > My Assets > Download / Import. |
| 6 | 1.2 | A | Magenta usually means a missing / wrong-pipeline shader. |
| 7 | 1.2 | B | Official complete-project dialog: Import or Switch Project. |
| 8 | 1.3 | B | Mesh Type Full Rect; Tight can break 9-slicing. |
| 9 | 1.3 | B | Sprite Editor L, R, T, B in pixels (green handles). |
| 10 | 1.3 | A | Draw Mode Sliced or Tiled; change Size, not Transform scale. |
| 11 | 1.3 | B | uGUI Image Type Sliced; Auto Tiling on Box or Polygon Collider 2D. |
| 12 | 1.4 | B | Triangle list; faces = indices / 3. |
| 13 | 1.4 | B | Unique edges = 12 × 3 / 2 = 18 when each edge is shared by two faces. |
| 14 | 1.4 | B | Splits from hard edges, UVs, or other vertex attributes. |
| 15 | 1.5 | B | Animation window / Curve Editor. |
| 16 | 1.5 | A | Linear tangents. |
| 17 | 1.5 | B | Broken / Free: in and out can differ. |
| 18 | 1.6 | B | Create and instantiate a prefab; edit the asset. |
| 19 | 1.6 | A | Prefab Variant with overrides, still linked to the base. |
| 20 | 1.6 | A | Play-mode edits are discarded unless saved outside Play. |
| 21 | 2.1 | B | Move / Rotate / Scale tools edit Transform. |
| 22 | 2.1 | A | Inspector is local; parent changes world position. |
| 23 | 2.1 | A | Official 9-slice rule: Transform scale does not 9-slice. |
| 24 | 2.2 | A | Grey-box first, then play the path. |
| 25 | 2.2 | B | Primitives or cheap low-poly meshes. |
| 26 | 2.2 | B | Replace art after the layout is accepted. |
| 27 | 2.3 | B | First Terrain Layer is the base and fills the landscape. |
| 28 | 2.3 | A | Paint Texture writes alphamap / splat weights. |
| 29 | 2.3 | B | Manual table: R metallic, G AO, B height, A smoothness. |
| 30 | 2.3 | A | Mask map lives on the layer asset; the brush paints weights. |
| 31 | 3.1 | A | Standard Shader Albedo. |
| 32 | 3.1 | B | Transparent keeps highlights; Fade also fades them. |
| 33 | 3.1 | B | URP Albedo twin is Base Map / Base Color; Standard is magenta on URP. |
| 34 | 3.1 | A | Cutout ≈ Alpha Clipping; Fade ≠ Transparent. |
| 35 | 3.2 | C | Directional = sun / moon, direction, main shadows. |
| 36 | 3.2 | B | Spot = cone, angle, range, direction. |
| 37 | 3.2 | A | Area; current Unity uses Rectangle or Disc. |
| 38 | 3.3 | B | Isometric ≈ orthographic, angled, ortho size not FOV. |
| 39 | 3.3 | B | Near clip and culling mask. |
| 40 | 3.3 | A | Clear Flags and Background. |
| 41 | 3.4 | A | URP for mobile / 2D / current Learn. |
| 42 | 3.4 | A | Stay on HDRP; translate, do not paste URP values. |
| 43 | 3.4 | A | Keep the project's URP choice; convert Standard materials to URP/Lit. |

Scoring: count correct answers / 43. This is only a self-check. The official exam is separately scored on a 700 / 1000 scale.
