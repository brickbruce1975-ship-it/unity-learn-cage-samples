#!/usr/bin/env python3
"""Write small synthetic OBJ fixtures for the packet tests. No DCC required."""
from __future__ import annotations

from pathlib import Path


def write(path: Path, text: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")


def unit_cube_textured(path: Path) -> None:
    # 1x1x1 cube, 12 tris, full 0-1 UVs per face, references cube.mtl + albedo.png
    # Each face uses a 1x1 UV square, world area 1, so density = texture_px.
    write(path, """# unit cube with UVs
mtllib cube.mtl
o UnitCube
v 0 0 0
v 1 0 0
v 1 1 0
v 0 1 0
v 0 0 1
v 1 0 1
v 1 1 1
v 0 1 1
vt 0 0
vt 1 0
vt 1 1
vt 0 1
usemtl CarPaint
# -Z
f 1/1 2/2 3/3
f 1/1 3/3 4/4
# +Z
f 5/1 8/4 7/3
f 5/1 7/3 6/2
# -Y
f 1/1 5/4 6/3
f 1/1 6/3 2/2
# +Y
f 4/1 3/2 7/3
f 4/1 7/3 8/4
# -X
f 1/1 4/4 8/3
f 1/1 8/3 5/2
# +X
f 2/1 6/2 7/3
f 2/1 7/3 3/4
""")
    write(path.parent / "cube.mtl", """newmtl CarPaint
Kd 0.8 0.1 0.1
map_Kd albedo.png
""")
    # 2x2 PPM is enough to exist as a "texture file" for the missing-map check.
    write(path.parent / "albedo.png", "P3\n1 1\n255\n255 0 0\n")  # not a real PNG; name only matters for existence


def open_plane_no_uv(path: Path) -> None:
    write(path, """# two-triangle plane, no UVs, no material
o OpenPlane
v 0 0 0
v 2 0 0
v 2 0 2
v 0 0 2
f 1 2 3
f 1 3 4
""")


def collapsed_uv_plane(path: Path) -> None:
    # World 2x2 plane, all UVs at the origin -> zero UV area
    write(path, """# collapsed UVs
mtllib missing.mtl
o Collapsed
v 0 0 0
v 2 0 0
v 2 0 2
v 0 0 2
vt 0 0
usemtl MissingTex
f 1/1 2/1 3/1
f 1/1 3/1 4/1
""")


def overbudget_grid(path: Path, cols: int = 40, rows: int = 40) -> None:
    # (cols*rows*2) triangles. 40x40 = 3200 tris, over a 500 budget.
    verts = []
    for y in range(rows + 1):
        for x in range(cols + 1):
            verts.append((float(x), 0.0, float(y)))
    faces = []
    def vid(x, y):
        return y * (cols + 1) + x + 1  # 1-based
    for y in range(rows):
        for x in range(cols):
            a, b, c, d = vid(x, y), vid(x + 1, y), vid(x + 1, y + 1), vid(x, y + 1)
            faces.append((a, b, c))
            faces.append((a, c, d))
    lines = ["# subdivided plane", f"o {path.stem}"]
    for x, y, z in verts:
        lines.append(f"v {x:.3f} {y:.3f} {z:.3f}")
    # Stretch UVs over the whole 0-1 square so density is even but low (large world size).
    # World size is cols x rows; UV area of whole mesh is 1, but we assign per-quad UVs.
    for y in range(rows + 1):
        for x in range(cols + 1):
            lines.append(f"vt {x / cols:.6f} {y / rows:.6f}")
    for a, b, c in faces:
        lines.append(f"f {a}/{a} {b}/{b} {c}/{c}")
    write(path, "\n".join(lines) + "\n")


def tiny_uv_island(path: Path) -> None:
    # 1x1 world quad with a tiny UV island (0.01 x 0.01) so density is very low at 2048 px.
    write(path, """# tiny UV island on a 1m quad
o TinyIsland
v 0 0 0
v 1 0 0
v 1 0 1
v 0 0 1
vt 0.00 0.00
vt 0.01 0.00
vt 0.01 0.01
vt 0.00 0.01
f 1/1 2/2 3/3
f 1/1 3/3 4/4
""")


def main() -> None:
    root = Path(__file__).resolve().parent / "fixtures"
    unit_cube_textured(root / "unit_cube" / "unit_cube.obj")
    open_plane_no_uv(root / "open_plane.obj")
    collapsed_uv_plane(root / "collapsed_uv.obj")
    overbudget_grid(root / "overbudget_grid.obj", 40, 40)
    # A medium grid used as LOD0, plus we leave LOD1/LOD2 to be built in tests.
    overbudget_grid(root / "ladder" / "TubeDress_LOD0.obj", 30, 30)
    tiny_uv_island(root / "tiny_uv_island.obj")
    print(f"wrote fixtures under {root}")


if __name__ == "__main__":
    main()
