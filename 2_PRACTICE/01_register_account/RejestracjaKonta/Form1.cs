// PRACTICE (not an official desktop task): "Rejestruj konto" - the INF.04-01-21.06 / 22.01 mobile task as a WinForms app.
// Practises: reading TextBoxes, a password field, if / else if / else with 3 messages in one Label.
// Spec + components: ../README.md
namespace RejestracjaKonta;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // the message order of the sheet: wrong e-mail first, then different passwords, otherwise a greeting
    private void buttonZatwierdz_Click(object sender, EventArgs e)
    {
        string email = textBoxEmail.Text.Trim();
        string haslo = textBoxHaslo.Text;
        string powtorzoneHaslo = textBoxPowtorzHaslo.Text;
        if (!email.Contains("@"))
        {
            labelKomunikat.Text = "Nieprawidłowy adres e-mail";
        }
        else if (haslo != powtorzoneHaslo)
        {
            labelKomunikat.Text = "Hasła się różnią";
        }
        else
        {
            labelKomunikat.Text = "Witaj " + email;
        }
    }
}
