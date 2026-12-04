// ======================================================================
// 04 STRINGS & RANDOM - text processing, ciphers, random numbers, number formatting.
// The text methods are "public static": the same code works in Form1, in the console Program and in unit tests.
// ======================================================================
namespace BlocksDemo;

public class Demo04Strings : DemoForm
{
    //@ STR-01 | Caesar cipher: a-z shifted by key (negative / > 26 OK), other chars kept (25.06) | -
    public static string Szyfruj(string tekst, int klucz)
    {
        int przesuniecie = klucz % 26;   // -3 -> -3 -> 23, 29 -> 3
        if (przesuniecie < 0)
        {
            przesuniecie += 26;
        }
        string wynik = "";
        foreach (char znak in tekst)
        {
            if (znak >= 'a' && znak <= 'z')
            {
                wynik += (char)('a' + (znak - 'a' + przesuniecie) % 26);
            }
            else
            {
                wynik += znak;
            }
        }
        return wynik;
    }

    //@ STR-02 | decrypt Caesar = encrypt with -key | -
    public static string Odszyfruj(string szyfr, int klucz)
    {
        return Szyfruj(szyfr, -klucz);
    }

    //@ STR-03 | reverse a string, palindrome check | -
    public static string Odwroc(string tekst)
    {
        string wynik = "";
        for (int i = tekst.Length - 1; i >= 0; i--)
        {
            wynik += tekst[i];
        }
        return wynik;
    }

    public static bool CzyPalindrom(string tekst)
    {
        string czysty = tekst.Replace(" ", "").ToLower();
        return czysty == Odwroc(czysty);
    }

    //@ STR-04 | count vowels (the same loop counts digits: char.IsDigit, upper-case: char.IsUpper) | -
    public static int PoliczSamogloski(string tekst)
    {
        int licznik = 0;
        foreach (char znak in tekst.ToLower())
        {
            if ("aeiouyąęó".Contains(znak))
            {
                licznik++;
            }
        }
        return licznik;
    }

    //@ STR-05 | capitalize first letter, every word | -
    public static string WielkaPierwsza(string tekst)
    {
        tekst = tekst.Trim();
        if (tekst == "")
        {
            return "";
        }
        return char.ToUpper(tekst[0]) + tekst.Substring(1).ToLower();
    }

    public static string KazdeSlowoWielka(string tekst)
    {
        string[] slowa = tekst.Split(' ');
        string wynik = "";
        foreach (string slowo in slowa)
        {
            if (slowo != "")
            {
                wynik += WielkaPierwsza(slowo) + " ";
            }
        }
        return wynik.Trim();
    }

    //@ STR-06 | random character from a set (one Random field for the whole form!) | -
    private static Random losowanie = new Random();

    private static char LosowyZnak(string zestaw)
    {
        return zestaw[losowanie.Next(zestaw.Length)];   // Next(n) = 0 .. n-1
    }

    //@ STR-07 | password generator of 23.01: lower-case + one upper / digit / special if checked | -
    private string haslo = "";

    private void buttonGenerujHaslo_Click(object sender, EventArgs e)
    {
        // zestawy znaków i hasło w zmiennych typu napisowego (klucz to sprawdza)
        string maleLitery = "abcdefghijklmnopqrstuvwxyz";
        string wielkieLitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string cyfry = "0123456789";
        string znakiSpecjalne = "!@#$%^&*()_+-=";

        int dlugosc = 0;
        int.TryParse(textBoxIleZnakow.Text.Trim(), out dlugosc);

        // arkusz pozwala na stałe pozycje: najpierw wybrane znaki, potem małe litery
        haslo = "";
        if (checkBoxCyfry.Checked)
        {
            haslo += LosowyZnak(cyfry);
        }
        if (checkBoxZnakiSpecjalne.Checked)
        {
            haslo += LosowyZnak(znakiSpecjalne);
        }
        if (checkBoxMaleWielkie.Checked)
        {
            haslo += LosowyZnak(wielkieLitery);
        }
        while (haslo.Length < dlugosc)
        {
            haslo += LosowyZnak(maleLitery);
        }
        MessageBox.Show(haslo);
    }

    //@ STR-08 | random integer in a range (dice 1-6), random element of a list | -
    public static int LosujZakres(int min, int max)
    {
        return losowanie.Next(min, max + 1);   // Next(min, max) never gives max -> +1
    }

    public static string LosowyElement(List<string> lista)
    {
        return lista[losowanie.Next(lista.Count)];
    }

    //@ STR-09 | shuffle a list of numbers | -
    public static void Tasuj(List<int> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = losowanie.Next(i + 1);
            int pomocnicza = lista[i];
            lista[i] = lista[j];
            lista[j] = pomocnicza;
        }
    }

    //@ STR-10 | n different random numbers (lotto 6 of 49) | -
    public static List<int> Lotto(int ile, int max)
    {
        List<int> wylosowane = new List<int>();
        while (wylosowane.Count < ile)
        {
            int liczba = losowanie.Next(1, max + 1);
            if (!wylosowane.Contains(liczba))
            {
                wylosowane.Add(liczba);
            }
        }
        wylosowane.Sort();
        return wylosowane;
    }

    //@ STR-11 | number with 2 decimals (price) | -
    public static string DwaMiejsca(double kwota)
    {
        return kwota.ToString("0.00") + " zł";   // 1234,50 zł (Polish Windows uses a comma)
    }

    //@ STR-12 | split a line into parts / join parts (CSV "a;b;c") | -
    public static string[] Podziel(string linia)
    {
        return linia.Split(';');               // czesci[0], czesci[1]... ; int.Parse(czesci[2]) for numbers
    }

    public static string Polacz(string[] czesci)
    {
        return string.Join(", ", czesci);
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private TextBox textBoxWejscie = new TextBox { Text = "ala ma kota", Width = 200 };
    private TextBox textBoxKlucz = new TextBox { Text = "3", Width = 40 };
    private Label labelStr = new Label { AutoSize = true, MaximumSize = new Size(500, 0) };
    private TextBox textBoxIleZnakow = new TextBox { Text = "10", Width = 40 };
    private CheckBox checkBoxMaleWielkie = new CheckBox { Text = "Małe i wielkie", Checked = true, AutoSize = true };
    private CheckBox checkBoxCyfry = new CheckBox { Text = "Cyfry", AutoSize = true };
    private CheckBox checkBoxZnakiSpecjalne = new CheckBox { Text = "Znaki specjalne", AutoSize = true };

    public Demo04Strings() : base("04 strings & random")
    {
        Row("input (text, key)", textBoxWejscie, textBoxKlucz);
        Row("STR-01..05",
            Btn("Szyfruj", (s, e) => labelStr.Text = Szyfruj(textBoxWejscie.Text, Klucz())),
            Btn("Odszyfruj", (s, e) => labelStr.Text = Odszyfruj(textBoxWejscie.Text, Klucz())),
            Btn("Odwróć", (s, e) => labelStr.Text = Odwroc(textBoxWejscie.Text) + "  palindrom: " + CzyPalindrom(textBoxWejscie.Text)),
            Btn("Samogłoski", (s, e) => labelStr.Text = PoliczSamogloski(textBoxWejscie.Text).ToString()),
            Btn("Wielkie", (s, e) => labelStr.Text = KazdeSlowoWielka(textBoxWejscie.Text)));
        Row("STR-07 password", textBoxIleZnakow, checkBoxMaleWielkie, checkBoxCyfry, checkBoxZnakiSpecjalne, Btn("Generuj hasło", buttonGenerujHaslo_Click));
        Row("STR-08..12",
            Btn("Kostka", (s, e) => labelStr.Text = LosujZakres(1, 6).ToString()),
            Btn("Tasuj", (s, e) => { List<int> liczby = new List<int> { 1, 2, 3, 4, 5 }; Tasuj(liczby); labelStr.Text = string.Join(" ", liczby); }),
            Btn("Lotto", (s, e) => labelStr.Text = string.Join(", ", Lotto(6, 49))),
            Btn("Cena", (s, e) => labelStr.Text = DwaMiejsca(1234.5)),
            Btn("Split", (s, e) => labelStr.Text = Polacz(Podziel("Jan;Kowalski;35"))));
        Row("result", labelStr);
    }

    private int Klucz()
    {
        int klucz = 0;
        int.TryParse(textBoxKlucz.Text, out klucz);
        return klucz;
    }
}
