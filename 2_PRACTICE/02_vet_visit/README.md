# PRACTICE "Wizyta u weterynarza" (INF.04-02-24.01 mobile task as a WinForms app)

Not an official desktop task. It trains **one control changing another** and a **summary line**.
Project: `WizytaWeterynarz/` · the code: [Form1.cs](WizytaWeterynarz/Form1.cs).

![filled in](../../9_SELF_TESTS/screenshots/p02_dane.png)

## Task
- Heading **"Wizyta u weterynarza"** (white text on a coloured Label).
- TextBox with placeholder **"Imię i nazwisko właściciela..."**.
- **"Gatunek"**: a ListBox with **Pies, Kot, Świnka morska**.
- **"Ile ma lat?"**, the value in a Label, a TrackBar 0..20. **Its Maximum follows the species:** Pies 18, Kot 20, Świnka morska 9.
- TextBox with placeholder **"Cel wizyty"**.
- **"Czas wizyty"**: a DateTimePicker showing only the time (`Format = Custom`, `CustomFormat = HH:mm`, `ShowUpDown = true`), 16:00 at start.
- **OK** → MessageBox `właściciel, gatunek, wiek, cel, czas` (joined with ", ").

## Checks
- [ ] Choosing a species changes the TrackBar's Maximum
- [ ] A lower Maximum lowers the age **and the Label** (the TrackBar does not fire ValueChanged then, so the handler refreshes the Label)
- [ ] The age Label follows the slider
- [ ] The message contains all 5 values joined with commas, the time as `HH:mm`

## Components used
CTRL-05 (selection event of a list), CTRL-06 (TrackBar → Label), CTRL-11 (DateTimePicker), MSG-04 (message built from many fields).
