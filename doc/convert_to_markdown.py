#!/usr/bin/env python3
"""Convert the historical GOTO++ documentation sources to UTF-8 Markdown."""

from pathlib import Path
import re

ROOT = Path(__file__).parent
SOURCE = ROOT / "src"
OUTPUT = ROOT / "markdown"


def read_legacy(path: Path) -> str:
    data = path.read_bytes()
    try:
        return data.decode("utf-8-sig")
    except UnicodeDecodeError:
        # A few untouched historical build inputs can still be Windows-1252.
        return data.decode("cp1252")


def inline(text: str) -> str:
    text = re.sub(r"\$([^$\n]+)\$", lambda m: f"`{m.group(1)}`", text)
    text = re.sub(r"£([^£\n]+)£", lambda m: f"`{m.group(1)}`", text)
    return text.strip()


def convert_guide(text: str, title: str) -> str:
    lines = text.replace("\r\n", "\n").replace("\r", "\n").split("\n")
    out = [f"# {title}", ""]
    i = 0
    section_count = 0
    while i < len(lines):
        line = lines[i]
        if line.startswith("$"):
            heading = line[1:].strip()
            if heading:
                section_count += 1
                out += [f"## {heading}", ""]
            i += 1
            continue
        if line in ("#titre", "#titre2"):
            depth = 2 if line == "#titre" else 3
            end = "titre#" if depth == 2 else "titre2#"
            i += 1
            heading = lines[i].strip() if i < len(lines) else ""
            i += 1
            if i < len(lines) and lines[i].strip() == end:
                i += 1
            out += [f"{'#' * depth} {heading}", ""]
            continue
        if line in ("#exemple", "#texte", "#table", "#liste"):
            kind = line[1:]
            end = {"exemple": "exemple#", "texte": "texte#", "table": "table#", "liste": "liste#"}[kind]
            i += 1
            block = []
            while i < len(lines) and lines[i].strip() != end:
                block.append(lines[i].rstrip())
                i += 1
            i += 1
            if kind == "exemple":
                out += ["```gotopp", *block, "```", ""]
            elif kind == "texte":
                out += ["```text", *block, "```", ""]
            elif kind == "liste":
                items = []
                for item in block:
                    item = item.strip()
                    if item:
                        if item.startswith("-"):
                            items.append("- " + item[1:].strip())
                        elif items:
                            items[-1] += " " + item
                        else:
                            items.append("- " + item)
                out += items + [""]
            else:
                try:
                    columns = int(block[0].strip())
                    cells = [cell.strip().replace("|", "\\|") for cell in block[1:]]
                    header = cells[:columns]
                    rows = [cells[j:j + columns] for j in range(columns, len(cells), columns)]
                    if len(header) == columns:
                        out += ["| " + " | ".join(header) + " |", "| " + " | ".join(["---"] * columns) + " |"]
                        out += ["| " + " | ".join(row) + " |" for row in rows if len(row) == columns]
                        out.append("")
                except (ValueError, IndexError):
                    out += ["```text", *block, "```", ""]
            continue
        if not line.strip() or line.strip() == "$":
            i += 1
            continue
        paragraph = []
        while i < len(lines) and lines[i].strip() and not lines[i].startswith(("$", "#titre", "#exemple", "#texte", "#table", "#liste")):
            paragraph.append(lines[i].strip())
            i += 1
        if paragraph:
            joined = inline(" ".join(paragraph))
            joined = re.sub(r"<p>(.*?)</p>", r"\1", joined)
            joined = re.sub(r'<a href="_codegpp\.html">(.*?)</a>', r"[\1](code-machine.md)", joined)
            out += [joined, ""]
    return "\n".join(out).rstrip() + "\n"


def convert_variables(text: str) -> str:
    out = ["# Variables prédéfinies", ""]
    for entry in re.findall(r"/\*AIDE\s*(.*?)\*/", text, re.S):
        lines = [line.rstrip() for line in entry.strip().splitlines()]
        if not lines:
            continue
        name = lines[0].strip()
        category = ""
        description = []
        target = None
        for line in lines[1:]:
            if line.strip() == "$CATEG":
                target = "category"
            elif line.strip() == "$DESC":
                target = "description"
            elif target == "category":
                category = line.strip()
            elif target == "description":
                description.append(line.strip())
        out += [f"## `{name}`", ""]
        if category:
            out += [f"**Catégorie :** {category}", ""]
        if description:
            out += [inline(" ".join(description)), ""]
    return "\n".join(out).rstrip() + "\n"


def convert_assembly(text: str) -> str:
    out = ["# Instructions du code machine", ""]
    current = None
    fields = {}
    def flush():
        if current is None:
            return
        out.append(f"## `{current}`")
        out.append("")
        if fields.get("pile"):
            out.append(f"**Pile :** `{fields['pile']}`")
            out.append("")
        if fields.get("desc"):
            out.append(fields["desc"].strip())
            out.append("")
    for line in text.splitlines():
        if line.startswith("$"):
            flush()
            current = line[1:].strip() or None
            fields = {}
        elif "=" in line:
            key, value = line.split("=", 1)
            if key in ("pile", "desc"):
                fields[key] = (fields.get(key, "") + " " + value).strip()
    flush()
    return "\n".join(out).rstrip() + "\n"


def convert_cli() -> str:
    return """# Interpréteur GOTO++ en ligne de commande

L’interpréteur actuel est fourni par GotoSharp. Depuis la racine du dépôt, les scripts `gotosharp.ps1`, `gotosharp.cmd` et `gotosharp.sh` le lancent avec `dotnet run`. Ils peuvent être appelés depuis n’importe quel répertoire.

## Utilisation

```text
gotosharp [projet.yml | programme.gpp] [arguments...]
```

- Sans argument, l’interpréteur cherche `majeur.yml` dans le répertoire courant.
- Avec un fichier `.yml` ou `.yaml`, il charge ce projet. Son `point_entree` est relatif au dossier du fichier YAML. Les arguments suivants sont transmis au programme GOTO++.
- Avec un fichier `.gpp`, il compile et exécute directement ce programme. Les arguments suivants lui sont transmis.

Le niveau gourou et la version du langage se configurent dans le fichier projet. Consultez [Projets GOTO++](projets.md) pour le format et les valeurs par défaut.

## Exemples

Depuis un dossier contenant `majeur.yml` :

```powershell
& C:\\chemin\\vers\\gotopp\\gotosharp.ps1
```

Pour lancer un projet explicite avec deux arguments :

```powershell
& C:\\chemin\\vers\\gotopp\\gotosharp.ps1 .\\jeu\\majeur.yml joueur1 joueur2
```

Pour lancer directement un programme :

```powershell
& C:\\chemin\\vers\\gotopp\\gotosharp.ps1 .\\hello.gpp
```

Les erreurs de chargement, de compilation ou d’exécution sont écrites sur la sortie d’erreur et donnent un code de sortie non nul.
"""


def convert_api(paths: list[Path], title: str = "Référence des fonctions et modules natifs", intro: str = "Référence générée depuis les blocs d’aide du code actuellement supporté.") -> str:
    out = [f"# {title}", "", intro, ""]
    for path in paths:
        source = read_legacy(path)
        for entry in re.findall(r"/\*AIDE(.*?)\*/", source, re.S):
            lines = [line.rstrip() for line in entry.strip().splitlines()]
            if not lines:
                continue
            name = lines[0].strip()
            intro = []
            tags: dict[str, list[str]] = {}
            active = "intro"
            for line in lines[1:]:
                directive = re.match(r"^\\(\w+)(?:\s+(.*))?$", line.strip())
                if directive:
                    active = directive.group(1).lower()
                    tags.setdefault(active, [])
                    if directive.group(2):
                        tags[active].append(directive.group(2).strip())
                elif active == "intro":
                    intro.append(line.strip())
                else:
                    tags.setdefault(active, []).append(line.strip())
            out += [f"## `{name}`", ""]
            summary = " ".join(part for part in intro if part)
            if summary:
                out += [inline(summary), ""]
            for param in tags.get("param", []):
                match = re.match(r"(\w+)\s+(\w+)\s*(.*)", param)
                if match:
                    pname, ptype, description = match.groups()
                    out.append(f"- **{pname}** (`{ptype}`) : {inline(description)}")
            if tags.get("param"):
                out.append("")
            if tags.get("retour"):
                out += ["**Retour :** " + inline(" ".join(tags["retour"])), ""]
            if tags.get("desc"):
                out += [inline(" ".join(tags["desc"])), ""]
            if tags.get("module"):
                out += [f"**Module :** `{inline(' '.join(tags['module']))}`", ""]
            example = "\n".join(tags.get("exemple", []))
            if example.strip():
                out.append("```gotopp")
                out.extend(example.splitlines())
                out += ["```", ""]
    return "\n".join(out).rstrip() + "\n"


def main() -> None:
    OUTPUT.mkdir(exist_ok=True)
    guides = {
        "grammaire": "Grammaire et langage",
        "utilisation": "Utilisation",
        "motsclefs": "Mots-clefs",
        "operateurs": "Opérateurs",
        "technique": "Informations techniques",
    }
    for filename, title in guides.items():
        (OUTPUT / f"{filename}.md").write_text(convert_guide(read_legacy(SOURCE / f"{filename}.txt"), title), encoding="utf-8")
    (OUTPUT / "introduction.md").write_text(convert_guide(read_legacy(SOURCE / "intro.txt"), "Introduction"), encoding="utf-8")
    (OUTPUT / "variables.md").write_text(convert_variables(read_legacy(SOURCE / "variables.txt")), encoding="utf-8")
    (OUTPUT / "code-machine.md").write_text(convert_assembly(read_legacy(SOURCE / "ass.txt")), encoding="utf-8")
    (OUTPUT / "ligne-de-commande.md").write_text(convert_cli(), encoding="utf-8")
    api_sources = [ROOT.parent / "GotoSharp" / name for name in ("StandardFunctions.cs", "BuiltinModules.cs")]
    (OUTPUT / "reference-modules-natifs.md").write_text(
        convert_api(api_sources, "Référence des fonctions et modules natifs", "Référence générée depuis les blocs `/*AIDE ... */` du code actuellement supporté."),
        encoding="utf-8",
    )
    links = [
        ("Introduction", "introduction.md"),
        ("Grammaire et langage", "grammaire.md"),
        ("Utilisation et lancement", "utilisation.md"),
        ("Mots-clefs", "motsclefs.md"),
        ("Opérateurs", "operateurs.md"),
        ("Variables prédéfinies", "variables.md"),
        ("Instructions du code machine", "code-machine.md"),
        ("Informations techniques", "technique.md"),
        ("Interpréteur en ligne de commande", "ligne-de-commande.md"),
        ("Fonctions et modules natifs", "reference-modules-natifs.md"),
        ("Projets GOTO++", "projets.md"),
    ]
    index = ["# Documentation GOTO++", "", "Les guides de syntaxe viennent de `doc/src/`; la référence des fonctions et modules natifs est générée depuis les blocs `/*AIDE ... */` du code actuellement supporté.", ""]
    index += [f"- [{label}]({path})" for label, path in links]
    index += ["", "Ce script régénère les pages Markdown UTF-8 et la référence native du code courant." , ""]
    (OUTPUT / "README.md").write_text("\n".join(index), encoding="utf-8")


if __name__ == "__main__":
    main()
