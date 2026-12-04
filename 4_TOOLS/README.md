# 4_TOOLS – scripts for exam day

Double-click a `.bat` file, or run it from a terminal with arguments. The `.ps1` files hold the code; each `.bat` just starts its `.ps1` without the PowerShell execution-policy problem.

| Tool | When | What it does |
|---|---|---|
| `nowy-projekt.bat <numer> [-Desktop desktopowa] [-Konsola konsolowa] [-Dokumentacja dokumentacja] [-Testy] [-Cel D:\]` | **start of the exam** | creates `<numer>\` with the folders + ready VS projects (number in the title and doc header, .NET version of this PC), `.sln` files, `egzamin.txt`. `-Testy` adds an MSTest project that references the console app |
| `spakuj.bat <folder> [-Zip desktop.zip] [-UsunProjekt]` | **end**, once per folder (desktopowa, konsolowa, testy) | `<folder>.zip` without bin/obj/.vs, copies the modified `.cs` files and the `.exe` (+ .dll, .runtimeconfig.json) next to it, checks the zip. A project referenced from another folder (testy → Konsola) is packed into the zip too, so every zip builds on its own. `-UsunProjekt` then deletes the project folders |
| `zainstaluj-snippety.bat` | once, before you start coding | copies the block snippets into Visual Studio. Type `ctrl05`, `str01`… + **Tab Tab** |
| `gen-snippets.mjs` | at home, after editing blocks (`node 4_TOOLS/gen-snippets.mjs`) | rebuilds `snippets/`, the VS Code snippets and `3_COMPONENTS/README.md` |

Folder names differ between sheets (`desktop` / `desktopowa`, `konsola` / `konsolowa`, `testy`). Always pass what the sheet says.
