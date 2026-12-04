// PRACTICE (not an official desktop task): "Notatki" - the INF.04-02-26.06 mobile task as a WinForms app.
// Practises: a class with ToString + a List of objects shown in a ListBox, a form that ADDS a new object,
// clearing the fields after adding. Spec + components: ../README.md
namespace Notatki;

public partial class Form1 : Form
{
    private List<Notatka> notatki = new List<Notatka>();

    public Form1()
    {
        InitializeComponent();
        notatki.Add(new Notatka("Zakupy", "Chleb, mleko, masło"));
        PokazNotatki();
    }

    private void PokazNotatki()
    {
        listBoxNotatki.Items.Clear();
        foreach (Notatka notatka in notatki)
        {
            listBoxNotatki.Items.Add(notatka.ToString());
        }
    }

    // DODAJ: a new object at the end of the list, then empty fields
    private void buttonDodaj_Click(object sender, EventArgs e)
    {
        notatki.Add(new Notatka(textBoxTytul.Text.Trim(), textBoxTresc.Text.Trim()));
        PokazNotatki();
        textBoxTytul.Clear();
        textBoxTresc.Clear();
    }
}

// one note (a class at the end of Form1.cs, or in its own file: Add -> Class)
public class Notatka
{
    public string Tytul;
    public string Tresc;

    public Notatka(string tytul, string tresc)
    {
        Tytul = tytul;
        Tresc = tresc;
    }

    // what the ListBox shows for one note
    public override string ToString()
    {
        return Tytul + ": " + Tresc;
    }
}
