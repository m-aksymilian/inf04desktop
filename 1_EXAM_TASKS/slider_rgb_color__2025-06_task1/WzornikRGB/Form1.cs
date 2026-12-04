// INF.04-01-25.06-SG "Wzornik kolorów RGB" - C# WinForms
// Exam: put YOUR number in the title. Spec + key: ../README.md
// The three TrackBars share ONE handler (Properties -> Events -> ValueChanged -> pick trackBarKolor_ValueChanged).
namespace WzornikRGB;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    // any slider moved -> its value label + colour of the big rectangle
    private void trackBarKolor_ValueChanged(object sender, EventArgs e)
    {
        labelWartoscR.Text = trackBarR.Value.ToString();
        labelWartoscG.Text = trackBarG.Value.ToString();
        labelWartoscB.Text = trackBarB.Value.ToString();
        panelDuzy.BackColor = Color.FromArgb(trackBarR.Value, trackBarG.Value, trackBarB.Value);
    }

    // only the button changes the small rectangle
    private void buttonPobierz_Click(object sender, EventArgs e)
    {
        labelMaly.BackColor = Color.FromArgb(trackBarR.Value, trackBarG.Value, trackBarB.Value);
        labelMaly.Text = trackBarR.Value + ", " + trackBarG.Value + ", " + trackBarB.Value;
    }
}
