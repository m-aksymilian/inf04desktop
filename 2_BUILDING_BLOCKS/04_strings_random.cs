// ======================================================================
// 04 STRINGS & RANDOM - text processing, ciphers, random numbers, number formatting.
// Pure methods (no controls) -> paste into Form1 AND reuse in the console app / unit tests.
// ======================================================================
namespace BlocksDemo;

public class Demo04Strings : DemoForm
{
    //@ STR-01 | Caesar cipher: a-z shifted by key (negative / > 26 OK), other chars kept (25.06) | -
    public static string Szyfruj(string tekst, int klucz)
    {
        int przesuniecie = ((klucz % 26) + 26) % 26;   // -3 -> 23, 29 -> 3
        string wynik = "";
        foreach (char znak in tekst)
        {
            if (znak >= 'a' && znak <= 'z')
            {
                wynik += (char)('a' + (znak - 'a' + przesuniecie) % 26);
            }
            else if (znak >= 'A' && znak <= 'Z')
            {
                wynik += (char)('A' + (znak - 'A' + przesuniecie) % 26);   // delete if only a-z is required
            }
            else
            {
                wynik += znak;
            }
        }
        return wynik;
    }

    //@ STR-02 | decrypt Caesar = encrypt with -key | STR-01
    public static string Odszyfruj(string szyfr, int klucz)
    {
        return Szyfruj(szyfr, -klucz);
    }

    //@ STR-03 | reverse a string, palindrome check | -
    public static string Odwroc(string tekst)
    {
        char[] znaki = tekst.ToCharArray();
        Array.Reverse(znaki);
        return new string(znaki);
    }

    public static bool CzyPalindrom(string tekst)
    {
        string czysty = tekst.Replace(" ", "").ToLower();
        return czysty == Odwroc(czysty);
    }

    //@ STR-04 | count vowels / digits / upper-case / a given char | -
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
        // others: tekst.Count(char.IsDigit), tekst.Count(char.IsUpper), tekst.Count(z => z == 'a')
    }

    //@ STR-05 | capitalize first letter, every word, trim extra spaces | -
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
        string[] slowa = tekst.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < slowa.Length; i++)
        {
            slowa[i] = WielkaPierwsza(slowa[i]);
        }
        return string.Join(" ", slowa);
    }

    //@ STR-06 | random character from a set (one Random field for the whole form!) | -
    private static readonly Random losowanie = new Random();

    private static char LosowyZnak(string zestaw)
    {
        return zestaw[losowanie.Next(zestaw.Length)];   // Next(n) = 0 .. n-1
    }

    //@ STR-07 | password generator: lower-case + optional upper / digit / special (23.01) | STR-06
    public static string GenerujHaslo(int dlugosc, bool wielkie, bool cyfry, bool specjalne)
    {
        string male = "abcdefghijklmnopqrstuvwxyz";
        char[] haslo = new char[dlugosc];
        for (int i = 0; i < dlugosc; i++)
        {
            haslo[i] = LosowyZnak(male);
        }
        // fixed positions are allowed by the sheet; random free positions would also be fine
        if (cyfry && dlugosc > 0)
        {
            haslo[0] = LosowyZnak("0123456789");
        }
        if (specjalne && dlugosc > 1)
        {
            haslo[1] = LosowyZnak("!@#$%^&*()_+-=");
        }
        if (wielkie && dlugosc > 2)
        {
            haslo[2] = LosowyZnak("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
        }
        return new string(haslo);
    }

    //@ STR-08 | random integer in a range, dice 1-6, random element of a list | STR-06 (Random field)
    public static int LosujZakres(int min, int max)
    {
        return losowanie.Next(min, max + 1);   // Next(min, maxExclusive) -> +1 to include max
    }

    public static string LosowyElement(List<string> lista)
    {
        return lista[losowanie.Next(lista.Count)];
    }

    //@ STR-09 | shuffle a list (Fisher-Yates) | STR-06 (Random field)
    public static void Tasuj<T>(List<T> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = losowanie.Next(i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
    }

    //@ STR-10 | n different random numbers (lotto 6 of 49) | STR-06 (Random field)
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

    //@ STR-11 | number formatting: 2 decimals, price, thousands, leading zeros | -
    public static string Formaty(double kwota, int numer)
    {
        return kwota.ToString("F2") + " | "          // 1234,50  (Polish Windows uses a comma)
             + kwota.ToString("N2") + " | "          // 1 234,50
             + kwota.ToString("C") + " | "           // 1 234,50 zł
             + numer.ToString("D3") + " | "          // 007
             + $"{kwota:0.0} zł";                    // 1234,5 zł
    }

    //@ STR-12 | split a line into parts / join parts (CSV "a;b;c") | -
    public static string[] Podziel(string linia)
    {
        return linia.Split(';');               // parts[0], parts[1]... ; int.Parse(parts[2]) for numbers
    }

    public static string Polacz(string[] czesci)
    {
        return string.Join(", ", czesci);
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private TextBox textBoxWejscie = new TextBox { Text = "ala ma kota", Width = 200 };
    private TextBox textBoxKluczStr = new TextBox { Text = "3", Width = 40 };
    private Label labelStr = new Label { AutoSize = true, MaximumSize = new Size(500, 0) };

    public Demo04Strings() : base("04 strings & random")
    {
        int Klucz() => int.TryParse(textBoxKluczStr.Text, out int k) ? k : 0;
        Row("input (text, key)", textBoxWejscie, textBoxKluczStr);
        Row("STR-01..05",
            Btn("Szyfruj", (s, e) => labelStr.Text = Szyfruj(textBoxWejscie.Text, Klucz())),
            Btn("Odszyfruj", (s, e) => labelStr.Text = Odszyfruj(textBoxWejscie.Text, Klucz())),
            Btn("Odwróć", (s, e) => labelStr.Text = Odwroc(textBoxWejscie.Text) + "  palindrom: " + CzyPalindrom(textBoxWejscie.Text)),
            Btn("Samogłoski", (s, e) => labelStr.Text = PoliczSamogloski(textBoxWejscie.Text).ToString()),
            Btn("Wielkie", (s, e) => labelStr.Text = KazdeSlowoWielka(textBoxWejscie.Text)));
        Row("STR-06..12",
            Btn("Hasło", (s, e) => labelStr.Text = GenerujHaslo(10, true, true, true)),
            Btn("Kostka", (s, e) => labelStr.Text = LosujZakres(1, 6).ToString()),
            Btn("Tasuj", (s, e) => { var l = new List<int> { 1, 2, 3, 4, 5 }; Tasuj(l); labelStr.Text = string.Join(" ", l); }),
            Btn("Lotto", (s, e) => labelStr.Text = string.Join(", ", Lotto(6, 49))),
            Btn("Formaty", (s, e) => labelStr.Text = Formaty(1234.5, 7)),
            Btn("Split", (s, e) => labelStr.Text = Polacz(Podziel("Jan;Kowalski;35"))));
        Row("result", labelStr);
    }
}
