# 01 – INF.04-01-23.01-SG "Dodaj pracownika"

Sheet: [exam_sheet_2023-01_task1_SG.pdf](exam_sheet_2023-01_task1_SG.pdf) ([AG](exam_sheet_2023-01_task1_AG.pdf)) · Key: [grading_key_2023-01_task1_SG.xlsx](grading_key_2023-01_task1_SG.xlsx) · Materials: none
Project: `DodajPracownika/`. Open `inf04-desktop.sln` and set it as the startup project.
Folders that year: `desktopowa` (zip `desktopowa.zip`), `dokumentacja`, `konsola`.

![start](../../9_SELF_TESTS/screenshots/01_start.png)

## Task
- Title **"Dodaj pracownika"** + your number.
- GroupBox **"Dane Pracownika"**:
  - **Imię** label + TextBox
  - **Nazwisko** label + TextBox
  - ComboBox **Stanowisko**: Kierownik, Starszy programista, Młodszy programista, Tester
- GroupBox **"Generowanie hasła"**:
  - **"Ile znaków?"** label + TextBox
  - CheckBoxes **"Małe i wielkie litery"** (checked), **"Cyfry"**, **"Znaki specjalne"**
  - Button **"Generuj hasło"**
- Button **"Zatwierdź"**, much longer than "Generuj hasło".
- Colours: window **LightSteelBlue**; buttons **SteelBlue** with **White** text (`UseVisualStyleBackColor = false`).
- **Generuj hasło** → MessageBox with a random password of N lower-case letters. Fixed positions (allowed by the sheet):
  - "Cyfry" checked → index 0 is a digit
  - "Znaki specjalne" checked → index 1 is a special character
  - "Małe i wielkie" checked → index 2 is upper-case
- **Zatwierdź** → MessageBox with the first name, last name, position and the password generated earlier.

## Key checks
- [ ] Title + number; both group titles
- [ ] The 4 combo items (designer: Items → `Items.AddRange(...)`)
- [ ] Password + character sets in `string` variables; `haslo` is a **field**, used by both handlers
- [ ] All controls; Zatwierdź longer than Generuj
- [ ] Buttons call functions
- [ ] Colours: window, buttons, white text

## How the code meets them
- `private string haslo = "";` is a field. `MaleLitery`, `WielkieLitery`, `Cyfry`, `ZnakiSpecjalne` are `const string`.
- `LosowyZnak(zestaw)` returns `zestaw[losowanie.Next(zestaw.Length)]`, using one `Random` field.

## Screenshots (desktop1, desktop2…)
1. Initial state
2. Password message (Obraz 2)
3. Zatwierdź message with all data (Obraz 3)

## Blocks used
CTRL-03 (CheckBox), CTRL-05 (ComboBox items), STR-06 (random from a set), STR-07 (password generator), MSG-01 (MessageBox), LOOK-01 (colours).
