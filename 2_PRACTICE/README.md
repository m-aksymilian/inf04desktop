# 2_PRACTICE – practice apps

[⬅ main playbook](../README.md)

The tasks of the other INF.04 parts (mobile sheets) done as WinForms apps: likely shapes of a future desktop task. The originals are solved in `inf04-mobile/1_EXAM_TASKS`, and the same five apps are in `inf04-react/2_PRACTICE`, so you can compare the three versions.
Open [`../inf04-desktop.sln`](../inf04-desktop.sln), right-click a project → **Set as Startup Project** → F5. Every app is clicked through by [9_SELF_TESTS](../9_SELF_TESTS/README.md).

| Folder | The app in one line | Look here when your task has… |
|---|---|---|
| [01_register_account](01_register_account/README.md) | e-mail + 2 passwords, one message Label | validation with several messages in the sheet's order |
| [02_vet_visit](02_vet_visit/README.md) | choosing a species changes the TrackBar's Maximum; summary in a MessageBox | one control changes another, TrackBar → Label, time in a DateTimePicker |
| [03_dice_game](03_dice_game/README.md) | 5 dice, click locks one, RZUT, sum | arrays, random numbers, one handler for 5 PictureBoxes, images from files |
| [04_quiz](04_quiz/README.md) | questions with radio answers, points, DALEJ | a class + List, current index with wrap-around, RadioButtons cleared |
| [05_notes](05_notes/README.md) | ListBox of notes + a form that adds one | a class with `ToString`, a List shown in a ListBox, clearing fields |

**Practise like the exam:** read the app's README (the task), close it, build the window in the designer from scratch, then write the handlers. Compare with `Form1.cs` only at the end.
