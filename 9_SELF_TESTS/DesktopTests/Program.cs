// Behaviour tests of every ready app = the "sprawdzić w uruchomionej aplikacji" checks from the grading keys.
// Run (from this folder): dotnet run      Screenshots of each state -> 9_SELF_TESTS/screenshots/*.png
using static DesktopTests.H;

namespace DesktopTests;

static class Program
{
    [STAThread]
    static int Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Run("01 dodaj pracownika", Test01);
        Run("02 nadaj przesylke", Test02);
        Run("03 paszport", Test03);
        Run("04 moje dzwieki", Test04);
        Run("05 wzornik rgb", Test05);
        Run("06 szyfrowanie", Test06);
        Run("building blocks", TestBlocks);

        Console.ForegroundColor = Failed == 0 ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"\n{Passed} passed, {Failed} failed");
        Console.ResetColor();
        return Failed == 0 ? 0 : 1;
    }

    static void Run(string name, Action test)
    {
        Section = name;
        Console.WriteLine(name);
        try
        {
            test();
        }
        catch (Exception ex)
        {
            Check(false, "exception: " + ex);
        }
    }

    // ------------------------------------------------------------------ blocks
    static void TestBlocks()
    {
        string folder = Path.Combine(Root, "3_COMPONENTS");
        var naglowek = new System.Text.RegularExpressions.Regex(@"^\s*//@ ([A-Z]+-\d{2}) \| ([^|]+?) \| (.+)$");
        List<string> ids = new List<string>();
        foreach (string plik in Directory.GetFiles(folder, "0*.cs").OrderBy(p => p))
        {
            string[] linie = File.ReadAllLines(plik);
            foreach (string linia in linie.Where(l => l.TrimStart().StartsWith("//@")))
            {
                var m = naglowek.Match(linia);
                Check(m.Success, $"{Path.GetFileName(plik)}: header format '{linia.Trim()}'");
                if (m.Success)
                {
                    ids.Add(m.Groups[1].Value);
                }
            }
            Check(linie.Any(l => l.TrimStart().StartsWith("//@")), Path.GetFileName(plik) + " has blocks");
            Check(!File.ReadAllText(plik).Contains("button1") && !File.ReadAllText(plik).Contains("textBox1"), Path.GetFileName(plik) + ": no default control names");
        }
        Check(ids.Count >= 70, $"at least 70 blocks ({ids.Count})");
        Eq(ids.Count, ids.Distinct().Count(), "block IDs unique");

        // every block ID used in a README must exist
        var odwolanie = new System.Text.RegularExpressions.Regex(@"\b([A-Z]{2,5}-\d{2})\b");
        foreach (string readme in Directory.GetFiles(Root, "README.md", SearchOption.AllDirectories).Where(p => !p.Contains("node_modules") && !p.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar)))
        {
            foreach (System.Text.RegularExpressions.Match m in odwolanie.Matches(File.ReadAllText(readme)))
            {
                Check(ids.Contains(m.Groups[1].Value), $"{Path.GetRelativePath(Root, readme)} refers to existing block {m.Groups[1].Value}");
            }
        }

        // every demo window opens without an exception
        foreach (Type typ in typeof(BlocksDemo.DemoForm).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(BlocksDemo.DemoForm))).OrderBy(t => t.Name))
        {
            Form demo = (Form)Activator.CreateInstance(typ);
            demo.StartPosition = FormStartPosition.Manual;
            demo.Location = new Point(-4000, -4000);
            demo.ShowInTaskbar = false;
            demo.Show();
            Application.DoEvents();
            Shot(demo, "blocks_" + typ.Name);
            demo.Close();
            Check(true, typ.Name);
        }
    }

    // ------------------------------------------------------------------ 23.01
    static void Test01()
    {
        var f = Open<DodajPracownika.Form1>();
        Check(f.Text.StartsWith("Dodaj pracownika"), "title");
        Eq(Color.LightSteelBlue, f.BackColor, "window LightSteelBlue");
        var generuj = Get<Button>(f, "buttonGenerujHaslo");
        var zatwierdz = Get<Button>(f, "buttonZatwierdz");
        foreach (var b in new[] { generuj, zatwierdz })
        {
            Eq(Color.SteelBlue, b.BackColor, b.Name + " SteelBlue");
            Eq(Color.White, b.ForeColor, b.Name + " white text");
        }
        Check(zatwierdz.Width > generuj.Width * 2, "Zatwierdź clearly longer");
        Eq("Dane Pracownika", Get<GroupBox>(f, "groupBoxDane").Text, "group 1");
        Eq("Generowanie hasła", Get<GroupBox>(f, "groupBoxHaslo").Text, "group 2");
        var combo = Get<ComboBox>(f, "comboBoxStanowisko");
        Eq("Kierownik|Starszy programista|Młodszy programista|Tester", string.Join("|", combo.Items.Cast<object>()), "combo items");
        Check(Get<CheckBox>(f, "checkBoxMaleWielkie").Checked, "upper-case checked at start");
        Check(!Get<CheckBox>(f, "checkBoxCyfry").Checked && !Get<CheckBox>(f, "checkBoxZnakiSpecjalne").Checked, "others unchecked");
        Check(f.GetType().GetField("haslo", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.FieldType == typeof(string), "haslo is a string field");
        Shot(f, "01_start");

        Get<TextBox>(f, "textBoxIleZnakow").Text = "8";
        Get<CheckBox>(f, "checkBoxCyfry").Checked = true;
        Get<CheckBox>(f, "checkBoxZnakiSpecjalne").Checked = true;
        string haslo = OneMessage(() => Click(generuj));
        Eq(8, haslo.Length, "password length 8");
        Check(haslo.Length == 8 && char.IsDigit(haslo[0]) && "!@#$%^&*()_+-=".Contains(haslo[1]) && char.IsUpper(haslo[2])
            && haslo.Substring(3).All(char.IsLower), $"digit/special/upper/lower layout ({haslo})");

        Get<CheckBox>(f, "checkBoxMaleWielkie").Checked = false;
        Get<CheckBox>(f, "checkBoxCyfry").Checked = false;
        Get<CheckBox>(f, "checkBoxZnakiSpecjalne").Checked = false;
        string male = OneMessage(() => Click(generuj));
        Check(male.Length == 8 && male.All(c => c >= 'a' && c <= 'z'), $"nothing checked -> only lower-case ({male})");

        Get<TextBox>(f, "textBoxImie").Text = "Jan";
        Get<TextBox>(f, "textBoxNazwisko").Text = "Kowalski";
        combo.SelectedItem = "Tester";
        string dane = OneMessage(() => Click(zatwierdz));
        Check(dane.Contains("Jan") && dane.Contains("Kowalski") && dane.Contains("Tester") && dane.Contains(male), $"Zatwierdź message ({dane})");
        f.Close();
    }

    // ------------------------------------------------------------------ 23.06
    static void Test02()
    {
        var f = Open<NadajPrzesylke.Form1>();
        Check(f.Text.StartsWith("Nadaj Przesyłkę"), "title");
        var obraz = Get<PictureBox>(f, "pictureBoxPrzesylka");
        var cena = Get<Label>(f, "labelCena");
        Check(Get<RadioButton>(f, "radioButtonPocztowka").Checked, "Pocztówka checked at start");
        Eq(Hash("pocztowka"), ImageHash(obraz.Image), "pocztowka.png at start (from resources)");
        Check(cena.Font.Bold && cena.Font.Size > f.Font.Size + 3, "Cena bold + bigger");
        Shot(f, "02_start");

        var sprawdz = Get<Button>(f, "buttonSprawdzCene");
        (string radio, string res, string tekst)[] przypadki =
        {
            ("radioButtonList", "list", "Cena: 1,5 zł"),
            ("radioButtonPaczka", "paczka", "Cena: 10 zł"),
            ("radioButtonPocztowka", "pocztowka", "Cena: 1 zł"),
        };
        foreach (var p in przypadki)
        {
            Get<RadioButton>(f, p.radio).Checked = true;
            Click(sprawdz);
            Eq(p.tekst, cena.Text, p.radio + " price");
            Eq(Hash(p.res), ImageHash(obraz.Image), p.radio + " image");
            if (p.res == "list")
            {
                Shot(f, "02_list");
            }
        }
        Get<RadioButton>(f, "radioButtonPaczka").Checked = true;
        Check(Get<RadioButton>(f, "radioButtonPocztowka").Checked == false, "radios grouped (only one checked)");

        var kod = Get<TextBox>(f, "textBoxKodPocztowy");
        var zatwierdz = Get<Button>(f, "buttonZatwierdz");
        (string kod, string msg)[] kody =
        {
            ("1234", "Nieprawidłowa liczba cyfr w kodzie pocztowym"),
            ("123456", "Nieprawidłowa liczba cyfr w kodzie pocztowym"),
            ("12-45", "Kod pocztowy powinien się składać z samych cyfr"),
            ("12a45", "Kod pocztowy powinien się składać z samych cyfr"),
            ("50001", "Dane przesyłki zostały wprowadzone"),
        };
        foreach (var k in kody)
        {
            kod.Text = k.kod;
            Eq(k.msg, OneMessage(() => Click(zatwierdz)), "postal code " + k.kod);
        }
        f.Close();

        static string Hash(string resource)
        {
            var type = typeof(NadajPrzesylke.Form1).Assembly.GetType("NadajPrzesylke.Properties.Resources");
            return ImageHash((Image)type.GetProperty(resource, System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).GetValue(null));
        }
    }

    // ------------------------------------------------------------------ 24.01
    static void Test03()
    {
        var f = Open<Paszport.Form1>();
        Check(f.Text.StartsWith("Wprowadzenie danych do paszportu. Wykonał: "), "title");
        Eq(Color.CadetBlue, f.BackColor, "window CadetBlue");
        foreach (string n in new[] { "textBoxNumer", "textBoxImie", "textBoxNazwisko", "buttonOK" })
        {
            Eq(Color.Azure, Get<Control>(f, n).BackColor, n + " Azure");
        }
        var zdjecie = Get<PictureBox>(f, "pictureBoxZdjecie");
        var odcisk = Get<PictureBox>(f, "pictureBoxOdcisk");
        Eq(zdjecie.Height, odcisk.Height, "same image height");
        Check(zdjecie.Image != null && odcisk.Image != null, "000 images at start");
        Check(Get<RadioButton>(f, "radioButtonNiebieskie").Checked, "niebieskie checked");
        Shot(f, "03_start");

        var numer = Get<TextBox>(f, "textBoxNumer");
        string start = ImageHash(zdjecie.Image);
        foreach (string n in new[] { "111", "333", "000" })
        {
            numer.Text = n;
            Raise(numer, "OnLeave");
            Check(zdjecie.Image != null && odcisk.Image != null, n + " -> both images");
            if (n == "333")
            {
                Check(ImageHash(zdjecie.Image) != start, "333 image differs from 000");
                Shot(f, "03_numer_333");
            }
        }
        numer.Text = "444";
        Raise(numer, "OnLeave");
        Check(zdjecie.Image == null && odcisk.Image == null, "444 -> no images");

        var ok = Get<Button>(f, "buttonOK");
        Eq("Wprowadź dane", OneMessage(() => Click(ok)), "empty -> Wprowadź dane");
        Get<TextBox>(f, "textBoxImie").Text = "Jan";
        Eq("Wprowadź dane", OneMessage(() => Click(ok)), "no surname -> Wprowadź dane");
        Get<TextBox>(f, "textBoxNazwisko").Text = "Kowalski";
        Get<RadioButton>(f, "radioButtonZielone").Checked = true;
        Eq("Jan Kowalski kolor oczu zielone", OneMessage(() => Click(ok)), "OK message");
        Get<RadioButton>(f, "radioButtonPiwne").Checked = true;
        Eq("Jan Kowalski kolor oczu piwne", OneMessage(() => Click(ok)), "OK message piwne");
        f.Close();
    }

    // ------------------------------------------------------------------ 24.06
    static void Test04()
    {
        var f = Open<MojeDzwieki.Form1>();
        Check(f.Text.StartsWith("MojeDźwięki, Wykonał:"), "title");
        Eq(Color.SeaGreen, f.BackColor, "window SeaGreen");
        var artysta = Get<Label>(f, "labelWykonawca");
        var tytul = Get<Label>(f, "labelTytul");
        var pobrania = Get<Label>(f, "labelLiczbaPobran");
        var pobierz = Get<Button>(f, "buttonPobierz");
        Eq(50f, artysta.Font.Size, "artist size 50");
        Eq(30f, tytul.Font.Size, "title size 30");
        Check(tytul.Font.Italic, "title italic");
        Eq(20f, Get<Label>(f, "labelRok").Font.Size, "year size 20");
        Check(pobierz.Font.Bold && pobierz.Font.Size == 20f, "Pobierz bold 20");
        Eq(Color.FromArgb(97, 217, 24).ToArgb(), pobierz.BackColor.ToArgb(), "Pobierz #61D918");
        Check(Get<Button>(f, "buttonPoprzedni").Image != null && Get<Button>(f, "buttonNastepny").Image != null, "arrow images");
        Check(Get<PictureBox>(f, "pictureBoxPlyta").Image != null, "vinyl image");

        Eq("Gorillaz", artysta.Text, "first album on load");
        Eq("\"The Now Now\"", tytul.Text, "first album title");
        Shot(f, "04_start");

        var poprzedni = Get<Button>(f, "buttonPoprzedni");
        var nastepny = Get<Button>(f, "buttonNastepny");
        Click(poprzedni);
        Eq("Faith No More", artysta.Text, "prev from first -> last");
        Click(nastepny);
        Eq("Gorillaz", artysta.Text, "next from last -> first");
        Click(nastepny);
        Eq("My Chemical Romance", artysta.Text, "next -> 2nd");
        Shot(f, "04_drugi");
        Click(poprzedni);

        Click(pobierz);
        Eq("Pobrań: 11000103", pobrania.Text, "Pobierz +1");
        Click(nastepny);
        Click(poprzedni);
        Eq("Pobrań: 11000103", pobrania.Text, "+1 kept after next/prev");

        bool znaleziono = false;
        for (int i = 0; i < 20; i++)
        {
            if (pobrania.Text == "Pobrań: 1506404300")
            {
                znaleziono = true;
            }
            Click(nastepny);
        }
        Check(znaleziono, "largest downloads 1506404300 shown correctly");
        f.Close();
    }

    // ------------------------------------------------------------------ 25.06 RGB
    static void Test05()
    {
        var f = Open<WzornikRGB.Form1>();
        Check(f.Text.StartsWith("Wzornik kolorów RGB. Wykonał"), "title");
        Eq(Color.Cornsilk, f.BackColor, "window Cornsilk");
        var r = Get<TrackBar>(f, "trackBarR");
        var g = Get<TrackBar>(f, "trackBarG");
        var b = Get<TrackBar>(f, "trackBarB");
        var duzy = Get<Panel>(f, "panelDuzy");
        var maly = Get<Label>(f, "labelMaly");
        var pobierz = Get<Button>(f, "buttonPobierz");
        foreach (var t in new[] { r, g, b })
        {
            Check(t.Minimum == 0 && t.Maximum == 255 && t.Value == 255, t.Name + " 0..255 = 255");
        }
        Eq("255", Get<Label>(f, "labelWartoscR").Text, "R label 255");
        Eq(Color.White, duzy.BackColor, "big white");
        Eq(Color.White, maly.BackColor, "small white");
        Eq("255, 255, 255", maly.Text, "small text");
        Eq(Color.Peru, pobierz.BackColor, "button Peru");
        Shot(f, "05_start");

        r.Value = 100;
        g.Value = 150;
        b.Value = 200;
        Eq("100", Get<Label>(f, "labelWartoscR").Text, "R label follows");
        Eq("150", Get<Label>(f, "labelWartoscG").Text, "G label follows");
        Eq("200", Get<Label>(f, "labelWartoscB").Text, "B label follows");
        Eq(Color.FromArgb(100, 150, 200).ToArgb(), duzy.BackColor.ToArgb(), "big colour follows");
        Eq(Color.White, maly.BackColor, "small unchanged before click");
        Shot(f, "05_suwaki");

        Click(pobierz);
        Eq(Color.FromArgb(100, 150, 200).ToArgb(), maly.BackColor.ToArgb(), "small colour after click");
        Eq("100, 150, 200", maly.Text, "small text after click");
        Shot(f, "05_pobierz");

        g.Value = 0;
        Eq("100, 150, 200", maly.Text, "small unchanged after more sliding");
        Eq(Color.FromArgb(100, 0, 200).ToArgb(), duzy.BackColor.ToArgb(), "big still follows");
        f.Close();
    }

    // ------------------------------------------------------------------ 25.06 cipher
    static void Test06()
    {
        var f = Open<Szyfrowanie.Form1>();
        Check(f.Text.StartsWith("Szyfrowanie. Wykonane przez "), "title");
        Eq(Color.CadetBlue, f.BackColor, "window CadetBlue");
        Eq(Color.LightBlue, Get<Button>(f, "buttonZaszyfruj").BackColor, "button LightBlue");
        Eq(Color.LightBlue, Get<Button>(f, "buttonZapisz").BackColor, "button 2 LightBlue");
        foreach (string n in new[] { "labelKlucz", "labelTekst", "labelTekstZaszyfrowany" })
        {
            Eq(Color.AntiqueWhite, Get<Label>(f, n).ForeColor, n + " AntiqueWhite");
        }
        var szyfr = Get<Label>(f, "labelSzyfr");
        Eq(Color.AliceBlue, szyfr.ForeColor, "output AliceBlue");
        var tekst = Get<TextBox>(f, "textBoxTekst");
        Check(tekst.Multiline && tekst.WordWrap, "multiline + word wrap");
        Shot(f, "06_start");

        var klucz = Get<TextBox>(f, "textBoxKlucz");
        var zaszyfruj = Get<Button>(f, "buttonZaszyfruj");
        (string t, string k, string wynik)[] przypadki =
        {
            ("abc", "3", "def"), ("xyz", "3", "abc"), ("def", "-3", "abc"), ("abc", "29", "def"),
            ("ab cd", "2", "cd ef"), ("abc", "x", "abc"), ("abc", "", "abc"), ("hello world", "0", "hello world"),
        };
        foreach (var p in przypadki)
        {
            tekst.Text = p.t;
            klucz.Text = p.k;
            Click(zaszyfruj);
            Eq(p.wynik, szyfr.Text, $"'{p.t}' key '{p.k}'");
        }
        tekst.Text = "ala ma kota";
        klucz.Text = "3";
        Click(zaszyfruj);
        Shot(f, "06_szyfr");

        var dialogi = Dialogs(() => Click(Get<Button>(f, "buttonZapisz")));
        Check(dialogi.Count == 1 && dialogi[0].Text == "", $"a save dialog (not a MessageBox) appeared: '{(dialogi.Count > 0 ? dialogi[0].Title : "")}'");
        // the dialog is cancelled by the test, so check in the code that OK writes the cipher text
        string zrodlo = File.ReadAllText(Path.Combine(Root, "1_EXAM_TASKS", "string_caesar_cipher_tests__2025-06_task2", "Szyfrowanie", "Form1.cs"));
        Check(zrodlo.Contains("ShowDialog() == DialogResult.OK") && zrodlo.Contains("File.WriteAllText(oknoZapisu.FileName, zaszyfrowanyTekst)"),
            "OK in the dialog writes the cipher text to the chosen file");
        f.Close();
    }
}
