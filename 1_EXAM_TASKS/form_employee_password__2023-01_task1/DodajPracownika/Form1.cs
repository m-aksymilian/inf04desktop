// INF.04-01-23.01-SG "Dodaj pracownika" - C# WinForms
// Exam: put YOUR number in the title (Form1.Designer.cs -> Text). Spec + key: ../README.md
namespace DodajPracownika;

public partial class Form1 : Form
{
    private static Random losowanie = new Random();
    private string haslo = "";   // pole: oba przyciski go używają

    public Form1()
    {
        InitializeComponent();
    }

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

    private void buttonZatwierdz_Click(object sender, EventArgs e)
    {
        string komunikat = "Dane pracownika: " + textBoxImie.Text.Trim() + " " + textBoxNazwisko.Text.Trim() + " "
            + comboBoxStanowisko.Text + " Hasło: " + haslo;
        MessageBox.Show(komunikat);
    }

    private static char LosowyZnak(string zestaw)
    {
        return zestaw[losowanie.Next(zestaw.Length)];   // Next(n) = 0 .. n-1
    }
}
