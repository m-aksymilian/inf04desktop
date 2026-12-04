namespace Notatki;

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
        listBoxNotatki = new ListBox();
        labelDodanie = new Label();
        labelTytulNotatki = new Label();
        textBoxTytul = new TextBox();
        labelTrescNotatki = new Label();
        textBoxTresc = new TextBox();
        buttonDodaj = new Button();
        SuspendLayout();
        //
        // labelTytul
        //
        labelTytul.AutoSize = true;
        labelTytul.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        labelTytul.ForeColor = Color.RoyalBlue;
        labelTytul.Location = new Point(20, 15);
        labelTytul.Name = "labelTytul";
        labelTytul.Size = new Size(110, 32);
        labelTytul.TabIndex = 0;
        labelTytul.Text = "Notatki";
        //
        // listBoxNotatki
        //
        listBoxNotatki.FormattingEnabled = true;
        listBoxNotatki.ItemHeight = 15;
        listBoxNotatki.Location = new Point(20, 60);
        listBoxNotatki.Name = "listBoxNotatki";
        listBoxNotatki.Size = new Size(360, 124);
        listBoxNotatki.TabIndex = 1;
        //
        // labelDodanie
        //
        labelDodanie.AutoSize = true;
        labelDodanie.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        labelDodanie.ForeColor = Color.RoyalBlue;
        labelDodanie.Location = new Point(20, 200);
        labelDodanie.Name = "labelDodanie";
        labelDodanie.Size = new Size(140, 21);
        labelDodanie.TabIndex = 2;
        labelDodanie.Text = "Dodanie notatki";
        //
        // labelTytulNotatki
        //
        labelTytulNotatki.AutoSize = true;
        labelTytulNotatki.Location = new Point(20, 235);
        labelTytulNotatki.Name = "labelTytulNotatki";
        labelTytulNotatki.Size = new Size(83, 15);
        labelTytulNotatki.TabIndex = 3;
        labelTytulNotatki.Text = "Tytuł notatki:";
        //
        // textBoxTytul
        //
        textBoxTytul.Location = new Point(120, 232);
        textBoxTytul.Name = "textBoxTytul";
        textBoxTytul.Size = new Size(260, 23);
        textBoxTytul.TabIndex = 4;
        //
        // labelTrescNotatki
        //
        labelTrescNotatki.AutoSize = true;
        labelTrescNotatki.Location = new Point(20, 270);
        labelTrescNotatki.Name = "labelTrescNotatki";
        labelTrescNotatki.Size = new Size(85, 15);
        labelTrescNotatki.TabIndex = 5;
        labelTrescNotatki.Text = "Treść notatki:";
        //
        // textBoxTresc
        //
        textBoxTresc.Location = new Point(120, 267);
        textBoxTresc.Name = "textBoxTresc";
        textBoxTresc.Size = new Size(260, 23);
        textBoxTresc.TabIndex = 6;
        //
        // buttonDodaj
        //
        buttonDodaj.BackColor = Color.WhiteSmoke;
        buttonDodaj.ForeColor = Color.RoyalBlue;
        buttonDodaj.Location = new Point(120, 305);
        buttonDodaj.Name = "buttonDodaj";
        buttonDodaj.Size = new Size(100, 30);
        buttonDodaj.TabIndex = 7;
        buttonDodaj.Text = "DODAJ";
        buttonDodaj.UseVisualStyleBackColor = false;
        buttonDodaj.Click += buttonDodaj_Click;
        //
        // Form1
        //
        AcceptButton = buttonDodaj;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 355);
        Controls.Add(labelTytul);
        Controls.Add(listBoxNotatki);
        Controls.Add(labelDodanie);
        Controls.Add(labelTytulNotatki);
        Controls.Add(textBoxTytul);
        Controls.Add(labelTrescNotatki);
        Controls.Add(textBoxTresc);
        Controls.Add(buttonDodaj);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Notatki. Wykonał: 00000000000";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelTytul;
    private ListBox listBoxNotatki;
    private Label labelDodanie;
    private Label labelTytulNotatki;
    private TextBox textBoxTytul;
    private Label labelTrescNotatki;
    private TextBox textBoxTresc;
    private Button buttonDodaj;
}
