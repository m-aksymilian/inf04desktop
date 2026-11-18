// ======================================================================
// 03 MESSAGES & VALIDATION - MessageBox in all forms, checking what the user typed.
// The keys check the EXACT message text - copy it from the sheet (Polish letters!).
// ======================================================================
namespace BlocksDemo;

public class Demo03Messages : DemoForm
{
    //@ MSG-01 | MessageBox: simple message (the "komunikat" of most sheets) | -
    private void buttonKomunikat_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Dane przesyłki zostały wprowadzone");
    }

    //@ MSG-02 | MessageBox with title, buttons and icon | -
    private void PokazBlad(string tresc)
    {
        MessageBox.Show(tresc, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
        // icons: Information, Warning, Error, Question
    }

    //@ MSG-03 | question Yes / No and react to the answer | -
    private void buttonUsun_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Na pewno usunąć?", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            labelWynikMsg.Text = "usunięto";
        }
        else
        {
            labelWynikMsg.Text = "anulowano";
        }
    }

    //@ MSG-04 | message built from many fields (interpolation, new lines) | TextBoxes, ComboBox
    private void buttonPodsumowanie_Click(object sender, EventArgs e)
    {
        string komunikat = $"{textBoxImieMsg.Text} {textBoxNazwiskoMsg.Text} kolor oczu niebieskie";
        string wieleLinii = "Imię: " + textBoxImieMsg.Text + "\n" + "Nazwisko: " + textBoxNazwiskoMsg.Text;
        MessageBox.Show(komunikat + "\n\n" + wieleLinii);
    }

    //@ VAL-01 | required fields: empty -> message, stop (return) | TextBox textBoxImieMsg, textBoxNazwiskoMsg
    private void buttonSprawdzPuste_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textBoxImieMsg.Text) || string.IsNullOrWhiteSpace(textBoxNazwiskoMsg.Text))
        {
            MessageBox.Show("Wprowadź dane");
            return;
        }
        MessageBox.Show("OK: " + textBoxImieMsg.Text + " " + textBoxNazwiskoMsg.Text);
    }

    //@ VAL-02 | exact length (e.g. postal code = 5 characters) | TextBox textBoxKodPocztowy
    private bool MaDlugosc(string tekst, int dlugosc)
    {
        return tekst.Length == dlugosc;
    }

    //@ VAL-03 | only digits: loop version (key-friendly) and LINQ version | -
    private bool SameCyfry(string tekst)
    {
        foreach (char znak in tekst)
        {
            if (znak < '0' || znak > '9')     // or: !char.IsDigit(znak)
            {
                return false;
            }
        }
        return true;
        // one line: return tekst.Length > 0 && tekst.All(char.IsDigit);
    }

    // postal-code check of 23.06, using VAL-02 + VAL-03 (order of messages = order of the sheet)
    private void buttonSprawdzKod_Click(object sender, EventArgs e)
    {
        string kod = textBoxKodPocztowy.Text;
        if (!MaDlugosc(kod, 5))
        {
            MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
        }
        else if (!SameCyfry(kod))
        {
            MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr");
        }
        else
        {
            MessageBox.Show("Dane przesyłki zostały wprowadzone");
        }
    }

    //@ VAL-04 | integer from a TextBox: int.TryParse, default value, range | TextBox textBoxLiczba
    private int PobierzLiczbe(string tekst, int domyslna)
    {
        if (int.TryParse(tekst.Trim(), out int liczba))
        {
            return liczba;
        }
        return domyslna;   // 25.06: "nie wpisano wartości liczbowej całkowitej -> klucz 0"
    }

    private void buttonSprawdzLiczbe_Click(object sender, EventArgs e)
    {
        int ile = PobierzLiczbe(textBoxLiczba.Text, 0);
        if (ile < 1 || ile > 20)
        {
            MessageBox.Show("Podaj liczbę od 1 do 20");
            return;
        }
        MessageBox.Show("Liczba: " + ile);
    }

    //@ VAL-05 | decimal number with comma or dot (12,5 and 12.5) | -
    private bool PobierzUlamek(string tekst, out double wartosc)
    {
        return double.TryParse(tekst.Replace('.', ','), System.Globalization.NumberStyles.Float,
            new System.Globalization.CultureInfo("pl-PL"), out wartosc);
    }

    //@ VAL-06 | e-mail check: has @ and a dot after it | -
    private bool PoprawnyEmail(string email)
    {
        int malpa = email.IndexOf('@');
        return malpa > 0 && email.LastIndexOf('.') > malpa + 1 && !email.EndsWith(".");
        // regex: System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
    }

    //@ VAL-07 | password strength: length, upper, lower, digit, special | -
    private string SilaHasla(string haslo)
    {
        int punkty = 0;
        if (haslo.Length >= 8)
        {
            punkty++;
        }
        if (haslo.Any(char.IsUpper))
        {
            punkty++;
        }
        if (haslo.Any(char.IsLower))
        {
            punkty++;
        }
        if (haslo.Any(char.IsDigit))
        {
            punkty++;
        }
        if (haslo.Any(znak => !char.IsLetterOrDigit(znak)))
        {
            punkty++;
        }

        if (punkty <= 2)
        {
            return "słabe";
        }
        if (punkty <= 4)
        {
            return "średnie";
        }
        return "silne";
    }

    //@ VAL-08 | PESEL: 11 digits + checksum (weights 1 3 7 9) | -
    private bool PoprawnyPesel(string pesel)
    {
        if (pesel.Length != 11 || !pesel.All(char.IsDigit))
        {
            return false;
        }
        int[] wagi = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
        int suma = 0;
        for (int i = 0; i < 10; i++)
        {
            suma += (pesel[i] - '0') * wagi[i];
        }
        int kontrolna = (10 - suma % 10) % 10;
        return kontrolna == pesel[10] - '0';
    }

    // ===================== demo UI (viewer only, not a block) =====================
    private Label labelWynikMsg = Lbl("", 100);
    private TextBox textBoxImieMsg = new TextBox { PlaceholderText = "imię" };
    private TextBox textBoxNazwiskoMsg = new TextBox { PlaceholderText = "nazwisko" };
    private TextBox textBoxKodPocztowy = new TextBox { PlaceholderText = "kod (5 cyfr)" };
    private TextBox textBoxLiczba = new TextBox { PlaceholderText = "1..20" };
    private TextBox textBoxTest = new TextBox { Width = 160 };

    public Demo03Messages() : base("03 messages & validation")
    {
        Row("MSG-01 / MSG-02", Btn("Komunikat", buttonKomunikat_Click), Btn("Błąd", (s, e) => PokazBlad("Coś poszło nie tak")));
        Row("MSG-03 Yes/No", Btn("Usuń", buttonUsun_Click), labelWynikMsg);
        Row("MSG-04 / VAL-01", textBoxImieMsg, textBoxNazwiskoMsg);
        Row("", Btn("Podsumowanie", buttonPodsumowanie_Click), Btn("Sprawdź puste", buttonSprawdzPuste_Click));
        Row("VAL-02 + VAL-03 postal code", textBoxKodPocztowy, Btn("Sprawdź", buttonSprawdzKod_Click));
        Row("VAL-04 int.TryParse", textBoxLiczba, Btn("Sprawdź", buttonSprawdzLiczbe_Click));
        Row("VAL-05..08 (type, then click)", textBoxTest,
            Btn("ułamek", (s, e) => MessageBox.Show(PobierzUlamek(textBoxTest.Text, out double w) ? w.ToString() : "nie liczba")),
            Btn("email", (s, e) => MessageBox.Show(PoprawnyEmail(textBoxTest.Text).ToString())),
            Btn("hasło", (s, e) => MessageBox.Show(SilaHasla(textBoxTest.Text))),
            Btn("PESEL", (s, e) => MessageBox.Show(PoprawnyPesel(textBoxTest.Text).ToString())));
    }
}
