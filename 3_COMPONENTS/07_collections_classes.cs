// ======================================================================
// 07 COLLECTIONS & CLASSES - data records, lists, "current item" navigation.
// A class goes at the END of Form1.cs (after the Form1 class) or in its own file (Add -> Class).
// ======================================================================
namespace BlocksDemo;

//@ COLL-01 | class for one record: 2 strings + 3 ints (24.06 Album) | -
public class Album
{
    public string Wykonawca;
    public string Tytul;
    public int LiczbaUtworow;
    public int Rok;
    public int LiczbaPobran;     // int = 32-bit (max 2 147 483 647); long for bigger numbers
}

//@ COLL-02 | simple record class with a constructor | -
public class Osoba
{
    public string Imie;
    public string Nazwisko;
    public int Wiek;

    public Osoba(string imie, string nazwisko, int wiek)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
    }
}

public class Demo07Collections : DemoForm
{
    //@ COLL-03 | current item with prev / next and wrap-around (24.06 «  »: first <-> last) | -
    private List<Album> albumy = new List<Album>();
    private int aktualny = 0;

    private void PokazAlbum()
    {
        if (albumy.Count == 0)
        {
            return;
        }
        Album album = albumy[aktualny];
        labelWykonawca.Text = album.Wykonawca;
        labelTytul.Text = album.Tytul;
        labelLiczbaUtworow.Text = album.LiczbaUtworow + " utworów";
        labelRok.Text = "Rok wydania: " + album.Rok;
        labelLiczbaPobran.Text = "Pobrań: " + album.LiczbaPobran;
    }

    private void buttonPoprzedni_Click(object sender, EventArgs e)
    {
        aktualny--;
        if (aktualny < 0)
        {
            aktualny = albumy.Count - 1;   // first -> last
        }
        PokazAlbum();
    }

    private void buttonNastepny_Click(object sender, EventArgs e)
    {
        aktualny++;
        if (aktualny >= albumy.Count)
        {
            aktualny = 0;                  // last -> first
        }
        PokazAlbum();
    }

    //@ COLL-04 | change a field of the current object (+1 downloads) - stays in the list | -
    private void buttonPobierz_Click(object sender, EventArgs e)
    {
        albumy[aktualny].LiczbaPobran++;
        PokazAlbum();
    }

    //@ COLL-05 | statistics with one loop: count, sum, average, oldest | -
    private string Statystyki(List<Osoba> osoby)
    {
        int dorosli = 0;
        int sumaLat = 0;
        Osoba najstarsza = osoby[0];
        foreach (Osoba osoba in osoby)
        {
            if (osoba.Wiek >= 18)
            {
                dorosli++;
            }
            sumaLat += osoba.Wiek;
            if (osoba.Wiek > najstarsza.Wiek)
            {
                najstarsza = osoba;
            }
        }
        double sredniWiek = (double)sumaLat / osoby.Count;
        return "dorośli: " + dorosli + ", suma lat: " + sumaLat + ", średnio: " + sredniWiek.ToString("0.0")
             + ", najstarsza: " + najstarsza.Imie;
    }

    //@ COLL-06 | show a list in a ListBox (one line of text per object) and react to selection | -
    private void WypelnijListe(List<Osoba> osoby)
    {
        listBoxOsoby.Items.Clear();
        foreach (Osoba osoba in osoby)
        {
            listBoxOsoby.Items.Add(osoba.Imie + " " + osoba.Nazwisko);
        }
    }

    private void listBoxOsoby_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (listBoxOsoby.SelectedIndex >= 0)
        {
            labelWybrana.Text = "Wybrano nr " + (listBoxOsoby.SelectedIndex + 1);
        }
    }

    //@ COLL-07 | array of 5 numbers filled in a loop (5 dice) + sum | -
    private int[] oczka = new int[5];       // losowanie = the one Random field of the form (STR-06)

    private int RzucKoscmi()
    {
        int suma = 0;
        for (int i = 0; i < oczka.Length; i++)
        {
            oczka[i] = losowanie.Next(1, 7);   // 1..6
            suma += oczka[i];
        }
        return suma;
    }

    //@ COLL-08 | count how many times each number appears (array of counters) | -
    private string PoliczWystapienia(int[] liczby)
    {
        int[] ile = new int[7];                // ile[3] = how many times 3 appeared (numbers 1..6)
        foreach (int liczba in liczby)
        {
            ile[liczba]++;
        }
        string wynik = "";
        for (int wartosc = 1; wartosc <= 6; wartosc++)
        {
            if (ile[wartosc] > 0)
            {
                wynik += wartosc + "x" + ile[wartosc] + " ";
            }
        }
        return wynik;
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private static Random losowanie = new Random();
    private Label labelWykonawca = Lbl("", 150);
    private Label labelTytul = Lbl("", 150);
    private Label labelLiczbaUtworow = Lbl("", 90);
    private Label labelRok = Lbl("", 110);
    private Label labelLiczbaPobran = Lbl("", 150);
    private ListBox listBoxOsoby = new ListBox { Height = 60, Width = 200 };
    private Label labelWybrana = Lbl("", 150);
    private Label labelStat = new Label { AutoSize = true, MaximumSize = new Size(500, 0) };
    private List<Osoba> osobyDemo = new List<Osoba>
    {
        new Osoba("Jan", "Kowalski", 35), new Osoba("Anna", "Nowak", 17), new Osoba("Piotr", "Adamski", 41),
    };

    public Demo07Collections() : base("07 collections & classes")
    {
        albumy.Add(new Album { Wykonawca = "Gorillaz", Tytul = "\"The Now Now\"", LiczbaUtworow = 11, Rok = 2018, LiczbaPobran = 11000102 });
        albumy.Add(new Album { Wykonawca = "Wilki", Tytul = "\"wilki\"", LiczbaUtworow = 12, Rok = 1992, LiczbaPobran = 4000230 });
        albumy.Add(new Album { Wykonawca = "Faith No More", Tytul = "\"Angel Dust\"", LiczbaUtworow = 14, Rok = 1992, LiczbaPobran = 1506404300 });
        listBoxOsoby.SelectedIndexChanged += listBoxOsoby_SelectedIndexChanged;
        Row("COLL-03 / COLL-04", Btn("«", buttonPoprzedni_Click), Btn("»", buttonNastepny_Click), Btn("Pobierz +1", buttonPobierz_Click));
        Row("", labelWykonawca, labelTytul, labelLiczbaUtworow, labelRok, labelLiczbaPobran);
        Row("COLL-05 one loop", Btn("Statystyki", (s, e) => labelStat.Text = Statystyki(osobyDemo)), labelStat);
        Row("COLL-06 ListBox", listBoxOsoby, labelWybrana);
        Row("COLL-07 / COLL-08", Btn("Rzuć 5 kośćmi", (s, e) => labelStat.Text = "suma: " + RzucKoscmi() + " (" + string.Join(" ", oczka) + ")  " + PoliczWystapienia(oczka)));
        WypelnijListe(osobyDemo);
        PokazAlbum();
    }
}
