// Regenerates from the //@ blocks in 3_COMPONENTS/*.cs:
//   - 3_COMPONENTS/README.md                       catalog (links to the exact line)
//   - README.md (between the PHRASES markers)       sheet phrase -> component
//   - 4_TOOLS/snippets/visual-studio/*.snippet          Visual Studio snippets (install: zainstaluj-snippety.bat)
//   - .vscode/inf04_csharp.code-snippets                VS Code snippets
// Run from anywhere:  node 4_TOOLS/gen-snippets.mjs      (needs Node.js; only at home, not at the exam)
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const dir = path.join(root, '3_COMPONENTS');

// ---------- parse ----------
const files = fs.readdirSync(dir).filter((f) => /^\d\d_.*\.cs$/.test(f)).sort();
const blocks = [];
const controlsByFile = {};                  // file -> { fieldName: type } from the "demo UI" part
for (const file of files) {
  const lines = fs.readFileSync(path.join(dir, file), 'utf8').split(/\r?\n/);
  const title = (lines.find((l) => /^\/\/ \d\d /.test(l)) || '').replace(/^\/\/ /, '');
  const controls = {};
  controlsByFile[file] = controls;
  let current = null;
  let inDemo = false;
  lines.forEach((line, i) => {
    const h = line.match(/^\s*\/\/@ ([A-Z]+-\d\d) \| (.+?) \| (.+)$/);
    if (h) {
      current = { id: h[1], desc: h[2], note: h[3], file, title, line: i + 1, code: [], topLevel: !/^\s/.test(line) };
      blocks.push(current);
    } else if (/^\s*\/\/ ={3,}/.test(line)) {
      current = null;                       // demo UI starts - not part of any block
      inDemo = true;
    } else if (current) {
      current.code.push(line);
      if (current.topLevel && line === '}') {
        current = null;                     // a top-level block (a whole class) ends with its closing brace
      }
    } else if (inDemo) {
      const f = line.match(/^\s*private ([\w.<>]+) (\w+)\s*=/);
      if (f) controls[f[2]] = f[1];
    }
  });
}
for (const b of blocks) {
  while (b.code.length && b.code[b.code.length - 1].trim() === '') b.code.pop();
  const indent = Math.min(...b.code.filter((l) => l.trim()).map((l) => l.length - l.trimStart().length));
  b.text = b.code.map((l) => l.slice(Math.min(indent, l.length - l.trimStart().length))).join('\n');
  b.prefix = b.id.replace('-', '').toLowerCase();
  b.methods = [...b.text.matchAll(/^\s*(?:private|public|protected)\s+(?:static\s+)?[\w<>\[\]]+\s+(\w+)\s*\(/gm)].map((m) => m[1]);
  b.fields = [...b.text.matchAll(/^\s*(?:private|public)\s+(?:static\s+)?(?:readonly\s+)?[\w<>\[\]]+\s+(\w+)\s*(?:=|;)/gm)].map((m) => m[1]);
}
// derived dependencies: the controls a block uses (by name) and other blocks whose methods it calls
const words = (t) => new Set(t.replace(/\/\/.*$/gm, '').match(/\b\w+\b/g) || []);
for (const b of blocks) {
  const used = words(b.text);
  const controls = controlsByFile[b.file];
  b.controls = Object.keys(controls).filter((n) => used.has(n)).map((n) => `${controls[n]} ${n}`);
  // a method / field the block uses but does not define comes from another block: the same file first,
  // then the other files (e.g. the one Random field of STR-06). Test classes call Program.X and are skipped.
  b.uses = [];
  for (const name of used) {
    if (b.methods.includes(name) || b.fields.includes(name)) continue;
    const defines = (o) => o !== b && (o.methods.includes(name) || o.fields.includes(name));
    let from = blocks.filter((o) => defines(o) && o.file === b.file);
    // from another file only a method the block CALLS, or a static field (a local / parameter can share a field's name)
    const called = new RegExp(`\\b${name}\\s*\\(`).test(b.text);
    const sharedHere = (o) => (called && o.methods.includes(name)) || new RegExp(`static\\s+[\\w<>\\[\\]]+\\s+${name}\\b`).test(o.text);
    if (from.length === 0 && !b.topLevel) from = blocks.filter((o) => defines(o) && !o.topLevel && sharedHere(o));
    if (from.length > 0 && !b.uses.includes(from[0].id)) b.uses.push(from[0].id);
  }
  const parts = [];
  if (b.controls.length) parts.push(b.controls.join(', '));
  if (b.uses.length) parts.push('+ paste ' + b.uses.join(', '));
  if (!b.controls.length && b.note !== '-') parts.push(b.note);
  b.needs = parts.join(' ') || '-';
  if (b.controls.length && !b.topLevel) {
    b.text = `// potrzebne kontrolki (Name): ${b.controls.join(', ')}\n` + b.text;
  }
}

// ---------- Polish task phrases -> blocks (edit this list when new sheets appear) ----------
const phrases = [
  ['"Okno o nazwie … numer zdającego" (title = Text in the designer; nowy-projekt sets it)', 'LOOK-06'],
  ['"pole edycyjne poprzedzone etykietą"', 'CTRL-01'],
  ['"pole wyboru", "domyślnie zaznaczone"', 'CTRL-03'],
  ['"pola radio", "grupa", "jednocześnie jedno pole"', 'CTRL-04'],
  ['"lista rozwijalna z elementami"', 'CTRL-05'],
  ['"suwak", "zakres wartości od 0 do 255"', 'CTRL-06'],
  ['"pole … nieaktywne gdy zaznaczone"', 'CTRL-09'],
  ['"pole edycyjne wielowierszowe", "zawijanie wierszy"', 'CTRL-10'],
  ['"po załadowaniu okna"', 'EVT-01'],
  ['"po opuszczeniu pola edycyjnego"', 'EVT-02'],
  ['"zmiana położenia suwaków" (one handler)', 'EVT-03'],
  ['"co sekundę", "odliczanie", "zegar"', 'EVT-06'],
  ['"wyświetlany jest komunikat"', 'MSG-01, MSG-04'],
  ['"Jeżeli nie wpisano … komunikat Wprowadź dane"', 'VAL-01'],
  ['"kod składa się z 5 cyfr", "liczba cyfr"', 'VAL-02, VAL-03'],
  ['"nie została wpisana wartość liczbowa całkowita"', 'VAL-04'],
  ['"szyfr Cezara", "klucz"', 'STR-01, STR-02'],
  ['"losowo", "generowanie hasła"', 'STR-06, STR-07'],
  ['"rzut kostką", "wylosuj"', 'STR-08, COLL-07'],
  ['"wczytuje dane z pliku", "rekord"', 'FILE-01, FILE-02, COLL-01'],
  ['"okno dialogowe do zapisu pliku"', 'FILE-03'],
  ['"pliki obrazów zapisane w zasobach"', 'IMG-01'],
  ['"nazwa pliku graficznego utworzona na podstawie numeru"', 'IMG-02'],
  ['"obrazy mają tę samą wysokość"', 'IMG-03'],
  ['"przyciski wypełnione grafiką"', 'IMG-04'],
  ['"tło koloru …", "kolor czcionki"', 'LOOK-01, LOOK-02'],
  ['"czcionka pogrubiona / pochylona, rozmiar"', 'LOOK-03'],
  ['"kolor odpowiadający wartościom RGB"', 'LOOK-04'],
  ['"obramowanie, rogi zaokrąglone"', 'LOOK-05'],
  ['"poprzedni / następny album", "gdy pierwszy → ostatni"', 'COLL-03'],
  ['"zwiększona o jeden liczba pobrań"', 'COLL-04'],
  ['"testy jednostkowe", "asercja"', 'TEST-01, TEST-02, TEST-03'],
  ['"nagłówek funkcji / klasy" (dokumentacja)', 'DOC-01, DOC-02'],
];
const ids = new Set(blocks.map((b) => b.id));
for (const [, list] of phrases) {
  for (const id of list.split(/,\s*/)) {
    if (!ids.has(id)) throw new Error('phrase table refers to unknown block ' + id);
  }
}
const link = (id) => {
  const b = blocks.find((x) => x.id === id);
  return `[${id}](${b.file}#L${b.line})`;
};

// ---------- catalog (3_COMPONENTS/README.md) ----------
const md = [
  '# 3_COMPONENTS – paste-ready component library',
  '',
  '[⬅ main playbook](../README.md) · [sheet phrase → component](../README.md#sheet-phrase--component)',
  '',
  'Small, self-contained pieces of code to paste into your `Form1.cs`. Each one is written the way [CODE_STYLE.md](../CODE_STYLE.md) shows and names the controls it needs.',
  '',
  '**How to paste a block**',
  '1. Find it below (or Ctrl+F its ID, e.g. `CTRL-05`, or a word: "ComboBox", "file", "random") and open the link: it jumps to the line.',
  '2. Copy everything under its `//@` line up to the next `//@` line into YOUR `Form1.cs`, inside `class Form1`. A whole class (COLL-01, COLL-02) goes at the end of the file.',
  '3. Give your controls the names from *Needs* (Properties → Name), or rename them in the pasted code.',
  '4. Hook the events in the designer: select the control → Properties → ⚡ → choose the method.',
  '5. *Needs* says "+ paste STR-06"? That block uses a method or field of STR-06: paste that one too (once).',
  '',
  '**Even faster: snippets.** Visual Studio: run `4_TOOLS\\zainstaluj-snippety.bat` once, then type the ID without the dash (`ctrl05`) + **Tab Tab**. VS Code: `ctrl05` + **Tab**.',
  '',
  '**See it working first:** run `BlocksDemo` (Set as Startup Project in `inf04-desktop.sln`): one demo window per file.',
  '',
  '> Generated by `node 4_TOOLS/gen-snippets.mjs` from the `//@` lines in the `.cs` files. Edit the `.cs` files, not this page.',
  '',
  `## Catalog (${blocks.length} blocks)`,
  '',
];
for (const file of files) {
  const own = blocks.filter((b) => b.file === file);
  // "01 CONTROLS - reading and ..." -> "Controls"; short words (&) stay as they are
  const temat = (own[0] ? own[0].title : file).replace(/^\d\d /, '').split(' - ')[0].trim();
  const slowa = temat.split(' ').map((slowo) => (slowo.length <= 2 ? slowo : slowo.toLowerCase())).join(' ');
  md.push(`### ${slowa.charAt(0).toUpperCase() + slowa.slice(1)} - [${file}](${file})`, '', '| ID | snippet | What it does | Needs |', '|---|---|---|---|');
  for (const b of own) {
    md.push(`| ${link(b.id)} | \`${b.prefix}\` | ${b.desc.replace(/\|/g, '\\|')} | ${b.needs.replace(/\|/g, '\\|')} |`);
  }
  md.push('');
}
md.push('## Projects in this folder', '',
  '| Folder | What |', '|---|---|',
  '| `BlocksDemo/` | compiles every block file + launcher with one demo window per file (viewer, not exam code) |',
  '| `BlocksTests/` | MSTest project that runs the TEST-xx blocks of `08_unit_tests.cs` |', '');
fs.writeFileSync(path.join(dir, 'README.md'), md.join('\n'));

// ---------- the phrase table in the main README (between the PHRASES markers) ----------
const glowny = path.join(root, 'README.md');
const tabela = ['<!-- PHRASES START (generated by 4_TOOLS/gen-snippets.mjs: edit the list there) -->',
  '| The sheet says… | Component |', '|---|---|',
  ...phrases.map(([p, list]) => `| ${p} | ${list.split(/,\s*/).map((id) => link(id).replace('](', '](3_COMPONENTS/')).join(' ')} |`),
  '<!-- PHRASES END -->'].join('\n');
const tekstGlowny = fs.readFileSync(glowny, 'utf8');
const poczatek = tekstGlowny.indexOf('<!-- PHRASES START');
const koniec = tekstGlowny.indexOf('<!-- PHRASES END -->');
if (poczatek < 0 || koniec < 0) throw new Error('README.md has no <!-- PHRASES START --> / <!-- PHRASES END --> markers');
fs.writeFileSync(glowny, tekstGlowny.slice(0, poczatek) + tabela + tekstGlowny.slice(koniec + '<!-- PHRASES END -->'.length));

// ---------- Visual Studio .snippet files ----------
const vsDir = path.join(root, '4_TOOLS', 'snippets', 'visual-studio');
fs.rmSync(vsDir, { recursive: true, force: true });
fs.mkdirSync(vsDir, { recursive: true });
const xml = (s) => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
for (const b of blocks) {
  if (b.text.includes('~')) throw new Error(b.id + ' contains ~ (used as snippet delimiter)');
  const snippet = `<?xml version="1.0" encoding="utf-8"?>
<CodeSnippets xmlns="http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet">
  <CodeSnippet Format="1.0.0">
    <Header>
      <Title>${xml(b.id + ' ' + b.desc)}</Title>
      <Shortcut>${b.prefix}</Shortcut>
      <Description>${xml(b.desc + ' | needs: ' + b.needs + ' (' + b.file + ')')}</Description>
      <Author>INF.04 toolbox</Author>
      <SnippetTypes><SnippetType>Expansion</SnippetType></SnippetTypes>
    </Header>
    <Snippet>
      <Code Language="csharp" Delimiter="~"><![CDATA[${b.text.replace(/]]>/g, ']]]]><![CDATA[>')}~end~]]></Code>
    </Snippet>
  </CodeSnippet>
</CodeSnippets>
`;
  fs.writeFileSync(path.join(vsDir, `${b.prefix}.snippet`), snippet);
}

// ---------- VS Code ----------
const vscode = {};
for (const b of blocks) {
  vscode[`${b.id} ${b.desc}`] = {
    scope: 'csharp',
    prefix: [b.prefix, b.id],
    description: `${b.desc} | needs: ${b.needs} (${b.file})`,
    body: b.text.split('\n').map((l) => l.replace(/\$/g, '\\$')),
  };
}
fs.mkdirSync(path.join(root, '.vscode'), { recursive: true });
fs.writeFileSync(path.join(root, '.vscode', 'inf04_csharp.code-snippets'), JSON.stringify(vscode, null, 2) + '\n');

// ---------- 9_SELF_TESTS/BlockCheck: every block pasted ALONE into an empty Form1 ----------
// Each block gets its own form class with only the controls it needs (as fields) + the blocks it calls.
// If a block uses anything else (a demo-only field, a method from elsewhere), this project does not compile.
const checkDir = path.join(root, '9_SELF_TESTS', 'BlockCheck');
fs.rmSync(path.join(checkDir, 'Generated'), { recursive: true, force: true });
fs.mkdirSync(path.join(checkDir, 'Generated'), { recursive: true });
fs.writeFileSync(path.join(checkDir, 'BlockCheck.csproj'), `<Project Sdk="Microsoft.NET.Sdk">
  <!-- GENERATED by 4_TOOLS/gen-snippets.mjs: every component block compiled on its own -->
  <PropertyGroup>
    <OutputType>Library</OutputType>
    <TargetFramework>net9.0-windows</TargetFramework>
    <Nullable>disable</Nullable>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
    <NoWarn>CS0169;CS0414;CS0649;CS8321</NoWarn>
  </PropertyGroup>
</Project>
`);
const classes = blocks.filter((b) => b.topLevel && !b.id.startsWith('TEST'));
fs.writeFileSync(path.join(checkDir, 'Generated', 'Classes.cs'),
  'namespace BlockCheck;\n\n' + classes.map((b) => `// ${b.id}\n${b.text}\n`).join('\n'));
// the exam resources (Properties.Resources.<name>) - stub so IMG-01 compiles like in a real project
fs.writeFileSync(path.join(checkDir, 'Generated', 'Resources.cs'),
  'namespace BlockCheck.Properties;\n\ninternal static class Resources\n{\n' +
  ['list', 'paczka', 'pocztowka'].map((n) => `    internal static Bitmap ${n} { get { return new Bitmap(1, 1); } }\n`).join('') + '}\n');
let checked = 0;
for (const b of blocks.filter((x) => !x.topLevel && !x.id.startsWith('TEST'))) {
  // "Type name" of every control this block and the blocks it uses need (each from its own file)
  const needed = b.controls.concat(...b.uses.map((id) => blocks.find((o) => o.id === id).controls));
  const fields = [...new Set(needed)].map((control) => `    private ${control} = new ${control.split(' ')[0]}();`);
  const extra = b.uses.map((id) => blocks.find((o) => o.id === id).text).join('\n\n');
  const body = (b.text + (extra ? '\n\n' + extra : '')).split('\n').map((l) => (l ? '    ' + l : l)).join('\n');
  const cls = 'K_' + b.id.replace('-', '_');
  fs.writeFileSync(path.join(checkDir, 'Generated', cls + '.cs'),
    `namespace BlockCheck;\n\n// ${b.id} ${b.desc}\npublic class ${cls} : Form\n{\n${fields.join('\n')}\n\n${body}\n}\n`);
  checked++;
}

console.log(`${blocks.length} blocks -> 3_COMPONENTS/README.md, ${blocks.length} .snippet files, VS Code snippets, BlockCheck (${checked} forms)`);
