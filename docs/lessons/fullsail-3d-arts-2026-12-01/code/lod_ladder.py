#!/usr/bin/env python3
"""Check or build a simple LOD ladder for OBJ meshes.

check: Group files by basename with optional _LOD0/_LOD1/_LOD2 (or LOD0) suffixes.
       Flag meshes over --high-budget that have no lower LODs, and ladders whose
       reduction ratios miss --lod1-ratio / --lod2-ratio.

build: Write a lower-density OBJ with vertex-grid clustering (a free, crude
       stand-in for a DCC decimator). Useful to practice a ladder before
       building real LODs in Blender. This is not a production remesher.

NOT_RUN in Unity, Blender, or Maya.

Examples:
  python3 lod_ladder.py check --dir meshes/ --high-budget 50000
  python3 lod_ladder.py build in.obj --out in_LOD1.obj --grid 12
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from collections import defaultdict
from pathlib import Path

_CODE = Path(__file__).resolve().parent
if str(_CODE) not in sys.path:
    sys.path.insert(0, str(_CODE))

from obj_mesh import load_obj, write_obj  # noqa: E402

LOD_RE = re.compile(r"(?P<base>.*?)(?:_|\b)(?P<lod>LOD)(?P<n>\d+)$", re.IGNORECASE)


def split_lod_name(stem: str) -> tuple[str, int | None]:
    m = LOD_RE.search(stem)
    if not m:
        return stem, None
    return m.group("base").rstrip("_"), int(m.group("n"))


def cluster_decimate(mesh, grid: int):
    """Weld vertices to a regular grid and drop degenerate faces.

    `grid` is the number of cells along the longest bbox axis (>= 2).
    Returns (vertices, triangle_index_triples, stats).
    """
    if grid < 2:
        raise ValueError("grid must be >= 2")
    if not mesh.vertices or not mesh.triangles:
        return [], [], {"input_triangles": 0, "output_triangles": 0}
    size = mesh.bbox_size()
    longest = max(size) if size else 1.0
    cell = (longest / grid) if longest > 0 else 1.0
    # Snap each unique source vertex used by triangles.
    clustered: dict[tuple[int, int, int], int] = {}
    new_verts: list[tuple[float, float, float]] = []
    # Average positions per cell for slightly less blocky output.
    acc: dict[tuple[int, int, int], list[tuple[float, float, float]]] = defaultdict(list)

    def key_for(v):
        return (round(v[0] / cell), round(v[1] / cell), round(v[2] / cell))

    for tri in mesh.triangles:
        for v in (tri.v0, tri.v1, tri.v2):
            acc[key_for(v)].append(v)

    for k, pts in acc.items():
        n = len(pts)
        avg = (sum(p[0] for p in pts) / n, sum(p[1] for p in pts) / n, sum(p[2] for p in pts) / n)
        clustered[k] = len(new_verts)
        new_verts.append(avg)

    faces = []
    seen = set()
    dropped = 0
    for tri in mesh.triangles:
        ia = clustered[key_for(tri.v0)]
        ib = clustered[key_for(tri.v1)]
        ic = clustered[key_for(tri.v2)]
        if ia == ib or ib == ic or ic == ia:
            dropped += 1
            continue
        key = tuple(sorted((ia, ib, ic)))
        if key in seen:
            dropped += 1
            continue
        seen.add(key)
        faces.append((ia, ib, ic))
    stats = {
        "input_triangles": mesh.triangle_count,
        "output_triangles": len(faces),
        "output_vertices": len(new_verts),
        "dropped_degenerate_or_dup": dropped,
        "grid": grid,
        "cell_size": cell,
        "reduction": round(len(faces) / mesh.triangle_count, 4) if mesh.triangle_count else None,
    }
    return new_verts, faces, stats


def check_dir(directory: Path, high_budget: int, lod1_ratio: float, lod2_ratio: float) -> dict:
    files = sorted(directory.glob("*.obj"))
    groups: dict[str, dict[int | None, Path]] = defaultdict(dict)
    for f in files:
        base, lod = split_lod_name(f.stem)
        groups[base][lod] = f

    ladders = []
    for base, members in sorted(groups.items()):
        levels = {}
        for lod, path in members.items():
            mesh = load_obj(path)
            levels[("LOD" + str(lod)) if lod is not None else "base"] = {
                "path": str(path),
                "triangle_count": mesh.triangle_count,
            }
        # Treat unsuffixed file as LOD0 if no LOD0 is present.
        lod0_path = members.get(0) or members.get(None)
        lod0_tris = load_obj(lod0_path).triangle_count if lod0_path else 0
        lod1_path = members.get(1)
        lod2_path = members.get(2)
        flags = []
        if lod0_tris > high_budget and lod1_path is None:
            flags.append("missing_lod1_over_high_budget")
        if lod0_tris > high_budget and lod2_path is None:
            flags.append("missing_lod2_over_high_budget")
        if lod0_tris >= 115_000 and lod1_path is None:
            flags.append("reported_orbit_tubedress_pattern_no_lod")
        ratios = {}
        if lod1_path is not None and lod0_tris:
            r1 = load_obj(lod1_path).triangle_count / lod0_tris
            ratios["lod1_over_lod0"] = round(r1, 4)
            if r1 > lod1_ratio:
                flags.append("lod1_reduction_short")
        if lod2_path is not None and lod0_tris:
            r2 = load_obj(lod2_path).triangle_count / lod0_tris
            ratios["lod2_over_lod0"] = round(r2, 4)
            if r2 > lod2_ratio:
                flags.append("lod2_reduction_short")
        ladders.append({
            "base": base,
            "levels": levels,
            "lod0_triangles": lod0_tris,
            "has_lod1": lod1_path is not None,
            "has_lod2": lod2_path is not None,
            "ratios": ratios,
            "flags": flags,
        })
    return {
        "tool": "lod_ladder.check",
        "directory": str(directory),
        "high_budget": high_budget,
        "lod1_ratio_max": lod1_ratio,
        "lod2_ratio_max": lod2_ratio,
        "group_count": len(ladders),
        "flagged_count": sum(1 for L in ladders if L["flags"]),
        "ladders": ladders,
        "honesty": "NOT_RUN in Unity/Blender/Maya. Proposed budgets only.",
    }


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    sub = parser.add_subparsers(dest="cmd", required=True)

    p_check = sub.add_parser("check", help="Audit LOD suffixes in a folder")
    p_check.add_argument("--dir", dest="directory", required=True)
    p_check.add_argument("--high-budget", type=int, default=20_000)
    p_check.add_argument("--lod1-ratio", type=float, default=0.50, help="Max LOD1/LOD0 triangle ratio")
    p_check.add_argument("--lod2-ratio", type=float, default=0.25, help="Max LOD2/LOD0 triangle ratio")

    p_build = sub.add_parser("build", help="Write a clustered lower-density OBJ")
    p_build.add_argument("src")
    p_build.add_argument("--out", required=True)
    p_build.add_argument("--grid", type=int, default=12, help="Grid cells along the longest axis")
    p_build.add_argument("--name", default=None)

    args = parser.parse_args(argv)
    if args.cmd == "check":
        directory = Path(args.directory)
        if not directory.is_dir():
            print(json.dumps({"error": "not_a_directory", "path": str(directory)}))
            return 2
        payload = check_dir(directory, args.high_budget, args.lod1_ratio, args.lod2_ratio)
        print(json.dumps(payload, indent=2))
        return 1 if payload["flagged_count"] else 0

    src = Path(args.src)
    if not src.is_file():
        print(json.dumps({"error": "not_found", "path": str(src)}))
        return 2
    mesh = load_obj(src)
    verts, faces, stats = cluster_decimate(mesh, args.grid)
    out = Path(args.out)
    out.parent.mkdir(parents=True, exist_ok=True)
    write_obj(out, verts, faces, name=args.name or out.stem)
    payload = {
        "tool": "lod_ladder.build",
        "src": str(src),
        "out": str(out),
        "stats": stats,
        "honesty": "NOT_RUN in Unity/Blender/Maya. Grid clustering only, not a production remesher.",
    }
    print(json.dumps(payload, indent=2))
    return 0


if __name__ == "__main__":
    sys.exit(main())
