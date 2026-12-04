namespace Konsola;

public class Program
{
    static void Main(string[] args)
    {
        Console.Write("Podaj tekst: ");
        string tekst = Console.ReadLine();

        Console.Write("Podaj liczbę: ");
        int liczba;
        while (!int.TryParse(Console.ReadLine(), out liczba))
        {
            Console.Write("To nie jest liczba całkowita, podaj ponownie: ");
        }

        Console.WriteLine("Wynik: " + Przetworz(tekst, liczba));
    }

    /**********************************************
     nazwa funkcji: Przetworz
     opis funkcji: <co robi funkcja>
     parametry: tekst - <opis>
                liczba - <opis>
     zwracany typ i opis: string - <co zwraca>
     autor: 00000000000
    ***********************************************/
    public static string Przetworz(string tekst, int liczba)
    {
        return tekst;
    }
}
