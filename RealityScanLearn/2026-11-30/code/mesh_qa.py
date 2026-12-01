#!/usr/bin/env python3
"""Photoscanned mesh QA against proposed Orbit budgets.

Pure-Python OBJ parser. trimesh was not installed on this box, so this
tool does not depend on it.

Checks:
- triangle count (n-gons are fan-triangulated)
- UV bounds (flag values outside 0..1)
- axis-aligned extent (treated as metres if the mesh is already in Unity units)
- holes, via boundary-edge loops (edges used by exactly one triangle)

Honesty: this does not run in Unity or RealityScan. It only reads an OBJ
on the box. The budgets in budgets.json are proposed, not measured from
the paused Orbit project.
"""
from __future__ import annotations

import argparse
import json
import sys
from collections import defaultdict
from pathlib import Path

HERE = Path(__file__).resolve().parent
DEFAULT_BUDGETS = json.loads((HERE / "budgets.json").read_text(encoding="utf-8"))


def _as_float(tok: str) -> float:
    return float(tok)


def parse_obj(text: str) -> dict:
    positions: list[tuple[float, float, float]] = []
    uvs: list[tuple[float, float]] = []
    triangles: list[tuple[int, int, int]] = []  # 0-based position indices
    triangle_uvs: list[tuple[int | None, int | None, int | None]] = []

    for raw in text.splitlines():
        line = raw.strip()
        if not line or line.startswith("#"):
            continue
        parts = line.split()
        tag = parts[0]
        if tag == "v" and len(parts) >= 4:
            positions.append((_as_float(parts[1]), _as_float(parts[2]), _as_float(parts[3])))
        elif tag == "vt" and len(parts) >= 3:
            uvs.append((_as_float(parts[1]), _as_float(parts[2])))
        elif tag == "f" and len(parts) >= 4:
            face = []
            face_uv = []
            for tok in parts[1:]:
                bits = tok.split("/")
                v = int(bits[0])
                v = v - 1 if v > 0 else len(positions) + v
                vt = None
                if len(bits) >= 2 and bits[1]:
                    vt_i = int(bits[1])
                    vt = vt_i - 1 if vt_i > 0 else len(uvs) + vt_i
                face.append(v)
                face_uv.append(vt)
            if len(face) < 3:
                continue
            for i in range(1, len(face) - 1):
                triangles.append((face[0], face[i], face[i + 1]))
                triangle_uvs.append((face_uv[0], face_uv[i], face_uv[i + 1]))
    return {
        "positions": positions,
        "uvs": uvs,
        "triangles": triangles,
        "triangle_uvs": triangle_uvs,
    }


def _extent(positions: list[tuple[float, float, float]]) -> dict:
    if not positions:
        return {"min": [0, 0, 0], "max": [0, 0, 0], "size": [0, 0, 0], "max_axis_m": 0.0}
    xs, ys, zs = zip(*positions)
    mn = [min(xs), min(ys), min(zs)]
    mx = [max(xs), max(ys), max(zs)]
    size = [mx[i] - mn[i] for i in range(3)]
    return {"min": mn, "max": mx, "size": size, "max_axis_m": max(size)}


def _uv_stats(uvs: list[tuple[float, float]], triangle_uvs, epsilon: float) -> dict:
    used = []
    for trip in triangle_uvs:
        for idx in trip:
            if idx is not None and 0 <= idx < len(uvs):
                used.append(uvs[idx])
    if not used:
        return {
            "present": False,
            "min": None,
            "max": None,
            "outside_0_1": 0,
            "count": 0,
        }
    us, vs = zip(*used)
    outside = sum(1 for u, v in used if u < -epsilon or u > 1 + epsilon or v < -epsilon or v > 1 + epsilon)
    return {
        "present": True,
        "min": [min(us), min(vs)],
        "max": [max(us), max(vs)],
        "outside_0_1": outside,
        "count": len(used),
    }


def _boundary_loops(triangles: list[tuple[int, int, int]]) -> dict:
    edges: dict[tuple[int, int], int] = defaultdict(int)
    for a, b, c in triangles:
        for u, v in ((a, b), (b, c), (c, a)):
            key = (u, v) if u < v else (v, u)
            edges[key] += 1
    boundary = [e for e, n in edges.items() if n == 1]
    # Build adjacency of boundary vertices and count cycles.
    adj: dict[int, list[int]] = defaultdict(list)
    for u, v in boundary:
        adj[u].append(v)
        adj[v].append(u)
    seen = set()
    loops = 0
    open_chains = 0
    for start in adj:
        if start in seen:
            continue
        # walk
        stack = [start]
        component = []
        while stack:
            x = stack.pop()
            if x in seen:
                continue
            seen.add(x)
            component.append(x)
            stack.extend(adj[x])
        odd = sum(1 for v in component if len(adj[v]) != 2)
        if odd == 0 and component:
            loops += 1
        else:
            open_chains += 1
    return {
        "boundary_edges": len(boundary),
        "boundary_loops": loops,
        "open_boundary_chains": open_chains,
        "watertight": len(boundary) == 0,
    }


def inspect_obj(path: Path, budgets: dict | None = None) -> dict:
    budgets = budgets or DEFAULT_BUDGETS
    mesh = parse_obj(path.read_text(encoding="utf-8", errors="replace"))
    tris = len(mesh["triangles"])
    extent = _extent(mesh["positions"])
    uv = _uv_stats(mesh["uvs"], mesh["triangle_uvs"], float(budgets["uv_epsilon"]))
    holes = _boundary_loops(mesh["triangles"])
    lod_limits = budgets["lod_triangle_limits"]
    # Tightest (smallest) LOD budget that still fits this triangle count.
    fits = [(name, int(limit)) for name, limit in lod_limits.items() if tris <= int(limit)]
    if fits:
        suggested = min(fits, key=lambda item: item[1])[0]
        over_all = False
    else:
        suggested = None
        over_all = True
    flags = []
    if over_all:
        flags.append(f"triangle_count {tris} exceeds every proposed Orbit LOD limit {lod_limits}")
    if not uv["present"]:
        flags.append("no UVs on faces; cannot check UV bounds or ready a textured HDRP Lit material")
    elif uv["outside_0_1"]:
        flags.append(f"{uv['outside_0_1']} face-used UV vertices sit outside 0..1")
    if extent["max_axis_m"] < float(budgets["extent_min_m"]):
        flags.append(f"max extent {extent['max_axis_m']:.4f} m is under {budgets['extent_min_m']} m (possible millimetre/centimetre scale)")
    if extent["max_axis_m"] > float(budgets["extent_max_m"]):
        flags.append(f"max extent {extent['max_axis_m']:.4f} m is over {budgets['extent_max_m']} m (possible 100x scale or a terrain chunk — check units)")
    if holes["boundary_loops"] > int(budgets["boundary_loops_warn_above"]) or holes["open_boundary_chains"]:
        flags.append(
            f"open mesh: {holes['boundary_edges']} boundary edges, "
            f"{holes['boundary_loops']} loops, {holes['open_boundary_chains']} open chains"
        )
    return {
        "path": str(path),
        "vertex_count": len(mesh["positions"]),
        "triangle_count": tris,
        "suggested_lod": suggested,
        "over_all_lod_budgets": over_all,
        "extent": extent,
        "uvs": uv,
        "holes": holes,
        "flags": flags,
        "ok": not flags,
        "budgets_honesty": budgets.get("honesty"),
    }


def main(argv: list[str] | None = None) -> int:
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("obj", nargs="+", type=Path, help="OBJ files to inspect.")
    p.add_argument("--budgets", type=Path, default=HERE / "budgets.json")
    p.add_argument("--json", action="store_true", help="Print JSON instead of a table.")
    args = p.parse_args(argv)
    budgets = json.loads(args.budgets.read_text(encoding="utf-8"))
    reports = [inspect_obj(path, budgets) for path in args.obj]
    if args.json:
        print(json.dumps(reports, indent=2))
    else:
        for r in reports:
            status = "OK" if r["ok"] else "FLAGGED"
            print(f"{status}  tris={r['triangle_count']}  lod={r['suggested_lod']}  extent={r['extent']['max_axis_m']:.3f}m  {r['path']}")
            for flag in r["flags"]:
                print(f"  - {flag}")
    return 0 if all(r["ok"] for r in reports) else 1


if __name__ == "__main__":
    sys.exit(main())
