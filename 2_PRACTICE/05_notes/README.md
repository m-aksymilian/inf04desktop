# PRACTICE "Notatki" (INF.04-02-26.06 mobile task as a WinForms app)

Not an official desktop task. It trains **a List of objects shown in a ListBox** and **a form that adds an object**.
Project: `Notatki/` · the code: [Form1.cs](Notatki/Form1.cs).

![after DODAJ](../../9_SELF_TESTS/screenshots/p05_dodana.png)

## Task
- Heading **"Notatki"**, a ListBox with one note at start: **"Zakupy: Chleb, mleko, masło"**.
- Heading **"Dodanie notatki"**, **"Tytuł notatki:"** + TextBox, **"Treść notatki:"** + TextBox, button **"DODAJ"**.
- **DODAJ** → a new note `Tytuł: Treść` at the end of the list; both fields are emptied.

## Checks
- [ ] A class `Notatka` (fields + constructor + `ToString`) and a `List<Notatka>`
- [ ] The ListBox is filled from the List with a loop
- [ ] The new note is at the end, the fields are empty afterwards

## Components used
COLL-02 (record class with a constructor), COLL-06 (show a List in a ListBox), CTRL-01 (Clear a TextBox).
