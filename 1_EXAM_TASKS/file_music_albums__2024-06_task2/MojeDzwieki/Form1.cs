// INF.04-02-24.06-SG "MojeDźwięki" - C# WinForms
// Exam: put YOUR number in the title. obraz.png / obraz2.png / obraz3.png in the app RESOURCES,
// Data.txt in the project with Copy to Output Directory = Copy if newer. Spec + key: ../README.md
// NOTE: obraz3.png is the « arrow (left button), obraz2.png the » arrow (right button).
namespace MojeDzwieki;

public partial class Form1 : Form
{
    private List<Album> albumy = new List<Album>();
    private int aktualny = 0;

    public Form1()
    {
        InitializeComponent();
    }

    // runs once after the window loads (event Load)
    private void Form1_Load(object sender, EventArgs e)
    {
        albumy = WczytajAlbumy(Path.Combine(Application.StartupPath, "Data.txt"));
        PokazAlbum();
    }

    // file format: 5 lines per album (artist, "album", songs, year, downloads) + an empty line
    private List<Album> WczytajAlbumy(string sciezka)
    {
        List<Album> albumy = new List<Album>();
        string[] linie = File.ReadAllLines(sciezka);   // UTF-8 with BOM is handled automatically
        List<string> rekord = new List<string>();

        foreach (string linia in linie)
        {
            if (linia.Trim() == "")
            {
                continue;
            }
            rekord.Add(linia.Trim());
            if (rekord.Count == 5)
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

    private void PokazAlbum()
    {
        if (albumy.Count == 0)
        {
            return;
        }
        Album album = albumy[aktualny];
        labelWykonawca.Text = album.Wykonawca;
        labelTytul.Text = album.Tytul;
        labelLiczbaUtworow.Text = album.LiczbaUtworow + " utworów";
        labelRok.Text = "Rok wydania: " + album.Rok;
        labelLiczbaPobran.Text = "Pobrań: " + album.LiczbaPobran;
    }

    private void buttonPoprzedni_Click(object sender, EventArgs e)
    {
        aktualny--;
        if (aktualny < 0)
        {
            aktualny = albumy.Count - 1;   // first -> last
        }
        PokazAlbum();
    }

    private void buttonNastepny_Click(object sender, EventArgs e)
    {
        aktualny++;
        if (aktualny >= albumy.Count)
        {
            aktualny = 0;                  // last -> first
        }
        PokazAlbum();
    }

    private void buttonPobierz_Click(object sender, EventArgs e)
    {
        albumy[aktualny].LiczbaPobran++;  // kept in the list, so it survives prev/next
        PokazAlbum();
    }
}

public class Album
{
    public string Wykonawca;
    public string Tytul;
    public int LiczbaUtworow;
    public int Rok;
    public int LiczbaPobran;   // int = 32 bit, max 2 147 483 647 (largest in file: 1 506 404 300)
}
