# 1_READY_APPS – every official desktop task, solved

Find the task that looks most like yours, open its folder, copy what you need.
Each folder has a **README** (task, key checklist, screenshots to take, blocks used) and a Visual Studio project.
To open them all at once, open [`../inf04-desktop.sln`](../inf04-desktop.sln), then right-click a project → **Set as Startup Project** → F5.

| Folder | Exam | The task in one line | Look here when your task has… |
|---|---|---|---|
| [01_dodaj_pracownika_2023_01](01_dodaj_pracownika_2023_01/) | 23.01 | 2 GroupBoxes, ComboBox, CheckBoxes → random password, MessageBox | password / random characters, ComboBox, CheckBoxes |
| [02_nadaj_przesylke_2023_06](02_nadaj_przesylke_2023_06/) | 23.06 | RadioButtons → image + price; postal-code validation | radio → different picture/text, images in **resources**, validation with several messages |
| [03_paszport_2024_01](03_paszport_2024_01/) | 24.01 | leaving a TextBox loads `<numer>-zdjecie.jpg`; message from fields | **Leave** event, image file chosen by typed text, "Wprowadź dane" |
| [04_moje_dzwieki_2024_06](04_moje_dzwieki_2024_06/) | 24.06 | albums from Data.txt, « » with wrap-around, Pobierz +1 | **reading a file** into a list of objects, prev/next, big styled labels |
| [05_wzornik_rgb_2025_06](05_wzornik_rgb_2025_06/) | 25.06 | 3 TrackBars → colour; button copies it | sliders, `Color.FromArgb`, one handler for many controls |
| [06_szyfrowanie_2025_06](06_szyfrowanie_2025_06/) | 25.06 | Caesar cipher GUI + SaveFileDialog + **console + unit tests** | cipher / text processing, **save to file**, **MSTest** tests, rounded border |

## What to copy from a ready app
| You need… | Copy |
|---|---|
| the logic (event handlers, helper methods) | `<Projekt>/Form1.cs`, everything inside `class Form1` |
| the whole window as it is (all controls + properties) | `Form1.Designer.cs` too. Change `namespace X;` at the top of both files to your project's name |
| images / data files | the `Resources/`, `zdjecia/` or `Data.txt` folder/file, plus the matching lines of the `.csproj` |

Every app is tested automatically by `9_SELF_TESTS` (clicks through the key's checks) and was screenshotted from that run.
