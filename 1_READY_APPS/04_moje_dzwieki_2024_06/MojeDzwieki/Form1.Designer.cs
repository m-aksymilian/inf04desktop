namespace MojeDzwieki;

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
        buttonPoprzedni = new Button();
        pictureBoxPlyta = new PictureBox();
        labelWykonawca = new Label();
        labelTytul = new Label();
        labelLiczbaUtworow = new Label();
        labelRok = new Label();
        labelLiczbaPobran = new Label();
        buttonPobierz = new Button();
        buttonNastepny = new Button();
        ((System.ComponentModel.ISupportInitialize)pictureBoxPlyta).BeginInit();
        SuspendLayout();
        //
        // buttonPoprzedni
        //
        buttonPoprzedni.FlatAppearance.BorderSize = 0;
        buttonPoprzedni.FlatStyle = FlatStyle.Flat;
        buttonPoprzedni.Image = Properties.Resources.obraz3;
        buttonPoprzedni.Location = new Point(12, 140);
        buttonPoprzedni.Name = "buttonPoprzedni";
        buttonPoprzedni.Size = new Size(100, 76);
        buttonPoprzedni.TabIndex = 0;
        buttonPoprzedni.UseVisualStyleBackColor = true;
        buttonPoprzedni.Click += buttonPoprzedni_Click;
        //
        // pictureBoxPlyta
        //
        pictureBoxPlyta.Image = Properties.Resources.obraz;
        pictureBoxPlyta.Location = new Point(125, 78);
        pictureBoxPlyta.Name = "pictureBoxPlyta";
        pictureBoxPlyta.Size = new Size(200, 200);
        pictureBoxPlyta.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxPlyta.TabIndex = 1;
        pictureBoxPlyta.TabStop = false;
        //
        // labelWykonawca
        //
        labelWykonawca.AutoSize = true;
        labelWykonawca.Font = new Font("Segoe UI", 50F);
        labelWykonawca.ForeColor = Color.White;
        labelWykonawca.Location = new Point(340, 10);
        labelWykonawca.Name = "labelWykonawca";
        labelWykonawca.Size = new Size(300, 89);
        labelWykonawca.TabIndex = 2;
        labelWykonawca.Text = "Wykonawca";
        //
        // labelTytul
        //
        labelTytul.AutoSize = true;
        labelTytul.Font = new Font("Segoe UI", 30F, FontStyle.Italic);
        labelTytul.ForeColor = Color.FromArgb(97, 217, 24);
        labelTytul.Location = new Point(345, 105);
        labelTytul.Name = "labelTytul";
        labelTytul.Size = new Size(200, 54);
        labelTytul.TabIndex = 3;
        labelTytul.Text = "Tytuł";
        //
        // labelLiczbaUtworow
        //
        labelLiczbaUtworow.AutoSize = true;
        labelLiczbaUtworow.Font = new Font("Segoe UI", 20F);
        labelLiczbaUtworow.ForeColor = Color.White;
        labelLiczbaUtworow.Location = new Point(350, 170);
        labelLiczbaUtworow.Name = "labelLiczbaUtworow";
        labelLiczbaUtworow.Size = new Size(150, 37);
        labelLiczbaUtworow.TabIndex = 4;
        labelLiczbaUtworow.Text = "0 utworów";
        //
        // labelRok
        //
        labelRok.AutoSize = true;
        labelRok.Font = new Font("Segoe UI", 20F);
        labelRok.ForeColor = Color.White;
        labelRok.Location = new Point(350, 210);
        labelRok.Name = "labelRok";
        labelRok.Size = new Size(150, 37);
        labelRok.TabIndex = 5;
        labelRok.Text = "Rok wydania:";
        //
        // labelLiczbaPobran
        //
        labelLiczbaPobran.AutoSize = true;
        labelLiczbaPobran.Font = new Font("Segoe UI", 20F);
        labelLiczbaPobran.ForeColor = Color.FromArgb(97, 217, 24);
        labelLiczbaPobran.Location = new Point(350, 250);
        labelLiczbaPobran.Name = "labelLiczbaPobran";
        labelLiczbaPobran.Size = new Size(150, 37);
        labelLiczbaPobran.TabIndex = 6;
        labelLiczbaPobran.Text = "Pobrań:";
        //
        // buttonPobierz
        //
        buttonPobierz.BackColor = Color.FromArgb(97, 217, 24);
        buttonPobierz.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        buttonPobierz.Location = new Point(350, 300);
        buttonPobierz.Name = "buttonPobierz";
        buttonPobierz.Size = new Size(200, 55);
        buttonPobierz.TabIndex = 7;
        buttonPobierz.Text = "Pobierz";
        buttonPobierz.UseVisualStyleBackColor = false;
        buttonPobierz.Click += buttonPobierz_Click;
        //
        // buttonNastepny
        //
        buttonNastepny.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        buttonNastepny.FlatAppearance.BorderSize = 0;
        buttonNastepny.FlatStyle = FlatStyle.Flat;
        buttonNastepny.Image = Properties.Resources.obraz2;
        buttonNastepny.Location = new Point(1068, 140);
        buttonNastepny.Name = "buttonNastepny";
        buttonNastepny.Size = new Size(100, 76);
        buttonNastepny.TabIndex = 8;
        buttonNastepny.UseVisualStyleBackColor = true;
        buttonNastepny.Click += buttonNastepny_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.SeaGreen;
        ClientSize = new Size(1180, 370);
        Controls.Add(buttonPoprzedni);
        Controls.Add(pictureBoxPlyta);
        Controls.Add(labelWykonawca);
        Controls.Add(labelTytul);
        Controls.Add(labelLiczbaUtworow);
        Controls.Add(labelRok);
        Controls.Add(labelLiczbaPobran);
        Controls.Add(buttonPobierz);
        Controls.Add(buttonNastepny);
        Name = "Form1";
        Text = "MojeDźwięki, Wykonał: 00000000000";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)pictureBoxPlyta).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button buttonPoprzedni;
    private PictureBox pictureBoxPlyta;
    private Label labelWykonawca;
    private Label labelTytul;
    private Label labelLiczbaUtworow;
    private Label labelRok;
    private Label labelLiczbaPobran;
    private Button buttonPobierz;
    private Button buttonNastepny;
}
