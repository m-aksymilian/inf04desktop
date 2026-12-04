# 1_EXAM_TASKS – every official desktop task, solved

[⬅ main playbook](../README.md)

Find the task that looks most like yours, open its folder, copy what you need.
Each folder has a **README** (task, key checklist, screenshots to take, components used), the official **sheet(s)**, the **grading key**, the exam **materials** (already unpacked) and a Visual Studio project.
To open them all at once, open [`../inf04-desktop.sln`](../inf04-desktop.sln), then right-click a project → **Set as Startup Project** → F5.

Folder names: `<category>_<topic>__<YYYY-MM>_task<N>`, where the date and task number are the sheet's (`2024-06_task2` = INF.04-**02**-**24.06**-SG). The same naming is used in the `C--` and `inf04-mobile` toolboxes.

| Folder | Exam | The task in one line | Look here when your task has… |
|---|---|---|---|
| [form_employee_password__2023-01_task1](form_employee_password__2023-01_task1/README.md) | 01-23.01-SG (+AG) | 2 GroupBoxes, ComboBox, CheckBoxes → random password, MessageBox | password / random characters, ComboBox, CheckBoxes |
| [form_parcel_postal_code__2023-06_task1](form_parcel_postal_code__2023-06_task1/README.md) | 01-23.06-SG | RadioButtons → image + price; postal-code validation | radio → different picture/text, images in **resources**, validation with several messages |
| [form_passport_photo__2024-01_task1](form_passport_photo__2024-01_task1/README.md) | 01-24.01-SG | leaving a TextBox loads `<numer>-zdjecie.jpg`; message from fields | **Leave** event, image file chosen by typed text, "Wprowadź dane" |
| [file_music_albums__2024-06_task2](file_music_albums__2024-06_task2/README.md) | 02-24.06-SG | albums from Data.txt, « » with wrap-around, Pobierz +1 | **reading a file** into a list of objects, prev/next, big styled labels |
| [slider_rgb_color__2025-06_task1](slider_rgb_color__2025-06_task1/README.md) | 01-25.06-SG (+AG) | 3 TrackBars → colour; button copies it | sliders, `Color.FromArgb`, one handler for many controls |
| [string_caesar_cipher_tests__2025-06_task2](string_caesar_cipher_tests__2025-06_task2/README.md) | 02-25.06-SG | Caesar cipher GUI + SaveFileDialog + **console + unit tests** | cipher / text processing, **save to file**, **MSTest** tests, rounded border |

## Rules in every desktop grading key
- "Kryteria … sprawdzić w kodzie źródłowym": the code is read, and the elements must be syntactically correct.
- If the app does not compile **because of your files**, all the "running" criteria fail. Errors elsewhere (libraries) get judged from code + screenshots.
- **Window title** with **your exam number** is always checked. It is usually also the first criterion with the list of controls.
- **Colours** are checked: window background, button background/foreground, label font colour. Use the exact named colour (`Color.CadetBlue`) or the hex value (`ColorTranslator.FromHtml("#5F9EA0")`).
- **Event handlers** must exist: "Po wciśnięciu przycisku wywoływana jest funkcja".
- **Readable code**: one statement per line, spaces around operators, consistent braces, meaningful names. Default `button1` / `textBox1` names count against you. Rename controls (`buttonZatwierdz`, `textBoxImie`).
- Typos in displayed texts are tolerated ("Dopuszcza się literówki").
- **Deliverables:** the folder `desktopowa` (2023.06: `desktop`) contains:
  - the **zipped whole project** (`desktopowa.zip` / `desktop.zip`),
  - the modified source files **outside** the zip (`Form1.cs` + `Form1.Designer.cs`),
  - optionally the executable.
- **Screenshots:** `desktop1`, `desktop2`, … of the whole screen, with the taskbar and the IDE visible.
- **egzamin document:** OS, IDE names, programming languages (2023–2024: office document with signed screenshots).
- **Documentation comment** (function header) is required in the **console** app, with `autor: <numer>`. The C++ toolbox has the template.

---

## Patterns across the 6 tasks (what to expect next)
| Pattern | 23.01 | 23.06 | 24.01 | 24.06 | 25.06a | 25.06b |
|---|:-:|:-:|:-:|:-:|:-:|:-:|
| Title with your number | ✔ | ✔ | ✔ | ✔ | ✔ | ✔ |
| Exact window / button / label colours | ✔ | | ✔ | ✔ | ✔ | ✔ |
| GroupBox + RadioButtons / CheckBoxes | ✔ | ✔ | ✔ | | | |
| ComboBox with fixed items | ✔ | | | | | |
| MessageBox with formatted text | ✔ | ✔ | ✔ | | | |
| Validation (length, digits, empty, int) | | ✔ | ✔ | | | ✔ |
| Images (resources / file by name / button image) | | ✔ | ✔ | ✔ | | |
| Event other than Click (Leave, Scroll, Load, Paint) | | | Leave | Load | Scroll | Paint |
| File read / write (records, SaveFileDialog) | | | | read | | write |
| List of objects + index with wrap-around | | | | ✔ | | |
| Random characters (password) | ✔ | | | | | |
| Unit tests | | | | | | ✔ |

## Sheets, keys and materials

| Exam | Sheet | Key | Materials + archive password |
|---|---|---|---|
| 01-23.01-SG | [SG](form_employee_password__2023-01_task1/exam_sheet_2023-01_task1_SG.pdf), [AG](form_employee_password__2023-01_task1/exam_sheet_2023-01_task1_AG.pdf) | [xlsx](form_employee_password__2023-01_task1/grading_key_2023-01_task1_SG.xlsx) | none |
| 01-23.06-SG | [SG](form_parcel_postal_code__2023-06_task1/exam_sheet_2023-06_task1_SG.pdf) | [xlsx](form_parcel_postal_code__2023-06_task1/grading_key_2023-06_task1_SG.xlsx) | `materialy/` · `%Twoj@Paczka&` |
| 01-24.01-SG | [SG](form_passport_photo__2024-01_task1/exam_sheet_2024-01_task1_SG.pdf) | [pdf](form_passport_photo__2024-01_task1/grading_key_2024-01_task1_SG.pdf) | `materialy/` (+ .7z) · `p@szporTy%` |
| 02-24.06-SG | [SG](file_music_albums__2024-06_task2/exam_sheet_2024-06_task2_SG.pdf) | [pdf](file_music_albums__2024-06_task2/grading_key_2024-06_task2_SG.pdf) | `materialy/` (+ .zip) · `My^SoUndS` |
| 01-25.06-SG | [SG](slider_rgb_color__2025-06_task1/exam_sheet_2025-06_task1_SG.pdf), [AG](slider_rgb_color__2025-06_task1/exam_sheet_2025-06_task1_AG.pdf) | [pdf](slider_rgb_color__2025-06_task1/grading_key_2025-06_task1_SG.pdf) | none |
| 02-25.06-SG | [SG](string_caesar_cipher_tests__2025-06_task2/exam_sheet_2025-06_task2_SG.pdf) | [pdf](string_caesar_cipher_tests__2025-06_task2/grading_key_2025-06_task2_SG.pdf) | none |

AG = the same task adapted for students with special needs. The SD sheets of those years have mobile/web parts, not desktop ones.
Sources: praktycznyegzamin.pl/inf04/praktyka; the 2025 sheets and all keys from github.com/Technikum-TEB-Edukacja-we-Wroclawiu/INF.04-rozwiazania (`_arkusze/`).

## What to copy from an exam task
| You need… | Copy |
|---|---|
| the logic (event handlers, helper methods) | `<Projekt>/Form1.cs`, everything inside `class Form1` |
| the whole window as it is (all controls + properties) | `Form1.Designer.cs` too. Change `namespace X;` at the top of both files to your project's name |
| images / data files | the `Resources/`, `zdjecia/` or `Data.txt` folder/file, plus the matching lines of the `.csproj` |

Every app is tested automatically by `9_SELF_TESTS` (clicks through the key's checks) and was screenshotted from that run.
