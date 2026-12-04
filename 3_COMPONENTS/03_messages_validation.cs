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
        DialogResult odpowiedz = MessageBox.Show("Na pewno usunąć?", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (odpowiedz == DialogResult.Yes)
        {
            labelWynik.Text = "usunięto";
        }
        else
        {
            labelWynik.Text = "anulowano";
        }
    }

    //@ MSG-04 | message built from many fields (several lines) | -
    private void buttonPodsumowanie_Click(object sender, EventArgs e)
    {
        string imie = textBoxImie.Text.Trim();
        string nazwisko = textBoxNazwisko.Text.Trim();
        string komunikat = "Imię: " + imie + Environment.NewLine + "Nazwisko: " + nazwisko;
        MessageBox.Show(komunikat);
    }

    //@ VAL-01 | required fields: empty -> "Wprowadź dane", stop (return) | -
    private void buttonSprawdzPuste_Click(object sender, EventArgs e)
    {
        string imie = textBoxImie.Text.Trim();
        string nazwisko = textBoxNazwisko.Text.Trim();
        if (imie == "" || nazwisko == "")
        {
            MessageBox.Show("Wprowadź dane");
            return;
        }
        MessageBox.Show(imie + " " + nazwisko);
    }

    //@ VAL-02 | postal code of 23.06: exactly 5 characters, only digits, 3 messages in the sheet's order | -
    private void buttonZatwierdz_Click(object sender, EventArgs e)
    {
        string kodPocztowy = textBoxKodPocztowy.Text.Trim();
        if (kodPocztowy.Length != 5)
        {
            MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
        }
        else if (!SameCyfry(kodPocztowy))
        {
            MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr");
        }
        else
        {
            MessageBox.Show("Dane przesyłki zostały wprowadzone");
        }
    }

    //@ VAL-03 | only digits: true when every character is 0..9 | -
    private bool SameCyfry(string tekst)
    {
        foreach (char znak in tekst)
        {
            if (!char.IsDigit(znak))
            {
                return false;
            }
        }
        return true;
    }

    //@ VAL-04 | integer from a TextBox: int.TryParse (not a number -> 0), range check | -
    private void buttonSprawdzLiczbe_Click(object sender, EventArgs e)
    {
        int liczba = 0;
        int.TryParse(textBoxLiczba.Text.Trim(), out liczba);   // not a number -> liczba stays 0
        if (liczba < 1 || liczba > 20)
        {
            MessageBox.Show("Podaj liczbę od 1 do 20");
            return;
        }
        MessageBox.Show("Liczba: " + liczba);
    }

    //@ VAL-05 | decimal number with comma or dot (12,5 and 12.5); not a number -> 0 | -
    private double PobierzUlamek(string tekst)
    {
        double liczba = 0;
        double.TryParse(tekst.Trim().Replace('.', ','), out liczba);
        return liczba;
    }

    //@ VAL-06 | e-mail check: has @ and a dot | -
    private bool PoprawnyEmail(string email)
    {
        return email.Contains("@") && email.Contains(".");
    }

    //@ VAL-07 | password strength: length, upper, lower, digit, special | -
    private string SilaHasla(string haslo)
    {
        bool maWielka = false;
        bool maMala = false;
        bool maCyfre = false;
        bool maSpecjalny = false;
        foreach (char znak in haslo)
        {
            if (char.IsUpper(znak))
            {
                maWielka = true;
            }
            else if (char.IsLower(znak))
            {
                maMala = true;
            }
            else if (char.IsDigit(znak))
            {
                maCyfre = true;
            }
            else
            {
                maSpecjalny = true;
            }
        }

        int punkty = 0;
        if (haslo.Length >= 8)
        {
            punkty++;
        }
        if (maWielka)
        {
            punkty++;
        }
        if (maMala)
        {
            punkty++;
        }
        if (maCyfre)
        {
            punkty++;
        }
        if (maSpecjalny)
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
        if (pesel.Length != 11 || !SameCyfry(pesel))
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
    private Label labelWynik = Lbl("", 100);
    private TextBox textBoxImie = new TextBox { PlaceholderText = "imię" };
    private TextBox textBoxNazwisko = new TextBox { PlaceholderText = "nazwisko" };
    private TextBox textBoxKodPocztowy = new TextBox { PlaceholderText = "kod (5 cyfr)" };
    private TextBox textBoxLiczba = new TextBox { PlaceholderText = "1..20" };
    private TextBox textBoxTest = new TextBox { Width = 160 };

    public Demo03Messages() : base("03 messages & validation")
    {
        Row("MSG-01 / MSG-02", Btn("Komunikat", buttonKomunikat_Click), Btn("Błąd", (s, e) => PokazBlad("Coś poszło nie tak")));
        Row("MSG-03 Yes/No", Btn("Usuń", buttonUsun_Click), labelWynik);
        Row("MSG-04 / VAL-01", textBoxImie, textBoxNazwisko);
        Row("", Btn("Podsumowanie", buttonPodsumowanie_Click), Btn("Sprawdź puste", buttonSprawdzPuste_Click));
        Row("VAL-02 + VAL-03 postal code", textBoxKodPocztowy, Btn("Sprawdź", buttonZatwierdz_Click));
        Row("VAL-04 int.TryParse", textBoxLiczba, Btn("Sprawdź", buttonSprawdzLiczbe_Click));
        Row("VAL-05..08 (type, then click)", textBoxTest,
            Btn("ułamek", (s, e) => MessageBox.Show(PobierzUlamek(textBoxTest.Text).ToString())),
            Btn("email", (s, e) => MessageBox.Show(PoprawnyEmail(textBoxTest.Text).ToString())),
            Btn("hasło", (s, e) => MessageBox.Show(SilaHasla(textBoxTest.Text))),
            Btn("PESEL", (s, e) => MessageBox.Show(PoprawnyPesel(textBoxTest.Text).ToString())));
    }
}
