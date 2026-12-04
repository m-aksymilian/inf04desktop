// INF.04-02-25.06-SG "Szyfrowanie" - C# WinForms (part II; part I + tests: ../SzyfrKonsola, ../SzyfrKonsola.Tests)
// Exam: put YOUR number in the title. Spec + key: ../README.md
namespace Szyfrowanie;

public partial class Form1 : Form
{
    private string zaszyfrowanyTekst = "";

    public Form1()
    {
        InitializeComponent();
    }

    private void buttonZaszyfruj_Click(object sender, EventArgs e)
    {
        int klucz = 0;
        int.TryParse(textBoxKlucz.Text.Trim(), out klucz);   // not an integer -> klucz stays 0
        zaszyfrowanyTekst = Szyfruj(textBoxTekst.Text, klucz);
        labelSzyfr.Text = zaszyfrowanyTekst;
    }

    private void buttonZapisz_Click(object sender, EventArgs e)
    {
        SaveFileDialog oknoZapisu = new SaveFileDialog();
        oknoZapisu.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
        oknoZapisu.FileName = "szyfr.txt";
        if (oknoZapisu.ShowDialog() == DialogResult.OK)
        {
            File.WriteAllText(oknoZapisu.FileName, zaszyfrowanyTekst);
        }
    }

    // the same Caesar function as in the console app
    private string Szyfruj(string tekst, int klucz)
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
                wynik += znak;                          // space (and anything else) unchanged
            }
        }
        return wynik;
    }

    // solid AntiqueWhite border with rounded corners (WinForms has no such property -> draw it)
    private void labelSzyfr_Paint(object sender, PaintEventArgs e)
    {
        Pen pioro = new Pen(Color.AntiqueWhite, 2);
        int promien = 10;                         // promień zaokrąglenia rogów
        int srednica = 2 * promien;
        int prawa = labelSzyfr.Width - 2;         // współrzędna prawej krawędzi
        int dol = labelSzyfr.Height - 2;          // współrzędna dolnej krawędzi
        e.Graphics.DrawArc(pioro, 1, 1, srednica, srednica, 180, 90);                                // lewy górny róg
        e.Graphics.DrawArc(pioro, prawa - srednica, 1, srednica, srednica, 270, 90);                 // prawy górny
        e.Graphics.DrawArc(pioro, prawa - srednica, dol - srednica, srednica, srednica, 0, 90);      // prawy dolny
        e.Graphics.DrawArc(pioro, 1, dol - srednica, srednica, srednica, 90, 90);                    // lewy dolny
        e.Graphics.DrawLine(pioro, 1 + promien, 1, prawa - promien, 1);                              // góra
        e.Graphics.DrawLine(pioro, 1 + promien, dol, prawa - promien, dol);                          // dół
        e.Graphics.DrawLine(pioro, 1, 1 + promien, 1, dol - promien);                                // lewa
        e.Graphics.DrawLine(pioro, prawa, 1 + promien, prawa, dol - promien);                        // prawa
    }
}
