# 05 – INF.04-01-25.06-SG "Wzornik kolorów RGB"

Sheet: [exam_sheet_2025-06_task1_SG.pdf](exam_sheet_2025-06_task1_SG.pdf) ([AG](exam_sheet_2025-06_task1_AG.pdf)) · Key: [grading_key_2025-06_task1_SG.pdf](grading_key_2025-06_task1_SG.pdf) · Materials: none
Project: `WzornikRGB/`. No materials.
Folders that year: `desktopowa` (zip `desktopowa.zip`), `dokumentacja`, `konsolowa`.

![after Pobierz](../../9_SELF_TESTS/screenshots/05_pobierz.png)

## Task
- Title **"Wzornik kolorów RGB. Wykonał"** + number. Window **Cornsilk**.
- Large rectangle (Panel, white).
- Label **"Dobierz kolor suwakami i zapisz przyciskiem:"**.
- 3 TrackBars with **Minimum 0, Maximum 255, Value 255**; labels R/G/B on the left and value labels ("255") on the right.
- Button **Pobierz**, **Peru**.
- Small rectangle (Label, white, BorderStyle FixedSingle, text **"255, 255, 255"**).
- Moving a slider changes its value label + the big rectangle's colour `Color.FromArgb(r, g, b)`.
- **Pobierz** copies the colour + `"r, g, b"` text into the small rectangle. Later slider moves don't change it.

## One handler for 3 TrackBars (Visual Studio)
1. Double-click trackBarR. VS creates `trackBarR_Scroll`; rename it to `suwak_ValueChanged` and put it under the **ValueChanged** event.
2. For trackBarG / trackBarB: Properties → ⚡ Events → **ValueChanged** → choose `suwak_ValueChanged` from the dropdown.

`Scroll` works too. `ValueChanged` also fires when the value is set from code.

## Key checks
- [ ] All controls laid out as in Obraz 2; the rectangles can be any control
- [ ] Start: white, "255, 255, 255", sliders 0–255 at 255, labels 255
- [ ] Click handler defined
- [ ] Each slider updates its label and the big colour
- [ ] Only the button changes the small rectangle's colour and text

## Screenshots
Start · after moving sliders (Obraz 3) · after Pobierz (Obraz 4) · more moves, small rectangle unchanged (Obraz 5).

## Blocks used
CTRL-06 (TrackBar), EVT-03 (one handler for many controls), LOOK-04 (Color.FromArgb).
