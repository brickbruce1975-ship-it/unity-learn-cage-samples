# unity-learn-cage-samples

Small Unity 6 C# samples for the Unity Learn lessons CAGE logged on 2026-11-28/30 that do **not** fit The Orbit
(a desktop HDRP coaster). Lessons that do fit The Orbit are coded there behind flags (BrickBruceOrbit
`feature/orbit-art84`, `Docs/orbit/v667/round667.cs`, flags `-orbit-save667` … `-orbit-vfx667`).

**Status: NOT_RUN.** These scripts have not been compiled or run in a Unity Editor. They target Unity 6000.0.36f1
with the packages listed in `Packages/manifest.json`. Do not call them tested until a Test Runner / Play mode run
exists. Only `tools/*.sh` were syntax-checked (`bash -n`).

Unity AI: Assistant, Generators and the `unity ai` CLI spend credits and stay **off** (`tools/no_paid_unity_ai.sh`).

| Lesson id(s) | File | Status |
|---|---|---|
| ul.oop-pillars-refactor, ul.review.override-keep-base | Assets/CageSamples/OOP/Vehicle.cs | NOT_RUN |
| ue.scripts-are-components, ul.review.config-before-logic | Assets/CageSamples/Components/RequiredParts.cs | NOT_RUN |
| jp.basic-gameplay-loop, jp.gameplay-mechanics-isolation, jp.sound-effects-and-particles, ul.greybox-first, gd.3d-then-optional-2d-prototype, gd.plan-before-polish, ul.review.build-then-expose-flaw | Assets/CageSamples/Gameplay/GreyboxLoop.cs | NOT_RUN |
| ue.2d-stack-is-separate | Assets/CageSamples/TwoD/TopDownMover2D.cs | NOT_RUN |
| vr.basics-do-not-map-to-desktop-ride, ul.vr-comfort, ul.measure-on-target-device | Assets/CageSamples/VR/ComfortRig.cs | NOT_RUN (no headset) |
| ul.ar-foundations, ul.review.runtime-content-lookup, ul.review.reset-helpers, ar.submissions-need-device-recordings | Assets/CageSamples/AR/PlaceOnPlane.cs | NOT_RUN (needs a phone) |
| cine.brain-and-virtual-cameras, cine.dolly-cart-and-track, cine.blend-shots-on-timeline, interact.cinemachine-follow-and-orbit-cameras, tl.sequence-on-timeline-and-record, cc.camera-readability | Assets/CageSamples/Cameras/CameraBeats.cs | NOT_RUN |
| u6.splines-for-path-placement | Assets/CageSamples/Splines/PlaceAlongSpline.cs | NOT_RUN |
| anim.animator-states-blends-and-events, cc.animation-and-vfx-not-invented | Assets/CageSamples/Animation/AnimatorDriver.cs | NOT_RUN |
| inp.input-system-with-uitk-and-rebinding, uitk.uxml-uss-builder-document | Assets/CageSamples/Input/RebindButton.cs | NOT_RUN |
| dp.observer-events-and-pooling, dp.patterns-state-factory-command-mvc | Assets/CageSamples/Patterns/PooledSpawner.cs | NOT_RUN |
| veh.wheelcolliders-com-and-ground-check, phys.rigidbody-modes-and-cheap-colliders | Assets/CageSamples/Vehicles/WheelCarSetup.cs | NOT_RUN |
| addr.address-load-and-release | Assets/CageSamples/Addressables/AddressLoader.cs | NOT_RUN |
| u6.urp-taa-stpp-lens-flares, ul.render-pipeline-default, sg.shader-graph-check-pipeline-first | Assets/CageSamples/URP/UrpCameraQuality.cs | NOT_RUN |
| eng.vfx-exhaust-lit-quad-not-cpu-particles, vfx.graph-sdf-fog-and-decals | Assets/CageSamples/VFX/ExhaustBinder.cs | NOT_RUN (needs an Editor-authored .vfx) |
| ue.play-mode-vs-saved-config, ue.pin-editor-version | Assets/CageSamples/Editor/PlayModeEditGuard.cs | NOT_RUN |
| ue.webgl-build-then-verify-in-browser, web.autoconnect-profiler-and-hosting, build.profiles-as-assets, ul.review.port-breaks-assumptions | Assets/CageSamples/Editor/BuildProfilesWeb.cs | NOT_RUN |
| eng.graphics-jobs-on-metal-unverified, eng.hdrp-lit-dots-instancing-unverified, eng.dynamic-batching-is-deprecated, artopt.lod-atlases-mips-and-baked-statics, maya.fbx-roundtrip-lods-and-maps, ul.draw-call-budget, u6.editor-overlays-and-piercing-menu | Assets/CageSamples/Editor/RenderingAudit.cs | NOT_RUN |
| cc.prototype-validation, devops.source-control-and-automated-tests, proc.no-tested-claims-without-a-run | Assets/CageSamples/Tests/PrototypeAcceptanceTests.cs | NOT_RUN |
| proc.noreply-numeric-author, proc.feature-branch-prs, ul.version-control-early, proc.do-not-fabricate-media | tools/cage_guard.sh | syntax-checked only |
| uai.credits-cost-money, uai.no-generators-or-assistant-without-approval, uai.dashboard-keep-model-training-off, uai.plugin-is-not-mcp, uai.cage-can-use-skills-without-spending-credits | tools/no_paid_unity_ai.sh | syntax-checked only |

Not coded (no code to write): process/catalog facts such as ul.catalog-shape, ul.pathway-pedagogy, gd.cert-is-separate-from-the-badge,
ul.badges-need-the-learner, proc.mark-complete-is-not-mastery, proc.machine-readable-refresh, proc.forms-need-real-media,
proc.reuse-real-work, assets.course-packs-are-not-commercial-licenses, uai.* install/prompting notes, and the not-applicable multiplayer lessons
(mp.*). Course asset packs are not copied here (learning licence only).

## Unity Certified User: Artist (2026-11-30)

Study packet, official-objective map, and **NOT_RUN** C# samples for the [Unity Certified User: Artist](https://www.credly.com/org/unity/badge/unity-certified-user-artist) exam. Packet: `cert-artist-2026-11-30/STUDY_PACKET.md`. Lessons: `cert-artist-2026-11-30/lessons_cert_artist.json`.

These scripts have not been compiled in a Unity Editor. They do not touch The Orbit. Unity AI stays off.

| Objective | File (Assets) | Status |
|---|---|---|
| 1.1 Import FBX/OBJ settings | `Assets/CageSamples/Editor/CertArtist/Obj11_ImportSettings.cs` | NOT_RUN |
| 1.2 Asset Store configure | `Assets/CageSamples/Editor/CertArtist/Obj12_AssetStoreImport.cs` | NOT_RUN |
| 1.3 Sprite Editor / 9-slicing | `Assets/CageSamples/Editor/CertArtist/Obj13_SpriteSlicer.cs` | NOT_RUN |
| 1.4 Mesh vertices, faces, edges | `Assets/CageSamples/CertArtist/Obj14_MeshComponents.cs` | NOT_RUN |
| 1.5 Animation window / Curve Editor tangents | `Assets/CageSamples/Editor/CertArtist/Obj15_AnimationAndAnimator.cs` | NOT_RUN |
| 1.6 Prefabs and variants | `Assets/CageSamples/Editor/CertArtist/Obj16_PrefabsAndVariants.cs` | NOT_RUN |
| 2.1 Transform tools | `Assets/CageSamples/CertArtist/Obj21_TransformTools.cs` | NOT_RUN |
| 2.2 Greybox primitives | `Assets/CageSamples/CertArtist/Obj22_GreyboxPrototype.cs` | NOT_RUN |
| 2.3 Terrain layers, paint, diffuse | `Assets/CageSamples/Editor/CertArtist/Obj23_TerrainLandscape.cs` | NOT_RUN |
| 3.1 Standard Shader materials | `Assets/CageSamples/CertArtist/Obj31_StandardShaderMaterial.cs` | NOT_RUN |
| 3.2 Lighting shapes and shadows | `Assets/CageSamples/CertArtist/Obj32_LightingSetup.cs` | NOT_RUN |
| 3.3 Single camera setup | `Assets/CageSamples/CertArtist/Obj33_SingleCameraSetup.cs` | NOT_RUN |
| 3.4 Render pipeline choice | `Assets/CageSamples/CertArtist/Obj34_RenderPipelineChoice.cs` | NOT_RUN |
| Adjacent: post-processing volume | `Assets/CageSamples/CertArtist/Adj_PostProcessingVolume.cs` | NOT_RUN |
| Adjacent: particles | `Assets/CageSamples/CertArtist/Adj_Particles.cs` | NOT_RUN |
| Adjacent: uGUI 9-sliced Image | `Assets/CageSamples/CertArtist/Adj_UI.cs` | NOT_RUN |
| Adjacent: Cinemachine follow rig | `Assets/CageSamples/CertArtist/Adj_CinemachineRig.cs` | NOT_RUN |

| 1.1 drill: Model + Materials tabs | `Assets/CageSamples/Editor/CertArtist/Obj11_ImporterSettingsDrill.cs` | NOT_RUN |
| 1.2 drill: My Assets flow + audit | `Assets/CageSamples/Editor/CertArtist/Obj12_AssetStoreFlow.cs` | NOT_RUN |
| 1.3 drill: Full Rect + Sliced apply | `Assets/CageSamples/Editor/CertArtist/Obj13_NineSliceApply.cs` | NOT_RUN |
| 2.3 drill: mask maps + alphamap | `Assets/CageSamples/Editor/CertArtist/Obj23_TerrainLayersAndMaskMaps.cs` | NOT_RUN |
| 3.1 drill: Standard vs URP/Lit names | `Assets/CageSamples/CertArtist/Obj31_StandardVsUrpLit.cs` | NOT_RUN |

Also in `cert-artist-2026-11-30/`: `STUDY_NOTES_GAPS.md`, `PRACTICE_EXAM.md` (43 self-written questions, not official items), `FREE_STEPS.md`, `SYNTAX_CHECK.md` (22/22 PARSED and COMPILED_AGAINST_STUBS; not COMPILED_AGAINST_UNITY).

Standalone copies of the same sources also live in `cert-artist-2026-11-30/code/`.
