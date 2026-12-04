# PRACTICE "Quiz" (góry) (INF.04-02-26.01 mobile task as a WinForms app)

Not an official desktop task. It trains **a class + a List of objects** and **the current index with wrap-around**.
Project: `Quiz/` (images `obrazy/zad1.jpg` … `zad3.jpg`) · the code: [Form1.cs](Quiz/Form1.cs).

![first question](../../9_SELF_TESTS/screenshots/p04_start.png)

## Task
- A PictureBox, the question (Label), 3 RadioButtons in a GroupBox, button **"DALEJ"**, Label **"Punkty: 0"**.
- 3 questions (from `pytania.txt`):

  | Question | Answers | Correct |
  |---|---|---|
  | Które to schronisko? | Na Rysiance. / Na Wielkiej Raczy. / Na Wielkiej Rycerzowej. | Na Wielkiej Raczy. |
  | Zwierzę na zdjęciu to | owczarek. / wilk. / kozica. | owczarek. |
  | W oddali są widoczne | Himalaje. / Alpy. / Tatry. | Tatry. |

- **DALEJ** → +1 point for the correct answer, "Punkty: X", the next question with **no answer chosen**; after the last question the first one comes back.

## Checks
- [ ] A class `Pytanie` (fields + constructor) and a `List<Pytanie>`
- [ ] The chosen radio is found with `if / else if` on `Checked`
- [ ] The radios are cleared for every new question
- [ ] After question 3 → question 1

## Components used
COLL-02 (record class with a constructor), COLL-03 (current item with wrap-around), CTRL-04 (which RadioButton is checked), IMG-02 (image from a file by name).
