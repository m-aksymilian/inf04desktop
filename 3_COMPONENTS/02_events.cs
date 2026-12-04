// ======================================================================
// 02 EVENTS - everything that is not a plain button Click.
// Hook them in the designer: select the control (or the form) -> Properties -> lightning icon
// -> double-click the event name. VS writes  control.Event += method;  into Form1.Designer.cs.
// ======================================================================
namespace BlocksDemo;

public class Demo02Events : DemoForm
{
    //@ EVT-01 | Load: run once when the window opens (read a file, fill controls) | Form event Load
    private void Form1_Load(object sender, EventArgs e)
    {
        // double-click on an empty part of the form in the designer creates this handler
        labelStart.Text = "Okno otwarte o " + DateTime.Now.ToString("HH:mm:ss");
    }

    //@ EVT-02 | Leave: field lost focus (24.01: load images after typing the number) | TextBox textBoxNumer (event Leave)
    private void textBoxNumer_Leave(object sender, EventArgs e)
    {
        labelNumer.Text = "Opuszczono pole, numer = " + textBoxNumer.Text;
        // Enter = the opposite (field got focus). Validating can cancel leaving: e.Cancel = true;
    }

    //@ EVT-03 | ONE handler for many controls (sender = the control that fired) | 3 Buttons / TrackBars / RadioButtons
    private void buttonCyfra_Click(object sender, EventArgs e)
    {
        Button klikniety = (Button)sender;
        labelCyfry.Text += klikniety.Text;
        // designer: for each control choose THIS method in Events -> Click (dropdown), do not double-click
    }

    //@ EVT-04 | TextChanged: react while typing (live preview / counter) | TextBox textBoxNapis
    private void textBoxNapis_TextChanged(object sender, EventArgs e)
    {
        labelPodglad.Text = textBoxNapis.Text.ToUpper() + "  (" + textBoxNapis.Text.Length + " znaków)";
    }

    //@ EVT-05 | KeyPress: allow only digits (and Backspace) in a TextBox | TextBox textBoxKod (event KeyPress)
    private void textBoxKod_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
        {
            e.Handled = true;   // the key is ignored
        }
    }

    //@ EVT-06 | Timer: clock / countdown every second | Timer timerZegar (Toolbox -> Components -> Timer)
    private int pozostalo = 10;

    private void buttonStartOdliczania_Click(object sender, EventArgs e)
    {
        pozostalo = 10;
        timerZegar.Interval = 1000;   // ms
        timerZegar.Start();
    }

    private void timerZegar_Tick(object sender, EventArgs e)
    {
        pozostalo--;
        labelOdliczanie.Text = pozostalo + " s";
        if (pozostalo <= 0)
        {
            timerZegar.Stop();
            labelOdliczanie.Text = "Koniec!";
        }
    }

    //@ EVT-07 | FormClosing: ask before closing the window | Form event FormClosing
    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        DialogResult odpowiedz = MessageBox.Show("Zamknąć aplikację?", "Pytanie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (odpowiedz == DialogResult.No)
        {
            e.Cancel = true;
        }
    }

    //@ EVT-08 | click on a PictureBox / Label (e.g. lock a die) + Enter = default button | PictureBox pictureBoxKosc
    private bool zablokowana = false;

    private void pictureBoxKosc_Click(object sender, EventArgs e)
    {
        zablokowana = !zablokowana;
        if (zablokowana)
        {
            pictureBoxKosc.BackColor = Color.Gray;
        }
        else
        {
            pictureBoxKosc.BackColor = Color.Transparent;
        }
        // Enter presses a button: form Properties -> AcceptButton = buttonOK (Esc: CancelButton)
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private Label labelStart = Lbl("", 250);
    private TextBox textBoxNumer = new TextBox();
    private Label labelNumer = Lbl("(wpisz i naciśnij Tab)", 250);
    private Label labelCyfry = Lbl("", 100);
    private TextBox textBoxNapis = new TextBox();
    private Label labelPodglad = Lbl("", 250);
    private TextBox textBoxKod = new TextBox();
    private System.Windows.Forms.Timer timerZegar = new System.Windows.Forms.Timer();
    private Label labelOdliczanie = Lbl("10 s", 80);
    private PictureBox pictureBoxKosc = new PictureBox { Width = 60, Height = 60, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };

    public Demo02Events() : base("02 events")
    {
        Load += Form1_Load;
        textBoxNumer.Leave += textBoxNumer_Leave;
        textBoxNapis.TextChanged += textBoxNapis_TextChanged;
        textBoxKod.KeyPress += textBoxKod_KeyPress;
        timerZegar.Tick += timerZegar_Tick;
        pictureBoxKosc.Click += pictureBoxKosc_Click;
        string plik = Path.Combine(Application.StartupPath, "zdjecia", "000-zdjecie.jpg");
        if (File.Exists(plik))
        {
            pictureBoxKosc.Image = Image.FromFile(plik);
        }

        Row("EVT-01 Load", labelStart);
        Row("EVT-02 Leave", textBoxNumer, labelNumer);
        Row("EVT-03 one handler", Btn("1", buttonCyfra_Click), Btn("2", buttonCyfra_Click), Btn("3", buttonCyfra_Click), labelCyfry);
        Row("EVT-04 TextChanged", textBoxNapis, labelPodglad);
        Row("EVT-05 KeyPress digits only", textBoxKod);
        Row("EVT-06 Timer", Btn("Start 10 s", buttonStartOdliczania_Click), labelOdliczanie);
        Row("EVT-07 FormClosing", Btn("Zamknij (z pytaniem)", (s, e) => { FormClosing += Form1_FormClosing; Close(); }));
        Row("EVT-08 click on image", pictureBoxKosc);
    }
}
