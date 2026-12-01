#!/usr/bin/env python3
"""Report triangle budgets, open edges, missing UVs, and material slots for OBJ meshes.

Intended as a free pre-import check for game assets (car body, wheels, props,
high-density dress meshes). Default budgets are *proposed* study values, not
measurements taken from The Orbit project in this pass.

NOT_RUN in Unity, Blender, or Maya. Run on exported OBJ files.

Example:
  python3 mesh_budget_check.py --budget 50000 path/to/mesh.obj
  python3 mesh_budget_check.py --budget 50000 --dir path/to/folder
"""
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

# Allow `python3 code/mesh_budget_check.py` from the packet root or code dir.
_CODE = Path(__file__).resolve().parent
if str(_CODE) not in sys.path:
    sys.path.insert(0, str(_CODE))

from obj_mesh import load_obj  # noqa: E402

# Proposed game-asset starting points for this study packet only.
# The 115000 figure is the published CAGE note on OrbitTubeDress pieces
# (7 pieces at ~115k triangles each, no LODs). It is not re-measured here.
DEFAULT_TRIANGLE_BUDGET = 20_000
ORBIT_TUBEDRESS_REPORTED_TRIANGLES = 115_000


def inspect(path: Path, budget: int) -> dict:
    mesh = load_obj(path)
    size = mesh.bbox_size()
    over = mesh.triangle_count > budget
    report = {
        "path": str(path),
        "name": mesh.name,
        "triangle_count": mesh.triangle_count,
        "vertex_count": mesh.vertex_count,
        "budget": budget,
        "over_budget": over,
        "budget_ratio": round(mesh.triangle_count / budget, 4) if budget else None,
        "open_edge_count": mesh.open_edge_count(),
        "nonmanifold_edge_count": mesh.nonmanifold_edge_count(),
        "missing_uv_triangle_count": mesh.missing_uv_triangle_count(),
        "materials_used": sorted(mesh.materials_used),
        "mtllibs": mesh.mtllibs,
        "untextured": (not mesh.materials_used) or mesh.missing_uv_triangle_count() == mesh.triangle_count,
        "bbox_size": list(size) if size else None,
        "object_names": sorted(mesh.object_names),
        "flags": [],
    }
    if over:
        report["flags"].append("over_budget")
    if mesh.triangle_count >= ORBIT_TUBEDRESS_REPORTED_TRIANGLES:
        report["flags"].append("at_or_above_reported_orbit_tubedress_115k")
    if mesh.missing_uv_triangle_count():
        report["flags"].append("missing_uvs")
    if report["untextured"]:
        report["flags"].append("untextured_or_no_materials")
    if mesh.open_edge_count():
        report["flags"].append("open_edges")
    if mesh.nonmanifold_edge_count():
        report["flags"].append("nonmanifold_edges")
    return report


def collect_paths(files: list[str], directory: str | None) -> list[Path]:
    paths: list[Path] = []
    for f in files:
        paths.append(Path(f))
    if directory:
        paths.extend(sorted(Path(directory).glob("*.obj")))
    # unique, keep order
    seen = set()
    out = []
    for p in paths:
        key = p.resolve() if p.exists() else p
        if key in seen:
            continue
        seen.add(key)
        out.append(p)
    return out


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("files", nargs="*", help="OBJ files to inspect")
    parser.add_argument("--dir", dest="directory", help="Folder of .obj files")
    parser.add_argument("--budget", type=int, default=DEFAULT_TRIANGLE_BUDGET,
                        help=f"Triangle budget per mesh (default {DEFAULT_TRIANGLE_BUDGET})")
    parser.add_argument("--json", action="store_true", help="Print JSON only")
    args = parser.parse_args(argv)
    paths = collect_paths(args.files, args.directory)
    if not paths:
        print("No OBJ files given. Pass paths or --dir.", file=sys.stderr)
        return 2
    reports = []
    errors = 0
    for p in paths:
        if not p.is_file():
            reports.append({"path": str(p), "error": "not_found"})
            errors += 1
            continue
        reports.append(inspect(p, args.budget))
    payload = {
        "tool": "mesh_budget_check",
        "budget": args.budget,
        "mesh_count": len(reports),
        "over_budget_count": sum(1 for r in reports if r.get("over_budget")),
        "reports": reports,
        "honesty": "NOT_RUN in Unity/Blender/Maya. Proposed budgets only.",
    }
    print(json.dumps(payload, indent=2))
    return 1 if errors or payload["over_budget_count"] else 0


if __name__ == "__main__":
    sys.exit(main())
