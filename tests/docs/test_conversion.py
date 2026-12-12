import re
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[2] / "doc"))
from convert_to_markdown import convert_api, convert_guide, generate_api_docs, generate_grammar_pages, generate_language_reference, generate_type_reference, split_markdown_categories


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

    def test_api_reference_is_split_into_module_and_function_pages(self):
        source_text = """/*AIDE PREMIERE
Une fonction de test.
\\module exemple
*/
/*AIDE DEUXIEME
Une autre fonction.
\\module exemple
*/
"""
        with tempfile.TemporaryDirectory() as temporary_directory:
            temporary = Path(temporary_directory)
            source = temporary / "functions.cs"
            source.write_text(source_text, encoding="utf-8")
            standard_source = temporary / "StandardFunctions.cs"
            standard_source.write_text("/*AIDE INTEGREE\nFonction toujours chargée.\n*/\n", encoding="utf-8")
            generate_api_docs([source, standard_source], temporary / "markdown")

            reference = temporary / "markdown" / "reference"
            self.assertTrue((reference / "index.md").is_file())
            integrated_index = (reference / "modules" / "module-integre" / "index.md").read_text(encoding="utf-8")
            self.assertIn("[Fonctions intégrées](fonctions-integrees/index.md)", integrated_index)
            self.assertIn("[Variables prédéfinies](variables.md)", integrated_index)
            self.assertTrue((reference / "modules" / "module-integre" / "fonctions-integrees" / "integree.md").is_file())
            modules_index = (reference / "modules" / "index.md").read_text(encoding="utf-8")
            self.assertIn("[Module intégré](module-integre/index.md)", modules_index)
            self.assertIn("[exemple](exemple/index.md)", modules_index)
            module_index = (reference / "modules" / "exemple" / "index.md").read_text(encoding="utf-8")
            self.assertIn("[`PREMIERE`](premiere.md)", module_index)
            self.assertIn("[`DEUXIEME`](deuxieme.md)", module_index)
            self.assertIn("# `PREMIERE`", (reference / "modules" / "exemple" / "premiere.md").read_text(encoding="utf-8"))
            self.assertIn("# `DEUXIEME`", (reference / "modules" / "exemple" / "deuxieme.md").read_text(encoding="utf-8"))

    def test_language_reference_is_generated_from_markdown_categories(self):
        keywords = "# Mots-clefs\n\n## Divers\n\n### existe\n\nDétecte une valeur invalide.\n"
        operators = "# Opérateurs\n\n## Opérateurs logiques\n\n### et\n\nÉvalue les deux côtés si nécessaire.\n"
        self.assertEqual([("Divers", "### existe\n\nDétecte une valeur invalide.")], split_markdown_categories(keywords))

        with tempfile.TemporaryDirectory() as temporary_directory:
            temporary = Path(temporary_directory)
            keyword_file = temporary / "motsclefs.md"
            operator_file = temporary / "operateurs.md"
            keyword_file.write_text(keywords, encoding="utf-8")
            operator_file.write_text(operators, encoding="utf-8")
            generate_language_reference(temporary / "markdown", keyword_file, operator_file)

            reference = temporary / "markdown" / "reference"
            self.assertTrue((reference / "mots-clefs" / "divers.md").is_file())
            self.assertTrue((reference / "operateurs" / "operateurs-logiques.md").is_file())
            self.assertIn("### existe", (reference / "mots-clefs" / "divers.md").read_text(encoding="utf-8"))
            self.assertIn("Opérateurs logiques", (reference / "operateurs" / "index.md").read_text(encoding="utf-8"))
            self.assertIn("## Langage", (reference / "index.md").read_text(encoding="utf-8"))
            self.assertTrue((reference / "modules" / "module-integre" / "variables.md").is_file())

    def test_predefined_type_page_is_published_under_reference(self):
        with tempfile.TemporaryDirectory() as temporary_directory:
            temporary = Path(temporary_directory)
            source = temporary / "types.md"
            source.write_text("# Types prédéfinis\n\n| Type | CLR |\n| --- | --- |\n| `entier` | `System.Int32` |\n", encoding="utf-8")
            generate_type_reference(temporary / "markdown", source)
            published = (temporary / "markdown" / "reference" / "types.md").read_text(encoding="utf-8")
            self.assertIn("`entier`", published)

    def test_grammar_is_split_into_linked_subpages(self):
        source = Path(__file__).resolve().parents[2] / "doc" / "reference-source" / "grammaire.md"
        with tempfile.TemporaryDirectory() as temporary_directory:
            output = Path(temporary_directory) / "markdown"
            generate_grammar_pages(output, source)

            grammar = output / "grammaire"
            index = (grammar / "index.md").read_text(encoding="utf-8")
            self.assertIn("[Types](types/index.md)", index)
            self.assertIn("[Troupeaux](troupeaux/index.md)", index)
            self.assertTrue((grammar / "types" / "entiers.md").is_file())
            machine_page = (grammar / "troupeaux" / "machines-a-pingouins.md").read_text(encoding="utf-8")
            self.assertIn("Vérifier le type d'un pingouin avec GOTOZAP", machine_page)


if __name__ == "__main__":
    unittest.main()
