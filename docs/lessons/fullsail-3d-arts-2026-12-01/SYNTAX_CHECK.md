# Syntax and box tests — Full Sail 3-D Arts packet

Written 2026-12-01, afternoon America/Chicago, on this box.

## Python

```
python3 -m py_compile code/obj_mesh.py code/mesh_budget_check.py \
    code/lod_ladder.py code/texel_density_check.py \
    tests/test_mesh_tools.py tests/make_fixtures.py
# OK

python3 -m unittest tests/test_mesh_tools.py -v
# 16 tests, OK
```

Fixture generator: `tests/make_fixtures.py` (synthetic OBJ only; no DCC).

Notable fixture result: `lod_ladder.py build` reduced a 1,800-triangle grid
to 288 triangles at `--grid 12` and to 72 triangles at `--grid 6`.

## C#

```
bash syntax-check/compile.sh
# mcs against syntax-check/UnityStubs.cs
# COMPILED_AGAINST_STUBS: /tmp/fullsail-3d-arts-syntax/FullSail3dArtsSamples.dll
```

COMPILED_AGAINST_UNITY: 0. NOT_RUN in the Unity Editor, Blender, Maya,
Substance 3D Painter, or Unreal.
