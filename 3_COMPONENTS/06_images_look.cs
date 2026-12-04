// ======================================================================
// 06 IMAGES & LOOK - pictures (resources / files), colours, fonts, borders, window settings.
// Most of this is set in the designer (Properties window) - the code shows the exact property names,
// which is also what the grader looks for in Form1.Designer.cs.
// ======================================================================
namespace BlocksDemo;

public class Demo06Look : DemoForm
{
    //@ IMG-01 | image from the app RESOURCES ("pliki obrazów zapisane w zasobach", 23.06) | -
    private void PokazZZasobow()
    {
        // 1) Project -> Properties -> Resources -> Add Resource -> Add Existing File... (list.png)
        // 2) in code: Properties.Resources.<file name without extension>
        // 3) start image in the designer: PictureBox -> Image -> "Project resource file" -> pick it
        pictureBoxObraz.Image = Properties.Resources.list;
    }

    //@ IMG-02 | image from a FILE by name, nothing when missing (24.01 <numer>-zdjecie.jpg) | -
    private Image WczytajObraz(string nazwaPliku)
    {
        string sciezka = Path.Combine(Application.StartupPath, "zdjecia", nazwaPliku);
        if (File.Exists(sciezka))
        {
            return Image.FromFile(sciezka);
        }
        return null;                      // pictureBox.Image = null -> empty box
    }

    //@ IMG-03 | PictureBox sizing: same height for several images, keep proportions | -
    private void UstawRozmiarObrazu(PictureBox obraz)
    {
        obraz.SizeMode = PictureBoxSizeMode.Zoom;   // Zoom = fit + keep ratio, StretchImage = fill, Normal = 1:1
        obraz.Height = 180;                         // "obrazy mają tę samą wysokość" -> same Height for all
    }

    //@ IMG-04 | image on a Button instead of text (arrows « ») | -
    private void UstawObrazPrzycisku(Button przycisk, Image obraz)
    {
        przycisk.Image = obraz;                     // designer: Image -> Project resource file -> obraz2
        przycisk.Text = "";
        przycisk.FlatStyle = FlatStyle.Flat;        // optional: no 3D border
        przycisk.FlatAppearance.BorderSize = 0;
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

    //@ LOOK-03 | font: size, bold, italic (designer: Font -> ...) | -
    private void UstawCzcionki()
    {
        labelDuzy.Font = new Font("Segoe UI", 20, FontStyle.Bold);                      // "pogrubiona, większa"
        labelPochylony.Font = new Font("Segoe UI", 14, FontStyle.Italic);
        labelOba.Font = new Font("Segoe UI", 12, FontStyle.Bold | FontStyle.Italic);    // both at once: |
    }

    //@ LOOK-04 | colour from 3 numbers / sliders (RGB 0-255) + text "r, g, b" | -
    private void PokazKolor(int r, int g, int b)
    {
        panelKolor.BackColor = Color.FromArgb(r, g, b);
        labelRgb.Text = r + ", " + g + ", " + b;
    }

    //@ LOOK-05 | solid border with ROUNDED corners around a Label (event Paint, 25.06) | -
    private void labelRamka_Paint(object sender, PaintEventArgs e)
    {
        Pen pioro = new Pen(Color.AntiqueWhite, 2);
        int promien = 10;                         // promień zaokrąglenia rogów
        int srednica = 2 * promien;
        int prawa = labelRamka.Width - 2;         // współrzędna prawej krawędzi
        int dol = labelRamka.Height - 2;          // współrzędna dolnej krawędzi
        e.Graphics.DrawArc(pioro, 1, 1, srednica, srednica, 180, 90);                                // lewy górny róg
        e.Graphics.DrawArc(pioro, prawa - srednica, 1, srednica, srednica, 270, 90);                 // prawy górny
        e.Graphics.DrawArc(pioro, prawa - srednica, dol - srednica, srednica, srednica, 0, 90);      // prawy dolny
        e.Graphics.DrawArc(pioro, 1, dol - srednica, srednica, srednica, 90, 90);                    // lewy dolny
        e.Graphics.DrawLine(pioro, 1 + promien, 1, prawa - promien, 1);                              // góra
        e.Graphics.DrawLine(pioro, 1 + promien, dol, prawa - promien, dol);                          // dół
        e.Graphics.DrawLine(pioro, 1, 1 + promien, 1, dol - promien);                                // lewa
        e.Graphics.DrawLine(pioro, prawa, 1 + promien, prawa, dol - promien);                        // prawa
        // a plain (square) border needs no code: BorderStyle = FixedSingle
    }

    //@ LOOK-06 | window: fixed size, centred (the TITLE with your number: Text in the designer) | -
    private void UstawOkno()
    {
        FormBorderStyle = FormBorderStyle.FixedDialog;   // no resizing
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        // "szerokość dopasowana do kontrolek": drag the form edge in the designer, or AutoSize = true
    }

    //@ LOOK-07 | "faded" / disabled look (e.g. locked die), show / hide | -
    private void Wyszarz(Control kontrolka, bool wyszarzony)
    {
        if (wyszarzony)
        {
            kontrolka.BackColor = Color.LightGray;
        }
        else
        {
            kontrolka.BackColor = SystemColors.Control;
        }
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
    private static Random losowanie = new Random();

    public Demo06Look() : base("06 images & look")
    {
        labelRamka.Paint += labelRamka_Paint;
        Row("IMG-01 / IMG-02 / IMG-03", pictureBoxObraz,
            Btn("z zasobów/pliku", (s, e) => { PokazZZasobow(); UstawRozmiarObrazu(pictureBoxObraz); pictureBoxObraz.Height = 100; }),
            Btn("brak pliku", (s, e) => pictureBoxObraz.Image = WczytajObraz("444-zdjecie.jpg")));
        Row("LOOK-01 / LOOK-02", buttonKolor, labelKolor, Btn("Ustaw kolory", (s, e) => UstawKolory()),
            Btn("#61D918", (s, e) => buttonKolor.BackColor = KolorHex("#61D918")));
        Row("LOOK-03", labelDuzy, labelPochylony, labelOba, Btn("Czcionki", (s, e) => UstawCzcionki()));
        Row("LOOK-04", panelKolor, labelRgb, Btn("Losowy kolor", (s, e) => PokazKolor(losowanie.Next(256), losowanie.Next(256), losowanie.Next(256))));
        Row("LOOK-05 Paint", labelRamka);
        Row("LOOK-06 / LOOK-07", Btn("Okno", (s, e) => UstawOkno()), buttonWyszarz, Btn("Wyszarz", (s, e) => Wyszarz(buttonWyszarz, buttonWyszarz.Enabled)));
    }
}
