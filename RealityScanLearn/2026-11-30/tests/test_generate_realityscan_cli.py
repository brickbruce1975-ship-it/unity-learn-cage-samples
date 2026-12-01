#!/usr/bin/env python3
"""Box tests for the RealityScan CLI generator. Does not run RealityScan."""
import json
import re
import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "code"))

import generate_realityscan_cli as gen  # noqa: E402

CITATIONS = json.loads((ROOT / "code" / "command_citations.json").read_text(encoding="utf-8"))
CMD_RE = re.compile(r"^-([A-Za-z][A-Za-z0-9]*)\b", re.M)


class GenerateCliTests(unittest.TestCase):
    def _generate(self, **overrides):
        tmp = Path(tempfile.mkdtemp(prefix="rscli-"))
        args = dict(
            images=r"C:\Scans\OrbitProp\Images",
            output=str(tmp),
            name="orbit_prop",
            quality="normal",
            lods="40000,12000,4000,1200",
            formats="fbx,obj",
            export_params=r"C:\Scans\export.xml",
            headless=True,
            include_subdirs=True,
            exe=gen.DEFAULT_EXE_WIN,
        )
        args.update(overrides)
        argv = [
            "--images", args["images"],
            "--output", args["output"],
            "--name", args["name"],
            "--quality", args["quality"],
            "--lods", args["lods"],
            "--formats", args["formats"],
            "--export-params", args["export_params"],
            "--exe", args["exe"],
        ]
        if args.get("headless"):
            argv.append("--headless")
        if args.get("include_subdirs"):
            argv.append("--include-subdirs")
        parsed = gen.parse_args(argv)
        files = gen.generate(parsed)
        rscmd = files["rscmd"].read_text(encoding="utf-8")
        return tmp, files, rscmd

    def test_only_documented_commands_are_emitted(self):
        _, _, rscmd = self._generate()
        cmds = CMD_RE.findall(rscmd)
        self.assertTrue(cmds)
        unknown = [c for c in cmds if c not in CITATIONS["commands"]]
        self.assertEqual(unknown, [], f"undocumented commands: {unknown}")

    def test_core_pipeline_matches_official_examples(self):
        _, _, rscmd = self._generate()
        # installation-linux and model-tools examples
        for cmd in [
            "headless", "newScene", "addFolder", "align",
            "selectMaximalComponent", "setReconstructionRegionAuto",
            "calculateNormalModel", "simplify", "calculateTexture",
            "exportSelectedModel", "save", "quit",
        ]:
            self.assertIn(f"-{cmd}", rscmd)

    def test_each_emitted_command_has_a_doc_citation(self):
        _, _, rscmd = self._generate()
        cmds = CMD_RE.findall(rscmd)
        for cmd in set(cmds):
            self.assertIn(f"DOC {cmd}:", rscmd)
            self.assertIn(CITATIONS["commands"][cmd]["url"], rscmd)

    def test_lod_triangle_targets_and_formats(self):
        _, files, rscmd = self._generate()
        for count in (40000, 12000, 4000, 1200):
            self.assertIn(f"-simplify {count}", rscmd)
        self.assertIn(".fbx", rscmd)
        self.assertIn(".obj", rscmd)
        self.assertIn("export.xml", rscmd)
        # four LODs times two formats
        exports = [line for line in rscmd.splitlines() if line.startswith("-exportSelectedModel")]
        self.assertEqual(len(exports), 8)

    def test_set_include_subdirs_is_documented_form(self):
        _, _, rscmd = self._generate()
        self.assertIn('-set "appIncSubdirs=true"', rscmd)

    def test_quality_switches_reconstruction_command(self):
        _, _, preview = self._generate(quality="preview", headless=False)
        self.assertIn("-calculatePreviewModel", preview)
        self.assertNotIn("-calculateNormalModel", preview)
        _, _, high = self._generate(quality="high", headless=False)
        self.assertIn("-calculateHighModel", high)

    def test_wrappers_call_execrscmd(self):
        _, files, _ = self._generate()
        bat = files["bat"].read_text(encoding="utf-8")
        ps1 = files["ps1"].read_text(encoding="utf-8")
        sh = files["sh"].read_text(encoding="utf-8")
        self.assertIn("-execRSCMD", bat)
        self.assertIn("-execRSCMD", ps1)
        self.assertIn("-execRSCMD", sh)
        self.assertIn("RealityScan.exe", bat)
        self.assertIn("realityscan-cli", sh)

    def test_model_name_inference_is_labelled(self):
        _, _, rscmd = self._generate()
        self.assertIn("INFERRED", rscmd)
        self.assertIn('-selectModel "Model 2"', rscmd)
        self.assertIn('-selectModel "Model 3"', rscmd)

    def test_refuses_undocumented_export_format(self):
        with self.assertRaises(SystemExit):
            gen.parse_args([
                "--images", "C:\\in",
                "--output", "C:\\out",
                "--formats", "usd",
            ])

    def test_not_run_disclaimer_present(self):
        _, files, rscmd = self._generate()
        self.assertIn("NOT_RUN", rscmd)
        self.assertIn("NOT_RUN", files["bat"].read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
