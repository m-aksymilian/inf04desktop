# 3_EXAM_TEMPLATE – clean starter projects

You normally don't open these by hand. `4_TOOLS\nowy-projekt.bat <numer>` copies them into the exam folders, puts your number in, and matches the .NET version of the PC.

| Folder | What | Starts with |
|---|---|---|
| `Desktopowa/` | WinForms app | empty `Form1` with the title "Tytuł okna <numer>" |
| `Konsola/` | console app | reading text + an integer safely, a function with the documentation header (DOC-01), `public` so tests can call it |
| `Testy/` | MSTest project (references `../Konsola`) | one test method; package versions that restore **offline** with VS 2022 |

## Without the tool (on any PC with Visual Studio)
1. **File → New → Project → "Windows Forms App"** (C#, *not* ".NET Framework" unless the PC has nothing else).
2. Name it like the sheet's folder, e.g. `desktopowa`.
3. **Rename controls** (Properties → Name) before writing code, so VS names the handlers `buttonZatwierdz_Click`, not `button1_Click`.
4. Tests: **Add → New Project → "MSTest Test Project"** → Add → Project Reference → your console project.
