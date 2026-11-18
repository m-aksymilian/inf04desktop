# 9_SELF_TESTS – checks of the toolbox itself (not needed at the exam)

`DesktopTests` opens every ready app off-screen and clicks through the grading key's "sprawdzić w uruchomionej aplikacji" checks:
- it fills TextBoxes, picks radios, moves sliders and presses buttons;
- it reads every MessageBox;
- it saves a screenshot of each state to `screenshots/`. The app READMEs use these.

It also checks the building blocks: the `//@` format, unique IDs, that every block ID mentioned in a README exists, and that every demo window opens.

```
cd 9_SELF_TESTS\DesktopTests
dotnet run                      # prints "N passed, 0 failed"
cd ..\..\2_BUILDING_BLOCKS\BlocksTests
dotnet test                     # the TEST-xx blocks
cd ..\..\1_READY_APPS\06_szyfrowanie_2025_06\SzyfrKonsola.Tests
dotnet test                     # the 5 test cases of the 25.06 key
```
Don't touch the mouse while `dotnet run` is going: message boxes pop up and close by themselves.
