// ======================================================================
// 01 CONTROLS - reading and setting the common WinForms controls.
// Each block:  //@ ID | what | needs  (controls with these Names - set Name in the designer!)
// Paste the method(s) into YOUR Form1 class (Form1.cs). Hook events in the designer:
// select the control -> Properties -> lightning (Events) -> pick the method (or double-click).
// ======================================================================
namespace BlocksDemo;

public class Demo01Controls : DemoForm
{
    //@ CTRL-01 | TextBox: read (Trim), write, clear, focus | TextBox textBoxImie, Label labelPowitanie, Button
    private void buttonPowitaj_Click(object sender, EventArgs e)
    {
        string imie = textBoxImie.Text.Trim();
        labelPowitanie.Text = "Witaj, " + imie + "!";
        textBoxImie.Clear();
        textBoxImie.Focus();
    }

    //@ CTRL-02 | Label: several lines of text (Environment.NewLine) | Label labelOpis
    private void PokazOpis(string imie, int wiek)
    {
        labelOpis.Text = "Imię: " + imie + Environment.NewLine + "Wiek: " + wiek + " lat";
    }

    //@ CTRL-03 | CheckBox: Checked + CheckedChanged event | CheckBox checkBoxZgoda, Button buttonDalej
    private void checkBoxZgoda_CheckedChanged(object sender, EventArgs e)
    {
        buttonDalej.Enabled = checkBoxZgoda.Checked;   // designer: checkBoxZgoda.Checked = true -> checked at start
    }

    //@ CTRL-04 | RadioButtons in a GroupBox: which one is checked | GroupBox groupBoxKolor with RadioButtons
    private string WybranyKolor()
    {
        // the key wants "pobrano stan przycisków radio i instrukcja warunkowa"
        string kolor = "niebieskie";
        if (radioButtonZielone.Checked)
        {
            kolor = "zielone";
        }
        else if (radioButtonPiwne.Checked)
        {
            kolor = "piwne";
        }
        return kolor;
    }

    //@ CTRL-05 | ComboBox: items, selected item / index, list-only | ComboBox comboBoxStanowisko
    private void UstawStanowiska()
    {
        // designer: Items (Collection...) - one item per line; DropDownStyle = DropDownList (no typing)
        comboBoxStanowisko.Items.Clear();
        comboBoxStanowisko.Items.Add("Kierownik");
        comboBoxStanowisko.Items.Add("Starszy programista");
        comboBoxStanowisko.Items.Add("Młodszy programista");
        comboBoxStanowisko.Items.Add("Tester");
        comboBoxStanowisko.SelectedIndex = 0;   // -1 = nothing selected
    }

    private void comboBoxStanowisko_SelectedIndexChanged(object sender, EventArgs e)
    {
        string wybrane = comboBoxStanowisko.Text;
        int indeks = comboBoxStanowisko.SelectedIndex;
        labelStanowisko.Text = indeks + ": " + wybrane;
    }

    //@ CTRL-06 | TrackBar (slider): range, value -> label | TrackBar trackBarWartosc, Label labelWartosc
    private void trackBarWartosc_ValueChanged(object sender, EventArgs e)
    {
        // designer: Minimum = 0, Maximum = 255, Value = 255, TickFrequency = 15
        // Maximum changed from code to less than Value? Value drops too, but WITHOUT ValueChanged: refresh the label yourself
        labelWartosc.Text = trackBarWartosc.Value.ToString();
    }

    //@ CTRL-07 | NumericUpDown: number without parsing (Value is decimal) | NumericUpDown numericUpDownIlosc
    private void numericUpDownIlosc_ValueChanged(object sender, EventArgs e)
    {
        int ilosc = (int)numericUpDownIlosc.Value;            // designer: Minimum, Maximum, DecimalPlaces
        double razem = ilosc * 2.5;
        labelIlosc.Text = "Razem: " + razem.ToString("0.00") + " zł";
    }

    //@ CTRL-08 | ListBox: add, remove selected, count | ListBox listBoxZadania, TextBox textBoxZadanie
    private void buttonDodajZadanie_Click(object sender, EventArgs e)
    {
        string zadanie = textBoxZadanie.Text.Trim();
        if (zadanie != "")
        {
            listBoxZadania.Items.Add(zadanie);
            textBoxZadanie.Clear();
        }
    }

    private void buttonUsunZadanie_Click(object sender, EventArgs e)
    {
        if (listBoxZadania.SelectedIndex >= 0)
        {
            listBoxZadania.Items.RemoveAt(listBoxZadania.SelectedIndex);
        }
        labelLiczbaZadan.Text = "Zadań: " + listBoxZadania.Items.Count;
    }

    //@ CTRL-09 | enable / disable a field from a CheckBox (e.g. password disabled when "generate") | CheckBox, TextBox
    private void checkBoxGeneruj_CheckedChanged(object sender, EventArgs e)
    {
        textBoxHaslo.Enabled = !checkBoxGeneruj.Checked;
        // other useful flags: ReadOnly (visible but not editable), Visible (hide completely)
    }

    //@ CTRL-10 | multi-line TextBox: append lines, read-only log | TextBox textBoxLog (Multiline, ScrollBars)
    private void DopiszDoLogu(string tekst)
    {
        // designer: Multiline = true, ScrollBars = Vertical, WordWrap = true, ReadOnly = true
        textBoxLog.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + tekst + Environment.NewLine);
    }

    //@ CTRL-11 | DateTimePicker: chosen date / time as text | DateTimePicker dateTimePickerData
    private void dateTimePickerData_ValueChanged(object sender, EventArgs e)
    {
        DateTime data = dateTimePickerData.Value;
        labelData.Text = data.ToString("dd.MM.yyyy") + " (" + data.ToString("dddd") + ")";
        // time only: designer Format = Time, ShowUpDown = true
    }

    //@ CTRL-12 | clear every TextBox in a container (GroupBox / the whole form) | GroupBox groupBoxDane
    private void WyczyscPola(Control kontener)
    {
        foreach (Control kontrolka in kontener.Controls)
        {
            if (kontrolka is TextBox)
            {
                kontrolka.Text = "";
            }
        }
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private TextBox textBoxImie = new TextBox();
    private Label labelPowitanie = Lbl("", 160);
    private Label labelOpis = new Label { AutoSize = true };
    private CheckBox checkBoxZgoda = new CheckBox { Text = "Zgoda", Checked = true };
    private Button buttonDalej = new Button { Text = "Dalej" };
    private GroupBox groupBoxKolor = new GroupBox { Text = "Kolor oczu", Height = 50, Width = 330 };
    private RadioButton radioButtonNiebieskie = new RadioButton { Text = "niebieskie", Checked = true, Location = new Point(10, 20), AutoSize = true };
    private RadioButton radioButtonZielone = new RadioButton { Text = "zielone", Location = new Point(110, 20), AutoSize = true };
    private RadioButton radioButtonPiwne = new RadioButton { Text = "piwne", Location = new Point(200, 20), AutoSize = true };
    private ComboBox comboBoxStanowisko = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private Label labelStanowisko = Lbl("", 180);
    private TrackBar trackBarWartosc = new TrackBar { Maximum = 255, Value = 255, TickFrequency = 15, Width = 250 };
    private Label labelWartosc = Lbl("255");
    private NumericUpDown numericUpDownIlosc = new NumericUpDown { Maximum = 100 };
    private Label labelIlosc = Lbl("", 120);
    private TextBox textBoxZadanie = new TextBox();
    private ListBox listBoxZadania = new ListBox { Height = 60 };
    private Label labelLiczbaZadan = Lbl("Zadań: 0");
    private CheckBox checkBoxGeneruj = new CheckBox { Text = "Generuj", Checked = true };
    private TextBox textBoxHaslo = new TextBox { Enabled = false, PasswordChar = '*' };
    private TextBox textBoxLog = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Width = 300, Height = 60 };
    private DateTimePicker dateTimePickerData = new DateTimePicker { Width = 200 };
    private Label labelData = Lbl("", 200);
    private GroupBox groupBoxDane = new GroupBox { Text = "Dane", Width = 330, Height = 55 };

    public Demo01Controls() : base("01 controls")
    {
        groupBoxKolor.Controls.AddRange(new Control[] { radioButtonNiebieskie, radioButtonZielone, radioButtonPiwne });
        groupBoxDane.Controls.Add(new TextBox { Text = "Jan", Location = new Point(10, 22) });
        groupBoxDane.Controls.Add(new TextBox { Text = "Kowalski", Location = new Point(120, 22) });
        checkBoxZgoda.CheckedChanged += checkBoxZgoda_CheckedChanged;
        comboBoxStanowisko.SelectedIndexChanged += comboBoxStanowisko_SelectedIndexChanged;
        trackBarWartosc.ValueChanged += trackBarWartosc_ValueChanged;
        numericUpDownIlosc.ValueChanged += numericUpDownIlosc_ValueChanged;
        checkBoxGeneruj.CheckedChanged += checkBoxGeneruj_CheckedChanged;
        dateTimePickerData.ValueChanged += dateTimePickerData_ValueChanged;

        Row("CTRL-01 TextBox", textBoxImie, Btn("Powitaj", buttonPowitaj_Click), labelPowitanie);
        Row("CTRL-02 multi-line Label", Btn("Pokaż opis", (s, e) => PokazOpis("Anna", 17)), labelOpis);
        Row("CTRL-03 CheckBox", checkBoxZgoda, buttonDalej);
        Row("CTRL-04 RadioButtons", groupBoxKolor, Btn("Który?", (s, e) => MessageBox.Show(WybranyKolor())));
        Row("CTRL-05 ComboBox", comboBoxStanowisko, labelStanowisko);
        Row("CTRL-06 TrackBar", trackBarWartosc, labelWartosc);
        Row("CTRL-07 NumericUpDown", numericUpDownIlosc, labelIlosc);
        Row("CTRL-08 ListBox", textBoxZadanie, Btn("Dodaj", buttonDodajZadanie_Click), listBoxZadania, Btn("Usuń", buttonUsunZadanie_Click), labelLiczbaZadan);
        Row("CTRL-09 enable/disable", checkBoxGeneruj, textBoxHaslo);
        Row("CTRL-10 log", textBoxLog, Btn("Dopisz", (s, e) => DopiszDoLogu("kliknięto")));
        Row("CTRL-11 DateTimePicker", dateTimePickerData, labelData);
        Row("CTRL-12 clear fields", groupBoxDane, Btn("Wyczyść", (s, e) => WyczyscPola(groupBoxDane)));
        UstawStanowiska();
    }
}
