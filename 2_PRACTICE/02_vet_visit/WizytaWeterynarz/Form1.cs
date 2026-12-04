// PRACTICE (not an official desktop task): "Wizyta u weterynarza" - the INF.04-02-24.01 mobile task as a WinForms app.
// Practises: a ListBox choice changes another control (TrackBar Maximum), TrackBar -> Label, time in a DateTimePicker,
// a summary of every field joined with ", " in a MessageBox. Spec + components: ../README.md
namespace WizytaWeterynarz;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // the oldest age depends on the species: Pies 18, Kot 20, Świnka morska 9
    private void listBoxGatunek_SelectedIndexChanged(object sender, EventArgs e)
    {
        string gatunek = listBoxGatunek.Text;
        if (gatunek == "Pies")
        {
            trackBarWiek.Maximum = 18;
        }
        else if (gatunek == "Kot")
        {
            trackBarWiek.Maximum = 20;
        }
        else
        {
            trackBarWiek.Maximum = 9;
        }
        // a lower Maximum also lowers Value, but WITHOUT the ValueChanged event, so refresh the label here too
        labelWartoscWieku.Text = trackBarWiek.Value.ToString();
    }

    private void trackBarWiek_ValueChanged(object sender, EventArgs e)
    {
        labelWartoscWieku.Text = trackBarWiek.Value.ToString();
    }

    private void buttonOK_Click(object sender, EventArgs e)
    {
        string podsumowanie = textBoxWlasciciel.Text.Trim() + ", " + listBoxGatunek.Text + ", " + trackBarWiek.Value
            + ", " + textBoxCelWizyty.Text.Trim() + ", " + dateTimePickerCzas.Value.ToString("HH:mm");
        MessageBox.Show(podsumowanie);
    }
}
