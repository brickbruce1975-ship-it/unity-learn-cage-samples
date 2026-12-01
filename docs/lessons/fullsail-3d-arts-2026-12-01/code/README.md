# Full Sail 3-D Arts — free mesh tools

Pure-Python OBJ checkers plus a Unity Editor audit that compiles only against
the stubs in `../syntax-check/UnityStubs.cs`.

**Honesty:** box-tested on synthetic fixtures. NOT_RUN in Unity, Blender, Maya,
Substance, or Unreal. COMPILED_AGAINST_UNITY: 0. Proposed budgets are study
defaults, not new Orbit measurements.

```bash
# from this folder, or add it to PYTHONPATH
python3 mesh_budget_check.py --budget 20000 path/to/mesh.obj
python3 lod_ladder.py check --dir path/to/objs --high-budget 20000
python3 lod_ladder.py build path/to/mesh.obj --out path/to/mesh_LOD1.obj --grid 12
python3 texel_density_check.py path/to/mesh.obj --texture-px 2048 --min-px 256 --max-px 1024
```

`lod_ladder.py build` is a grid-clustering decimator for practice ladders. It
is not a production remesher. Build real Orbit LODs in Blender (free).

The C# menu item is `CAGE/Full Sail 3D Arts/Audit Meshes (LOD + Texel)` and
will not appear until the script is compiled in a real Unity Editor, which
this packet did not do.
