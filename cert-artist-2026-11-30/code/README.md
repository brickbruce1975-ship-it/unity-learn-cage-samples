# Unity Certified User: Artist — C# samples

Status: **NOT_RUN**. These scripts have not been compiled or played in a Unity Editor on this box. They are study code for the official exam objectives, written for Unity 6 (pinned in the samples project as 6000.0.36f1). Do not call them tested until an Editor compile and a Play-mode or Test Runner run exists.

One file per official objective (1.1–3.4), plus four adjacent files (`Adj_*`) for Creative Core skills that help on the job but are not named in the official objective-domain PDF: post-processing volumes, particles, uGUI, and a Cinemachine rig.

Unity AI Assistant, Generators, and the `unity ai` CLI stay **off** (they spend Unity Credits).

Drop the files into a Unity 6 project (the `unity-learn-cage-samples` project already has URP, Cinemachine, uGUI, and an Editor asmdef). Editor-only scripts use `#if UNITY_EDITOR` so they can also live in this folder as standalone sources. In the samples repo they are also copied under `Assets/CageSamples/CertArtist/` and `Assets/CageSamples/Editor/CertArtist/`.

These samples are for learning. They are **not** official exam items, and they do not replace hands-on work in the Editor.

## Gap-closing drills (2026-11-30, later the same day)

Deeper **NOT_RUN** samples for the remaining gaps and partials. Study notes: `../STUDY_NOTES_GAPS.md`.

| Objective | File | Status |
|---|---|---|
| 2.3 Terrain layers, mask maps, alphamap paint | `Obj23_TerrainLayersAndMaskMaps.cs` | NOT_RUN |
| 1.3 Full Rect, borders, Draw Mode Sliced, uGUI Sliced | `Obj13_NineSliceApply.cs` | NOT_RUN |
| 3.1 Standard vs URP/Lit property map | `Obj31_StandardVsUrpLit.cs` | NOT_RUN |
| 1.1 Model + Materials importer tabs | `Obj11_ImporterSettingsDrill.cs` | NOT_RUN |
| 1.2 Asset Store My Assets flow + audit | `Obj12_AssetStoreFlow.cs` | NOT_RUN |
