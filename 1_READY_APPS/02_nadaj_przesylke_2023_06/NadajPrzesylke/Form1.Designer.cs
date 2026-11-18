namespace NadajPrzesylke;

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
        groupBoxRodzaj = new GroupBox();
        radioButtonPocztowka = new RadioButton();
        radioButtonList = new RadioButton();
        radioButtonPaczka = new RadioButton();
        buttonSprawdzCene = new Button();
        pictureBoxPrzesylka = new PictureBox();
        labelCena = new Label();
        groupBoxAdres = new GroupBox();
        labelUlica = new Label();
        textBoxUlica = new TextBox();
        labelKodPocztowy = new Label();
        textBoxKodPocztowy = new TextBox();
        labelMiasto = new Label();
        textBoxMiasto = new TextBox();
        buttonZatwierdz = new Button();
        groupBoxRodzaj.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxPrzesylka).BeginInit();
        groupBoxAdres.SuspendLayout();
        SuspendLayout();
        //
        // groupBoxRodzaj
        //
        groupBoxRodzaj.Controls.Add(radioButtonPocztowka);
        groupBoxRodzaj.Controls.Add(radioButtonList);
        groupBoxRodzaj.Controls.Add(radioButtonPaczka);
        groupBoxRodzaj.Location = new Point(12, 12);
        groupBoxRodzaj.Name = "groupBoxRodzaj";
        groupBoxRodzaj.Size = new Size(200, 110);
        groupBoxRodzaj.TabIndex = 0;
        groupBoxRodzaj.TabStop = false;
        groupBoxRodzaj.Text = "Rodzaj przesyłki";
        //
        // radioButtonPocztowka
        //
        radioButtonPocztowka.AutoSize = true;
        radioButtonPocztowka.Checked = true;
        radioButtonPocztowka.Location = new Point(15, 25);
        radioButtonPocztowka.Name = "radioButtonPocztowka";
        radioButtonPocztowka.Size = new Size(79, 19);
        radioButtonPocztowka.TabIndex = 0;
        radioButtonPocztowka.TabStop = true;
        radioButtonPocztowka.Text = "Pocztówka";
        radioButtonPocztowka.UseVisualStyleBackColor = true;
        //
        // radioButtonList
        //
        radioButtonList.AutoSize = true;
        radioButtonList.Location = new Point(15, 50);
        radioButtonList.Name = "radioButtonList";
        radioButtonList.Size = new Size(43, 19);
        radioButtonList.TabIndex = 1;
        radioButtonList.Text = "List";
        radioButtonList.UseVisualStyleBackColor = true;
        //
        // radioButtonPaczka
        //
        radioButtonPaczka.AutoSize = true;
        radioButtonPaczka.Location = new Point(15, 75);
        radioButtonPaczka.Name = "radioButtonPaczka";
        radioButtonPaczka.Size = new Size(60, 19);
        radioButtonPaczka.TabIndex = 2;
        radioButtonPaczka.Text = "Paczka";
        radioButtonPaczka.UseVisualStyleBackColor = true;
        //
        // buttonSprawdzCene
        //
        buttonSprawdzCene.Location = new Point(12, 132);
        buttonSprawdzCene.Name = "buttonSprawdzCene";
        buttonSprawdzCene.Size = new Size(200, 30);
        buttonSprawdzCene.TabIndex = 1;
        buttonSprawdzCene.Text = "Sprawdź Cenę";
        buttonSprawdzCene.UseVisualStyleBackColor = true;
        buttonSprawdzCene.Click += buttonSprawdzCene_Click;
        //
        // pictureBoxPrzesylka
        //
        pictureBoxPrzesylka.Image = Properties.Resources.pocztowka;
        pictureBoxPrzesylka.Location = new Point(12, 172);
        pictureBoxPrzesylka.Name = "pictureBoxPrzesylka";
        pictureBoxPrzesylka.Size = new Size(200, 126);
        pictureBoxPrzesylka.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxPrzesylka.TabIndex = 2;
        pictureBoxPrzesylka.TabStop = false;
        //
        // labelCena
        //
        labelCena.AutoSize = true;
        labelCena.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        labelCena.Location = new Point(12, 305);
        labelCena.Name = "labelCena";
        labelCena.Size = new Size(64, 25);
        labelCena.TabIndex = 3;
        labelCena.Text = "Cena: ";
        //
        // groupBoxAdres
        //
        groupBoxAdres.Controls.Add(labelUlica);
        groupBoxAdres.Controls.Add(textBoxUlica);
        groupBoxAdres.Controls.Add(labelKodPocztowy);
        groupBoxAdres.Controls.Add(textBoxKodPocztowy);
        groupBoxAdres.Controls.Add(labelMiasto);
        groupBoxAdres.Controls.Add(textBoxMiasto);
        groupBoxAdres.Location = new Point(230, 12);
        groupBoxAdres.Name = "groupBoxAdres";
        groupBoxAdres.Size = new Size(240, 190);
        groupBoxAdres.TabIndex = 4;
        groupBoxAdres.TabStop = false;
        groupBoxAdres.Text = "Dane adresowe";
        //
        // labelUlica
        //
        labelUlica.AutoSize = true;
        labelUlica.Location = new Point(15, 25);
        labelUlica.Name = "labelUlica";
        labelUlica.Size = new Size(97, 15);
        labelUlica.TabIndex = 0;
        labelUlica.Text = "Ulica z numerem";
        //
        // textBoxUlica
        //
        textBoxUlica.Location = new Point(15, 43);
        textBoxUlica.Name = "textBoxUlica";
        textBoxUlica.Size = new Size(210, 23);
        textBoxUlica.TabIndex = 1;
        //
        // labelKodPocztowy
        //
        labelKodPocztowy.AutoSize = true;
        labelKodPocztowy.Location = new Point(15, 75);
        labelKodPocztowy.Name = "labelKodPocztowy";
        labelKodPocztowy.Size = new Size(80, 15);
        labelKodPocztowy.TabIndex = 2;
        labelKodPocztowy.Text = "Kod pocztowy";
        //
        // textBoxKodPocztowy
        //
        textBoxKodPocztowy.Location = new Point(15, 93);
        textBoxKodPocztowy.Name = "textBoxKodPocztowy";
        textBoxKodPocztowy.Size = new Size(210, 23);
        textBoxKodPocztowy.TabIndex = 3;
        //
        // labelMiasto
        //
        labelMiasto.AutoSize = true;
        labelMiasto.Location = new Point(15, 125);
        labelMiasto.Name = "labelMiasto";
        labelMiasto.Size = new Size(43, 15);
        labelMiasto.TabIndex = 4;
        labelMiasto.Text = "Miasto";
        //
        // textBoxMiasto
        //
        textBoxMiasto.Location = new Point(15, 143);
        textBoxMiasto.Name = "textBoxMiasto";
        textBoxMiasto.Size = new Size(210, 23);
        textBoxMiasto.TabIndex = 5;
        //
        // buttonZatwierdz
        //
        buttonZatwierdz.Location = new Point(230, 212);
        buttonZatwierdz.Name = "buttonZatwierdz";
        buttonZatwierdz.Size = new Size(240, 30);
        buttonZatwierdz.TabIndex = 5;
        buttonZatwierdz.Text = "Zatwierdź";
        buttonZatwierdz.UseVisualStyleBackColor = true;
        buttonZatwierdz.Click += buttonZatwierdz_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(484, 342);
        Controls.Add(groupBoxRodzaj);
        Controls.Add(buttonSprawdzCene);
        Controls.Add(pictureBoxPrzesylka);
        Controls.Add(labelCena);
        Controls.Add(groupBoxAdres);
        Controls.Add(buttonZatwierdz);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "Form1";
        Text = "Nadaj Przesyłkę 00000000000";
        groupBoxRodzaj.ResumeLayout(false);
        groupBoxRodzaj.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxPrzesylka).EndInit();
        groupBoxAdres.ResumeLayout(false);
        groupBoxAdres.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox groupBoxRodzaj;
    private RadioButton radioButtonPocztowka;
    private RadioButton radioButtonList;
    private RadioButton radioButtonPaczka;
    private Button buttonSprawdzCene;
    private PictureBox pictureBoxPrzesylka;
    private Label labelCena;
    private GroupBox groupBoxAdres;
    private Label labelUlica;
    private TextBox textBoxUlica;
    private Label labelKodPocztowy;
    private TextBox textBoxKodPocztowy;
    private Label labelMiasto;
    private TextBox textBoxMiasto;
    private Button buttonZatwierdz;
}
