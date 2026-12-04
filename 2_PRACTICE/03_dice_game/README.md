# PRACTICE "Gra w kości" (INF.04-01-26.01 mobile task as a WinForms app)

Not an official desktop task. It trains **arrays, random numbers and one click handler for several images**.
Project: `GraWKosci/` (images `kosci/kosc0.png` … `kosc6.png`, copied next to the .exe by the `.csproj`) · the code: [Form1.cs](GraWKosci/Form1.cs).

![one die kept](../../9_SELF_TESTS/screenshots/p03_zatrzymana.png)

## Task
- 5 PictureBoxes in a row, `kosc0.png` (no dots) at start; button **"RZUT"**; a big Label with the sum, **0** at start.
- **RZUT** → every die that takes part gets a random 1..6; the Label shows the sum of all dots.
- **Click a die** → it is kept (grey background) and keeps its dots on the next RZUT; a second click → it takes part again.

## Checks
- [ ] One handler (`pictureBoxKosc_Click`) is chosen in Events → Click for all 5 PictureBoxes
- [ ] One `Random` field for the whole form
- [ ] A kept die does not change, a released one does
- [ ] The sum is counted with a loop

## Components used
STR-06 (one Random field), COLL-07 (array of 5 dice filled in a loop + sum), EVT-03 (one handler for many controls, `sender`), EVT-08 (click on a PictureBox toggles), IMG-02 (image from a file by name).
