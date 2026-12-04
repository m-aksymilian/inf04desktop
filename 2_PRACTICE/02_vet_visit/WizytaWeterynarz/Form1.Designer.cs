namespace WizytaWeterynarz;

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
        labelTytul = new Label();
        textBoxWlasciciel = new TextBox();
        labelGatunek = new Label();
        listBoxGatunek = new ListBox();
        labelWiek = new Label();
        labelWartoscWieku = new Label();
        trackBarWiek = new TrackBar();
        textBoxCelWizyty = new TextBox();
        labelCzas = new Label();
        dateTimePickerCzas = new DateTimePicker();
        buttonOK = new Button();
        ((System.ComponentModel.ISupportInitialize)trackBarWiek).BeginInit();
        SuspendLayout();
        //
        // labelTytul
        //
        labelTytul.BackColor = Color.SteelBlue;
        labelTytul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        labelTytul.ForeColor = Color.White;
        labelTytul.Location = new Point(0, 0);
        labelTytul.Name = "labelTytul";
        labelTytul.Size = new Size(400, 45);
        labelTytul.TabIndex = 0;
        labelTytul.Text = "Wizyta u weterynarza";
        labelTytul.TextAlign = ContentAlignment.MiddleCenter;
        //
        // textBoxWlasciciel
        //
        textBoxWlasciciel.Location = new Point(20, 60);
        textBoxWlasciciel.Name = "textBoxWlasciciel";
        textBoxWlasciciel.PlaceholderText = "Imię i nazwisko właściciela...";
        textBoxWlasciciel.Size = new Size(360, 23);
        textBoxWlasciciel.TabIndex = 1;
        //
        // labelGatunek
        //
        labelGatunek.AutoSize = true;
        labelGatunek.Location = new Point(20, 95);
        labelGatunek.Name = "labelGatunek";
        labelGatunek.Size = new Size(52, 15);
        labelGatunek.TabIndex = 2;
        labelGatunek.Text = "Gatunek";
        //
        // listBoxGatunek
        //
        listBoxGatunek.FormattingEnabled = true;
        listBoxGatunek.ItemHeight = 15;
        listBoxGatunek.Items.AddRange(new object[] { "Pies", "Kot", "Świnka morska" });
        listBoxGatunek.Location = new Point(20, 115);
        listBoxGatunek.Name = "listBoxGatunek";
        listBoxGatunek.Size = new Size(360, 49);
        listBoxGatunek.TabIndex = 3;
        listBoxGatunek.SelectedIndexChanged += listBoxGatunek_SelectedIndexChanged;
        //
        // labelWiek
        //
        labelWiek.AutoSize = true;
        labelWiek.Location = new Point(20, 182);
        labelWiek.Name = "labelWiek";
        labelWiek.Size = new Size(67, 15);
        labelWiek.TabIndex = 4;
        labelWiek.Text = "Ile ma lat?";
        //
        // labelWartoscWieku
        //
        labelWartoscWieku.AutoSize = true;
        labelWartoscWieku.Location = new Point(95, 182);
        labelWartoscWieku.Name = "labelWartoscWieku";
        labelWartoscWieku.Size = new Size(13, 15);
        labelWartoscWieku.TabIndex = 5;
        labelWartoscWieku.Text = "0";
        //
        // trackBarWiek
        //
        trackBarWiek.Location = new Point(120, 175);
        trackBarWiek.Maximum = 20;
        trackBarWiek.Name = "trackBarWiek";
        trackBarWiek.Size = new Size(260, 45);
        trackBarWiek.TabIndex = 6;
        trackBarWiek.ValueChanged += trackBarWiek_ValueChanged;
        //
        // textBoxCelWizyty
        //
        textBoxCelWizyty.Location = new Point(20, 225);
        textBoxCelWizyty.Name = "textBoxCelWizyty";
        textBoxCelWizyty.PlaceholderText = "Cel wizyty";
        textBoxCelWizyty.Size = new Size(360, 23);
        textBoxCelWizyty.TabIndex = 7;
        //
        // labelCzas
        //
        labelCzas.AutoSize = true;
        labelCzas.Location = new Point(20, 265);
        labelCzas.Name = "labelCzas";
        labelCzas.Size = new Size(72, 15);
        labelCzas.TabIndex = 8;
        labelCzas.Text = "Czas wizyty";
        //
        // dateTimePickerCzas
        //
        dateTimePickerCzas.CustomFormat = "HH:mm";
        dateTimePickerCzas.Format = DateTimePickerFormat.Custom;
        dateTimePickerCzas.Location = new Point(120, 261);
        dateTimePickerCzas.Name = "dateTimePickerCzas";
        dateTimePickerCzas.ShowUpDown = true;
        dateTimePickerCzas.Size = new Size(80, 23);
        dateTimePickerCzas.TabIndex = 9;
        dateTimePickerCzas.Value = new DateTime(2026, 1, 1, 16, 0, 0, 0);
        //
        // buttonOK
        //
        buttonOK.BackColor = Color.SteelBlue;
        buttonOK.ForeColor = Color.White;
        buttonOK.Location = new Point(20, 305);
        buttonOK.Name = "buttonOK";
        buttonOK.Size = new Size(360, 32);
        buttonOK.TabIndex = 10;
        buttonOK.Text = "OK";
        buttonOK.UseVisualStyleBackColor = false;
        buttonOK.Click += buttonOK_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 355);
        Controls.Add(labelTytul);
        Controls.Add(textBoxWlasciciel);
        Controls.Add(labelGatunek);
        Controls.Add(listBoxGatunek);
        Controls.Add(labelWiek);
        Controls.Add(labelWartoscWieku);
        Controls.Add(trackBarWiek);
        Controls.Add(textBoxCelWizyty);
        Controls.Add(labelCzas);
        Controls.Add(dateTimePickerCzas);
        Controls.Add(buttonOK);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Wizyta u weterynarza. Wykonał: 00000000000";
        ((System.ComponentModel.ISupportInitialize)trackBarWiek).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelTytul;
    private TextBox textBoxWlasciciel;
    private Label labelGatunek;
    private ListBox listBoxGatunek;
    private Label labelWiek;
    private Label labelWartoscWieku;
    private TrackBar trackBarWiek;
    private TextBox textBoxCelWizyty;
    private Label labelCzas;
    private DateTimePicker dateTimePickerCzas;
    private Button buttonOK;
}
