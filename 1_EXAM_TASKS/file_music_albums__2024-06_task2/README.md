# 04 – INF.04-02-24.06-SG "MojeDźwięki"

Sheet: [exam_sheet_2024-06_task2_SG.pdf](exam_sheet_2024-06_task2_SG.pdf) · Key: [grading_key_2024-06_task2_SG.pdf](grading_key_2024-06_task2_SG.pdf) · Materials: `materialy/` (archive `pliki2_2024_06.zip`, password `My^SoUndS`)
Project: `MojeDzwieki/`. Materials: `pliki2.zip`, password **`My^SoUndS`**, holding `Data.txt`, `DataStructure.txt`, `obraz.png`, `obraz2.png` (»), `obraz3.png` («).
Folders that year: `desktopowa` (zip `desktopowa.zip`), `dokumentacja`, `konsolowa`.

![2nd album](../../9_SELF_TESTS/screenshots/04_drugi.png)

## Task
- Title **"MojeDźwięki, Wykonał:"** + number. Window **SeaGreen**.
- « and » image buttons on the left and right.
- Vinyl image.
- 5 labels: artist (**50**), title (**30, italic**), songs / year / downloads (**20**). Fonts in white and **#61D918**.
- **Pobierz**: background #61D918, **bold 20**.
- **Load** event: read `Data.txt` and show the 1st album (Gorillaz).
- «: previous album, wrapping from the first to the last. »: next album, wrapping from the last to the first.
- **Pobierz**: downloads + 1, kept in the list. It must still be +1 after moving away and back.

## Data.txt
Each record is 5 lines + an empty line, UTF-8 with BOM:
```
Gorillaz
"The Now Now"
11
2018
11000102
```
The sheet's desktop part says "Dane.txt", but the file in the archive is **Data.txt**. Downloads go up to 1 506 404 300, which fits in `int` (max 2 147 483 647).

## Key checks
- [ ] Title + number; 3 buttons incl. Pobierz; 5 labels; the image
- [ ] SeaGreen; white/#61D918; sizes 50/30/20; italic title; bold button
- [ ] A button with obraz2/obraz3; the vinyl image
- [ ] Albums kept in variables (`List<Album>`)
- [ ] The start screen shows album 1; prev/next in file order; wrap both ways
- [ ] Pobierz +1, still kept after going away and back

## Screenshots
Start · after » · « from the first album (→ last) · after Pobierz, then away and back.

## Blocks used
FILE-01 (records from a file), COLL-01 (class + List), COLL-03 (index with wrap-around), EVT-01 (Load), IMG-01 (resources: button images), LOOK-02/03 (hex colour, font size/italic/bold).
