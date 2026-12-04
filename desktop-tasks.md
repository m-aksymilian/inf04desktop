# INF.04 – desktop app tasks: full requirements

Every desktop task from the official INF.04 sheets (2021-06 … 2026-06), taken from the CKE sheets and grading keys.
Exact strings to type are in **"quotes"**; keep the Polish characters. "Okno o nazwie …" = the window title (`this.Text`).
Each task folder in `1_EXAM_TASKS/` holds its sheet (`exam_sheet_…`), grading key (`grading_key_…`, "zasady oceniania") and unpacked materials (`materialy/`).
The 2025 sheets and keys come from the TEB Wrocław solutions repo (praktycznyegzamin.pl returns 404 for them).

| # | Exam | Task | Sheet | Key | Ready app |
|---|---|---|---|---|---|
| 1 | INF.04-01-23.01-SG | Dodaj pracownika (groups, combo, checkboxes, password generator) | `inf_04_2023_01_01_SG_kolor.pdf` | `INF_04_2023_01_01_SG_zo_punktacja.xlsx` | `form_employee_password__2023-01_task1` |
| 2 | INF.04-01-23.06-SG | Nadaj Przesyłkę (radio → image + price, postal-code validation) | `inf_04_2023_06_01_SG_kolor.pdf` | `INF_04_2023_06_01_SG_zo.xlsx` | `form_parcel_postal_code__2023-06_task1` |
| 3 | INF.04-01-24.01-SG | Paszport (Leave event → images from file name, radio, message) | `inf_04_2024_01_01_SG_kolor.pdf` | `INF_04_2024_01_01_SG_zo.pdf` | `form_passport_photo__2024-01_task1` |
| 4 | INF.04-02-24.06-SG | MojeDźwięki (read records from file, prev/next with wrap, +1) | `inf_04_2024_06_02_SG_kolor.pdf` | `INF_04_2024_06_02_SG_zo.pdf` | `file_music_albums__2024-06_task2` |
| 5 | INF.04-01-25.06-SG | Wzornik kolorów RGB (3 TrackBars → colour, button copies it) | `inf_04_2025_06_01_SG.pdf` | `INF_04_2025_06_01_SG_zo.pdf` | `slider_rgb_color__2025-06_task1` |
| 6 | INF.04-02-25.06-SG | Szyfrowanie (Caesar, SaveFileDialog) + **unit tests** | `inf_04_2025_06_02_SG.pdf` | `INF_04_2025_06_02_SG_zo.pdf` | `string_caesar_cipher_tests__2025-06_task2` |

The AG variants (`exam_sheet_…_AG.pdf` in the task folders) are adapted versions of tasks 1 and 5. The SD variants contain mobile/web parts, not desktop ones.

---

## Rules common to ALL desktop tasks (from every key)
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

## 1. INF.04-01-23.01-SG – "Dodaj pracownika"
**Folders:** `desktopowa`, `dokumentacja`, `konsola`. Zip: `desktopowa.zip`. **Materials:** none.

### Layout
- Window title **"Dodaj pracownika"** + your number.
- GroupBox **"Dane Pracownika"** containing:
  - **"Imię"** label + TextBox
  - **"Nazwisko"** label + TextBox
  - ComboBox **"Stanowisko"** with exactly: **Kierownik, Starszy programista, Młodszy programista, Tester**
- GroupBox **"Generowanie hasła"** containing:
  - **"Ile znaków?"** label + TextBox
  - CheckBoxes **"Małe i wielkie litery"** (checked by default), **"Cyfry"**, **"Znaki specjalne"**
  - Button **"Generuj hasło"**
- Button **"Zatwierdź"** at the bottom, **clearly longer** than "Generuj hasło".
- Window background **LightSteelBlue (#B0C4DE)**. Buttons: background **SteelBlue (#4682B4)**, **white** text.

### Logic
- **"Generuj hasło"**:
  - The password has N characters (N from "Ile znaków?"), each drawn at random from the **lower-case letters**.
  - "Małe i wielkie litery" checked → one character is drawn from the upper-case letters.
  - "Cyfry" checked → one character is a digit.
  - "Znaki specjalne" checked → one character comes from `!@#$%^&*()_+-=`.
  - A fixed position is allowed, e.g. digit at index 0, special character at index 1.
  - The password is shown in a **MessageBox**.
  - The password and the character sets are kept in **string variables**.
  - The password must be a **field**, visible to both click handlers.
- **"Zatwierdź"** → MessageBox with the employee data + the password generated earlier, e.g. `Dane pracownika: Jan Kowalski Kierownik Hasło: …`.
- No validation of empty fields / too-short length is required.

### Key checks
- [ ] Title + number; the two groups named correctly
- [ ] Combo has the 4 items
- [ ] Password + sets are `string`; the password is a field used by both handlers
- [ ] All controls present; "Zatwierdź" longer than "Generuj hasło"
- [ ] At least one button calls a function
- [ ] Colours: window LightSteelBlue, buttons SteelBlue + white text

---

## 2. INF.04-01-23.06-SG – "Nadaj Przesyłkę"
**Folders:** `konsola`, `desktop`, `dokumentacja`. Zip: `desktop.zip`.
**Materials:** `materialy.zip`, password **`%Twoj@Paczka&`**, containing `pocztowka.png`, `list.png`, `paczka.png`.

### Layout
- Title **"Nadaj Przesyłkę"** + number. Window width fits the controls.
- GroupBox with RadioButtons **Pocztówka / List / Paczka**; Pocztówka checked at start.
- GroupBox with TextBoxes labelled **"Ulica z numerem"**, **"Kod pocztowy"**, **"Miasto"**.
- Buttons **"Sprawdź Cenę"** and **"Zatwierdź"**.
- PictureBox showing `pocztowka.png` at start. **Images stored in the app's resources** (Properties → Resources).
- Label **"Cena: "**, **bold** and visibly **larger** font.

### Logic
- **"Sprawdź Cenę"** checks which radio is selected, then:
  - Pocztówka → `pocztowka.png`, **"Cena: 1 zł"**
  - List → `list.png`, **"Cena: 1,5 zł"**
  - Paczka → `paczka.png`, **"Cena: 10 zł"**
- **"Zatwierdź"** validates the postal code (5 digits, no "-") and shows a MessageBox:
  - not exactly 5 characters → **"Nieprawidłowa liczba cyfr w kodzie pocztowym"**
  - a non-digit → **"Kod pocztowy powinien się składać z samych cyfr"**
  - OK → **"Dane przesyłki zostały wprowadzone"**
- Exactly two events: a click for each button.

### Key checks
- [ ] Title + number; width fits
- [ ] All controls; "Cena:" bold and larger
- [ ] A button calls a function
- [ ] The price handler reads the radio state and branches (if/switch)
- [ ] The confirm handler reads the postal code and checks its length
- [ ] Start: Pocztówka checked, pocztowka.png shown, radios grouped
- [ ] Prices and images per radio; the three postal-code messages

---

## 3. INF.04-01-24.01-SG – "Wprowadzenie danych do paszportu"
**Folders:** `desktopowa`, `dokumentacja`, `konsola`. Zip: `desktopowa.zip`.
**Materials:** `materialy.7z`, password **`p@szporTy%`**. It contains `000-`, `111-`, `333-` × `zdjecie.jpg` / `odcisk.jpg`.

### Layout
- Title **"Wprowadzenie danych do paszportu. Wykonał: "** + number.
- TextBoxes labelled **"Numer"**, **"Imię"**, **"Nazwisko"**.
- GroupBox **"Kolor oczu"** with RadioButtons **"niebieskie"** (checked), **"zielone"**, **"piwne"**. Only one can be selected.
- Button **"OK"**.
- Two PictureBoxes: `000-zdjecie.jpg` and `000-odcisk.jpg`, **same height** (180 in the illustration).
- Window **CadetBlue (#5F9EA0)**. TextBoxes and the button **Azure (#F0FFFF)**.

### Logic
- **Leaving the "Numer" field** (`Leave` event) loads both images:
  - `<numer>-zdjecie.jpg` and `<numer>-odcisk.jpg` (e.g. 333 → `333-zdjecie.jpg`);
  - if the file does not exist (e.g. 444), **no image** is shown.
- **"OK"**:
  - all fields filled → MessageBox **"<imie> <nazwisko> kolor oczu <kolor>"**;
  - otherwise (no first name or last name) → **"Wprowadź dane"**.

### Key checks
- [ ] Title + number; 3 TextBoxes, 3 RadioButtons, 2 PictureBoxes, a button
- [ ] Colours: CadetBlue window, Azure fields + button
- [ ] Radios grouped; "niebieskie" checked at start
- [ ] A function runs on leaving "Numer" (or on the button)
- [ ] Same image height
- [ ] 111 / 333 / 000 show both images; any other number shows none
- [ ] The message text; "Wprowadź dane"
- [ ] Start: the 000 images are visible

---

## 4. INF.04-02-24.06-SG – "MojeDźwięki"
**Folders:** `desktopowa`, `dokumentacja`, `konsolowa`. Zip: `desktopowa.zip`.
**Materials:** `pliki2.zip`, password **`My^SoUndS`**, containing:
- `Data.txt`: UTF-8 with BOM. Each record is 5 lines followed by an empty line: artist / `"album"` / songs / year / downloads.
- `DataStructure.txt`
- `obraz.png` (vinyl), `obraz2.png` / `obraz3.png` (arrows).

The sheet's desktop part calls the file "Dane.txt", but the archive has **Data.txt**.

### Layout
- Title **"MojeDźwięki, Wykonał:"** + number. Window **SeaGreen (#2E8B57)**.
- Left and right Buttons with images `obraz2.png` / `obraz3.png` (image height 70).
- PictureBox with `obraz.png` (vinyl record).
- 5 Labels: artist, album title, number of songs, year, downloads.
  - Fonts: white and **#61D918**; sizes **50** (artist), **30** (title, *italic*), **20** (the rest).
- Button **"Pobierz"**: background **#61D918**, **bold** font size **20**.

### Logic
- **On load:** read the file and show the first album (Gorillaz).
- **Left:** previous album; from the first one, jump to the last (Faith No More).
- **Right:** next album; from the last one, jump to the first.
- **"Pobierz":** downloads + 1 for the current album, kept in memory. It must still be +1 after moving away and back.
- Use a class/struct: 2 strings + 3 ints (≥ 32-bit; the largest value is 1506404300, which fits in `int`).

### Key checks
- [ ] Title + number; 3 buttons incl. "Pobierz", 5 labels, the image
- [ ] SeaGreen window; white/#61D918 labels; sizes 50/30/20; italic title; bold button
- [ ] At least one button with obraz2/obraz3; the vinyl image
- [ ] Album data kept in variables (a list of objects)
- [ ] The start screen shows the first album; prev/next work in file order; wrap-around both ways
- [ ] Pobierz +1, still kept after navigating away and back

---

## 5. INF.04-01-25.06-SG – "Wzornik kolorów RGB"
**Folders:** `desktopowa`, `dokumentacja`, `konsolowa`. Zip: `desktopowa.zip`. **Materials:** none.

### Layout
- Title **"Wzornik kolorów RGB. Wykonał"** + number. Window **Cornsilk (#FFF8DC)**.
- Large rectangle (Panel/Label), white at start.
- Label **"Dobierz kolor suwakami i zapisz przyciskiem:"**.
- Three TrackBars, range **0–255**, initial value **255**:
  - labels **R / G / B** on their left;
  - value labels (**255**) on their right.
- Button **"Pobierz"**, colour **Peru (#CD853F)**.
- Small rectangle (Label): white, text **"255, 255, 255"**.

### Logic
- Moving any slider updates its value label and the large rectangle's colour (`Color.FromArgb(r, g, b)`).
- **"Pobierz"** copies the current colour + text `"r, g, b"` into the small rectangle.
- Later slider moves change only the large rectangle.

### Key checks
- [ ] All controls laid out as in the illustration; the rectangles can be any control
- [ ] Start: white rectangles, "255, 255, 255", sliders 0–255 at 255, labels 255
- [ ] Click handler defined
- [ ] Each slider updates its label and the big colour
- [ ] Only the button changes the small rectangle's colour + text

---

## 6. INF.04-02-25.06-SG – "Szyfrowanie" (+ unit tests)
**Folders:** `desktopowa`, `konsolowa`, `testy`, with the file `egzamin` in the main folder. **Materials:** none.

### Console part (needed by the GUI)
Caesar cipher in a separate function `Szyfruj(string tekst, int klucz)`:
- shifts only `a`–`z` (ASCII 97–122);
- keeps spaces;
- the key can be negative or > 26;
- key 0 → the same text.

### Layout
- Title **"Szyfrowanie. Wykonane przez "** + number. Window **CadetBlue (#5F9EA0)**.
- Labels **"Podaj wartość klucza"**, **"Podaj tekst"**, **"Tekst zaszyfrowany"**, font **AntiqueWhite (#FAEBD7)**.
- A TextBox for the key.
- A multiline TextBox for the text, with **WordWrap**.
- An output field (Label):
  - font **AliceBlue (#F0F8FF)**;
  - **solid AntiqueWhite border with rounded corners**. WinForms has no rounded border, so paint it in the `Paint` event.
- Buttons **"Zaszyfruj"** and **"Zapisz szyfr w pliku"**, background **LightBlue (#ADD8E6)**.

### Logic
- **"Zaszyfruj"**: read the key (not an integer → **0**) and the text, then show `Szyfruj(text, key)`.
- **"Zapisz szyfr w pliku"**: open a **SaveFileDialog** and write the encrypted text to the chosen file.

### Unit tests (Część III, folder `testy`)
One test method per case, each with an assert, with names that say what is tested:

| # | Goal | Text | Key | Expected |
|---|---|---|---|---|
| 1 | basic | abc | 3 | def |
| 2 | wrap-around | xyz | 3 | abc |
| 3 | negative key (decrypt) | def | -3 | abc |
| 4 | key > 26 | abc | 29 | def |
| 5 | space in text | ab cd | 2 | cd ef |

Screenshots `test1.png`, … showing the test results. Zip the test project and also copy the test file out of the zip.

### Key checks
- [ ] Title + number; 3 labels, 2 text fields, output field, 2 buttons
- [ ] Colours: CadetBlue, LightBlue, AntiqueWhite labels, AliceBlue output
- [ ] Click handler(s); the logic uses the cipher function
- [ ] The cipher result is shown; SaveFileDialog opens; the file holds the result
- [ ] Tests: assertions, meaningful names, the 5 cases, a screenshot of the run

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
