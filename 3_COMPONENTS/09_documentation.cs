// ======================================================================
// 09 DOCUMENTATION - the comment headers the keys check (console app every year, sometimes desktop).
// Copy the pattern of the sheet's "Listing 1" exactly (field names in Polish); "autor" = exam number.
// ======================================================================
namespace BlocksDemo;

public class Demo09Docs : DemoForm
{
    //@ DOC-01 | function / method header comment (Listing 1 pattern) | -
    /**********************************************
     nazwa funkcji: NWD
     opis funkcji: zwraca największy wspólny dzielnik dwóch liczb (algorytm Euklidesa)
     parametry: a - pierwsza liczba całkowita dodatnia
                b - druga liczba całkowita dodatnia
     zwracany typ i opis: int - największy wspólny dzielnik a i b
     autor: 00000000000
    ***********************************************/
    private int NWD(int a, int b)
    {
        while (a != b)
        {
            if (a > b)
            {
                a = a - b;
            }
            else
            {
                b = b - a;
            }
        }
        return a;
    }

    //@ DOC-02 | class header comment (2023 pattern) | -
    /**********************************************
     nazwa klasy: Album
     opis klasy: przechowuje dane jednego albumu muzycznego wczytanego z pliku
     pola: Wykonawca - nazwa wykonawcy
           Tytul - tytuł albumu
           LiczbaUtworow - liczba utworów na albumie
           Rok - rok wydania
           LiczbaPobran - liczba pobrań
     autor: 00000000000
    ***********************************************/
    private class Album
    {
    }

    //@ DOC-03 | function WITHOUT parameters / return value -> write "brak" | -
    /**********************************************
     nazwa funkcji: PokazAlbum
     opis funkcji: wyświetla w etykietach dane aktualnie wybranego albumu
     parametry: brak
     zwracany typ i opis: brak (void)
     autor: 00000000000
    ***********************************************/
    private void PokazAlbum()
    {
    }

    // ===================== demo UI (viewer only, not a block) =====================
    public Demo09Docs() : base("09 documentation")
    {
        Row("DOC-01..03", Lbl("Only comments - open 3_COMPONENTS/09_documentation.cs"));
    }
}
