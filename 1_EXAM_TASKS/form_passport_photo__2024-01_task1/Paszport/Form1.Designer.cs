namespace Paszport;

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
        labelNumer = new Label();
        textBoxNumer = new TextBox();
        labelImie = new Label();
        textBoxImie = new TextBox();
        labelNazwisko = new Label();
        textBoxNazwisko = new TextBox();
        groupBoxKolorOczu = new GroupBox();
        radioButtonNiebieskie = new RadioButton();
        radioButtonZielone = new RadioButton();
        radioButtonPiwne = new RadioButton();
        buttonOK = new Button();
        pictureBoxZdjecie = new PictureBox();
        pictureBoxOdcisk = new PictureBox();
        groupBoxKolorOczu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxZdjecie).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxOdcisk).BeginInit();
        SuspendLayout();
        //
        // labelNumer
        //
        labelNumer.AutoSize = true;
        labelNumer.Location = new Point(15, 18);
        labelNumer.Name = "labelNumer";
        labelNumer.Size = new Size(44, 15);
        labelNumer.TabIndex = 0;
        labelNumer.Text = "Numer";
        //
        // textBoxNumer
        //
        textBoxNumer.BackColor = Color.Azure;
        textBoxNumer.Location = new Point(90, 15);
        textBoxNumer.Name = "textBoxNumer";
        textBoxNumer.Size = new Size(160, 23);
        textBoxNumer.TabIndex = 1;
        textBoxNumer.Leave += textBoxNumer_Leave;
        //
        // labelImie
        //
        labelImie.AutoSize = true;
        labelImie.Location = new Point(15, 53);
        labelImie.Name = "labelImie";
        labelImie.Size = new Size(30, 15);
        labelImie.TabIndex = 2;
        labelImie.Text = "Imię";
        //
        // textBoxImie
        //
        textBoxImie.BackColor = Color.Azure;
        textBoxImie.Location = new Point(90, 50);
        textBoxImie.Name = "textBoxImie";
        textBoxImie.Size = new Size(160, 23);
        textBoxImie.TabIndex = 3;
        //
        // labelNazwisko
        //
        labelNazwisko.AutoSize = true;
        labelNazwisko.Location = new Point(15, 88);
        labelNazwisko.Name = "labelNazwisko";
        labelNazwisko.Size = new Size(57, 15);
        labelNazwisko.TabIndex = 4;
        labelNazwisko.Text = "Nazwisko";
        //
        // textBoxNazwisko
        //
        textBoxNazwisko.BackColor = Color.Azure;
        textBoxNazwisko.Location = new Point(90, 85);
        textBoxNazwisko.Name = "textBoxNazwisko";
        textBoxNazwisko.Size = new Size(160, 23);
        textBoxNazwisko.TabIndex = 5;
        //
        // groupBoxKolorOczu
        //
        groupBoxKolorOczu.Controls.Add(radioButtonNiebieskie);
        groupBoxKolorOczu.Controls.Add(radioButtonZielone);
        groupBoxKolorOczu.Controls.Add(radioButtonPiwne);
        groupBoxKolorOczu.Location = new Point(15, 120);
        groupBoxKolorOczu.Name = "groupBoxKolorOczu";
        groupBoxKolorOczu.Size = new Size(235, 105);
        groupBoxKolorOczu.TabIndex = 6;
        groupBoxKolorOczu.TabStop = false;
        groupBoxKolorOczu.Text = "Kolor oczu";
        //
        // radioButtonNiebieskie
        //
        radioButtonNiebieskie.AutoSize = true;
        radioButtonNiebieskie.Checked = true;
        radioButtonNiebieskie.Location = new Point(15, 22);
        radioButtonNiebieskie.Name = "radioButtonNiebieskie";
        radioButtonNiebieskie.Size = new Size(79, 19);
        radioButtonNiebieskie.TabIndex = 0;
        radioButtonNiebieskie.TabStop = true;
        radioButtonNiebieskie.Text = "niebieskie";
        radioButtonNiebieskie.UseVisualStyleBackColor = true;
        //
        // radioButtonZielone
        //
        radioButtonZielone.AutoSize = true;
        radioButtonZielone.Location = new Point(15, 47);
        radioButtonZielone.Name = "radioButtonZielone";
        radioButtonZielone.Size = new Size(64, 19);
        radioButtonZielone.TabIndex = 1;
        radioButtonZielone.Text = "zielone";
        radioButtonZielone.UseVisualStyleBackColor = true;
        //
        // radioButtonPiwne
        //
        radioButtonPiwne.AutoSize = true;
        radioButtonPiwne.Location = new Point(15, 72);
        radioButtonPiwne.Name = "radioButtonPiwne";
        radioButtonPiwne.Size = new Size(57, 19);
        radioButtonPiwne.TabIndex = 2;
        radioButtonPiwne.Text = "piwne";
        radioButtonPiwne.UseVisualStyleBackColor = true;
        //
        // buttonOK
        //
        buttonOK.BackColor = Color.Azure;
        buttonOK.Location = new Point(15, 235);
        buttonOK.Name = "buttonOK";
        buttonOK.Size = new Size(235, 30);
        buttonOK.TabIndex = 7;
        buttonOK.Text = "OK";
        buttonOK.UseVisualStyleBackColor = false;
        buttonOK.Click += buttonOK_Click;
        //
        // pictureBoxZdjecie
        //
        pictureBoxZdjecie.Location = new Point(270, 15);
        pictureBoxZdjecie.Name = "pictureBoxZdjecie";
        pictureBoxZdjecie.Size = new Size(156, 180);
        pictureBoxZdjecie.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxZdjecie.TabIndex = 8;
        pictureBoxZdjecie.TabStop = false;
        //
        // pictureBoxOdcisk
        //
        pictureBoxOdcisk.Location = new Point(440, 15);
        pictureBoxOdcisk.Name = "pictureBoxOdcisk";
        pictureBoxOdcisk.Size = new Size(120, 180);
        pictureBoxOdcisk.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxOdcisk.TabIndex = 9;
        pictureBoxOdcisk.TabStop = false;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.CadetBlue;
        ClientSize = new Size(576, 280);
        Controls.Add(labelNumer);
        Controls.Add(textBoxNumer);
        Controls.Add(labelImie);
        Controls.Add(textBoxImie);
        Controls.Add(labelNazwisko);
        Controls.Add(textBoxNazwisko);
        Controls.Add(groupBoxKolorOczu);
        Controls.Add(buttonOK);
        Controls.Add(pictureBoxZdjecie);
        Controls.Add(pictureBoxOdcisk);
        Name = "Form1";
        Text = "Wprowadzenie danych do paszportu. Wykonał: 00000000000";
        groupBoxKolorOczu.ResumeLayout(false);
        groupBoxKolorOczu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBoxZdjecie).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxOdcisk).EndInit();
        Load += Form1_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelNumer;
    private TextBox textBoxNumer;
    private Label labelImie;
    private TextBox textBoxImie;
    private Label labelNazwisko;
    private TextBox textBoxNazwisko;
    private GroupBox groupBoxKolorOczu;
    private RadioButton radioButtonNiebieskie;
    private RadioButton radioButtonZielone;
    private RadioButton radioButtonPiwne;
    private Button buttonOK;
    private PictureBox pictureBoxZdjecie;
    private PictureBox pictureBoxOdcisk;
}
