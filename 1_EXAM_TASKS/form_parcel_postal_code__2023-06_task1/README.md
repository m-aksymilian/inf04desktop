# 02 – INF.04-01-23.06-SG "Nadaj Przesyłkę"

Sheet: [exam_sheet_2023-06_task1_SG.pdf](exam_sheet_2023-06_task1_SG.pdf) · Key: [grading_key_2023-06_task1_SG.xlsx](grading_key_2023-06_task1_SG.xlsx) · Materials: `materialy/` (unpacked; password below)
Project: `NadajPrzesylke/`. Materials: `materialy.zip`, password **`%Twoj@Paczka&`**, holding `pocztowka.png`, `list.png`, `paczka.png`.
Folders that year: `konsola`, `desktop` (zip `desktop.zip`), `dokumentacja`.

![list](../../9_SELF_TESTS/screenshots/02_list.png)

## Task
- Title **"Nadaj Przesyłkę"** + number. Window width fits the controls.
- GroupBox with RadioButtons **Pocztówka** (checked) / **List** / **Paczka**.
- GroupBox with TextBoxes **Ulica z numerem**, **Kod pocztowy**, **Miasto**.
- **"Sprawdź Cenę"** → image + price for the checked radio: 1 zł / 1,5 zł / 10 zł.
- **"Zatwierdź"** → postal-code validation (exactly 5 digits) with 3 messages.
- Label **"Cena: "**: bold and bigger.
- **Images in the app resources.**

## Adding images to resources (Visual Studio)
1. Project → Properties → **Resources** → (create if asked) → Add Resource → **Add Existing File…** → select the 3 PNGs.
2. Use them in code as `Properties.Resources.pocztowka` (the file name without extension).
3. Start image: in the designer select the PictureBox → Image → **Project resource file** → pocztowka.

This folder already has this done: `Properties/Resources.resx`, `Resources/*.png`, and the matching entries in the `.csproj`.

## Key checks
- [ ] Title + number; width fits
- [ ] "Cena:" bold + larger
- [ ] Price handler: reads `radioButton….Checked` and uses if/else
- [ ] Confirm handler: reads the postal code and checks `.Length != 5`
- [ ] Start: Pocztówka checked, pocztowka.png shown; radios grouped
- [ ] Prices and images for all 3 radios; all 3 postal-code messages

## Screenshots
Initial state · each radio after "Sprawdź Cenę" · the 3 postal-code messages.

## Blocks used
CTRL-04 (RadioButton group), IMG-01 (resources), VAL-02 (length), VAL-03 (only digits), MSG-01, LOOK-03 (bold/bigger font).
