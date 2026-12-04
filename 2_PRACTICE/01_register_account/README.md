# PRACTICE "Rejestruj konto" (INF.04-01-21.06 / 22.01 mobile task as a WinForms app)

Not an official desktop task. It trains **validation with several messages in one Label**.
Project: `RejestracjaKonta/` · the code: [Form1.cs](RejestracjaKonta/Form1.cs).

![after a correct registration](../../9_SELF_TESTS/screenshots/p01_witaj.png)

## Task
- Title **"Rejestracja konta. Wykonał: <numer>"**, heading **"Rejestruj konto"**.
- Labels + TextBoxes: **"Podaj e-mail:"** (placeholder "email"), **"Podaj hasło:"**, **"Powtórz hasło:"** (both hidden: `PasswordChar = '*'`).
- Button **"ZATWIERDŹ"**, and under it a Label with **"Autor: <numer>"** at start.
- ZATWIERDŹ, in this order:
  1. no `@` in the e-mail → **"Nieprawidłowy adres e-mail"**
  2. different passwords → **"Hasła się różnią"**
  3. otherwise → **"Witaj <e-mail>"**

## Checks
- [ ] Controls renamed (`textBoxEmail`, `buttonZatwierdz`…), the password fields hide the characters
- [ ] The start text of the Label is "Autor: <numer>"
- [ ] Each of the 3 cases shows its message; the order of the checks is the sheet's

## Components used
CTRL-01 (read a TextBox with Trim), VAL-06 (e-mail has `@`), LOOK-01 (button colour: `UseVisualStyleBackColor = false`).
