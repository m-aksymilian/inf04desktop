// INF.04-01-23.01-SG "Dodaj pracownika" - C# WinForms
// Exam: put YOUR number in the title (Form1.Designer.cs -> Text). Spec + key: ../README.md
namespace DodajPracownika;

public partial class Form1 : Form
{
    // character sets and the password are string variables (key checks it);
    // haslo is a FIELD so both button handlers can use it
    private const string MaleLitery = "abcdefghijklmnopqrstuvwxyz";
    private const string WielkieLitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Cyfry = "0123456789";
    private const string ZnakiSpecjalne = "!@#$%^&*()_+-=";

    private readonly Random losowanie = new Random();
    private string haslo = "";

    public Form1()
    {
        InitializeComponent();
    }

    private void buttonGenerujHaslo_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(textBoxIleZnakow.Text, out int dlugosc) || dlugosc < 1)
        {
            MessageBox.Show("Podaj liczbę znaków");
            return;
        }

        char[] znaki = new char[dlugosc];
        for (int i = 0; i < dlugosc; i++)
        {
            znaki[i] = LosowyZnak(MaleLitery);
        }

        // fixed positions are allowed by the sheet: digit = 1st, special = 2nd, upper-case = 3rd
        if (checkBoxCyfry.Checked && dlugosc > 0)
        {
            znaki[0] = LosowyZnak(Cyfry);
        }
        if (checkBoxZnakiSpecjalne.Checked && dlugosc > 1)
        {
            znaki[1] = LosowyZnak(ZnakiSpecjalne);
        }
        if (checkBoxMaleWielkie.Checked && dlugosc > 2)
        {
            znaki[2] = LosowyZnak(WielkieLitery);
        }

        haslo = new string(znaki);
        MessageBox.Show(haslo);
    }

    private void buttonZatwierdz_Click(object sender, EventArgs e)
    {
        string komunikat = "Dane pracownika: " + textBoxImie.Text + " " + textBoxNazwisko.Text + " "
            + comboBoxStanowisko.Text + " Hasło: " + haslo;
        MessageBox.Show(komunikat);
    }

    private char LosowyZnak(string zestaw)
    {
        return zestaw[losowanie.Next(zestaw.Length)];
    }
}
