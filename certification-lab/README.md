# Unity Certification Lab

A source-code study kit for all nine certifications in Unity's Explore Certifications section. The tenth trainer tab covers the additional User Game Developer track listed by Certiport. Questions are original practice scenarios based on public topic outlines.

## Run the browser trainer

Extract the zip and open `index.html`. Pick a track, answer scenarios, and read the feedback. Progress records correctly answered scenarios on this device when browser storage is available. Overlapping scenarios count in each mapped track. The app runs locally and needs no account or server.

Use the four playgrounds to practice invalid state transitions, dead-zone tuning, duplicate part-ID handling, and evidence requirements for a release. All four use `engine.js`. Track names, sources, and scenario-to-track mappings are in `objectives.js`.

Run the portable checks from the extracted directory:

```sh
node --test tests/lab.test.cjs
```

## Generate and run the Unity labs

1. Add the extracted `UnityProject` folder to Unity Hub. The project is pinned to Unity 6000.0.23f1 and uses the Built-in Render Pipeline. Unity resolves uGUI and Timeline on import. Use an isolated copy for exercises and keep Active Input Handling set to **Input Manager (Old)** or **Both**.
2. In the Unity Editor, use **Certification Lab → Generate practice scenes**. The generator writes four original scenes and their assets to `Assets/CertificationLabGenerated`. Use **Certification Lab → Verify generated assets and logic** to check the C# model and generated bindings. For a clean regeneration, extract a fresh copy.
3. Enter Play Mode in the generated Gameplay scene. The top controls load the four lab rooms asynchronously. Stop Play Mode before editing and saving your solution. Install the target's build-support module before using **Certification Lab → Build active target**. The build receipt preserves the Unity version, target, output and size. Use the actual built player for the smoke test.
4. For a WebGL build, serve `Builds/WebGL/Web` over HTTP, for example with `python3 -m http.server --directory Builds/WebGL/Web 8080`. Verify startup, movement, scene changes, sound, and control focus in the target browser. Keep a record of failures and the tested build.

| Room or tool | Code to inspect | Assignment and observable result |
|---|---|---|
| Gameplay | `LabRoom.cs`, `LabRules.cs`, `LabPickup.cs` | Start a round, collect three targets, reload, and verify the saved best score. Reset and repeat to exercise object reuse. In the Profiler find `CertificationLab.FixedStep`. Change one movement or allocation variable, then compare equal-length captures. |
| Art | `CertificationWorkshop.cs`, `LabGradeCamera.cs`, `Grade.shader` | Compare perspective and orthographic framing, graded and ungraded shots, and particle settings. Try two Animator speed values and replay the generated three-second camera Timeline. Inspect the LOD Group, generated Terrain, tile grid, nested prefab, variant, material, sprite border and probe setup. |
| XR interaction | `LabRoom.cs`, `CertificationWorkshop.cs` | In desktop mode, check the world-space sound button, move to the marked pad, snap turn, grab and release the prop, and listen to the spatial cue. For headset practice, configure the vendor-supported XR loader and interaction package. Replace desktop controls with tracked input, then verify grab, safe locomotion, ray UI and comfort on the actual headset. |
| Industry | `LabRules.cs`, `LabRoom.cs`, `CertificationWorkshop.cs` | Inspect the generated OBJ import scale, geometry and mesh compression. Select a part, restart, and verify that its selection persists. Submit a duplicate ID or invalid mass and confirm the previous catalog is still usable. Then add a valid new part and verify the published ID, label and unit. |
| Release | `CertificationWorkshop.Build`, `WorkshopChecks.Verify`, `engine.js` | Generate a development build and capture exact revision, Editor version, target, build location, size, and smoke-test result. For collaboration, review a scene change and its associated .meta files together in Git. |
 
## Track coverage

| Certification | Start with |
|---|---|
| User Programmer | Editor setup, type and reference reasoning, component lifecycle, input and collision, and gameplay state machine. |
| User Artist | Asset import, transforms and grayboxing, sprite borders and tiles, prefab reuse, camera projection, terrain, materials, lighting, and keyed animation. |
| User VR Developer | Unity and XR concepts, scene planning, world-space UI, grabs, spatial audio, locomotion, diagnostics and optimization. |
| Associate Game Developer | Gameplay, physics, UI, art and audio, timeline, build and playtest, project production, portfolio and service choices. |
| Associate Programmer | C# integration, asynchronous scene flow, persistence, UI events, prefab hierarchy, diagnostics and platform builds. |
| Associate Artist | Scene content, importing and optimizing assets, materials and effects, terrain and tiles, cameras, lights, Animator and pipeline choice. |
| Associate Industry | Scope an interactive visualizer, import and configure part data, validate integrations, compare display settings, profile and build for the target, and study XR delivery. |
| Professional Programmer | Input, transforms and physics, callbacks, reusable state and pooling, rendering and animation control, settings and persistence, async scene loading, platform profiling and review. |
| Professional Artist | Rendering, lighting and probes, particles and grade, interactive scene previews, 2D assets, animation, Timeline, team workflow and pipeline decisions. |
| Certiport User Game Developer supplement | Foundational production, gameplay, art, QA and delivery scenarios derived from Certiport's public scope. |

## Versions and verification

The Unity 6 project gives you a common practice workspace. Check the exam's release information before practicing version-specific steps. Unity's Professional pages link older objective documents, and the Professional Programmer page's release label and linked PDF disagree on the version. The project exercises Built-in grading through a shader and camera script. Shader Graph, Cinemachine, ProBuilder, SRP Volumes, full sprite-sheet tooling, proprietary CAD importers, commercial Unity services, and headset deployment require additional package-, project-, or device-specific practice. Matching public topic areas with original scenarios is the coverage level here. No exam items or paid courseware are included.

Five Node checks passed. A headless Chromium test opened the offline trainer, switched all ten tracks, checked progress after reload and exercised all four playgrounds at a 390-pixel viewport. A C# grammar parser checked the seven Unity source files. Use the included Editor verification menu and platform playtests to establish Unity compilation and runtime results. There are no Unity credential or official exam results in this kit.

## Public sources

- [Unity certification catalog](https://unity.com/products/unity-certifications#explore-certifications--2)
- [Certiport Unity Certified User overview](https://certiport.pearsonvue.com/Certifications/Unity/Certified-User/Overview)
- [Certiport objective domains](https://certiport.pearsonvue.com/Educator-resources/Exam-details/Objective-domains?ot=collapseUnity)
- All Unity track pages are linked from the browser trainer and its objective registry. The Associate and Professional pages link the applicable official objective guides.
