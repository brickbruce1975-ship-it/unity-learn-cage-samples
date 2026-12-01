# RealityScan code samples (free, box-only)

Status labels used everywhere:

- **NOT_RUN in RealityScan** — the installer was not downloaded and the CLI was not executed.
- **COMPILED_AGAINST_STUBS** — `mcs` built the C# against `syntax-check/UnityStubs.cs`, which is not Unity.
- **COMPILED_AGAINST_UNITY** — not claimed.
- **BOX_TESTS_PASSED** — Python unit tests ran on this box.

Orbit is paused and muted. Nothing here edits The Orbit.

## (a) CLI generator

```bash
python3 code/generate_realityscan_cli.py \
  --images "C:\Scans\OrbitProp\Images" \
  --output "C:\Scans\OrbitProp\Out" \
  --name orbit_prop \
  --quality normal \
  --lods 40000,12000,4000,1200 \
  --formats fbx,obj \
  --export-params "C:\Scans\export.xml" \
  --headless
```

Writes a `.rscmd` file plus `.bat`, `.ps1`, and a Linux `realityscan-cli` wrapper. Every emitted command is cited from official docs in `command_citations.json`. After each `-simplify`, model names `Model 2`, `Model 3`, … are **inferred** from the official model-tools example and must be confirmed in the UI on a first run.

`export.xml` must be saved from the RealityScan **Export model** dialog. This packet does not invent that XML schema.

## (b) Unity HDRP importer drill

`PhotoscannedMeshImporter.cs` — menu **CAGE/RealityScan/Apply Photoscan Import Settings**. Editor-only. Apply metre units, build an LOD Group, cap and compress textures, assign an HDRP Lit material. Run it in a Unity Editor only after James OKs that (not on the paused Orbit Mac until he says so).

## (c) Mesh QA

```bash
python3 code/mesh_qa.py tests/fixtures/good_unit_cube.obj
python3 -m unittest tests/test_mesh_qa.py tests/test_generate_realityscan_cli.py
```

Pure Python. `trimesh` was not installed. Budgets in `budgets.json` are proposed, not measured from The Orbit.

## Syntax check

```bash
bash syntax-check/compile.sh
```
