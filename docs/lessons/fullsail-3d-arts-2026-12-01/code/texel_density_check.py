#!/usr/bin/env python3
"""Estimate texel density (pixels per world unit) from an OBJ and a texture size.

For each triangle with UVs:
    density = texture_edge_px * sqrt(uv_area) / sqrt(world_area)

That is the usual px-per-world-unit figure used to keep a car body, wheels,
and nearby props consistent. World units are whatever the OBJ was exported
in (Unity/Unreal commonly use 1 unit = 1 meter — that is an assumption here,
not a measurement of The Orbit).

Flags:
  - missing UVs
  - zero UV area (collapsed island)
  - no usemtl / no mtllib (untextured)
  - map_Kd in the MTL that is missing on disk
  - mean density outside --min-px and --max-px

NOT_RUN in Unity, Blender, Substance, or Maya.

Example:
  python3 texel_density_check.py mesh.obj --texture-px 2048 --min-px 256 --max-px 1024
"""
from __future__ import annotations

import argparse
import json
import math
import sys
from pathlib import Path

_CODE = Path(__file__).resolve().parent
if str(_CODE) not in sys.path:
    sys.path.insert(0, str(_CODE))

from obj_mesh import load_obj  # noqa: E402


def parse_mtl_maps(mtl_path: Path) -> dict[str, list[str]]:
    """Return {material_name: [map file names]} for map_Kd / map_Ks / norm."""
    maps: dict[str, list[str]] = {}
    if not mtl_path.is_file():
        return maps
    current = None
    for raw in mtl_path.read_text(encoding="utf-8", errors="replace").splitlines():
        bits = raw.split()
        if not bits:
            continue
        if bits[0] == "newmtl" and len(bits) >= 2:
            current = " ".join(bits[1:])
            maps.setdefault(current, [])
        elif bits[0] in {"map_Kd", "map_Ks", "map_Bump", "bump", "norm", "map_ns"} and current:
            maps[current].append(bits[-1])
    return maps


def triangle_density(world_area: float, uv_area: float, texture_px: int) -> float | None:
    if world_area <= 0 or uv_area <= 0 or texture_px <= 0:
        return None
    return (texture_px * math.sqrt(uv_area)) / math.sqrt(world_area)


def inspect(path: Path, texture_px: int, min_px: float, max_px: float) -> dict:
    mesh = load_obj(path)
    densities = []
    zero_uv = 0
    missing_uv = 0
    for tri in mesh.triangles:
        ua = tri.uv_area()
        wa = tri.world_area()
        if not tri.has_uvs():
            missing_uv += 1
            continue
        if ua is None or ua <= 0:
            zero_uv += 1
            continue
        d = triangle_density(wa, ua, texture_px)
        if d is not None:
            densities.append(d)

    mtl_issues = []
    maps_found = {}
    for lib in mesh.mtllibs:
        mtl_path = (path.parent / lib)
        if not mtl_path.is_file():
            mtl_issues.append({"mtllib": lib, "error": "mtllib_missing"})
            continue
        parsed = parse_mtl_maps(mtl_path)
        maps_found.update(parsed)
        for mat, files in parsed.items():
            if not files:
                mtl_issues.append({"material": mat, "error": "no_map_in_mtl"})
                continue
            for fn in files:
                if not (path.parent / fn).is_file() and not Path(fn).is_file():
                    mtl_issues.append({"material": mat, "map": fn, "error": "map_file_missing"})

    mean = sum(densities) / len(densities) if densities else None
    flags = []
    if missing_uv:
        flags.append("missing_uvs")
    if zero_uv:
        flags.append("zero_uv_area")
    if not mesh.materials_used:
        flags.append("no_materials")
    if mtl_issues:
        flags.append("mtl_or_map_issues")
    if mean is not None and (mean < min_px or mean > max_px):
        flags.append("density_out_of_range")
    if not densities and mesh.triangle_count:
        flags.append("no_usable_uv_density")

    return {
        "path": str(path),
        "name": mesh.name,
        "triangle_count": mesh.triangle_count,
        "texture_px": texture_px,
        "sample_count": len(densities),
        "missing_uv_triangle_count": missing_uv,
        "zero_uv_area_triangle_count": zero_uv,
        "mean_px_per_world_unit": None if mean is None else round(mean, 3),
        "min_px_per_world_unit": None if not densities else round(min(densities), 3),
        "max_px_per_world_unit": None if not densities else round(max(densities), 3),
        "target_min_px": min_px,
        "target_max_px": max_px,
        "materials_used": sorted(mesh.materials_used),
        "mtllibs": mesh.mtllibs,
        "maps_found": maps_found,
        "mtl_issues": mtl_issues,
        "flags": flags,
    }


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("files", nargs="+", help="OBJ files")
    parser.add_argument("--texture-px", type=int, default=2048, help="Assumed square texture edge, in pixels")
    parser.add_argument("--min-px", type=float, default=256.0, help="Minimum mean px per world unit")
    parser.add_argument("--max-px", type=float, default=1024.0, help="Maximum mean px per world unit")
    args = parser.parse_args(argv)
    reports = []
    for f in args.files:
        p = Path(f)
        if not p.is_file():
            reports.append({"path": str(p), "error": "not_found", "flags": ["not_found"]})
            continue
        reports.append(inspect(p, args.texture_px, args.min_px, args.max_px))
    payload = {
        "tool": "texel_density_check",
        "texture_px": args.texture_px,
        "reports": reports,
        "flagged_count": sum(1 for r in reports if r.get("flags")),
        "honesty": (
            "NOT_RUN in Unity/Blender/Substance/Maya. "
            "World units are the OBJ's export units; 1 unit = 1 meter is an assumption, not an Orbit measurement."
        ),
    }
    print(json.dumps(payload, indent=2))
    return 1 if payload["flagged_count"] else 0


if __name__ == "__main__":
    sys.exit(main())
