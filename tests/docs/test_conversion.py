import re
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "doc"))
from convert_to_markdown import convert_api, convert_guide


class DocumentationConversionTests(unittest.TestCase):
    def test_api_example_lines_are_one_markdown_code_block(self):
        source_text = """/*AIDE Exemple
Description de l'exemple.
\\exemple
J=*(1)
GOTOPRINT()
GOTO Affiche 1
*/
"""
        with tempfile.TemporaryDirectory() as temporary_directory:
            source = Path(temporary_directory) / "module.cpp"
            source.write_text(source_text, encoding="utf-8")
            markdown = convert_api([source])

        blocks = re.findall(r"(?ms)^```gotopp\s*\n(.*?)^```\s*$", markdown)
        self.assertEqual(["J=*(1)\nGOTOPRINT()\nGOTO Affiche 1\n"], blocks)

    def test_text_fence_is_not_treated_as_gotopp_source(self):
        markdown = convert_guide("#texte\nSyntaxe : gpp source\ntexte#\n", "Test")
        self.assertIn("```text\nSyntaxe : gpp source\n```", markdown)
        self.assertNotIn("```gotopp", markdown)


if __name__ == "__main__":
    unittest.main()
