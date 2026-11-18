// ======================================================================
// 09 DOCUMENTATION - the comment headers the keys check (console app every year, sometimes desktop).
// Copy the pattern of the sheet's "Listing 1" exactly (field names in Polish); "autor" = exam number.
// ======================================================================
namespace BlocksDemo;

public class Demo09Docs : DemoForm
{
    //@ DOC-01 | function / method header comment (Listing 1 pattern) | -
    /**********************************************
     nazwa funkcji: Szyfruj
     opis funkcji: szyfruje tekst szyfrem Cezara, przesuwając każdą małą literę o klucz pozycji
     parametry: tekst - tekst jawny do zaszyfrowania
                klucz - liczba całkowita, przesunięcie w alfabecie (może być ujemna)
     zwracany typ i opis: string - tekst zaszyfrowany
     autor: 00000000000
    ***********************************************/
    private string SzyfrujDoc(string tekst, int klucz)
    {
        return Demo04Strings.Szyfruj(tekst, klucz);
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
    private class AlbumDoc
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
    private void PokazAlbumDoc()
    {
    }

    // ===================== demo UI (viewer only, not a block) =====================
    public Demo09Docs() : base("09 documentation")
    {
        Row("DOC-01..03", Lbl("Only comments - open 2_BUILDING_BLOCKS/09_documentation.cs"));
    }
}
