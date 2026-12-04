// PRACTICE (not an official desktop task): "Gra w kości" - the INF.04-01-26.01 mobile task as a WinForms app.
// Practises: arrays (dots + "takes part" flags + the 5 PictureBoxes), random numbers, ONE click handler for 5 images,
// images from files next to the .exe (kosci\kosc0.png .. kosc6.png), a sum with a loop. Spec + components: ../README.md
namespace GraWKosci;

public partial class Form1 : Form
{
    private static Random losowanie = new Random();
    private int[] oczka = new int[5];                                   // 0 = not thrown yet (kosc0.png)
    private bool[] dostepna = { true, true, true, true, true };         // false = the die keeps its dots
    private PictureBox[] obrazyKosci;

    public Form1()
    {
        InitializeComponent();
        obrazyKosci = new PictureBox[] { pictureBoxKosc1, pictureBoxKosc2, pictureBoxKosc3, pictureBoxKosc4, pictureBoxKosc5 };
        PokazKosci();
    }

    // RZUT: only the dice that take part get new dots
    private void buttonRzut_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < oczka.Length; i++)
        {
            if (dostepna[i])
            {
                oczka[i] = losowanie.Next(1, 7);                        // 1..6
            }
        }
        PokazKosci();
    }

    // one handler for the 5 PictureBoxes: sender = the clicked one
    private void pictureBoxKosc_Click(object sender, EventArgs e)
    {
        for (int i = 0; i < obrazyKosci.Length; i++)
        {
            if (obrazyKosci[i] == sender)
            {
                dostepna[i] = !dostepna[i];
            }
        }
        PokazKosci();
    }

    // images, grey background of the dice that are kept, the sum of all dots
    private void PokazKosci()
    {
        int suma = 0;
        for (int i = 0; i < oczka.Length; i++)
        {
            string plik = Path.Combine(Application.StartupPath, "kosci", "kosc" + oczka[i] + ".png");
            if (File.Exists(plik))
            {
                obrazyKosci[i].Image = Image.FromFile(plik);
            }
            if (dostepna[i])
            {
                obrazyKosci[i].BackColor = Color.Transparent;
            }
            else
            {
                obrazyKosci[i].BackColor = Color.Gray;
            }
            suma = suma + oczka[i];
        }
        labelWynik.Text = suma.ToString();
    }
}
