# Syntax-check and test results — RealityScan packet

Written: Monday, Nov 30, 2026, 8:18 PM America/Chicago.

## What was run

The Mac and The Orbit were **not** used (Orbit is paused). RealityScan was **not** installed or run. The C# importer was **not** compiled against a Unity Editor or official Unity managed assemblies. Honest labels:

- **PARSED** — a brace/string/comment scan on the box succeeded.
- **COMPILED_AGAINST_STUBS** — `mcs` (Mono C# compiler 6.12.0.199) built the sample against hand-written API stubs in `syntax-check/UnityStubs.cs`. Those stubs are **not** Unity.
- **COMPILED_AGAINST_UNITY** — not claimed. There is no Unity Editor or official Unity managed assembly on this box.
- **BOX_TESTS_PASSED** — Python unit tests ran here.
- **NOT_RUN in RealityScan** — generated `.rscmd` / `.bat` / `.ps1` / `.linux.sh` scripts were not executed against RealityScan.exe.

Compiling the C# **in Unity** on a machine James already has is a free next step, and it needs his OK. Do not use the paused Orbit Mac for that until he says so. Running the CLI needs a Windows or official Linux RealityScan install, also only with his go.

Reproduce the box checks (from this folder):

```bash
python3 -m unittest tests/test_generate_realityscan_cli.py tests/test_mesh_qa.py
bash syntax-check/compile.sh
```

## Python tests

**17/17 passed** (`unittest`, 0.20 s). Coverage:

- CLI generator emits only documented commands, each with a doc URL and quote.
- Pipeline matches official examples (`-newScene -addFolder -align -selectMaximalComponent -setReconstructionRegionAuto -calculateNormalModel -simplify -calculateTexture -exportSelectedModel -save -quit`).
- LOD triangle targets 40000, 12000, 4000, 1200 and both `.fbx` and `.obj` exports.
- Wrappers call `-execRSCMD`. Undocumented formats such as `usd` are refused.
- Mesh QA: watertight 1 m cube OK; open plane, UVs outside 0–1, 1000 m scale, 1 cm scale, and a 45,000-tri grid are flagged.

## C# syntax check

The stub compile printed one warning (`Mesh.name` hides `Object.name` in the stub file only). The sample compile produced `/tmp/realityscan-syntax/RealityScanSamples.dll` with **0 errors and 0 warnings** after a unused-variable fix.

| File | PARSED | COMPILED_AGAINST_STUBS | COMPILED_AGAINST_UNITY |
|---|---|---|---|
| code/PhotoscannedMeshImporter.cs | PARSED | yes | no |

**Summary: 1/1 PARSED, 1/1 COMPILED_AGAINST_STUBS, 0/1 COMPILED_AGAINST_UNITY. RealityScan runtime claims stay NOT_RUN.**
