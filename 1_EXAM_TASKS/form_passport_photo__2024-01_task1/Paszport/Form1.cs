// INF.04-01-24.01-SG "Wprowadzenie danych do paszportu" - C# WinForms
// Exam: put YOUR number in the title. Images 000/111/333-zdjecie.jpg / -odcisk.jpg from materialy.7z
// go to the project folder "zdjecia" with Copy to Output Directory = Copy if newer. Spec + key: ../README.md
namespace Paszport;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // start state: the 000 images are visible (event Load)
    private void Form1_Load(object sender, EventArgs e)
    {
        PokazZdjecia("000");
    }

    // runs when the "Numer" field loses focus (event Leave)
    private void textBoxNumer_Leave(object sender, EventArgs e)
    {
        PokazZdjecia(textBoxNumer.Text.Trim());
    }

    private void PokazZdjecia(string numer)
    {
        pictureBoxZdjecie.Image = WczytajObraz(numer + "-zdjecie.jpg");
        pictureBoxOdcisk.Image = WczytajObraz(numer + "-odcisk.jpg");
    }

    private Image WczytajObraz(string nazwaPliku)
    {
        string sciezka = Path.Combine(Application.StartupPath, "zdjecia", nazwaPliku);
        if (File.Exists(sciezka))
        {
            return Image.FromFile(sciezka);
        }
        return null;   // no file (e.g. 444) -> no image
    }

    private void buttonOK_Click(object sender, EventArgs e)
    {
        string imie = textBoxImie.Text.Trim();
        string nazwisko = textBoxNazwisko.Text.Trim();
        string numer = textBoxNumer.Text.Trim();

        if (imie == "" || nazwisko == "" || numer == "")
        {
            MessageBox.Show("Wprowadź dane");
            return;
        }

        string kolor = "niebieskie";
        if (radioButtonZielone.Checked)
        {
            kolor = "zielone";
        }
        else if (radioButtonPiwne.Checked)
        {
            kolor = "piwne";
        }

        MessageBox.Show(imie + " " + nazwisko + " kolor oczu " + kolor);
    }
}
