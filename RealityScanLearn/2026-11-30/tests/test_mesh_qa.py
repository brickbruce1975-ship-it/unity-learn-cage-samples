#!/usr/bin/env python3
"""Box tests for the pure-Python OBJ mesh QA checker."""
import sys
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "code"))

import mesh_qa  # noqa: E402

FIX = ROOT / "tests" / "fixtures"


class MeshQaTests(unittest.TestCase):
    def test_good_unit_cube_is_ok(self):
        report = mesh_qa.inspect_obj(FIX / "good_unit_cube.obj")
        self.assertEqual(report["triangle_count"], 12)
        self.assertTrue(report["holes"]["watertight"])
        self.assertAlmostEqual(report["extent"]["max_axis_m"], 1.0)
        self.assertEqual(report["uvs"]["outside_0_1"], 0)
        self.assertEqual(report["suggested_lod"], "LOD3")
        self.assertTrue(report["ok"], report["flags"])

    def test_open_plane_flags_holes(self):
        report = mesh_qa.inspect_obj(FIX / "open_plane.obj")
        self.assertFalse(report["holes"]["watertight"])
        self.assertGreater(report["holes"]["boundary_edges"], 0)
        self.assertFalse(report["ok"])
        self.assertTrue(any("open mesh" in f for f in report["flags"]))

    def test_bad_uvs_flagged(self):
        report = mesh_qa.inspect_obj(FIX / "bad_uvs.obj")
        self.assertGreater(report["uvs"]["outside_0_1"], 0)
        self.assertTrue(any("UV" in f for f in report["flags"]))

    def test_wrong_scale_flagged(self):
        report = mesh_qa.inspect_obj(FIX / "wrong_scale.obj")
        self.assertAlmostEqual(report["extent"]["max_axis_m"], 1000.0)
        self.assertTrue(any("over" in f and "50.0" in f for f in report["flags"]))

    def test_tiny_scale_flagged(self):
        report = mesh_qa.inspect_obj(FIX / "tiny_scale.obj")
        self.assertLess(report["extent"]["max_axis_m"], 0.05)
        self.assertTrue(any("under" in f for f in report["flags"]))

    def test_overbudget_grid_exceeds_all_lods(self):
        report = mesh_qa.inspect_obj(FIX / "overbudget_grid.obj")
        self.assertEqual(report["triangle_count"], 45000)
        self.assertTrue(report["over_all_lod_budgets"])
        self.assertIsNone(report["suggested_lod"])
        self.assertTrue(any("triangle_count" in f for f in report["flags"]))

    def test_cli_json_and_exit_codes(self):
        rc_ok = mesh_qa.main(["--json", str(FIX / "good_unit_cube.obj")])
        self.assertEqual(rc_ok, 0)
        rc_bad = mesh_qa.main(["--json", str(FIX / "open_plane.obj")])
        self.assertEqual(rc_bad, 1)


if __name__ == "__main__":
    unittest.main()
