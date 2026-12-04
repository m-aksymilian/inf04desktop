// PRACTICE (not an official desktop task): "Quiz" (góry) - the INF.04-02-26.01 mobile task as a WinForms app.
// Practises: a class for one question + a List of them, the index of the current question, RadioButtons cleared on
// "DALEJ", going back to the first question after the last one, points. Images obrazy\zad1.jpg .. zad3.jpg.
// Spec + components: ../README.md
namespace Quiz;

public partial class Form1 : Form
{
    private List<Pytanie> pytania = new List<Pytanie>();
    private int numerPytania = 0;
    private int punkty = 0;

    public Form1()
    {
        InitializeComponent();
        // copied from pytania.txt
        pytania.Add(new Pytanie("Które to schronisko?", "Na Rysiance.", "Na Wielkiej Raczy.", "Na Wielkiej Rycerzowej.", "Na Wielkiej Raczy.", "zad1.jpg"));
        pytania.Add(new Pytanie("Zwierzę na zdjęciu to", "owczarek.", "wilk.", "kozica.", "owczarek.", "zad2.jpg"));
        pytania.Add(new Pytanie("W oddali są widoczne", "Himalaje.", "Alpy.", "Tatry.", "Tatry.", "zad3.jpg"));
        PokazPytanie();
    }

    private void PokazPytanie()
    {
        Pytanie pytanie = pytania[numerPytania];
        labelPytanie.Text = pytanie.Tresc;
        radioButtonOdpowiedz1.Text = pytanie.Odpowiedz1;
        radioButtonOdpowiedz2.Text = pytanie.Odpowiedz2;
        radioButtonOdpowiedz3.Text = pytanie.Odpowiedz3;
        radioButtonOdpowiedz1.Checked = false;                   // no answer chosen for a new question
        radioButtonOdpowiedz2.Checked = false;
        radioButtonOdpowiedz3.Checked = false;
        string plik = Path.Combine(Application.StartupPath, "obrazy", pytanie.Obraz);
        if (File.Exists(plik))
        {
            pictureBoxObraz.Image = Image.FromFile(plik);
        }
    }

    // DALEJ: a point for the correct answer, then the next question (after the last one: the first again)
    private void buttonDalej_Click(object sender, EventArgs e)
    {
        string wybrana = "";
        if (radioButtonOdpowiedz1.Checked)
        {
            wybrana = radioButtonOdpowiedz1.Text;
        }
        else if (radioButtonOdpowiedz2.Checked)
        {
            wybrana = radioButtonOdpowiedz2.Text;
        }
        else if (radioButtonOdpowiedz3.Checked)
        {
            wybrana = radioButtonOdpowiedz3.Text;
        }

        if (wybrana == pytania[numerPytania].Poprawna)
        {
            punkty++;
        }
        labelPunkty.Text = "Punkty: " + punkty;

        numerPytania++;
        if (numerPytania >= pytania.Count)
        {
            numerPytania = 0;
        }
        PokazPytanie();
    }
}

// one question of the quiz (a class at the end of Form1.cs, or in its own file: Add -> Class)
public class Pytanie
{
    public string Tresc;
    public string Odpowiedz1;
    public string Odpowiedz2;
    public string Odpowiedz3;
    public string Poprawna;
    public string Obraz;

    public Pytanie(string tresc, string odpowiedz1, string odpowiedz2, string odpowiedz3, string poprawna, string obraz)
    {
        Tresc = tresc;
        Odpowiedz1 = odpowiedz1;
        Odpowiedz2 = odpowiedz2;
        Odpowiedz3 = odpowiedz3;
        Poprawna = poprawna;
        Obraz = obraz;
    }
}
