# How the code in this toolbox is written

[⬅ main playbook](README.md)

Every exam solution, practice app and component uses the same **plain exam style**: only what the INF.04 keys check and what you can retype from memory. If something here looks unfamiliar, it shouldn't be in the toolbox.

## 1. The shape of Form1.cs

```csharp
namespace Desktopowa;

public partial class Form1 : Form
{
    private int licznik = 0;                     // 1. fields (the form's data)

    public Form1()
    {
        InitializeComponent();                   // 2. constructor: start values, filling lists
    }

    private void buttonDodaj_Click(object sender, EventArgs e)   // 3. event handlers
    {
        licznik++;
        PokazLicznik();
    }

    private void PokazLicznik()                  // 4. your own helper methods
    {
        labelLicznik.Text = "Licznik: " + licznik;
    }
}

public class Album                               // 5. extra classes: at the end of the file (or Add -> Class)
{
    public string Tytul;
}
```

## 2. Controls and events

- **Rename every control first:** the type + a Polish name, `textBoxImie`, `buttonZatwierdz`, `labelWynik`. The keys count `button1` / `textBox1` against you.
- Handlers keep the name Visual Studio gives them: `buttonZatwierdz_Click(object sender, EventArgs e)`. Hook them in the designer: Properties → ⚡.
- **Windows Forms .NET** (not .NET Framework), C#, the designer for every control. No controls created in code.

## 3. Reading what the user typed

```csharp
string imie = textBoxImie.Text.Trim();
int liczba = 0;
int.TryParse(textBoxLiczba.Text.Trim(), out liczba);   // not a number -> liczba stays 0
```

- `int.TryParse` for what the user types. `int.Parse` only for data from the task's own file.
- `NumericUpDown.Value` is a `decimal`: write `(int)numericUpDownIlosc.Value`.

## 4. Text

| Instead of | Write |
|---|---|
| `$"Wynik: {x}"`, `string.Format` | `"Wynik: " + x` |
| `"\n"` | `Environment.NewLine` |
| `x.ToString("F2")`, `{x:0.00}` | `x.ToString("0.00")` |

Messages: `MessageBox.Show("…")` with the sheet's text copied exactly (Polish letters too).

## 5. Conditions and loops

```csharp
if (kodPocztowy.Length != 5)
{
    MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
}
else if (!SameCyfry(kodPocztowy))
{
    MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr");
}
```

- `if / else if / else`, never `?:` or `??`.
- `foreach (Album album in albumy)` when only the elements are needed, `for (int i = 0; i < n; i++)` when the index is needed too.
- `return;` at the top of a handler to stop after an error message.

## 6. Data

| You need… | Write |
|---|---|
| a fixed number of values (5 dice) | an array: `int[] oczka = new int[5];` |
| a list that grows (albums from a file, notes) | `List<Album> albumy = new List<Album>();` |
| one record (album, person, question) | a class with **public fields** and a constructor that assigns them |
| text of an object in a ListBox | `public override string ToString()` in the class |
| random numbers | ONE field for the whole form: `private static Random losowanie = new Random();` then `losowanie.Next(1, 7)` (1..6) |

Not used at all: `var`, lambdas (`=>`), LINQ (`Select`, `Where`, `Sum`, `Any`, `OrderBy`), properties `{ get; set; }`, tuples, `record`, `async`, `Convert.ToInt32`.

## 7. Look

- Colours: the named colour from the sheet (`Color.CadetBlue`) or its hex (`ColorTranslator.FromHtml("#5F9EA0")`).
- A button with a colour also needs `UseVisualStyleBackColor = false`.
- Fonts: `new Font("Segoe UI", 14, FontStyle.Bold)`.
- Set the look in the designer whenever you can: the grader reads it in `Form1.Designer.cs`.

## 8. Files and images

- Data and image files go next to the `.exe` (the template `.csproj` copies `*.txt`, `*.csv`, `*.jpg`, `*.png` automatically).
- `Path.Combine(Application.StartupPath, "zdjecia", nazwa)` + `File.Exists` before `Image.FromFile`.
- `File.ReadAllLines(sciezka)` for a whole file.

## 9. Formatting and names

- Braces on their own lines and always written (even for one line), 4 spaces.
- Polish names written in full: `liczbaPobran`, `aktualny`, `PokazAlbum`.
- Methods and classes in PascalCase (`PokazAlbum`, `Album`); fields, variables and parameters in camelCase (`aktualny`, `nowyTytul`); public fields of a class in PascalCase (`album.Tytul`).
- The documentation comment (DOC-01 / DOC-02) above the method or class the sheet names.
- Methods the unit tests call: `public static` in `public class Program` of the console project.
