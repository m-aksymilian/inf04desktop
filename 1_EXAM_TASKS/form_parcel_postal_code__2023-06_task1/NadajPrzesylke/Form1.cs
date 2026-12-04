// INF.04-01-23.06-SG "Nadaj Przesyłkę" - C# WinForms
// Exam: put YOUR number in the title. Images pocztowka/list/paczka.png are in the app RESOURCES
// (Project -> Properties -> Resources -> Add existing file), used as Properties.Resources.<name>.
// Spec + key: ../README.md
namespace NadajPrzesylke;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void buttonSprawdzCene_Click(object sender, EventArgs e)
    {
        if (radioButtonPocztowka.Checked)
        {
            pictureBoxPrzesylka.Image = Properties.Resources.pocztowka;
            labelCena.Text = "Cena: 1 zł";
        }
        else if (radioButtonList.Checked)
        {
            pictureBoxPrzesylka.Image = Properties.Resources.list;
            labelCena.Text = "Cena: 1,5 zł";
        }
        else if (radioButtonPaczka.Checked)
        {
            pictureBoxPrzesylka.Image = Properties.Resources.paczka;
            labelCena.Text = "Cena: 10 zł";
        }
    }

    private void buttonZatwierdz_Click(object sender, EventArgs e)
    {
        string kodPocztowy = textBoxKodPocztowy.Text.Trim();

        if (kodPocztowy.Length != 5)
        {
            MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
        }
        else if (!SameCyfry(kodPocztowy))
        {
            MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr");
        }
        else
        {
            MessageBox.Show("Dane przesyłki zostały wprowadzone");
        }
    }

    private bool SameCyfry(string tekst)
    {
        foreach (char znak in tekst)
        {
            if (!char.IsDigit(znak))
            {
                return false;
            }
        }
        return true;
    }
}
