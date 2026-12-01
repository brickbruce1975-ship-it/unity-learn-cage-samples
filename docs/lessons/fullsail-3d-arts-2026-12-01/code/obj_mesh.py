"""Minimal Wavefront OBJ helpers for the Full Sail 3-D Arts free tool set.

No Blender, Maya, or Unity runtime is required. This is a pure-Python parser
for triangle/quad OBJ files used by the budget, LOD, and texel-density checks.
It has been unit-tested on synthetic fixtures on this box. It is NOT_RUN
against The Orbit project or in a DCC.
"""
from __future__ import annotations

import math
from dataclasses import dataclass, field
from pathlib import Path
from typing import Iterable


@dataclass
class Triangle:
    v0: tuple[float, float, float]
    v1: tuple[float, float, float]
    v2: tuple[float, float, float]
    uv0: tuple[float, float] | None = None
    uv1: tuple[float, float] | None = None
    uv2: tuple[float, float] | None = None
    material: str | None = None
    object_name: str = "default"

    def world_area(self) -> float:
        ax, ay, az = (self.v1[0] - self.v0[0], self.v1[1] - self.v0[1], self.v1[2] - self.v0[2])
        bx, by, bz = (self.v2[0] - self.v0[0], self.v2[1] - self.v0[1], self.v2[2] - self.v0[2])
        cx = ay * bz - az * by
        cy = az * bx - ax * bz
        cz = ax * by - ay * bx
        return 0.5 * math.sqrt(cx * cx + cy * cy + cz * cz)

    def uv_area(self) -> float | None:
        if self.uv0 is None or self.uv1 is None or self.uv2 is None:
            return None
        ax, ay = self.uv1[0] - self.uv0[0], self.uv1[1] - self.uv0[1]
        bx, by = self.uv2[0] - self.uv0[0], self.uv2[1] - self.uv0[1]
        return 0.5 * abs(ax * by - ay * bx)

    def has_uvs(self) -> bool:
        return self.uv0 is not None and self.uv1 is not None and self.uv2 is not None


@dataclass
class Mesh:
    path: Path
    name: str
    vertices: list[tuple[float, float, float]] = field(default_factory=list)
    uvs: list[tuple[float, float]] = field(default_factory=list)
    triangles: list[Triangle] = field(default_factory=list)
    materials_used: set[str] = field(default_factory=set)
    mtllibs: list[str] = field(default_factory=list)
    object_names: set[str] = field(default_factory=set)

    @property
    def triangle_count(self) -> int:
        return len(self.triangles)

    @property
    def vertex_count(self) -> int:
        return len(self.vertices)

    def bbox(self) -> tuple[tuple[float, float, float], tuple[float, float, float]] | None:
        if not self.vertices:
            return None
        xs, ys, zs = zip(*self.vertices)
        return (min(xs), min(ys), min(zs)), (max(xs), max(ys), max(zs))

    def bbox_size(self) -> tuple[float, float, float] | None:
        box = self.bbox()
        if box is None:
            return None
        (minx, miny, minz), (maxx, maxy, maxz) = box
        return (maxx - minx, maxy - miny, maxz - minz)

    def missing_uv_triangle_count(self) -> int:
        return sum(1 for t in self.triangles if not t.has_uvs())

    def open_edge_count(self) -> int:
        """Edges used by exactly one triangle (boundary / hole)."""
        counts: dict[tuple[tuple[float, float, float], tuple[float, float, float]], int] = {}
        for tri in self.triangles:
            for a, b in ((tri.v0, tri.v1), (tri.v1, tri.v2), (tri.v2, tri.v0)):
                key = (a, b) if a < b else (b, a)
                counts[key] = counts.get(key, 0) + 1
        return sum(1 for c in counts.values() if c == 1)

    def nonmanifold_edge_count(self) -> int:
        """Edges used by three or more triangles."""
        counts: dict[tuple[tuple[float, float, float], tuple[float, float, float]], int] = {}
        for tri in self.triangles:
            for a, b in ((tri.v0, tri.v1), (tri.v1, tri.v2), (tri.v2, tri.v0)):
                key = (a, b) if a < b else (b, a)
                counts[key] = counts.get(key, 0) + 1
        return sum(1 for c in counts.values() if c >= 3)


def _face_vert(token: str) -> tuple[int, int | None]:
    """Parse a v, v/vt, or v/vt/vn token into 1-based vertex and optional uv indices."""
    parts = token.split("/")
    v = int(parts[0])
    vt = int(parts[1]) if len(parts) > 1 and parts[1] else None
    return v, vt


def _resolve_index(idx: int, length: int) -> int:
    return idx - 1 if idx > 0 else length + idx


def load_obj(path: str | Path) -> Mesh:
    path = Path(path)
    mesh = Mesh(path=path, name=path.stem)
    current_object = path.stem
    current_material: str | None = None
    verts: list[tuple[float, float, float]] = []
    uvs: list[tuple[float, float]] = []

    with path.open("r", encoding="utf-8", errors="replace") as fh:
        for raw in fh:
            line = raw.strip()
            if not line or line.startswith("#"):
                continue
            bits = line.split()
            tag = bits[0]
            if tag == "v" and len(bits) >= 4:
                verts.append((float(bits[1]), float(bits[2]), float(bits[3])))
            elif tag == "vt" and len(bits) >= 3:
                uvs.append((float(bits[1]), float(bits[2])))
            elif tag in {"o", "g"} and len(bits) >= 2:
                current_object = " ".join(bits[1:])
                mesh.object_names.add(current_object)
            elif tag == "usemtl" and len(bits) >= 2:
                current_material = " ".join(bits[1:])
                mesh.materials_used.add(current_material)
            elif tag == "mtllib" and len(bits) >= 2:
                mesh.mtllibs.extend(bits[1:])
            elif tag == "f" and len(bits) >= 4:
                corners = [_face_vert(tok) for tok in bits[1:]]
                # Fan triangulation for triangles and quads (and n-gons).
                for i in range(1, len(corners) - 1):
                    trio = (corners[0], corners[i], corners[i + 1])
                    resolved_v = []
                    resolved_uv = []
                    ok = True
                    for v_idx, vt_idx in trio:
                        vi = _resolve_index(v_idx, len(verts))
                        if vi < 0 or vi >= len(verts):
                            ok = False
                            break
                        resolved_v.append(verts[vi])
                        if vt_idx is None:
                            resolved_uv.append(None)
                        else:
                            ti = _resolve_index(vt_idx, len(uvs))
                            if 0 <= ti < len(uvs):
                                resolved_uv.append(uvs[ti])
                            else:
                                resolved_uv.append(None)
                    if not ok:
                        continue
                    mesh.triangles.append(
                        Triangle(
                            v0=resolved_v[0],
                            v1=resolved_v[1],
                            v2=resolved_v[2],
                            uv0=resolved_uv[0],
                            uv1=resolved_uv[1],
                            uv2=resolved_uv[2],
                            material=current_material,
                            object_name=current_object,
                        )
                    )

    mesh.vertices = verts
    mesh.uvs = uvs
    if not mesh.object_names:
        mesh.object_names.add(current_object)
    return mesh


def write_obj(path: str | Path, vertices: Iterable[tuple[float, float, float]], triangles: Iterable[tuple[int, int, int]], name: str = "mesh") -> None:
    """Write a simple triangle OBJ. Triangle indices are 0-based into vertices."""
    path = Path(path)
    verts = list(vertices)
    faces = list(triangles)
    with path.open("w", encoding="utf-8") as fh:
        fh.write(f"# written by cage obj_mesh.py\no {name}\n")
        for x, y, z in verts:
            fh.write(f"v {x:.6f} {y:.6f} {z:.6f}\n")
        for a, b, c in faces:
            fh.write(f"f {a + 1} {b + 1} {c + 1}\n")
