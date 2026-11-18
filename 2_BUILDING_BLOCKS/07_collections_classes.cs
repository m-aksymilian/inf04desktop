// ======================================================================
// 07 COLLECTIONS & CLASSES - data records, lists, "current item" navigation, LINQ basics.
// A class can go at the END of Form1.cs (after the Form1 class) or in its own file (Add -> Class).
// ======================================================================
namespace BlocksDemo;

//@ COLL-01 | class with properties for one record (2 strings + 3 ints, 24.06) | -
public class Album
{
    public string Wykonawca { get; set; }
    public string Tytul { get; set; }
    public int LiczbaUtworow { get; set; }
    public int Rok { get; set; }
    public int LiczbaPobran { get; set; }     // int = 32-bit (max 2 147 483 647); long for bigger numbers

    public override string ToString()          // what a ListBox / ComboBox shows for this object
    {
        return Wykonawca + " - " + Tytul;
    }
}

//@ COLL-07 | simple record class with a constructor | -
public class Osoba
{
    public string Imie { get; set; }
    public string Nazwisko { get; set; }
    public int Wiek { get; set; }

    public Osoba()
    {
    }

    public Osoba(string imie, string nazwisko, int wiek)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
    }
}

public class Demo07Collections : DemoForm
{
    //@ COLL-02 | current item with prev / next and wrap-around (first <-> last) | List albumy, int aktualny
    private List<Album> albumy = new List<Album>();
    private int aktualny = 0;

    private void buttonPoprzedni_Click(object sender, EventArgs e)
    {
        aktualny--;
        if (aktualny < 0)
        {
            aktualny = albumy.Count - 1;
        }
        PokazAktualny();
    }

    private void buttonNastepny_Click(object sender, EventArgs e)
    {
        aktualny++;
        if (aktualny >= albumy.Count)
        {
            aktualny = 0;
        }
        PokazAktualny();
        // one line: aktualny = (aktualny + 1) % albumy.Count;   back: (aktualny - 1 + albumy.Count) % albumy.Count
    }

    //@ COLL-03 | change a field of the current object (+1 downloads) - stays in the list | COLL-02
    private void buttonPobierzAlbum_Click(object sender, EventArgs e)
    {
        albumy[aktualny].LiczbaPobran++;
        PokazAktualny();
    }

    private void PokazAktualny()
    {
        Album a = albumy[aktualny];
        labelAlbum.Text = $"{aktualny + 1}/{albumy.Count}: {a.Wykonawca} {a.Tytul} - pobrań {a.LiczbaPobran}";
    }

    //@ COLL-04 | LINQ: filter, find, sum, max, average, sort | using System.Linq (implicit)
    private string Statystyki(List<Osoba> osoby)
    {
        List<Osoba> dorosli = osoby.Where(o => o.Wiek >= 18).ToList();
        Osoba najstarsza = osoby.OrderByDescending(o => o.Wiek).First();
        Osoba anna = osoby.FirstOrDefault(o => o.Imie == "Anna");          // null when not found
        int sumaLat = osoby.Sum(o => o.Wiek);
        double sredniWiek = osoby.Average(o => o.Wiek);
        List<Osoba> wgNazwiska = osoby.OrderBy(o => o.Nazwisko).ToList();
        return $"dorośli: {dorosli.Count}, najstarsza: {najstarsza.Imie}, Anna: {(anna != null ? "jest" : "brak")}, "
             + $"suma lat: {sumaLat}, średnio: {sredniWiek:F1}, pierwszy wg nazwiska: {wgNazwiska[0].Nazwisko}";
    }

    //@ COLL-05 | show a list in a ListBox (objects -> ToString) and react to selection | ListBox listBoxOsoby
    private void WypelnijListe(List<Osoba> osoby)
    {
        listBoxOsoby.Items.Clear();
        foreach (Osoba o in osoby)
        {
            listBoxOsoby.Items.Add(o.Imie + " " + o.Nazwisko);
        }
    }

    private void listBoxOsoby_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (listBoxOsoby.SelectedIndex >= 0)
        {
            labelWybrana.Text = "Wybrano nr " + (listBoxOsoby.SelectedIndex + 1);
        }
    }

    //@ COLL-06 | array of N objects created in a loop (e.g. 5 dice) + sum with a loop | -
    private int[] oczka = new int[5];

    private int RzucKoscmi()
    {
        int suma = 0;
        for (int i = 0; i < oczka.Length; i++)
        {
            oczka[i] = Random.Shared.Next(1, 7);
            suma += oczka[i];
        }
        return suma;
    }

    //@ COLL-08 | Dictionary: count occurrences / look up by key | -
    private string PoliczWystapienia(int[] liczby)
    {
        Dictionary<int, int> ile = new Dictionary<int, int>();
        foreach (int liczba in liczby)
        {
            if (ile.ContainsKey(liczba))
            {
                ile[liczba]++;
            }
            else
            {
                ile[liczba] = 1;
            }
        }
        return string.Join(", ", ile.OrderBy(p => p.Key).Select(p => $"{p.Key}x{p.Value}"));
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private Label labelAlbum = Lbl("", 450);
    private ListBox listBoxOsoby = new ListBox { Height = 60, Width = 200 };
    private Label labelWybrana = Lbl("", 150);
    private Label labelStat = new Label { AutoSize = true, MaximumSize = new Size(500, 0) };
    private List<Osoba> osobyDemo = new List<Osoba>
    {
        new Osoba("Jan", "Kowalski", 35), new Osoba("Anna", "Nowak", 17), new Osoba("Piotr", "Adamski", 41),
    };

    public Demo07Collections() : base("07 collections & classes")
    {
        albumy.Add(new Album { Wykonawca = "Gorillaz", Tytul = "\"The Now Now\"", LiczbaPobran = 11000102 });
        albumy.Add(new Album { Wykonawca = "Wilki", Tytul = "\"wilki\"", LiczbaPobran = 4000230 });
        albumy.Add(new Album { Wykonawca = "Faith No More", Tytul = "\"Angel Dust\"", LiczbaPobran = 1506404300 });
        listBoxOsoby.SelectedIndexChanged += listBoxOsoby_SelectedIndexChanged;
        Row("COLL-02 / COLL-03", Btn("«", buttonPoprzedni_Click), Btn("»", buttonNastepny_Click), Btn("Pobierz +1", buttonPobierzAlbum_Click));
        Row("", labelAlbum);
        Row("COLL-04 LINQ", Btn("Statystyki", (s, e) => labelStat.Text = Statystyki(osobyDemo)), labelStat);
        Row("COLL-05 ListBox", listBoxOsoby, labelWybrana);
        Row("COLL-06 / COLL-08", Btn("Rzuć 5 kośćmi", (s, e) => labelStat.Text = "suma: " + RzucKoscmi() + " (" + string.Join(" ", oczka) + ")  " + PoliczWystapienia(oczka)));
        WypelnijListe(osobyDemo);
        PokazAktualny();
    }
}
