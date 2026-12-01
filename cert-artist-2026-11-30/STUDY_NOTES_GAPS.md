# Deeper free study notes — UCU Artist gaps and drills

Written: Monday, Nov 30, 2026, 11:30 AM America/Chicago.

These notes close the remaining free study gaps for the Unity Certified User: Artist exam. They are CAGE study notes, not official exam items. Every technical claim below is cited to a free official Unity Manual, Scripting API, or Unity Learn page. Editor exercises in James's completed pathways were marked complete in the browser and were **NOT_RUN** in an Editor; practice these in a throwaway project when he is ready. Unity AI stays off. No purchases, sign-ups, or SheerID submissions were made in this pass.

## 2.3 Terrain: layers, mask maps, and texture painting (gap)

Official Manual: [Terrain Layers](https://docs.unity3d.com/6000.2/Documentation/Manual/class-TerrainLayer.html) (Unity 6). Paint-tool overview (package manual, still official Unity docs): [Paint Texture](https://docs.unity3d.com/Packages/com.unity.terrain-tools@5.3/manual/paint-texture.html). Free Learn course (older version, still useful for the tool shape): [Working with the Terrain Editor](https://learn.unity.com/course/introduction-to-terrain-editor/tutorial/working-with-the-terrain-editor-1?version=2019.4).

### What a Terrain Layer is

A Terrain Layer is an **asset** that holds the textures and values the Terrain material uses to draw one surface type (grass, dirt, sand). You can reuse a layer on more than one Terrain tile. A new Terrain with no layers shows a checkerboard until you add a layer. The **first** layer you apply becomes the **base layer** and spreads over the whole landscape. Later layers are painted on with the Paint Texture tool so you can blend, for example, grass into a beach.

### How to create and assign layers (Editor)

From the Terrain Inspector: paintbrush / Paint Terrain, then **Paint Texture**. Under Terrain Layers, **Edit Terrain Layers > Create Layer**. Unity asks you to pick a Texture2D for the **Diffuse** channel. To add a Normal Map or a **Mask Map**, select the Terrain Layer asset in the Project window and use its Inspector — those maps are not chosen in the Create Layer texture picker. You can also create a layer from the Project window: **Create > Terrain Layer**, then assign it with **Edit Terrain Layers > Add Layer**.

In the Terrain Tools overlay path (Unity 6): Materials Mode > Paint Texture > Edit Terrain Layers.

### Diffuse, normal, and visual sliders

- **Diffuse** is the base color (albedo) texture of the layer. In HDRP and URP, the diffuse alpha is used for **Smoothness**, unless a Mask Map is present; if a Mask Map is assigned, the diffuse alpha is used for **Density** values instead.
- HDRP/URP also expose **Color Tint** on the layer when a diffuse is assigned, and **Opacity as Density** in some Terrain Lit setups (when height-based blend is off and both a diffuse and a mask map are assigned).
- **Normal Map** holds normal information for lighting. Whether Unity uses it also depends on Terrain instancing: if instancing is on and a normal map is assigned, Unity uses the layer normal map; if instancing is off, the built-in Terrain material uses normals from the Terrain geometry even if a layer normal map is assigned.
- **Visual settings** on the layer also include **Specular** (highlight color), **Metallic**, and **Smoothness** sliders, plus **Size** and **Offset** tiling in Terrain space.

### Mask maps (this is the named exam detail)

The **Mask Map** is a separate Texture2D on the Terrain Layer (`TerrainLayer.maskMapTexture`). The TerrainLit shader in **URP and HDRP** reads it. Custom Terrain shaders can use it for other things (AO, height-based blend, and so on).

Per the Unity 6 Manual [Terrain Layers — Mask map](https://docs.unity3d.com/6000.2/Documentation/Manual/class-TerrainLayer.html), for the HDRP and URP TerrainLit shader the mask-map **RGBA channels** are:

| Channel | Meaning |
|---|---|
| R | Metallic |
| G | Ambient Occlusion |
| B | Height |
| A | Smoothness (and the diffuse alpha then becomes Density) |

If you assign a Mask Map, the Inspector also shows **Channel Remapping** (min/max per RGBA channel).

A Scripting API page for `TerrainLayer.maskMapTexture` describes HDRP TerrainLit channels differently in one sentence (R Height, G Smoothness, B Metallic): [TerrainLayer.maskMapTexture](https://docs.unity3d.com/6000.4/Documentation/ScriptReference/TerrainLayer-maskMapTexture.html). Prefer the Inspector and the Manual table for the Editor you have open, and use Channel Remapping if a packed map was authored to a different layout. Do not memorize one page and ignore the Inspector.

Painting does **not** paint into the mask map. **Paint Texture** paints **splat / alphamap weights** (how much of each layer is visible at each point). The mask map is shader data on the layer asset itself.

### Texture painting (alphamap / splatmap)

After the base layer covers the tile, select Paint Texture, pick a layer, and paint with a brush (size and opacity). The alphamap stores a weight per layer per texel. In script this is `TerrainData.GetAlphamaps` / `SetAlphamaps` (and `TerrainPaintUtility.BeginPaintTexture` for brush-style edits). Adding a new Terrain tile with no layers and then painting it will automatically add the selected layer as that tile's base layer.

### Performance (useful for 3.4 too)

- **URP or Built-in:** up to four Terrain Layers per texture pass, extra passes are allowed but cost time. For speed, keep each tile to **four layers** if you can.
- **HDRP:** up to **eight** layers in a single pass. Layers after the eighth appear in the Inspector but do not render (those painted areas look black) until you remove an earlier layer.

Sample code: `code/Obj23_TerrainLandscape.cs` (overview) and `code/Obj23_TerrainLayersAndMaskMaps.cs` (mask-map channels, remapping, alphamap paint). Both **NOT_RUN** in a Unity Editor.

## 1.3 Sprite Editor and 9-slicing (gap)

Official Manual: [Set up your sprite for 9-slicing](https://docs.unity3d.com/6000.2/Documentation/Manual/sprite/9-slice/set-sprite-9slicing.html), [9-slice your sprite](https://docs.unity3d.com/6000.2/Documentation/Manual/sprite/9-slice/9-slice-sprite.html), [Sprite Editor tab reference](https://docs.unity3d.com/6000.4/Documentation/Manual/sprite/sprite-editor/sprite-editor-window-reference.html). Free Learn (older UI course): [Using 9-Slicing for Scalable Sprites](https://learn.unity.com/course/developing-interactive-user-interfaces-toolkit-2019-2/tutorial/using-9-slicing-for-scalable-sprites). Creative Core UI (images, not a full 9-slice drill): [Create a menu background with images](https://learn.unity.com/pathway/creative-core/unit/creative-core-ui/tutorial/create-a-menu-background-with-images-3).

### Import and slice the sheet

1. Import the texture as **Sprite (2D and UI)**. For a sheet of several cells, set **Sprite Mode** (Sprite Import Mode) to **Multiple**.
2. Open the **Sprite Editor** from the Inspector (Sprite Editor button).
3. Use **Slice**: Automatic (by transparency), Grid By Cell Size, Grid By Cell Count, or Isometric Grid. Apply.
4. Each cell is a SpriteRect (white/blue outline). Select one to name it, set position, pivot, and **Border**.

### Borders (the 9-slice definition)

Borders are **L, R, T, and B** in **pixels** (left, right, top, bottom). In the Sprite Editor they also appear as a **green** outline with square handles. Drag the green dots or type the values, then click **Apply**. Those four values are `Sprite.border` / `SpriteMetaData.border` as (L, B, R, T) in the API.

### Mesh Type must be Full Rect

Before 9-slicing, set **Mesh Type** to **Full Rect**. If it is **Tight**, 9-slicing may not work correctly, because of how the Sprite Renderer builds the mesh. This is easy to miss and is called out on the official setup page.

### Applying 9-slice in a scene

**Sprite Renderer:** Draw Mode defaults to **Simple**, which scales the whole image (not 9-slice). Set Draw Mode to:

- **Sliced** — corners stay the same size; top and bottom stretch horizontally; sides stretch vertically; the centre stretches both ways. Change size with the Sprite Renderer **Size** property or the Rect tool. Scaling with the Transform tool scales the sprite **without** applying 9-slicing.
- **Tiled** — corners stay; edges and centre **repeat** instead of stretching. An extra **Tile Mode** appears: Continuous (repeat evenly) or Adaptive (repeat only after a Stretch Value threshold).

**uGUI Image:** set Image Type to **Sliced** (or Tiled). The sprite must have borders defined. **Fill Center** can be turned off if you want only the frame.

**Colliders:** only **BoxCollider2D** and **PolygonCollider2D** support 9-slicing. Enable **Auto Tiling** so the collider shape follows the sliced size. Otherwise the collider stays the original shape.

Sample code: `code/Obj13_SpriteSlicer.cs` and `code/Obj13_NineSliceApply.cs`. **NOT_RUN**.

## 3.1 Built-in Standard Shader versus URP/Lit (partial)

The official exam objective names the **Standard Shader** and the properties albedo, specular, transparency, and normal. Creative Core teaches **URP/Lit**. These are not the same Inspector, and a Standard material turns **magenta** (the error shader) on URP or HDRP.

Official sources:

- Built-in Standard Inspector: [Standard Shader Material Inspector window reference](https://docs.unity3d.com/6000.2/Documentation/Manual/StandardShaderMaterialParameters.html)
- Albedo: [Set the color of a material in the Standard Shader](https://docs.unity3d.com/6000.2/Documentation/Manual/StandardShaderMaterialParameterAlbedoColor.html)
- Metallic vs specular workflows: [Metallic and specular workflows](https://docs.unity3d.com/6000.4/Documentation/Manual/StandardShaderMetallicVsSpecular.html) and [Configure reflections in prebuilt shaders](https://docs.unity3d.com/6000.0/Documentation/Manual/StandardShaderMaterialParameterMetallic.html)
- URP Lit Inspector (package 17.0, matches the samples project): [Lit shader material Inspector window reference for URP](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/lit-shader.html)
- Mapping: Built-in **Standard** and **Standard (Specular setup)** both convert to **Universal Render Pipeline/Lit**. [Built-In prebuilt shaders in URP](https://docs.unity3d.com/7000.0/Documentation/Manual/urp/upgrading-your-shaders.html) and [Upgrading your Shaders](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@8.0/manual/upgrading-your-shaders.html)

### Property-name drill (Inspector name → think of the twin)

| Idea | Built-in Standard | URP/Lit |
|---|---|---|
| Shader | `Standard` (metallic) or `Standard (Specular setup)` | `Universal Render Pipeline/Lit` (Workflow Mode: Metallic or Specular) |
| Base color / texture (albedo) | Albedo; `_Color`, `_MainTex` | Base Map / color; `_BaseColor`, `_BaseMap` |
| Specular color (specular workflow) | Specular; `_SpecColor` (and a specular map) | Specular Map; visible only when Workflow Mode is Specular |
| Metallic (metallic workflow) | Metallic; `_Metallic` | Metallic Map / slider; `_Metallic`; only when Workflow Mode is Metallic |
| Smoothness | Smoothness (`_Glossiness`); source can be Metallic/Specular alpha or Albedo alpha | Smoothness; source Metallic Alpha (default) or Albedo Alpha |
| Normal | Normal Map; `_BumpMap`, `_BumpScale` | Normal Map (picker + intensity slider); commonly `_BumpMap` |
| Transparency | **Rendering Mode**: Opaque, Cutout, Transparent, Fade | **Surface Type**: Opaque or Transparent, then **Blending Mode** (Alpha, Premultiply, Additive, Multiply). Hard edges: **Alpha Clipping** (close to Standard Cutout). **Preserve Specular Lighting** can keep highlights on transparent Alpha/Additive surfaces (close in spirit to Standard Transparent, which keeps reflections at full clarity; Standard **Fade** also fades highlights) |
| Emission, occlusion, height, detail maps | Present on Standard | Present on Lit (Surface Inputs / Detail Inputs) |

**Rendering Mode details (Standard, official):** Opaque is the default solid look. **Cutout** is a hard edge (leaves, holes) with no semi-transparency. **Transparent** is for glass/plastic: the surface uses albedo alpha, but reflections and highlights stay clear. **Fade** fades the whole object, including highlights — good for a fade-in/out, not for realistic glass.

**Workflow (both pipelines):** Metallic 0 is dielectric (non-metal); 1 is metal. Specular workflow sets the highlight color directly (black = no reflections, white = full). Smoothness is microsurface: low = blurry, high = sharp.

When a Creative Core or Asset Store material is magenta, the shader does not exist in the active pipeline. Convert or reassign; do not paste Standard numbers into an HDRP/Lit or URP/Lit slot and expect the same result. The Orbit desktop project is HDRP — do not paste these URP or Standard values into it. Dev stays paused.

Sample code: `code/Obj31_StandardShaderMaterial.cs` and `code/Obj31_StandardVsUrpLit.cs`. **NOT_RUN**.

## 1.1 FBX / OBJ importer settings (partial)

Official Manual: [Model tab Import Settings reference](https://docs.unity3d.com/6000.1/Documentation/Manual/FBXImporter-Model.html), [Materials tab](https://docs.unity3d.com/6000.2/Documentation/Manual/FBXImporter-Materials.html). Older Learn: [Importing Assets](https://learn.unity.com/tutorial/importing-assets-2019-3). Essentials: [Get 3D assets](https://learn.unity.com/course/essentials-of-unity/unit/essentials-of-real-time-3d/tutorial/get-3d-assets?version=2021.3).

Select the FBX or OBJ in the Project window. The Inspector is the **Model Importer**.

### Model tab (the usual scale and lighting problems)

- **Scale Factor** applies a global scale when the file's units do not match the project. Unity physics expects **1 unit = 1 metre**.
- **Convert Units** converts the scale defined in the model file to Unity's scale.
- **Bake Axis Conversion** bakes a different axis system into the data; if it is off, Unity compensates on the root Transform at runtime.
- **Import BlendShapes / Visibility / Cameras / Lights** pull those FBX extras in (or not).
- **Mesh Compression** (Off / Low / Medium / High) reduces size at the cost of precision.
- **Read/Write** keeps a CPU copy of the mesh. Leave it off unless a script must read the mesh at runtime.
- **Normals:** Import (default), Calculate, or None. None is only for meshes that are not normal-mapped and not lit in real time.
- **Tangents:** needed for **normal maps**. **Calculate Mikktspace** is the default when normals are calculated. **None** means the mesh has no tangents and will not work with normal-mapped shaders. If a character looks wrong at UV seams, the legacy "split tangent" option exists for that case.
- Generate Lightmap UVs if the mesh will be lightmapped.

A model that is 100 times too large is almost always Scale Factor / Convert Units, not a Transform you should leave at 0.01 forever.

### Materials tab (associated textures)

- **Material Creation Mode:** None (Unity default diffuse), Standard (Legacy), or **Import via MaterialDescription** (recommended in the Manual for more accurate results, including Arnold / Physical / HDRP materials).
- **Extract Textures** pulls textures embedded in the file into the project (the usual "associated textures" step).
- **Extract Materials** writes materials out as assets so later reimports do not overwrite your edits.
- **Location:** Use Embedded Materials (current default) or the legacy external-materials path.
- **Search and Remap** maps imported materials to existing project materials by naming and search scope (local Materials folder, recursive-up, or project-wide).

If textures stay inside the FBX and materials are magenta after a pipeline change, extract, remap, and assign a shader that exists in this project.

Sample code: `code/Obj11_ImportSettings.cs` and `code/Obj11_ImporterSettingsDrill.cs`. **NOT_RUN**.

## 1.2 Asset Store import and configure (partial)

Official Manual: [Download and import an asset package](https://docs.unity3d.com/6000.2/Documentation/Manual/upm-ui-import.html). The Editor uses **Window > Package Manager > My Assets**, under the Unity ID that bought or downloaded the package. This pass did not sign in to a Unity ID and did not download anything.

### Official Editor flow (`.unitypackage` assets)

1. Acquire the package from the Asset Store (free or already owned). It should then appear under **My Assets**.
2. Open Package Manager, select **My Assets**.
3. Select the package. If it is not on this computer yet, click **Download**; when it is cached, click **Import #.# to project**.
4. In the Import window, clear anything you do not want, then Import. Contents land in the **Assets** folder.
5. You can later review **Imported Assets** on the package's details tab.
6. If the package is a **complete project**, Package Manager warns you: **Import** adds assets (and may **override** project settings you leave checked) or **Switch Project** opens a temporary project so you can inspect it safely.

UPM-format Asset Store packages use a different install path (Install a UPM package from Asset Store). Know that both formats exist.

### Configure after import (the exam skill)

Importing is not the end:

- Check FBX/OBJ **importer** scale and materials (1.1) on the new models.
- If materials are **magenta**, the package was built for another pipeline. Reassign or convert shaders (3.1 / 3.4).
- Confirm textures arrived (extract if they were embedded).
- Do not treat Unity Learn course packs as a commercial licence (`assets.course-packs-are-not-commercial-licenses`).

Sample code: `code/Obj12_AssetStoreImport.cs` and `code/Obj12_AssetStoreFlow.cs`. The scripts do not download or purchase anything. **NOT_RUN**.

## How to use these notes

Work in a throwaway Unity 6 project, in the Editor, without Unity AI. Do Terrain (2.3) and Sprite Editor (1.3) first, then the Standard vs Lit table (3.1) and one FBX plus one free already-owned Asset Store package (1.1–1.2). Then sit the self-written practice exam in `PRACTICE_EXAM.md` and, when you choose, the free Certiport Test Drive (see `FREE_STEPS.md`). Compiling these samples in the Editor is a later free step that needs James's OK; this box does not use the Mac while Orbit is paused.
