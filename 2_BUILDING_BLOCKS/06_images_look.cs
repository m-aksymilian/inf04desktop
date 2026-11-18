// ======================================================================
// 06 IMAGES & LOOK - pictures (resources / files), colours, fonts, borders, window settings.
// Most of this is set in the designer (Properties window) - the code shows the exact property names,
// which is also what the grader looks for in Form1.Designer.cs.
// ======================================================================
using System.Drawing.Drawing2D;

namespace BlocksDemo;

public class Demo06Look : DemoForm
{
    //@ IMG-01 | image from the app RESOURCES ("pliki obrazów zapisane w zasobach") | Properties.Resources.<name>
    private void PokazZZasobow()
    {
        // 1) Project -> Properties -> Resources -> Add Resource -> Add Existing File... (pocztowka.png)
        // 2) use the file name without extension:
        //      pictureBoxPrzesylka.Image = Properties.Resources.pocztowka;
        // 3) start image in the designer: PictureBox -> Image -> "Project resource file" -> pick it
        // (this demo project has no resources, so it loads the same picture from a file instead)
        pictureBoxObraz.Image = Image.FromFile(Path.Combine(Application.StartupPath, "dane", "list.png"));
    }

    //@ IMG-02 | image from a FILE by name, nothing when missing (24.01 <numer>-zdjecie.jpg) | PictureBox pictureBoxObraz
    private Image WczytajObraz(string nazwaPliku)
    {
        string sciezka = Path.Combine(Application.StartupPath, nazwaPliku);
        if (File.Exists(sciezka))
        {
            return Image.FromFile(sciezka);
        }
        return null;                      // pictureBox.Image = null -> empty box
    }

    //@ IMG-03 | PictureBox sizing: same height for several images, keep proportions | PictureBox
    private void UstawRozmiarObrazu(PictureBox obraz)
    {
        obraz.SizeMode = PictureBoxSizeMode.Zoom;   // Zoom = fit + keep ratio, StretchImage = fill, Normal = 1:1
        obraz.Height = 180;                         // "obrazy mają tę samą wysokość" -> same Height for all
    }

    //@ IMG-04 | image on a Button (arrows) / image chosen by number (dice kosc1..6.png) | Button, ImageList or files
    private void UstawObrazPrzycisku(Button przycisk, Image obraz)
    {
        przycisk.Image = obraz;                     // designer: Image = Project resource file -> obraz2
        przycisk.Text = "";
        przycisk.FlatStyle = FlatStyle.Flat;        // optional: no 3D border
        przycisk.FlatAppearance.BorderSize = 0;
        // dice: pictureBoxKosc.Image = WczytajObraz($"kosc{oczka}.png");
    }

    //@ LOOK-01 | named colours: window, button (UseVisualStyleBackColor = false!), text | -
    private void UstawKolory()
    {
        BackColor = Color.LightSteelBlue;           // window = Form1.BackColor
        buttonKolor.BackColor = Color.SteelBlue;    // without the next line some styles ignore BackColor
        buttonKolor.UseVisualStyleBackColor = false;
        buttonKolor.ForeColor = Color.White;
        labelKolor.ForeColor = Color.AntiqueWhite;
        // designer: BackColor -> Web tab -> pick the name the sheet gives (CadetBlue, Cornsilk, SeaGreen...)
    }

    //@ LOOK-02 | hex colour from the sheet (#61D918) | -
    private Color KolorHex(string hex)
    {
        return ColorTranslator.FromHtml(hex);       // "#61D918"
        // designer writes it as Color.FromArgb(97, 217, 24) - type 97; 217; 24 in the BackColor box
    }

    //@ LOOK-03 | font: size, bold, italic (from code; designer: Font -> ...) | Label
    private void UstawCzcionki()
    {
        labelDuzy.Font = new Font("Segoe UI", 20F, FontStyle.Bold);                       // "pogrubiona, większa"
        labelPochylony.Font = new Font(labelPochylony.Font.FontFamily, 14F, FontStyle.Italic);
        labelOba.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
    }

    //@ LOOK-04 | colour from 3 numbers / sliders (RGB 0-255) + text "r, g, b" | TrackBars (CTRL-06)
    private void PokazKolor(int r, int g, int b)
    {
        panelKolor.BackColor = Color.FromArgb(r, g, b);
        labelRgb.Text = r + ", " + g + ", " + b;
    }

    //@ LOOK-05 | rounded solid border around a Label / Panel (event Paint) | Label labelRamka (event Paint)
    private void labelRamka_Paint(object sender, PaintEventArgs e)
    {
        Control kontrolka = (Control)sender;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle ramka = new Rectangle(1, 1, kontrolka.Width - 3, kontrolka.Height - 3);
        int promien = 12;
        using GraphicsPath sciezka = new GraphicsPath();
        sciezka.AddArc(ramka.X, ramka.Y, promien, promien, 180, 90);
        sciezka.AddArc(ramka.Right - promien, ramka.Y, promien, promien, 270, 90);
        sciezka.AddArc(ramka.Right - promien, ramka.Bottom - promien, promien, promien, 0, 90);
        sciezka.AddArc(ramka.X, ramka.Bottom - promien, promien, promien, 90, 90);
        sciezka.CloseFigure();
        using Pen pioro = new Pen(Color.AntiqueWhite, 2);
        e.Graphics.DrawPath(pioro, sciezka);
        // a plain (square) border needs no code: BorderStyle = FixedSingle
    }

    //@ LOOK-06 | window: title with exam number, fixed size, centred, fits controls | Form properties
    private void UstawOkno()
    {
        Text = "Nadaj Przesyłkę 00000000000";       // "okno o nazwie ... + numer zdającego"
        FormBorderStyle = FormBorderStyle.FixedDialog;   // no resizing
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        // "szerokość dopasowana do kontrolek": drag the form edge in the designer, or AutoSize = true
    }

    //@ LOOK-07 | "faded" / disabled look (e.g. locked die), show / hide | -
    private void Wyszarz(Control kontrolka, bool wyszarzony)
    {
        kontrolka.BackColor = wyszarzony ? Color.LightGray : SystemColors.Control;
        kontrolka.Enabled = !wyszarzony;
        // hide completely: kontrolka.Visible = false;
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private PictureBox pictureBoxObraz = new PictureBox { Width = 160, Height = 100, BorderStyle = BorderStyle.FixedSingle };
    private Button buttonKolor = new Button { Text = "Przycisk", Width = 100 };
    private Label labelKolor = Lbl("Napis");
    private Label labelDuzy = Lbl("Cena: 1 zł");
    private Label labelPochylony = Lbl("\"Tytuł albumu\"");
    private Label labelOba = Lbl("oba");
    private Panel panelKolor = new Panel { Width = 120, Height = 40, BorderStyle = BorderStyle.FixedSingle };
    private Label labelRgb = Lbl("", 100);
    private Label labelRamka = new Label { Text = "zaokrąglona ramka", Width = 200, Height = 50, ForeColor = Color.AliceBlue, BackColor = Color.CadetBlue, TextAlign = ContentAlignment.MiddleCenter };
    private Button buttonWyszarz = new Button { Text = "Kość", Width = 80 };

    public Demo06Look() : base("06 images & look")
    {
        labelRamka.Paint += labelRamka_Paint;
        Row("IMG-01 / IMG-02 / IMG-03", pictureBoxObraz,
            Btn("z zasobów/pliku", (s, e) => { PokazZZasobow(); UstawRozmiarObrazu(pictureBoxObraz); pictureBoxObraz.Height = 100; }),
            Btn("brak pliku", (s, e) => pictureBoxObraz.Image = WczytajObraz("444-zdjecie.jpg")));
        Row("LOOK-01 / LOOK-02", buttonKolor, labelKolor, Btn("Ustaw kolory", (s, e) => UstawKolory()),
            Btn("#61D918", (s, e) => buttonKolor.BackColor = KolorHex("#61D918")));
        Row("LOOK-03", labelDuzy, labelPochylony, labelOba, Btn("Czcionki", (s, e) => UstawCzcionki()));
        Row("LOOK-04", panelKolor, labelRgb, Btn("Losowy kolor", (s, e) => PokazKolor(Random.Shared.Next(256), Random.Shared.Next(256), Random.Shared.Next(256))));
        Row("LOOK-05 Paint", labelRamka);
        Row("LOOK-06 / LOOK-07", Btn("Okno", (s, e) => UstawOkno()), buttonWyszarz, Btn("Wyszarz", (s, e) => Wyszarz(buttonWyszarz, buttonWyszarz.Enabled)));
    }
}
