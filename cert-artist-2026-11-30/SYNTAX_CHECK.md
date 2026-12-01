# Syntax-check results — Cert Artist samples

Written: Monday, Nov 30, 2026, 11:32 AM America/Chicago.

## What was run

The Mac and The Orbit were **not** used (Orbit is paused). These scripts were **not** compiled against a Unity Editor or `UnityEngine.dll` from a Unity install. The honest labels:

- **PARSED** — a brace/string/comment scan on the box succeeded.
- **COMPILED_AGAINST_STUBS** — `mcs` (Mono C# compiler 6.12.0.199, installed with the free `mono-mcs` / `mono-devel` packages on this box) built the samples against hand-written API stubs in `syntax-check/UnityStubs.cs`. Those stubs are **not** Unity.
- **COMPILED_AGAINST_UNITY** — not claimed. There is no Unity Editor or official Unity managed assembly on this box.

Compiling the samples **in Unity** on a machine James already has is the next free step, and it needs his OK. Do not use the paused Orbit Mac for that until he says so.

Reproduce the box check (from this folder):

```bash
mcs -target:library -out:/tmp/UnityStubs.dll syntax-check/UnityStubs.cs
mcs -define:UNITY_EDITOR -reference:/tmp/UnityStubs.dll -target:library -out:/tmp/CertArtistSamples.dll code/*.cs
```

The stub compile printed one warning (`Mesh.name` hides `Object.name` in the stub file only). The sample compile produced `/tmp/cert-artist-syntax/CertArtistSamples.dll` with **0 errors**.

## Per-file results (22 `.cs` files)

| File | PARSED | COMPILED_AGAINST_STUBS | COMPILED_AGAINST_UNITY |
|---|---|---|---|
| Adj_CinemachineRig.cs | PARSED | yes (in the combined stub assembly) | no |
| Adj_Particles.cs | PARSED | yes | no |
| Adj_PostProcessingVolume.cs | PARSED | yes | no |
| Adj_UI.cs | PARSED | yes | no |
| Obj11_ImportSettings.cs | PARSED | yes | no |
| Obj11_ImporterSettingsDrill.cs | PARSED | yes | no |
| Obj12_AssetStoreFlow.cs | PARSED | yes | no |
| Obj12_AssetStoreImport.cs | PARSED | yes | no |
| Obj13_NineSliceApply.cs | PARSED | yes | no |
| Obj13_SpriteSlicer.cs | PARSED | yes | no |
| Obj14_MeshComponents.cs | PARSED | yes | no |
| Obj15_AnimationAndAnimator.cs | PARSED | yes | no |
| Obj16_PrefabsAndVariants.cs | PARSED | yes | no |
| Obj21_TransformTools.cs | PARSED | yes | no |
| Obj22_GreyboxPrototype.cs | PARSED | yes | no |
| Obj23_TerrainLandscape.cs | PARSED | yes | no |
| Obj23_TerrainLayersAndMaskMaps.cs | PARSED | yes | no |
| Obj31_StandardShaderMaterial.cs | PARSED | yes | no |
| Obj31_StandardVsUrpLit.cs | PARSED | yes | no |
| Obj32_LightingSetup.cs | PARSED | yes | no |
| Obj33_SingleCameraSetup.cs | PARSED | yes | no |
| Obj34_RenderPipelineChoice.cs | PARSED | yes | no |

**Summary: 22/22 PARSED, 22/22 COMPILED_AGAINST_STUBS, 0/22 COMPILED_AGAINST_UNITY. All Editor-run claims stay NOT_RUN.**
