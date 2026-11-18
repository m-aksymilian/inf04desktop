namespace Szyfrowanie;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        labelKlucz = new Label();
        textBoxKlucz = new TextBox();
        labelTekst = new Label();
        textBoxTekst = new TextBox();
        buttonZaszyfruj = new Button();
        labelTekstZaszyfrowany = new Label();
        labelSzyfr = new Label();
        buttonZapisz = new Button();
        SuspendLayout();
        //
        // labelKlucz
        //
        labelKlucz.AutoSize = true;
        labelKlucz.ForeColor = Color.AntiqueWhite;
        labelKlucz.Location = new Point(20, 20);
        labelKlucz.Name = "labelKlucz";
        labelKlucz.Size = new Size(118, 15);
        labelKlucz.TabIndex = 0;
        labelKlucz.Text = "Podaj wartość klucza";
        //
        // textBoxKlucz
        //
        textBoxKlucz.Location = new Point(20, 40);
        textBoxKlucz.Name = "textBoxKlucz";
        textBoxKlucz.Size = new Size(120, 23);
        textBoxKlucz.TabIndex = 1;
        //
        // labelTekst
        //
        labelTekst.AutoSize = true;
        labelTekst.ForeColor = Color.AntiqueWhite;
        labelTekst.Location = new Point(20, 75);
        labelTekst.Name = "labelTekst";
        labelTekst.Size = new Size(64, 15);
        labelTekst.TabIndex = 2;
        labelTekst.Text = "Podaj tekst";
        //
        // textBoxTekst
        //
        textBoxTekst.Location = new Point(20, 95);
        textBoxTekst.Multiline = true;
        textBoxTekst.Name = "textBoxTekst";
        textBoxTekst.ScrollBars = ScrollBars.Vertical;
        textBoxTekst.Size = new Size(400, 90);
        textBoxTekst.TabIndex = 3;
        textBoxTekst.WordWrap = true;
        //
        // buttonZaszyfruj
        //
        buttonZaszyfruj.BackColor = Color.LightBlue;
        buttonZaszyfruj.Location = new Point(20, 195);
        buttonZaszyfruj.Name = "buttonZaszyfruj";
        buttonZaszyfruj.Size = new Size(120, 30);
        buttonZaszyfruj.TabIndex = 4;
        buttonZaszyfruj.Text = "Zaszyfruj";
        buttonZaszyfruj.UseVisualStyleBackColor = false;
        buttonZaszyfruj.Click += buttonZaszyfruj_Click;
        //
        // labelTekstZaszyfrowany
        //
        labelTekstZaszyfrowany.AutoSize = true;
        labelTekstZaszyfrowany.ForeColor = Color.AntiqueWhite;
        labelTekstZaszyfrowany.Location = new Point(20, 240);
        labelTekstZaszyfrowany.Name = "labelTekstZaszyfrowany";
        labelTekstZaszyfrowany.Size = new Size(108, 15);
        labelTekstZaszyfrowany.TabIndex = 5;
        labelTekstZaszyfrowany.Text = "Tekst zaszyfrowany";
        //
        // labelSzyfr
        //
        labelSzyfr.ForeColor = Color.AliceBlue;
        labelSzyfr.Location = new Point(20, 260);
        labelSzyfr.Name = "labelSzyfr";
        labelSzyfr.Padding = new Padding(8);
        labelSzyfr.Size = new Size(400, 80);
        labelSzyfr.TabIndex = 6;
        labelSzyfr.Paint += labelSzyfr_Paint;
        //
        // buttonZapisz
        //
        buttonZapisz.BackColor = Color.LightBlue;
        buttonZapisz.Location = new Point(20, 350);
        buttonZapisz.Name = "buttonZapisz";
        buttonZapisz.Size = new Size(160, 30);
        buttonZapisz.TabIndex = 7;
        buttonZapisz.Text = "Zapisz szyfr w pliku";
        buttonZapisz.UseVisualStyleBackColor = false;
        buttonZapisz.Click += buttonZapisz_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.CadetBlue;
        ClientSize = new Size(440, 395);
        Controls.Add(labelKlucz);
        Controls.Add(textBoxKlucz);
        Controls.Add(labelTekst);
        Controls.Add(textBoxTekst);
        Controls.Add(buttonZaszyfruj);
        Controls.Add(labelTekstZaszyfrowany);
        Controls.Add(labelSzyfr);
        Controls.Add(buttonZapisz);
        Name = "Form1";
        Text = "Szyfrowanie. Wykonane przez 00000000000";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelKlucz;
    private TextBox textBoxKlucz;
    private Label labelTekst;
    private TextBox textBoxTekst;
    private Button buttonZaszyfruj;
    private Label labelTekstZaszyfrowany;
    private Label labelSzyfr;
    private Button buttonZapisz;
}
