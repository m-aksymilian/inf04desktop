namespace DodajPracownika;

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
        groupBoxDane = new GroupBox();
        labelImie = new Label();
        textBoxImie = new TextBox();
        labelNazwisko = new Label();
        textBoxNazwisko = new TextBox();
        labelStanowisko = new Label();
        comboBoxStanowisko = new ComboBox();
        groupBoxHaslo = new GroupBox();
        labelIleZnakow = new Label();
        textBoxIleZnakow = new TextBox();
        checkBoxMaleWielkie = new CheckBox();
        checkBoxCyfry = new CheckBox();
        checkBoxZnakiSpecjalne = new CheckBox();
        buttonGenerujHaslo = new Button();
        buttonZatwierdz = new Button();
        groupBoxDane.SuspendLayout();
        groupBoxHaslo.SuspendLayout();
        SuspendLayout();
        //
        // groupBoxDane
        //
        groupBoxDane.Controls.Add(labelImie);
        groupBoxDane.Controls.Add(textBoxImie);
        groupBoxDane.Controls.Add(labelNazwisko);
        groupBoxDane.Controls.Add(textBoxNazwisko);
        groupBoxDane.Controls.Add(labelStanowisko);
        groupBoxDane.Controls.Add(comboBoxStanowisko);
        groupBoxDane.Location = new Point(12, 12);
        groupBoxDane.Name = "groupBoxDane";
        groupBoxDane.Size = new Size(300, 175);
        groupBoxDane.TabIndex = 0;
        groupBoxDane.TabStop = false;
        groupBoxDane.Text = "Dane Pracownika";
        //
        // labelImie
        //
        labelImie.AutoSize = true;
        labelImie.Location = new Point(15, 32);
        labelImie.Name = "labelImie";
        labelImie.Size = new Size(30, 15);
        labelImie.TabIndex = 0;
        labelImie.Text = "Imię";
        //
        // textBoxImie
        //
        textBoxImie.Location = new Point(110, 29);
        textBoxImie.Name = "textBoxImie";
        textBoxImie.Size = new Size(175, 23);
        textBoxImie.TabIndex = 1;
        //
        // labelNazwisko
        //
        labelNazwisko.AutoSize = true;
        labelNazwisko.Location = new Point(15, 72);
        labelNazwisko.Name = "labelNazwisko";
        labelNazwisko.Size = new Size(57, 15);
        labelNazwisko.TabIndex = 2;
        labelNazwisko.Text = "Nazwisko";
        //
        // textBoxNazwisko
        //
        textBoxNazwisko.Location = new Point(110, 69);
        textBoxNazwisko.Name = "textBoxNazwisko";
        textBoxNazwisko.Size = new Size(175, 23);
        textBoxNazwisko.TabIndex = 3;
        //
        // labelStanowisko
        //
        labelStanowisko.AutoSize = true;
        labelStanowisko.Location = new Point(15, 112);
        labelStanowisko.Name = "labelStanowisko";
        labelStanowisko.Size = new Size(67, 15);
        labelStanowisko.TabIndex = 4;
        labelStanowisko.Text = "Stanowisko";
        //
        // comboBoxStanowisko
        //
        comboBoxStanowisko.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxStanowisko.FormattingEnabled = true;
        comboBoxStanowisko.Items.AddRange(new object[] { "Kierownik", "Starszy programista", "Młodszy programista", "Tester" });
        comboBoxStanowisko.Location = new Point(110, 109);
        comboBoxStanowisko.Name = "comboBoxStanowisko";
        comboBoxStanowisko.Size = new Size(175, 23);
        comboBoxStanowisko.TabIndex = 5;
        //
        // groupBoxHaslo
        //
        groupBoxHaslo.Controls.Add(labelIleZnakow);
        groupBoxHaslo.Controls.Add(textBoxIleZnakow);
        groupBoxHaslo.Controls.Add(checkBoxMaleWielkie);
        groupBoxHaslo.Controls.Add(checkBoxCyfry);
        groupBoxHaslo.Controls.Add(checkBoxZnakiSpecjalne);
        groupBoxHaslo.Controls.Add(buttonGenerujHaslo);
        groupBoxHaslo.Location = new Point(330, 12);
        groupBoxHaslo.Name = "groupBoxHaslo";
        groupBoxHaslo.Size = new Size(300, 175);
        groupBoxHaslo.TabIndex = 1;
        groupBoxHaslo.TabStop = false;
        groupBoxHaslo.Text = "Generowanie hasła";
        //
        // labelIleZnakow
        //
        labelIleZnakow.AutoSize = true;
        labelIleZnakow.Location = new Point(15, 32);
        labelIleZnakow.Name = "labelIleZnakow";
        labelIleZnakow.Size = new Size(68, 15);
        labelIleZnakow.TabIndex = 0;
        labelIleZnakow.Text = "Ile znaków?";
        //
        // textBoxIleZnakow
        //
        textBoxIleZnakow.Location = new Point(110, 29);
        textBoxIleZnakow.Name = "textBoxIleZnakow";
        textBoxIleZnakow.Size = new Size(80, 23);
        textBoxIleZnakow.TabIndex = 1;
        //
        // checkBoxMaleWielkie
        //
        checkBoxMaleWielkie.AutoSize = true;
        checkBoxMaleWielkie.Checked = true;
        checkBoxMaleWielkie.CheckState = CheckState.Checked;
        checkBoxMaleWielkie.Location = new Point(15, 62);
        checkBoxMaleWielkie.Name = "checkBoxMaleWielkie";
        checkBoxMaleWielkie.Size = new Size(141, 19);
        checkBoxMaleWielkie.TabIndex = 2;
        checkBoxMaleWielkie.Text = "Małe i wielkie litery";
        checkBoxMaleWielkie.UseVisualStyleBackColor = true;
        //
        // checkBoxCyfry
        //
        checkBoxCyfry.AutoSize = true;
        checkBoxCyfry.Location = new Point(15, 87);
        checkBoxCyfry.Name = "checkBoxCyfry";
        checkBoxCyfry.Size = new Size(54, 19);
        checkBoxCyfry.TabIndex = 3;
        checkBoxCyfry.Text = "Cyfry";
        checkBoxCyfry.UseVisualStyleBackColor = true;
        //
        // checkBoxZnakiSpecjalne
        //
        checkBoxZnakiSpecjalne.AutoSize = true;
        checkBoxZnakiSpecjalne.Location = new Point(15, 112);
        checkBoxZnakiSpecjalne.Name = "checkBoxZnakiSpecjalne";
        checkBoxZnakiSpecjalne.Size = new Size(107, 19);
        checkBoxZnakiSpecjalne.TabIndex = 4;
        checkBoxZnakiSpecjalne.Text = "Znaki specjalne";
        checkBoxZnakiSpecjalne.UseVisualStyleBackColor = true;
        //
        // buttonGenerujHaslo
        //
        buttonGenerujHaslo.BackColor = Color.SteelBlue;
        buttonGenerujHaslo.ForeColor = Color.White;
        buttonGenerujHaslo.Location = new Point(15, 138);
        buttonGenerujHaslo.Name = "buttonGenerujHaslo";
        buttonGenerujHaslo.Size = new Size(130, 28);
        buttonGenerujHaslo.TabIndex = 5;
        buttonGenerujHaslo.Text = "Generuj hasło";
        buttonGenerujHaslo.UseVisualStyleBackColor = false;
        buttonGenerujHaslo.Click += buttonGenerujHaslo_Click;
        //
        // buttonZatwierdz
        //
        buttonZatwierdz.BackColor = Color.SteelBlue;
        buttonZatwierdz.ForeColor = Color.White;
        buttonZatwierdz.Location = new Point(12, 200);
        buttonZatwierdz.Name = "buttonZatwierdz";
        buttonZatwierdz.Size = new Size(618, 34);
        buttonZatwierdz.TabIndex = 2;
        buttonZatwierdz.Text = "Zatwierdź";
        buttonZatwierdz.UseVisualStyleBackColor = false;
        buttonZatwierdz.Click += buttonZatwierdz_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.LightSteelBlue;
        ClientSize = new Size(642, 246);
        Controls.Add(groupBoxDane);
        Controls.Add(groupBoxHaslo);
        Controls.Add(buttonZatwierdz);
        Name = "Form1";
        Text = "Dodaj pracownika 00000000000";
        groupBoxDane.ResumeLayout(false);
        groupBoxDane.PerformLayout();
        groupBoxHaslo.ResumeLayout(false);
        groupBoxHaslo.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox groupBoxDane;
    private Label labelImie;
    private TextBox textBoxImie;
    private Label labelNazwisko;
    private TextBox textBoxNazwisko;
    private Label labelStanowisko;
    private ComboBox comboBoxStanowisko;
    private GroupBox groupBoxHaslo;
    private Label labelIleZnakow;
    private TextBox textBoxIleZnakow;
    private CheckBox checkBoxMaleWielkie;
    private CheckBox checkBoxCyfry;
    private CheckBox checkBoxZnakiSpecjalne;
    private Button buttonGenerujHaslo;
    private Button buttonZatwierdz;
}
