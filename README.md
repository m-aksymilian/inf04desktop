# INF.04 desktop toolbox + playbook (C# WinForms)

The desktop part of my INF.04 toolbox (siblings: `C--` console, `inf04-mobile` Android, `inf04-react` web).
**Every official INF.04 desktop task 2023–2025 is solved** (6 tasks), plus 5 practice apps and **75 paste-ready components**. Everything builds and is clicked through by `9_SELF_TESTS`.

## What do you need? → go here

| I need… | Open |
|---|---|
| **the steps for exam day** | [Exam day – steps](#exam-day--steps) below |
| **the exact task from a past exam** | [1_EXAM_TASKS](1_EXAM_TASKS/README.md): one folder per task with the project, sheet, grading key, materials and README |
| **a bigger app like a likely task** (form + validation, dice, quiz, notes…) | [2_PRACTICE](2_PRACTICE/README.md): 5 apps |
| **code for one thing** (ComboBox, Leave event, read a file, Caesar, MessageBox, colours…) | [3_COMPONENTS](3_COMPONENTS/README.md): 75 components, or the [sheet phrase → component](#sheet-phrase--component) table below |
| to **see a component working** before copying it | `3_COMPONENTS/BlocksDemo` → run it, one window per component file |
| to **start the exam** (folders + empty projects with my number) | [4_TOOLS](4_TOOLS/README.md) → `nowy-projekt.bat <numer>` (it copies [0_EXAM_TEMPLATE](0_EXAM_TEMPLATE/README.md)) |
| to **hand in** (zip without bin/obj, sources + exe outside) | [4_TOOLS](4_TOOLS/README.md) → `spakuj.bat <folder>` |
| **unit tests** (MSTest, offline) | [string_caesar_cipher_tests__2025-06_task2](1_EXAM_TASKS/string_caesar_cipher_tests__2025-06_task2/README.md) + components TEST-01..04 |
| the **documentation comment** (nagłówek funkcji/klasy) | DOC-01 / DOC-02 in `3_COMPONENTS/09_documentation.cs` |
| **how the code is written** (renamed controls, named handlers, `+` for text, if/else, no LINQ) | [CODE_STYLE.md](CODE_STYLE.md) |
| the **exact requirements / grading key** of a past task | the task's folder (`exam_sheet_…pdf`, `grading_key_…`); the rules every key checks are in [1_EXAM_TASKS](1_EXAM_TASKS/README.md#rules-in-every-desktop-grading-key) |

| Folder | What's inside |
|---|---|
| [0_EXAM_TEMPLATE](0_EXAM_TEMPLATE/README.md) | empty Desktop / Console / Tests projects; `nowy-projekt` copies them for you |
| [1_EXAM_TASKS](1_EXAM_TASKS/README.md) | the 6 official tasks: project + sheet(s) + key + materials + README |
| [2_PRACTICE](2_PRACTICE/README.md) | 5 practice apps (the mobile tasks done in WinForms) |
| [3_COMPONENTS](3_COMPONENTS/README.md) | **the component library**: 75 pieces of code in 9 topic files, each with the control names it needs; `BlocksDemo` runs them |
| [4_TOOLS](4_TOOLS/README.md) | start-the-exam and packing scripts, VS snippets |
| [9_SELF_TESTS](9_SELF_TESTS/README.md) | the toolbox's own tests; ignore at the exam |

`inf04-desktop.sln` opens every project in Visual Studio at once.

## How names work

Every name says **what** is inside first, so a folder listing reads like a table of contents. The same patterns are used in `C--`, `inf04-react` and `inf04-mobile`.

| Where | Pattern | Example | Read it as |
|---|---|---|---|
| exam task folder | `<category>_<topic>__<YYYY-MM>_task<N>` | `file_music_albums__2024-06_task2` | a file task, exam session June 2024, task 2 (= INF.04-**02**-**24.06**-SG) |
| sheet / key in a task folder | `exam_sheet_<YYYY-MM>_task<N>_<SG/SD/AG>.pdf`, `grading_key_….pdf/.xlsx` | `exam_sheet_2023-01_task1_AG.pdf` | sheet INF.04-01-23.01-AG (SG = main session, SD = extra date, AG = adapted version) |
| practice app | `<NN>_<topic>/<ProjectName>` | `03_dice_game/GraWKosci` | 3rd practice app, project GraWKosci |
| component file | `<NN>_<topic>.cs`, the blocks inside have IDs | `01_controls.cs` → `CTRL-05` | controls, block 5 |
| snippet | the ID without the dash | `ctrl05` + Tab Tab | CTRL-05 |

Exam task categories: `form_` (a form with messages), `file_` (data from a file), `slider_`, `string_`.
Names stay as they are where the exam or Visual Studio decides them: the project names (`MojeDzwieki`, `Szyfrowanie`), `Form1.cs`, the files given with the sheet (`Data.txt`), the folders the sheet names (`desktopowa`, `konsolowa`, `testy`).

## Past desktop tasks

| Sheet | Task | Folder |
|---|---|---|
| 01-23.01-SG (+AG) | Dodaj pracownika: GroupBoxy, ComboBox, CheckBoxy → losowe hasło | [form_employee_password__2023-01_task1](1_EXAM_TASKS/form_employee_password__2023-01_task1/README.md) |
| 01-23.06-SG | Nadaj Przesyłkę: radio → obraz z zasobów + cena, kod pocztowy | [form_parcel_postal_code__2023-06_task1](1_EXAM_TASKS/form_parcel_postal_code__2023-06_task1/README.md) |
| 01-24.01-SG | Paszport: zdarzenie Leave → zdjęcie `<numer>-zdjecie.jpg`, komunikat | [form_passport_photo__2024-01_task1](1_EXAM_TASKS/form_passport_photo__2024-01_task1/README.md) |
| 02-24.06-SG | MojeDźwięki: albumy z Data.txt, « », Pobierz +1 | [file_music_albums__2024-06_task2](1_EXAM_TASKS/file_music_albums__2024-06_task2/README.md) |
| 01-25.06-SG (+AG) | Wzornik RGB: 3 suwaki → kolor, przycisk kopiuje kolor | [slider_rgb_color__2025-06_task1](1_EXAM_TASKS/slider_rgb_color__2025-06_task1/README.md) |
| 02-25.06-SG | Szyfrowanie: szyfr Cezara, zapis do pliku + konsola + testy MSTest | [string_caesar_cipher_tests__2025-06_task2](1_EXAM_TASKS/string_caesar_cipher_tests__2025-06_task2/README.md) |

---

## Exam day – steps
Write the code the way [CODE_STYLE.md](CODE_STYLE.md) shows: renamed controls, a named handler for every event, `+` for text, `if / else`.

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
   - Paste the handler code from the closest exam task or component.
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
- **Unit tests without internet**: use the package versions from `C:\Program Files (x86)\Microsoft SDKs\NuGetPackages` (TEST-03).
- **Forgot your number in the title** → it is checked in every key. Look at the title bar in the screenshot.

## Sheet phrase → component

Found a phrase in the sheet? Open the component next to it.

<!-- PHRASES START (generated by 4_TOOLS/gen-snippets.mjs: edit the list there) -->
| The sheet says… | Component |
|---|---|
| "Okno o nazwie … numer zdającego" (title = Text in the designer; nowy-projekt sets it) | [LOOK-06](3_COMPONENTS/06_images_look.cs#L98) |
| "pole edycyjne poprzedzone etykietą" | [CTRL-01](3_COMPONENTS/01_controls.cs#L11) |
| "pole wyboru", "domyślnie zaznaczone" | [CTRL-03](3_COMPONENTS/01_controls.cs#L26) |
| "pola radio", "grupa", "jednocześnie jedno pole" | [CTRL-04](3_COMPONENTS/01_controls.cs#L32) |
| "lista rozwijalna z elementami" | [CTRL-05](3_COMPONENTS/01_controls.cs#L48) |
| "suwak", "zakres wartości od 0 do 255" | [CTRL-06](3_COMPONENTS/01_controls.cs#L67) |
| "pole … nieaktywne gdy zaznaczone" | [CTRL-09](3_COMPONENTS/01_controls.cs#L103) |
| "pole edycyjne wielowierszowe", "zawijanie wierszy" | [CTRL-10](3_COMPONENTS/01_controls.cs#L110) |
| "po załadowaniu okna" | [EVT-01](3_COMPONENTS/02_events.cs#L10) |
| "po opuszczeniu pola edycyjnego" | [EVT-02](3_COMPONENTS/02_events.cs#L17) |
| "zmiana położenia suwaków" (one handler) | [EVT-03](3_COMPONENTS/02_events.cs#L24) |
| "co sekundę", "odliczanie", "zegar" | [EVT-06](3_COMPONENTS/02_events.cs#L47) |
| "wyświetlany jest komunikat" | [MSG-01](3_COMPONENTS/03_messages_validation.cs#L9) [MSG-04](3_COMPONENTS/03_messages_validation.cs#L36) |
| "Jeżeli nie wpisano … komunikat Wprowadź dane" | [VAL-01](3_COMPONENTS/03_messages_validation.cs#L45) |
| "kod składa się z 5 cyfr", "liczba cyfr" | [VAL-02](3_COMPONENTS/03_messages_validation.cs#L58) [VAL-03](3_COMPONENTS/03_messages_validation.cs#L76) |
| "nie została wpisana wartość liczbowa całkowita" | [VAL-04](3_COMPONENTS/03_messages_validation.cs#L89) |
| "szyfr Cezara", "klucz" | [STR-01](3_COMPONENTS/04_strings_random.cs#L9) [STR-02](3_COMPONENTS/04_strings_random.cs#L32) |
| "losowo", "generowanie hasła" | [STR-06](3_COMPONENTS/04_strings_random.cs#L94) [STR-07](3_COMPONENTS/04_strings_random.cs#L102) |
| "rzut kostką", "wylosuj" | [STR-08](3_COMPONENTS/04_strings_random.cs#L137) [COLL-07](3_COMPONENTS/07_collections_classes.cs#L120) |
| "wczytuje dane z pliku", "rekord" | [FILE-01](3_COMPONENTS/05_files.cs#L10) [FILE-02](3_COMPONENTS/05_files.cs#L38) [COLL-01](3_COMPONENTS/07_collections_classes.cs#L7) |
| "okno dialogowe do zapisu pliku" | [FILE-03](3_COMPONENTS/05_files.cs#L54) |
| "pliki obrazów zapisane w zasobach" | [IMG-01](3_COMPONENTS/06_images_look.cs#L10) |
| "nazwa pliku graficznego utworzona na podstawie numeru" | [IMG-02](3_COMPONENTS/06_images_look.cs#L19) |
| "obrazy mają tę samą wysokość" | [IMG-03](3_COMPONENTS/06_images_look.cs#L30) |
| "przyciski wypełnione grafiką" | [IMG-04](3_COMPONENTS/06_images_look.cs#L37) |
| "tło koloru …", "kolor czcionki" | [LOOK-01](3_COMPONENTS/06_images_look.cs#L46) [LOOK-02](3_COMPONENTS/06_images_look.cs#L57) |
| "czcionka pogrubiona / pochylona, rozmiar" | [LOOK-03](3_COMPONENTS/06_images_look.cs#L64) |
| "kolor odpowiadający wartościom RGB" | [LOOK-04](3_COMPONENTS/06_images_look.cs#L72) |
| "obramowanie, rogi zaokrąglone" | [LOOK-05](3_COMPONENTS/06_images_look.cs#L79) |
| "poprzedni / następny album", "gdy pierwszy → ostatni" | [COLL-03](3_COMPONENTS/07_collections_classes.cs#L34) |
| "zwiększona o jeden liczba pobrań" | [COLL-04](3_COMPONENTS/07_collections_classes.cs#L72) |
| "testy jednostkowe", "asercja" | [TEST-01](3_COMPONENTS/08_unit_tests.cs#L11) [TEST-02](3_COMPONENTS/08_unit_tests.cs#L46) [TEST-03](3_COMPONENTS/08_unit_tests.cs#L69) |
| "nagłówek funkcji / klasy" (dokumentacja) | [DOC-01](3_COMPONENTS/09_documentation.cs#L9) [DOC-02](3_COMPONENTS/09_documentation.cs#L34) |
<!-- PHRASES END -->
