# INF.04 desktop toolbox (C# WinForms)

The desktop part of my INF.04 toolbox (siblings: `C--` for the console part, `inf04-react` for web). It is made for **finding a piece of code fast** while writing the exam task.

## What do you need? → go here

| I need… | Open |
|---|---|
| **a task like one from a past exam**, fully solved | [1_READY_APPS](1_READY_APPS/README.md): 6 official desktop tasks 2023–2025, one line each |
| **one piece of code** (ComboBox, Leave event, read a file, Caesar, MessageBox, colours…) | [2_BUILDING_BLOCKS](2_BUILDING_BLOCKS/README.md): 76 blocks; search by the **sheet's Polish wording** or Ctrl+F |
| to **see a block working** before copying it | `2_BUILDING_BLOCKS/BlocksDemo` → run it, one window per block file |
| to **start the exam** (folders + empty projects with my number) | [4_TOOLS](4_TOOLS/README.md) → `nowy-projekt.bat <numer>` |
| to **hand in** (zip without bin/obj, sources + exe outside) | [4_TOOLS](4_TOOLS/README.md) → `spakuj.bat <folder>` |
| **unit tests** (MSTest, offline) | [06_szyfrowanie](1_READY_APPS/06_szyfrowanie_2025_06/README.md) + blocks TEST-01..04 |
| the **documentation comment** (nagłówek funkcji/klasy) | block DOC-01 / DOC-02 in `2_BUILDING_BLOCKS/09_documentation.cs` |
| the **exact requirements / grading key** of a past task | [desktop-tasks.md](desktop-tasks.md) (text), [5_ARKUSZE](5_ARKUSZE/README.md) (PDFs, keys, materials + passwords) |

**Folders** (numbered in the order you use them):
- `1_READY_APPS`: solved tasks.
- `2_BUILDING_BLOCKS`: pieces of code.
- `3_EXAM_TEMPLATE`: empty projects; the tool copies them for you.
- `4_TOOLS`: setup and packing scripts.
- `5_ARKUSZE`: sheets and keys.
- `9_SELF_TESTS`: the toolbox's own tests; ignore at the exam.

`inf04-desktop.sln` opens every project in Visual Studio at once.

---

## Exam day – steps
1. **Read the sheet** and write down:
   - the folder names (`desktop` / `desktopowa`, `konsola` / `konsolowa`, `testy`);
   - the window title;
   - the exact texts and colours;
   - the archive password.
2. **Create everything:** `4_TOOLS\nowy-projekt.bat <numer> -Desktop desktopowa -Konsola konsolowa` (add `-Testy` if the sheet has unit tests). Then open `desktopowa\Desktopowa.sln`.
3. **Snippets (optional, 10 s):** `4_TOOLS\zainstaluj-snippety.bat`, then restart Visual Studio. Type `ctrl05` + Tab Tab.
4. **Design the window** in the designer, following the sheet's illustration:
   - drag the controls from the Toolbox;
   - **rename every control first** (`textBoxImie`, `buttonZatwierdz`);
   - set Text, colours and fonts in Properties.
5. **Events:**
   - double-click a button to get its Click handler;
   - other events: Properties → ⚡ (Load, Leave, ValueChanged, Paint).
   - Paste the handler code from the closest ready app or block.
6. **Materials:**
   - images "w zasobach" → IMG-01;
   - files read at runtime → add to the project + **Copy to Output Directory = Copy if newer** (FILE-06).
7. **Check against the key** (list below), run (F5), take the **screenshots** (`desktop1`, `desktop2`…).
8. **Build → Build Solution**, close the app, then `4_TOOLS\spakuj.bat <numer>\desktopowa` (and the same for `konsolowa`, `testy`). Check the zips, then delete the projects (`-UsunProjekt`).
9. **egzamin** document: OS, IDE, languages, frameworks (skeleton in `dokumentacja\egzamin.txt`). 2025.06-02 wanted it in the main folder. Follow the sheet.

## Grader checklist (from every desktop key)
- [ ] Window **title** exactly as in the sheet + **your exam number**
- [ ] All controls from the illustration, same layout; **GroupBox** where the sheet says "grupa"
- [ ] Exact **texts** of labels, buttons and messages (typos are tolerated, missing words are not)
- [ ] **Colours**:
  - window `BackColor`;
  - button `BackColor` + `UseVisualStyleBackColor = false`;
  - text `ForeColor`;
  - the sheet's named or hex colour.
- [ ] **Fonts**: size / bold / italic where required
- [ ] **Start state**: what's checked/selected/shown when the window opens
- [ ] Each required **event** has a handler that calls the logic ("po wciśnięciu przycisku wywoływana jest funkcja")
- [ ] The **logic** uses what the key names: `if` on `radioButton.Checked`, `.Length`, a `string` field, a separate method…
- [ ] **Readable code**:
  - meaningful names (no `button1`);
  - one statement per line;
  - braces;
  - Ctrl+K, Ctrl+D to format.
- [ ] Runs without exceptions; screenshots of each interaction, **whole screen with the taskbar and VS visible**
- [ ] Hand-in: zip of the whole project + modified `Form1.cs` / `Form1.Designer.cs` + exe **outside** the zip

## Pitfalls (WinForms + Visual Studio)
- **Double-clicked by mistake / deleted a handler → build error** "does not contain a definition for button1_Click". Fix: open `Form1.Designer.cs` and delete the line `button1.Click += button1_Click;`, or re-create the method.
- **Rename controls BEFORE double-clicking.** Renaming later does not rename the handler, so you keep `button1_Click`.
- **Button colour ignored** → set `UseVisualStyleBackColor = false` (or `FlatStyle = Flat`).
- **Image / data file not found at runtime** → it must be next to the exe: Copy to Output Directory, path from `Application.StartupPath`. Images "w zasobach" → `Properties.Resources.nazwa`.
- **TrackBar range**: Minimum/Maximum/Value in the designer, otherwise it is 0–10.
- **`int.Parse` crashes** on empty or letters → `int.TryParse` (VAL-04).
- **MessageBox text** must match the sheet exactly, including Polish letters. Copy it from the PDF.
- **Comments in `Form1.Designer.cs` disappear** when the designer saves. Put notes in `Form1.cs`.
- **.NET version**: the exam PC may have .NET 8 or 6. `nowy-projekt` adapts the project automatically; when copying a project by hand, change `<TargetFramework>` in the .csproj.
- **Unit tests without internet**: use the package versions from `C:\Program Files (x86)\Microsoft SDKs\NuGetPackages` (TEST-04).
- **Forgot your number in the title** → it is checked in every key. Look at the title bar in the screenshot.
