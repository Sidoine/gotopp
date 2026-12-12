#!/usr/bin/env python3
"""Convert the historical GOTO++ documentation sources to UTF-8 Markdown."""

from pathlib import Path
import hashlib
import re
import shutil
import unicodedata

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
            joined = re.sub(r'<a href="_codegpp\.html">(.*?)</a>', r"[\1](technique/code-machine.md)", joined)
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


def parse_api_entry(entry: str, source: Path) -> tuple[str, str, str] | None:
    lines = [line.rstrip() for line in entry.strip().splitlines()]
    if not lines:
        return None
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
    # Explicit module tags win. Methods conventionally use Type%Method; plain
    # functions in StandardFunctions belong to the always-loaded standard set.
    module = " ".join(tags.get("module", [])).strip()
    if not module:
        module = name.split("%", 1)[0] if "%" in name else ("fonctions-standard" if source.name == "StandardFunctions.cs" else "standard")
    body = []
    summary = " ".join(part for part in intro if part)
    if summary:
        body += [inline(summary), ""]
    for param in tags.get("param", []):
        match = re.match(r"(\w+)\s+(\w+)\s*(.*)", param)
        if match:
            pname, ptype, description = match.groups()
            body.append(f"- **{pname}** (`{ptype}`) : {inline(description)}")
    if tags.get("param"):
        body.append("")
    if tags.get("retour"):
        body += ["**Retour :** " + inline(" ".join(tags["retour"])), ""]
    if tags.get("desc"):
        body += [inline(" ".join(tags["desc"])), ""]
    example = "\n".join(tags.get("exemple", []))
    if example.strip():
        body += ["```gotopp", *example.splitlines(), "```", ""]
    return name, module, f"# `{name}`\n\n" + "\n".join(body).rstrip() + "\n"


def convert_api(paths: list[Path], title: str = "Référence des fonctions et modules natifs", intro: str = "Référence générée depuis les blocs d’aide du code actuellement supporté.") -> str:
    out = [f"# {title}", "", intro, ""]
    for path in paths:
        source = read_legacy(path)
        for entry in re.findall(r"/\*AIDE(.*?)\*/", source, re.S):
            parsed = parse_api_entry(entry, path)
            if parsed is None:
                continue
            name, _, page = parsed
            out += [f"## `{name}`", "", *page.splitlines()[2:], ""]
    return "\n".join(out).rstrip() + "\n"


def slugify(value: str) -> str:
    normalized = unicodedata.normalize("NFKD", value).encode("ascii", "ignore").decode("ascii")
    slug = re.sub(r"[^a-z0-9]+", "-", normalized.lower()).strip("-")
    return slug or "fonction"


def write_markdown(path: Path, content: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8", newline="\n") as stream:
        stream.write(content)


def generate_api_docs(paths: list[Path], output_root: Path | None = None) -> None:
    root = (output_root or OUTPUT) / "reference"
    if root.exists():
        shutil.rmtree(root)
    groups: dict[str, list[tuple[str, str, str]]] = {}
    for path in paths:
        source = read_legacy(path)
        for entry in re.findall(r"/\*AIDE(.*?)\*/", source, re.S):
            parsed = parse_api_entry(entry, path)
            if parsed:
                name, module, content = parsed
                groups.setdefault(slugify(module), []).append((name, module, content))

    root.mkdir(parents=True, exist_ok=True)
    module_titles = {"fonctions-standard": "Fonctions intégrées", "fichier": "fichier", "repertoire": "Repertoire", "chaussettes": "chaussettes", "tuerogre": "TuerOgre"}
    modules_root = root / "modules"
    module_links = []
    integrated_function_count = len(groups.get("fonctions-standard", []))
    for module_slug, entries in groups.items():
        module_name = module_titles.get(module_slug, entries[0][1])
        relative_group = Path("module-integre") / "fonctions-integrees" if module_slug == "fonctions-standard" else Path(module_slug)
        group_dir = modules_root / relative_group
        group_dir.mkdir(parents=True, exist_ok=True)
        used: dict[str, int] = {}
        prepared = []
        for name, module, content in entries:
            base = slugify(name)
            used[base] = used.get(base, 0) + 1
            prepared.append((name, module, content, base))
        counts = {base: sum(1 for _, _, _, item_base in prepared if item_base == base) for _, _, _, base in prepared}
        links = []
        for name, _, content, base in prepared:
            page_slug = base if counts[base] == 1 else f"{base}-{hashlib.sha1(name.encode('utf-8')).hexdigest()[:6]}"
            write_markdown(group_dir / f"{page_slug}.md", content)
            description = content.splitlines()[2] if len(content.splitlines()) > 2 else ""
            links.append(f"- [`{name}`]({page_slug}.md) — {description}")
        group_intro = f"# {module_name}\n\nFonctions et méthodes documentées dans le code courant.\n\n"
        write_markdown(group_dir / "index.md", group_intro + "\n".join(links) + "\n")
        if module_slug != "fonctions-standard":
            module_links.append(f"- [{module_name}]({module_slug}/index.md) — {len(entries)} fonction(s)")

    integrated_dir = modules_root / "module-integre"
    integrated_dir.mkdir(parents=True, exist_ok=True)
    write_markdown(integrated_dir / "index.md",
        "# Module intégré\n\nContenu automatiquement disponible, sans instruction `GOTOMODULE`.\n\n"
        f"- [Fonctions intégrées](fonctions-integrees/index.md) — {integrated_function_count} fonction(s)\n"
        "- [Variables prédéfinies](variables.md)\n")
    module_links.insert(0, f"- [Module intégré](module-integre/index.md) — {integrated_function_count} fonction(s) et variables prédéfinies")
    write_markdown(modules_root / "index.md",
        "# Modules\n\nModules natifs disponibles dans GOTO++.\n\n"
        + "\n".join(module_links) + "\n")
    write_markdown(root / "index.md",
        "# Référence\n\nRéférence du langage et des fonctions natives actuellement supportées.\n\n"
        "- [Modules](modules/index.md)\n")


def split_markdown_categories(markdown: str) -> list[tuple[str, str]]:
    categories: list[tuple[str, list[str]]] = []
    current_name: str | None = None
    current_lines: list[str] = []
    for line in markdown.replace("\r\n", "\n").replace("\r", "\n").splitlines():
        heading = re.match(r"^##\s+(.+?)\s*$", line)
        if heading:
            if current_name:
                categories.append((current_name, current_lines))
            current_name = heading.group(1).strip().strip("`")
            current_lines = []
        elif current_name:
            current_lines.append(line)
    if current_name:
        categories.append((current_name, current_lines))
    return [(name, "\n".join(lines).strip()) for name, lines in categories if name]


def generate_language_reference(
    output_root: Path | None = None,
    keyword_source: Path | None = None,
    operator_source: Path | None = None,
    variables_source: Path | None = None,
) -> None:
    root = (output_root or OUTPUT) / "reference"
    root.mkdir(parents=True, exist_ok=True)
    sections = [
        ("mots-clefs", "Mots-clefs", keyword_source or ROOT / "reference-source" / "motsclefs.md"),
        ("operateurs", "Opérateurs", operator_source or ROOT / "reference-source" / "operateurs.md"),
    ]
    top_links = []
    for section_slug, section_title, source_path in sections:
        section_dir = root / section_slug
        section_dir.mkdir(parents=True, exist_ok=True)
        categories = split_markdown_categories(source_path.read_text(encoding="utf-8"))
        category_links = []
        for category, content in categories:
            category_slug = slugify(category)
            markdown = f"# {category}\n\n{content}\n" if content else f"# {category}\n"
            write_markdown(section_dir / f"{category_slug}.md", markdown)
            category_links.append(f"- [{category}]({category_slug}.md)")
        write_markdown(section_dir / "index.md",
            f"# {section_title}\n\nRéférence des {section_title.lower()} classés par catégorie.\n\n"
            + "\n".join(category_links) + "\n")
        top_links.append(f"- [{section_title}]({section_slug}/index.md)")

    variables = (variables_source or ROOT / "reference-source" / "variables.md").read_text(encoding="utf-8")
    write_markdown(root / "modules" / "module-integre" / "variables.md", variables)

    index_path = root / "index.md"
    current = index_path.read_text(encoding="utf-8") if index_path.exists() else "# Référence\n\n"
    current = re.sub(r"\n## (?:Syntaxe du langage|Langage)\n[\s\S]*$", "", current).rstrip()
    current = current.rstrip() + "\n\n## Langage\n\n- [Types prédéfinis](types.md)\n\n" + "\n".join(top_links) + "\n"
    write_markdown(index_path, current)


def generate_type_reference(output_root: Path | None = None, source_path: Path | None = None) -> None:
    root = (output_root or OUTPUT) / "reference"
    source_path = source_path or ROOT / "reference-source" / "types.md"
    write_markdown(root / "types.md", source_path.read_text(encoding="utf-8"))


def split_markdown_h2(markdown: str) -> tuple[str, list[tuple[str, str]]]:
    preamble: list[str] = []
    sections: list[tuple[str, list[str]]] = []
    current_name: str | None = None
    current_lines: list[str] = []
    fenced = False
    for line in markdown.replace("\r\n", "\n").replace("\r", "\n").splitlines():
        if line.startswith("```") or line.startswith("~~~"):
            fenced = not fenced
        heading = re.match(r"^##\s+(.+?)\s*$", line) if not fenced else None
        if heading:
            if current_name:
                sections.append((current_name, current_lines))
            current_name = heading.group(1).strip().strip("`")
            current_lines = []
        elif current_name:
            current_lines.append(line)
        else:
            preamble.append(line)
    if current_name:
        sections.append((current_name, current_lines))
    return "\n".join(preamble).strip(), [(name, "\n".join(lines).strip()) for name, lines in sections]


def generate_grammar_pages(output_root: Path | None = None, source_path: Path | None = None) -> None:
    source_path = source_path or ROOT / "reference-source" / "grammaire.md"
    output_root = output_root or OUTPUT
    source = source_path.read_text(encoding="utf-8")
    preamble, extracted = split_markdown_h2(source)
    sections = dict(extracted)

    def body(section: str) -> str:
        try:
            return sections.pop(section)
        except KeyError as error:
            raise ValueError(f"La section de grammaire « {section} » n’a pas été trouvée dans {source_path}.") from error

    def page(path: Path, title: str, content: str) -> None:
        write_markdown(path, f"# {title}\n\n{content.strip()}\n")

    def group(folder: str, title: str, first_section: str, child_sections: list[str]) -> None:
        group_dir = output_root / "grammaire" / folder
        group_dir.mkdir(parents=True, exist_ok=True)
        intro = body(first_section)
        links = []
        for section in child_sections:
            slug = slugify(section)
            page(group_dir / f"{slug}.md", section, body(section))
            links.append(f"- [{section}]({slug}.md)")
        content = intro + ("\n\n" if intro else "") + "À consulter dans cette section :\n\n" + "\n".join(links)
        page(group_dir / "index.md", title, content)

    grammar_dir = output_root / "grammaire"
    grammar_dir.mkdir(parents=True, exist_ok=True)
    source_title = re.match(r"(?m)^#\s+(.+?)\s*$", source)
    title = source_title.group(1).strip() if source_title else "Grammaire et langage"
    links: list[str] = []

    for section in ("Présentation", "Notions de base"):
        slug = slugify(section)
        page(grammar_dir / f"{slug}.md", section, body(section))
        links.append(f"- [{section}]({slug}.md)")

    group("types", "Types", "Types", [
        "Variables dynamiques et variables typées", "Entiers", "Chances", "Caractère",
        "Caractère de contrôle", "Chaîne de caractères",
    ])
    links.append("- [Types](types/index.md)")
    page(grammar_dir / "etiquettes.md", "Etiquettes", body("Etiquettes"))
    links.append("- [Etiquettes](etiquettes.md)")

    group("troupeaux", "Troupeaux", "Troupeaux", [
        "Troupeaux de pingouins anonymes", "Troupeaux de pingouins déclarés",
        "Troupeau anonyme de troupeaux déclarés", "Machines à pingouins",
        "Dérivation de troupeau", "Berger", "Pingouins givré", "Tables de hachage", "Interfaces communes",
    ])
    links.append("- [Troupeaux](troupeaux/index.md)")

    page(grammar_dir / "les-modules.md", "Les modules", body("Les modules"))
    links.append("- [Les modules](les-modules.md)")

    group("trucs-avances", "Trucs avancés", "Trucs avancés", [
        "Probabilité de sauter une ligne", "Changement de type de troupeau",
        "Numéro d'une propriété", "Machins en vrac", "Constantes bush",
    ])
    links.append("- [Trucs avancés](trucs-avances/index.md)")

    group("expressions-regulieres", "Les expressions régulières", "Les expressions régulières", [
        "Création", "Utilisation", "Syntaxe",
    ])
    links.append("- [Les expressions régulières](expressions-regulieres/index.md)")

    if sections:
        raise ValueError("Sections de grammaire non classées : " + ", ".join(sections))
    intro = re.sub(r"^#\s+.+?(?:\n|$)", "", preamble, count=1).strip()
    content = (intro + "\n\n" if intro else "") + "Le guide est réparti en sous-pages pour faciliter la consultation.\n\n" + "\n".join(links)
    page(grammar_dir / "index.md", title, content)


def main() -> None:
    OUTPUT.mkdir(exist_ok=True)
    api_sources = [ROOT.parent / "GotoSharp.Core" / "Runtime" / "StandardFunctions.cs", ROOT.parent / "GotoSharp.Core" / "Modules" / "BuiltinModules.cs"]
    generate_api_docs(api_sources)
    generate_language_reference()
    generate_type_reference()
    generate_grammar_pages()
    (OUTPUT / "reference-modules-natifs.md").unlink(missing_ok=True)
    links = [
        ("Introduction", "introduction.md"),
        ("Grammaire et langage", "grammaire/index.md"),
        ("Utilisation et lancement", "utilisation.md"),
        ("Interpréteur en ligne de commande", "ligne-de-commande.md"),
        ("Projets GOTO++", "projets.md"),
        ("Référence", "reference/index.md"),
        ("Informations techniques", "technique/index.md"),
    ]
    index = ["# Documentation GOTO++", "", "Les fichiers Markdown de ce dossier sont la source de référence du manuel. La référence du code natif est générée depuis les blocs `/*AIDE ... */` du code actuellement supporté.", ""]
    index += [f"- [{label}]({path})" for label, path in links]
    index += ["", "Ce script régénère la référence native et les pages par catégorie depuis les fichiers Markdown.", ""]
    write_markdown(OUTPUT / "README.md", "\n".join(index))


if __name__ == "__main__":
    main()
