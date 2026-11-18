// INF.04-02-25.06-SG "Szyfrowanie" - C# WinForms (part II; part I + tests: ../SzyfrKonsola, ../SzyfrKonsola.Tests)
// Exam: put YOUR number in the title. Spec + key: ../README.md
using System.Drawing.Drawing2D;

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
        // not an integer -> key 0 (TryParse sets klucz = 0 when it fails)
        int.TryParse(textBoxKlucz.Text.Trim(), out int klucz);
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
        int przesuniecie = ((klucz % 26) + 26) % 26;   // works for negative keys and keys > 26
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
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle ramka = new Rectangle(1, 1, labelSzyfr.Width - 3, labelSzyfr.Height - 3);
        int promien = 12;
        using GraphicsPath sciezka = new GraphicsPath();
        sciezka.AddArc(ramka.X, ramka.Y, promien, promien, 180, 90);
        sciezka.AddArc(ramka.Right - promien, ramka.Y, promien, promien, 270, 90);
        sciezka.AddArc(ramka.Right - promien, ramka.Bottom - promien, promien, promien, 0, 90);
        sciezka.AddArc(ramka.X, ramka.Bottom - promien, promien, promien, 90, 90);
        sciezka.CloseFigure();
        using Pen pioro = new Pen(Color.AntiqueWhite, 2);
        e.Graphics.DrawPath(pioro, sciezka);
    }
}
