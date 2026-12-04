// ======================================================================
// 05 FILES - read data files, save / open with system dialogs.
// Data files given with the task: add them to the project, then in Solution Explorer select the file
// -> Properties -> Copy to Output Directory = "Copy if newer". Read them from Application.StartupPath.
// ======================================================================
namespace BlocksDemo;

public class Demo05Files : DemoForm
{
    //@ FILE-01 | records of N lines each (+ empty line) -> List of objects (24.06 Data.txt) | class Album (COLL-01)
    private List<Album> WczytajAlbumy(string sciezka)
    {
        List<Album> albumy = new List<Album>();
        string[] linie = File.ReadAllLines(sciezka);    // UTF-8 with BOM is handled automatically
        List<string> rekord = new List<string>();
        foreach (string linia in linie)
        {
            if (linia.Trim() == "")
            {
                continue;                                // empty separator line
            }
            rekord.Add(linia.Trim());
            if (rekord.Count == 5)                       // 5 = lines per record
            {
                Album album = new Album();
                album.Wykonawca = rekord[0];
                album.Tytul = rekord[1];
                album.LiczbaUtworow = int.Parse(rekord[2]);
                album.Rok = int.Parse(rekord[3]);
                album.LiczbaPobran = int.Parse(rekord[4]);
                albumy.Add(album);
                rekord.Clear();
            }
        }
        return albumy;
    }

    //@ FILE-02 | one record per line with a separator ("Jan;Kowalski;35") -> List | class Osoba
    private List<Osoba> WczytajOsoby(string sciezka)
    {
        List<Osoba> osoby = new List<Osoba>();
        foreach (string linia in File.ReadAllLines(sciezka))
        {
            string[] czesci = linia.Split(';');
            if (czesci.Length < 3)
            {
                continue;
            }
            osoby.Add(new Osoba(czesci[0], czesci[1], int.Parse(czesci[2])));
        }
        return osoby;
    }

    //@ FILE-03 | SaveFileDialog: choose a file and write text (25.06 "Zapisz szyfr w pliku") | -
    private void buttonZapiszPlik_Click(object sender, EventArgs e)
    {
        SaveFileDialog oknoZapisu = new SaveFileDialog();
        oknoZapisu.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
        oknoZapisu.FileName = "wynik.txt";
        if (oknoZapisu.ShowDialog() == DialogResult.OK)
        {
            File.WriteAllText(oknoZapisu.FileName, textBoxTrescPliku.Text);
            MessageBox.Show("Zapisano: " + oknoZapisu.FileName);
        }
    }

    //@ FILE-04 | OpenFileDialog: choose a file and show its content | TextBox textBoxTrescPliku (Multiline)
    private void buttonOtworzPlik_Click(object sender, EventArgs e)
    {
        OpenFileDialog oknoOtwierania = new OpenFileDialog();
        oknoOtwierania.Filter = "Pliki tekstowe (*.txt)|*.txt|Wszystkie pliki (*.*)|*.*";
        if (oknoOtwierania.ShowDialog() == DialogResult.OK)
        {
            textBoxTrescPliku.Text = File.ReadAllText(oknoOtwierania.FileName);
        }
    }

    //@ FILE-05 | append a line to a file (log) / write many lines | -
    private void DopiszLinie(string sciezka, string linia)
    {
        File.AppendAllText(sciezka, linia + Environment.NewLine);
    }

    //@ FILE-06 | path of a file next to the .exe + check it exists | -
    private string SciezkaDanych(string nazwaPliku)
    {
        string sciezka = Path.Combine(Application.StartupPath, nazwaPliku);
        if (!File.Exists(sciezka))
        {
            MessageBox.Show("Brak pliku: " + sciezka);
        }
        return sciezka;
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private TextBox textBoxTrescPliku = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Width = 500, Height = 150, Text = "Treść do zapisania" };

    public Demo05Files() : base("05 files")
    {
        Row("FILE-01 dane/albumy.txt (24.06 format)", Btn("Wczytaj albumy", buttonWczytajAlbumy_Click));
        Row("FILE-02 dane/osoby.csv", Btn("Wczytaj osoby", buttonWczytajOsoby_Click));
        Row("FILE-03 / FILE-04", Btn("Zapisz...", buttonZapiszPlik_Click), Btn("Otwórz...", buttonOtworzPlik_Click));
        Row("FILE-05", Btn("Dopisz do log.txt", (s, e) => { DopiszLinie(Path.Combine(Path.GetTempPath(), "inf04_log.txt"), DateTime.Now.ToString()); textBoxTrescPliku.Text = File.ReadAllText(Path.Combine(Path.GetTempPath(), "inf04_log.txt")); }));
        Row("content", textBoxTrescPliku);
    }

    private void buttonWczytajAlbumy_Click(object sender, EventArgs e)
    {
        textBoxTrescPliku.Text = "";
        foreach (Album album in WczytajAlbumy(SciezkaDanych(Path.Combine("dane", "albumy.txt"))))
        {
            textBoxTrescPliku.AppendText(album.Wykonawca + " - " + album.Tytul + " (" + album.Rok + ") " + album.LiczbaPobran + Environment.NewLine);
        }
    }

    private void buttonWczytajOsoby_Click(object sender, EventArgs e)
    {
        textBoxTrescPliku.Text = "";
        foreach (Osoba osoba in WczytajOsoby(SciezkaDanych(Path.Combine("dane", "osoby.csv"))))
        {
            textBoxTrescPliku.AppendText(osoba.Imie + " " + osoba.Nazwisko + ", " + osoba.Wiek + Environment.NewLine);
        }
    }
}
