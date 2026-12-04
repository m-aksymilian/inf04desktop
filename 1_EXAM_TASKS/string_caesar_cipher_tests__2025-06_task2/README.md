# 06 – INF.04-02-25.06-SG "Szyfrowanie" (desktop + console + unit tests)

Sheet: [exam_sheet_2025-06_task2_SG.pdf](exam_sheet_2025-06_task2_SG.pdf) · Key: [grading_key_2025-06_task2_SG.pdf](grading_key_2025-06_task2_SG.pdf) · Materials: none

This folder holds the WHOLE sheet:

| Part | Project | What |
|---|---|---|
| I console | `SzyfrKonsola/` | `Program.Szyfruj(tekst, klucz)` Caesar + reads text/key, with the function header comment |
| II desktop | `Szyfrowanie/` | window, Zaszyfruj, SaveFileDialog |
| III tests | `SzyfrKonsola.Tests/` | MSTest: 5 test methods = Tabela 4 |

Folders that year: `desktopowa`, `konsolowa`, `testy`, plus the file `egzamin` in the main folder. Each folder holds its zip, the modified files and its screenshots.

![cipher](../../9_SELF_TESTS/screenshots/06_szyfr.png)

## Task (desktop)
- Title **"Szyfrowanie. Wykonane przez "** + number. Window **CadetBlue**.
- Labels **"Podaj wartość klucza"**, **"Podaj tekst"**, **"Tekst zaszyfrowany"**, font **AntiqueWhite**.
- TextBox for the key.
- Multiline TextBox for the text (**WordWrap**).
- Output Label: font **AliceBlue**, **AntiqueWhite solid border with rounded corners**.
  - WinForms has no rounded-border property, so the border is drawn in the label's **Paint** event (`GraphicsPath` + 4 arcs).
- Buttons **Zaszyfruj** and **Zapisz szyfr w pliku**, **LightBlue**.
- Zaszyfruj: key not an integer → 0 (`int.TryParse` leaves 0 on failure).
- Zapisz: `SaveFileDialog`; on OK, `File.WriteAllText(fileName, cipher)`.

## Caesar (ASCII a–z only, spaces kept, any key)
```csharp
int przesuniecie = ((klucz % 26) + 26) % 26;   // -3 -> 23, 29 -> 3
wynik += (char)('a' + (znak - 'a' + przesuniecie) % 26);
```

## Unit tests in Visual Studio (offline!)
1. Solution → Add → New Project → **MSTest Test Project** (C#).
2. In the test project: Add → **Project Reference** → the console project.
3. Make the class and the method `public` (`public class Program`, `public static string Szyfruj`).
4. Write one `[TestMethod]` per case with `Assert.AreEqual(expected, Program.Szyfruj(...))`. Names should describe the case, e.g. `Szyfruj_KluczUjemny_Odszyfrowuje`.
5. **Test → Run All Tests**, then screenshot the Test Explorer (`test1.png`).

If restore fails without internet, pin the versions VS ships offline:
- `Microsoft.NET.Test.Sdk 17.10.0-preview-24080-01`
- `MSTest.TestAdapter 3.1.1`
- `MSTest.TestFramework 3.1.1`

They are in `C:\Program Files (x86)\Microsoft SDKs\NuGetPackages`. This project uses exactly those versions; a restore from that folder alone was tested and works.

## Key checks (desktop)
- [ ] Title + number; 3 labels, a TextBox and a multiline TextBox, output field, 2 buttons
- [ ] Colours: CadetBlue, LightBlue buttons, AntiqueWhite labels, AliceBlue output
- [ ] A click handler; the logic uses the cipher function
- [ ] The result is shown; the save dialog opens; the file holds the result

## Key checks (tests)
- [ ] At least one test method with an assert and a meaningful name
- [ ] abc,3→def · xyz,3→abc · def,-3→abc · abc,29→def · "ab cd",2→"cd ef"
- [ ] Screenshot of the test run, whole screen

## Blocks used
STR-01 (Caesar), VAL-04 (int.TryParse default), FILE-03 (SaveFileDialog), LOOK-05 (rounded border via Paint), TEST-01..03 (MSTest).
