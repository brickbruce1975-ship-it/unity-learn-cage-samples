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
