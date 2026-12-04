# 03 – INF.04-01-24.01-SG "Wprowadzenie danych do paszportu"

Sheet: [exam_sheet_2024-01_task1_SG.pdf](exam_sheet_2024-01_task1_SG.pdf) · Key: [grading_key_2024-01_task1_SG.pdf](grading_key_2024-01_task1_SG.pdf) · Materials: `materialy/` (archive `materialy_2024_01.7z`; password below)
Project: `Paszport/`. Materials: `materialy.7z`, password **`p@szporTy%`**, holding 000/111/333 `-zdjecie.jpg` and `-odcisk.jpg`.
Folders that year: `desktopowa` (zip `desktopowa.zip`), `dokumentacja`, `konsola`.

![333](../../9_SELF_TESTS/screenshots/03_numer_333.png)

## Task
- Title **"Wprowadzenie danych do paszportu. Wykonał: "** + number.
- TextBoxes **Numer**, **Imię**, **Nazwisko**.
- GroupBox **"Kolor oczu"** with RadioButtons **niebieskie** (checked) / zielone / piwne.
- Button **OK**.
- Two PictureBoxes with the **same height**: 180, `SizeMode = Zoom`.
- Colours: window **CadetBlue**; TextBoxes + button **Azure**.
- **Leaving "Numer"** (event **Leave**) loads `<numer>-zdjecie.jpg` and `<numer>-odcisk.jpg`. No such file → no image.
- At start the **000** images are shown.
- **OK**:
  - data filled → MessageBox **"<imie> <nazwisko> kolor oczu <kolor>"**;
  - otherwise **"Wprowadź dane"**.

## Adding the Leave event (Visual Studio)
Select textBoxNumer → Properties → ⚡ **Events** → **Leave** → double-click. VS creates `textBoxNumer_Leave`.

## Image files
- Copy the jpgs into the project folder `zdjecia`.
- Select them in Solution Explorer → Properties → **Copy to Output Directory = Copy if newer**.
- The code loads them from `Application.StartupPath\zdjecia`, so they work when started from VS and from the exe.

## Key checks
- [ ] Title + number; 3 TextBoxes, 3 radios, 2 images, button
- [ ] CadetBlue window, Azure fields + button
- [ ] Radios grouped, niebieskie checked
- [ ] A function runs on Leave of Numer
- [ ] Same image height
- [ ] 111 / 333 / 000 → both images; 444 → none
- [ ] OK message text; "Wprowadź dane"
- [ ] Start: the 000 images are visible

## Screenshots
Start (000) · after 111 · after 333 · after 444 (no images) · OK message · "Wprowadź dane".

## Blocks used
EVT-02 (Leave), IMG-02 (image from file, File.Exists), CTRL-04 (radio group → text), VAL-01 (empty fields), MSG-01, LOOK-01.
