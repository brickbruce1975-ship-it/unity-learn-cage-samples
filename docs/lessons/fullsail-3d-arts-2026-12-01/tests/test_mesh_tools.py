#!/usr/bin/env python3
"""Box tests for the Full Sail 3-D Arts mesh / LOD / texel tools.

These run against synthetic OBJ fixtures. They are not tests in Unity, Blender,
Maya, or Substance, and they do not read The Orbit project.
"""
from __future__ import annotations

import json
import subprocess
import sys
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
CODE = ROOT / "code"
FIXTURES = Path(__file__).resolve().parent / "fixtures"
sys.path.insert(0, str(CODE))

from obj_mesh import load_obj  # noqa: E402
from lod_ladder import cluster_decimate, split_lod_name, check_dir  # noqa: E402
from mesh_budget_check import inspect as budget_inspect  # noqa: E402
from texel_density_check import inspect as texel_inspect, triangle_density  # noqa: E402


def _ensure_fixtures() -> None:
    gen = Path(__file__).resolve().parent / "make_fixtures.py"
    subprocess.check_call([sys.executable, str(gen)])


class ObjParserTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        _ensure_fixtures()

    def test_unit_cube_has_12_tris_and_uvs(self):
        mesh = load_obj(FIXTURES / "unit_cube" / "unit_cube.obj")
        self.assertEqual(mesh.triangle_count, 12)
        self.assertEqual(mesh.missing_uv_triangle_count(), 0)
        self.assertIn("CarPaint", mesh.materials_used)
        self.assertEqual(mesh.open_edge_count(), 0)
        size = mesh.bbox_size()
        self.assertIsNotNone(size)
        self.assertAlmostEqual(size[0], 1.0, places=5)

    def test_open_plane_has_boundary_and_no_uvs(self):
        mesh = load_obj(FIXTURES / "open_plane.obj")
        self.assertEqual(mesh.triangle_count, 2)
        self.assertEqual(mesh.missing_uv_triangle_count(), 2)
        self.assertGreaterEqual(mesh.open_edge_count(), 4)


class BudgetTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        _ensure_fixtures()

    def test_cube_under_budget(self):
        r = budget_inspect(FIXTURES / "unit_cube" / "unit_cube.obj", budget=100)
        self.assertFalse(r["over_budget"])
        self.assertEqual(r["triangle_count"], 12)

    def test_grid_over_budget(self):
        r = budget_inspect(FIXTURES / "overbudget_grid.obj", budget=500)
        self.assertEqual(r["triangle_count"], 40 * 40 * 2)
        self.assertTrue(r["over_budget"])
        self.assertIn("over_budget", r["flags"])

    def test_untextured_flag_on_open_plane(self):
        r = budget_inspect(FIXTURES / "open_plane.obj", budget=100)
        self.assertIn("untextured_or_no_materials", r["flags"])
        self.assertIn("missing_uvs", r["flags"])

    def test_cli_json_exit(self):
        proc = subprocess.run(
            [sys.executable, str(CODE / "mesh_budget_check.py"),
             "--budget", "500", str(FIXTURES / "overbudget_grid.obj")],
            capture_output=True, text=True, check=False,
        )
        self.assertEqual(proc.returncode, 1)
        payload = json.loads(proc.stdout)
        self.assertEqual(payload["over_budget_count"], 1)


class LodTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        _ensure_fixtures()

    def test_split_names(self):
        self.assertEqual(split_lod_name("TubeDress_LOD0"), ("TubeDress", 0))
        self.assertEqual(split_lod_name("TubeDress_LOD2"), ("TubeDress", 2))
        self.assertEqual(split_lod_name("Wheel"), ("Wheel", None))

    def test_cluster_reduces_triangles(self):
        mesh = load_obj(FIXTURES / "overbudget_grid.obj")
        verts, faces, stats = cluster_decimate(mesh, grid=8)
        self.assertGreater(stats["input_triangles"], 0)
        self.assertLess(stats["output_triangles"], stats["input_triangles"])
        self.assertGreater(stats["output_triangles"], 0)
        self.assertEqual(len(faces), stats["output_triangles"])
        self.assertEqual(len(verts), stats["output_vertices"])

    def test_check_flags_missing_lod_on_high_budget(self):
        # overbudget_grid.obj has no LOD suffixes and is well over 500 tris
        folder = FIXTURES
        payload = check_dir(folder, high_budget=500, lod1_ratio=0.5, lod2_ratio=0.25)
        flagged = [L for L in payload["ladders"] if "missing_lod1_over_high_budget" in L["flags"]]
        self.assertTrue(flagged, msg=payload)

    def test_build_and_check_ladder(self):
        src = FIXTURES / "ladder" / "TubeDress_LOD0.obj"
        out1 = FIXTURES / "ladder" / "TubeDress_LOD1.obj"
        out2 = FIXTURES / "ladder" / "TubeDress_LOD2.obj"
        subprocess.check_call([sys.executable, str(CODE / "lod_ladder.py"),
                               "build", str(src), "--out", str(out1), "--grid", "12"])
        subprocess.check_call([sys.executable, str(CODE / "lod_ladder.py"),
                               "build", str(src), "--out", str(out2), "--grid", "6"])
        payload = check_dir(FIXTURES / "ladder", high_budget=500, lod1_ratio=0.95, lod2_ratio=0.95)
        tube = next(L for L in payload["ladders"] if L["base"] == "TubeDress")
        self.assertTrue(tube["has_lod1"])
        self.assertTrue(tube["has_lod2"])
        self.assertLess(tube["ratios"]["lod1_over_lod0"], 1.0)
        self.assertLess(tube["ratios"]["lod2_over_lod0"], tube["ratios"]["lod1_over_lod0"])


class TexelTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        _ensure_fixtures()

    def test_formula_unit_square(self):
        # world area 1, uv area 1, 2048 px -> density 2048
        self.assertAlmostEqual(triangle_density(1.0, 1.0, 2048), 2048.0)

    def test_unit_cube_mean_near_texture_px(self):
        r = texel_inspect(FIXTURES / "unit_cube" / "unit_cube.obj", texture_px=2048, min_px=1024, max_px=4096)
        self.assertIsNotNone(r["mean_px_per_world_unit"])
        self.assertAlmostEqual(r["mean_px_per_world_unit"], 2048.0, delta=1.0)
        self.assertNotIn("density_out_of_range", r["flags"])
        self.assertNotIn("missing_uvs", r["flags"])

    def test_missing_uvs_and_no_material(self):
        r = texel_inspect(FIXTURES / "open_plane.obj", texture_px=2048, min_px=256, max_px=1024)
        self.assertIn("missing_uvs", r["flags"])
        self.assertIn("no_materials", r["flags"])
        self.assertIn("no_usable_uv_density", r["flags"])

    def test_tiny_island_out_of_range(self):
        r = texel_inspect(FIXTURES / "tiny_uv_island.obj", texture_px=2048, min_px=256, max_px=1024)
        self.assertIn("density_out_of_range", r["flags"])
        self.assertLess(r["mean_px_per_world_unit"], 256)

    def test_collapsed_uv_and_missing_mtl(self):
        r = texel_inspect(FIXTURES / "collapsed_uv.obj", texture_px=2048, min_px=256, max_px=1024)
        self.assertIn("zero_uv_area", r["flags"])
        self.assertIn("mtl_or_map_issues", r["flags"])

    def test_cli_runs(self):
        proc = subprocess.run(
            [sys.executable, str(CODE / "texel_density_check.py"),
             str(FIXTURES / "unit_cube" / "unit_cube.obj"),
             "--texture-px", "2048", "--min-px", "1024", "--max-px", "4096"],
            capture_output=True, text=True, check=False,
        )
        self.assertEqual(proc.returncode, 0, proc.stdout + proc.stderr)
        payload = json.loads(proc.stdout)
        self.assertEqual(payload["flagged_count"], 0)


if __name__ == "__main__":
    unittest.main()
