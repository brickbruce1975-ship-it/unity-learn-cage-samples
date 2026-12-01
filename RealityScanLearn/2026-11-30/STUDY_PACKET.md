# CAGE Lessons Packet — RealityScan (formerly RealityCapture)

Written: Monday, Nov 30, 2026, 8:18 PM America/Chicago.

Prompt: [t1093u] "learn all and code https://www.realityscan.com/download".

This packet is study and sample code only. **Orbit stays paused and muted.** The RealityScan installer was not downloaded. No Epic account, mobile install, seat purchase, or trial was started. Unity AI stayed off. Free compute only.

Repo: `brickbruce1975-ship-it/unity-learn-cage-samples@9edc48cf3569727a380fc639ed83a24999ba3a19`, branch `realityscan-2026-11-30` (draft PR, unmerged). A follow-up stamp commit on the same branch may update `lessons.json` metadata; the code files landed in that SHA.

---

## License summary (free or not for James)

Public terms, not a legal opinion, and not a verification of James's revenue or institution status.

**Desktop RealityScan is free** for:

- Individuals and small businesses with less than **$1 million USD gross revenue in the past 12 months** (download page, license page, FAQ). The EULA measures this across the corporate group and **includes advances and funds raised**.
- **Students, educators, and educational institutions.** The download page says educators and schools have **no revenue limit**. The EULA educational exception is narrower: an educational institution (school, library) using the software **only for educational purposes**.
- **Non-commercial** use with no direct or indirect commercial benefit (EULA). Use by or on behalf of a commercial entity is treated as commercial.
- **Government** organizations when used for **non-commercial** purposes (FAQ); commercial government use is procured through a third party and follows the usual thresholds.

**Above the $1M company gross-revenue threshold:** a RealityScan seat is **$1,250 per user per year**, managed in the Epic Developer Portal. The license page also offers a **30-day trial** of that paid tier. We did not start a trial and should not buy a seat unless James confirms he is over the threshold and wants that.

Other license notes:

- RealityScan was **formerly RealityCapture** (EULA). Sample datasets are **non-commercial only**.
- FAQ: the $1M test is **company** gross revenue, converted reasonably to USD, not product revenue.
- An **offline installer** exists for paid subscribers (Developer Portal) and for educational labs **by request**. This packet did not request or download one.
- Users located, organized, or ordinarily resident in **Russia or Belarus** are not eligible (EULA).

**RealityScan Mobile is free**, including device exports (mobile FAQ). Sketchfab monthly upload limits follow the Sketchfab plan; the FAQ says a first upload upgrades that account to Sketchfab Pro for a year. We did not sign up or upload.

**Bottom line for this pass:** stay on the published free desktop exception and/or the free mobile app. Do not purchase seats, start the trial, or submit anything paid. James should confirm which free exception applies to him before installing the desktop app.

Sources: [Download](https://www.realityscan.com/download), [Licensing](https://www.realityscan.com/license), [EULA](https://www.realityscan.com/eula), [Mobile](https://www.realityscan.com/mobile).

---

## Product and system requirements

RealityScan desktop is Epic's photogrammetry tool (image + LiDAR alignment, mesh, texture, export). RealityScan Mobile is a free iOS/Android app that uses the same engine and can export locally or to Sketchfab.

**Windows** (download page): Windows 8 / 8.1 / 10 / 11 64-bit or Windows Server 2008+, 8 GB RAM, NVIDIA GPU with CUDA 3.5 and 1 GB VRAM.

**Official hardware page** (stricter CPU wording): 64-bit machine, AVX2, 8 GB RAM, 1 GB VRAM, CUDA 3.5+ (6.1+ recommended). Registration can run without a compatible NVIDIA GPU; **models and textures cannot**. Recommended: 4+ CPU cores, 16 GB RAM, 1024 CUDA cores, NVMe, CUDA 6.1+. Meshing, coloring, and texturing are documented as out-of-core.

**Linux** (download page + Linux docs): Ubuntu 24.04 (kernel 6.14) or Fedora 39 (kernel 6.10), 16 GB RAM or more, NVIDIA GPU with at least 8 GB VRAM. Distributed as `.deb` / `.rpm` (or Docker). Recommended **only for CLI workflows**; the UI is for troubleshooting. Same CLI pipeline as Windows, via `realityscan-cli` and a bundled Wine path to `RealityScan.exe`.

**Mobile** (FAQ): iPhone/iPad **iOS 16.1+**; Android phones/tablets with **ARCore**, **Android 7 (API 24)+**.

This box did not meet a "run RealityScan" path: we did not install it, and we did not use the paused Orbit Mac.

---

## Documented CLI pipeline (used by the generator)

Fetched official command pages. Commands the generator emits are only those listed in `code/command_citations.json`, each with a doc URL and a short quote.

Typical official shape ([Linux install](https://dev.epicgames.com/documentation/en-us/realityscan/installation-linux), [Model Tools](https://dev.epicgames.com/documentation/en-us/realityscan/model-tools), [Reconstruction](https://dev.epicgames.com/documentation/en-us/realityscan/reconstruction-commands), [RSCMD](https://dev.epicgames.com/documentation/en-us/realityscan/rscmd-command-file)):

```
RealityScan.exe
  -newScene
  -addFolder "C:\Images"
  -align
  -selectMaximalComponent
  -setReconstructionRegionAuto
  -calculateNormalModel
  -simplify 100000
  -smooth
  -calculateTexture
  -selectModel "Model 2"
  -exportSelectedModel "C:\Out\Object.obj" "C:\Out\objParams.xml"
  -save "C:\Out\Project.rsproj"
  -quit
```

Quality switches: `-calculatePreviewModel`, `-calculateNormalModel`, `-calculateHighModel`.

Export: `-exportModel "Model 1" path params.xml` or `-exportSelectedModel path params.xml`. The file extension (`.fbx`, `.obj`) selects the format. The params.xml is saved from the **Export model** dialog — this packet does not invent that XML.

LOD set: repeat `-selectModel "LOD0_source" -simplify <count>` for each budget, then texture and export. Official examples name the first simplified model **"Model 2"**. Later names (Model 3, …) are **inferred** and must be confirmed in the UI on a first run. The generated `.rscmd` labels that warning.

Headless and scripts: `-headless` at startup; `.rscmd` files via `-execRSCMD` (comments: `#`, `//`, `REM`, `rem`).

---

## Mobile, Sketchfab, Fab, Unreal, Unity

- Capture: AR mode, auto-capture, high overlap, several heights, max 300 images, reconstruction-region crop, then process and auto-download.
- Device export: **Android GLB**; **iOS USDZ and OBJ**. Sketchfab downloads: OBJ, USDZ, glTF, GLB.
- AR mode is documented as accurate real-world scale — useful before a Unity import that expects 1 unit = 1 metre.
- Unreal path (RC 1.2.2 course): FBX with the **Unreal Engine transformation preset**, then Unreal import with **Convert Scene Unit**. For raw scans, optionally uncheck Remove degenerates; for huge meshes enable High Precision Tangent Basis and Full Precision UVs.
- Unity path (this packet): no named RealityScan "Unity" preset was found in the fetched docs. Use metre units + `PhotoscannedMeshImporter.cs` (LOD Group, texture caps, HDRP Lit).
- Fab appears in ecosystem tutorials as the asset library next to Unreal and Twinmotion.

---

## Code in this packet

All under `/workspace/realityscan-learn-2026-11-30/` (copied into the samples repo on the draft PR).

| Path | Role | Status |
|---|---|---|
| `code/generate_realityscan_cli.py` | CLI / `.rscmd` / `.bat` / `.ps1` / Linux wrapper generator | Box-tested; **NOT_RUN in RealityScan** |
| `code/command_citations.json` | Allowlist + official quotes | Used by tests |
| `code/budgets.json` | Proposed Orbit LOD / texture / scale budgets | Proposed, not measured from Orbit |
| `code/mesh_qa.py` | Pure-Python OBJ QA | **BOX_TESTS_PASSED** |
| `code/PhotoscannedMeshImporter.cs` | Unity Editor importer + LOD + HDRP Lit | **COMPILED_AGAINST_STUBS**; **NOT_RUN** in Unity |
| `tests/` | 17 unit tests + OBJ fixtures | **17/17 passed** |
| `syntax-check/` | `mcs` stubs + `compile.sh` | 1/1 stub-compile |

Proposed Orbit budgets (hero props, Unity 6.5 HDRP, 60 FPS intent):

- Tris: LOD0 40,000 / LOD1 12,000 / LOD2 4,000 / LOD3 1,200
- Texture max: 2048 / 1024 / 512 / 256
- UV in 0–1; extent under 0.05 m or over 50 m is flagged as a likely unit error

---

## Lesson counts

Schema: `cage.unity_learn_lessons_packet.v1` in `lessons.json` (same tag definitions as the Artist cert packet and the Unreal learning walk).

The Epic learning API `application_families[]=realityscan` advertised **215** items. This packet retrieved **213 unique** items across pages 1–11 (last page had 15). Two advertised slots were not recovered (likely a Trending shift or a duplicate). Catalog lessons use the API title and description; JS-only tutorial bodies were not fully rendered.

| Tag | Count | Meaning here |
|---|---|---|
| applied-in-Orbit | **0** | Orbit is paused; nothing was applied |
| pushed-on-branch | **6** | Official CLI / export / Unity importer / mesh QA, once the draft PR exists |
| applicable-next | **214** | Official license/install/mobile/integration lessons plus on-topic catalog items |
| not-applicable | **9** | Fortnite/UEFN talk, "Fort menu", and old paid Enterprise / FastSpring checkout articles |
| **Total** | **229** | 16 official + 213 catalog |

---

## Top 10 Orbit lessons

1. **Free-tier license and when a $1,250 seat is required** (`rs.license-free-under-1m`) — stay free unless James confirms otherwise.
2. **Documented CLI pipeline** (`rs.cli-align-reconstruct-texture-export`) — images to a textured mesh without a UI click-path.
3. **Simplify to an LOD set** (`rs.simplify-lod-set`) — 40k / 12k / 4k / 1.2k triangle targets for a 60 FPS HDRP ride.
4. **FBX/OBJ export plus params.xml** (`rs.export-params-xml-fbx-obj`) — scale and axis live in the UI-saved XML.
5. **Unity HDRP importer drill** (`rs.unity-hdrp-importer-lod-textures`) — metres, LOD Group, compressed maps, HDRP Lit.
6. **Mesh QA against proposed budgets** (`rs.mesh-qa-orbit-budgets`) — tris, UVs, scale, holes, runnable on this box.
7. **How to capture (desktop or mobile)** (`rs.mobile-capture-overlap-and-scale` and catalog "Taking pictures for photogrammetry" / "How to take photos for RealityCapture") — overlap, several heights, AR scale.
8. **Mobile is free field capture** (`rs.mobile-free-exports`) — iOS OBJ/USDZ, Android GLB, optional Sketchfab.
9. **Unreal / Fab / Sketchfab export settings** (`rs.unreal-fab-sketchfab-integration`) — Unreal transform preset for the Unreal side repo; do not assume that preset in Unity.
10. **Windows vs Linux requirements** (`rs.system-requirements`) — a CUDA NVIDIA box is required to build models and textures; the Orbit Mac stays untouched.

---

## What needs James's go

- Install RealityScan **on Windows** through the Epic Games Launcher (Epic account + accepted EULA).
- Or install the official **Linux** `.deb`/`.rpm` on a machine with a suitable NVIDIA GPU (CLI).
- A **phone or tablet scan** in RealityScan Mobile, and any optional Sketchfab upload.
- Saving an **export params.xml** (and optional texture/unwrap XML) from the RealityScan UI.
- Confirming **model names after the first `-simplify`** (Model 2 / Model 3 inference).
- Compiling and running `PhotoscannedMeshImporter.cs` **in a Unity Editor** (not the paused Orbit Mac until he says dev).
- Applying any scan to **The Orbit** (still paused and muted).
- **Merging** the draft PR. This packet must not be merged without his yes.
- Buying a seat, starting the 30-day trial, or requesting an offline installer — not recommended unless he is over the published threshold or needs a lab installer.

---

## Honesty

- No RealityScan executable was run. CLI scripts are generators only.
- C# is COMPILED_AGAINST_STUBS, never COMPILED_AGAINST_UNITY.
- Mesh QA ran only on synthetic OBJ fixtures.
- Official docs were fetched as public HTML on 2026-11-30. A few marketing FAQ answers were read from the page payload; they match the visible FAQ questions on the license and mobile pages.
- Some older knowledge-base articles still describe RealityCapture-only licensing or "no Linux." Current official docs have a Linux CLI and the $1M free tier — prefer those.
- This packet does not change billing, does not use card 7022, and does not touch `feature/orbit-art84` or the Orbit Mac.
