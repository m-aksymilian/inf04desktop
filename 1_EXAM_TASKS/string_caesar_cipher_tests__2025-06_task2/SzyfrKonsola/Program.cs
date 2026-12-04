// INF.04-02-25.06-SG part I - console app: Caesar cipher (tests: ../SzyfrKonsola.Tests)
namespace SzyfrKonsola;

public class Program
{
    static void Main(string[] args)
    {
        Console.Write("Podaj tekst do zaszyfrowania (małe litery i spacje): ");
        string tekst = Console.ReadLine();

        Console.Write("Podaj klucz (liczba całkowita): ");
        int klucz;
        while (!int.TryParse(Console.ReadLine(), out klucz))
        {
            Console.Write("To nie jest liczba całkowita, podaj klucz ponownie: ");
        }

        Console.WriteLine("Tekst zaszyfrowany: " + Szyfruj(tekst, klucz));
    }

    /**********************************************
     nazwa funkcji: Szyfruj
     opis funkcji: szyfruje tekst szyfrem Cezara - każdą małą literę a-z przesuwa w alfabecie
                   o klucz pozycji (z zawijaniem), spacje zostają bez zmian
     parametry: tekst - tekst jawny (małe litery i spacje)
                klucz - przesunięcie, dowolna liczba całkowita (ujemna = w lewo, może być > 26)
     zwracany typ i opis: string - tekst zaszyfrowany
     autor: 00000000000
    ***********************************************/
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
}
