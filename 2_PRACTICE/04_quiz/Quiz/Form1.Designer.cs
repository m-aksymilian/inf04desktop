namespace Quiz;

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
        pictureBoxObraz = new PictureBox();
        labelPytanie = new Label();
        groupBoxOdpowiedzi = new GroupBox();
        radioButtonOdpowiedz1 = new RadioButton();
        radioButtonOdpowiedz2 = new RadioButton();
        radioButtonOdpowiedz3 = new RadioButton();
        buttonDalej = new Button();
        labelPunkty = new Label();
        ((System.ComponentModel.ISupportInitialize)pictureBoxObraz).BeginInit();
        groupBoxOdpowiedzi.SuspendLayout();
        SuspendLayout();
        //
        // pictureBoxObraz
        //
        pictureBoxObraz.Location = new Point(20, 20);
        pictureBoxObraz.Name = "pictureBoxObraz";
        pictureBoxObraz.Size = new Size(400, 220);
        pictureBoxObraz.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxObraz.TabIndex = 0;
        pictureBoxObraz.TabStop = false;
        //
        // labelPytanie
        //
        labelPytanie.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        labelPytanie.ForeColor = Color.White;
        labelPytanie.Location = new Point(20, 250);
        labelPytanie.Name = "labelPytanie";
        labelPytanie.Size = new Size(400, 30);
        labelPytanie.TabIndex = 1;
        labelPytanie.Text = "Pytanie";
        //
        // groupBoxOdpowiedzi
        //
        groupBoxOdpowiedzi.Controls.Add(radioButtonOdpowiedz1);
        groupBoxOdpowiedzi.Controls.Add(radioButtonOdpowiedz2);
        groupBoxOdpowiedzi.Controls.Add(radioButtonOdpowiedz3);
        groupBoxOdpowiedzi.ForeColor = Color.White;
        groupBoxOdpowiedzi.Location = new Point(20, 285);
        groupBoxOdpowiedzi.Name = "groupBoxOdpowiedzi";
        groupBoxOdpowiedzi.Size = new Size(400, 105);
        groupBoxOdpowiedzi.TabIndex = 2;
        groupBoxOdpowiedzi.TabStop = false;
        groupBoxOdpowiedzi.Text = "Odpowiedzi";
        //
        // radioButtonOdpowiedz1
        //
        radioButtonOdpowiedz1.AutoSize = true;
        radioButtonOdpowiedz1.Location = new Point(15, 22);
        radioButtonOdpowiedz1.Name = "radioButtonOdpowiedz1";
        radioButtonOdpowiedz1.Size = new Size(90, 19);
        radioButtonOdpowiedz1.TabIndex = 0;
        radioButtonOdpowiedz1.Text = "odpowiedź 1";
        //
        // radioButtonOdpowiedz2
        //
        radioButtonOdpowiedz2.AutoSize = true;
        radioButtonOdpowiedz2.Location = new Point(15, 49);
        radioButtonOdpowiedz2.Name = "radioButtonOdpowiedz2";
        radioButtonOdpowiedz2.Size = new Size(90, 19);
        radioButtonOdpowiedz2.TabIndex = 1;
        radioButtonOdpowiedz2.Text = "odpowiedź 2";
        //
        // radioButtonOdpowiedz3
        //
        radioButtonOdpowiedz3.AutoSize = true;
        radioButtonOdpowiedz3.Location = new Point(15, 76);
        radioButtonOdpowiedz3.Name = "radioButtonOdpowiedz3";
        radioButtonOdpowiedz3.Size = new Size(90, 19);
        radioButtonOdpowiedz3.TabIndex = 2;
        radioButtonOdpowiedz3.Text = "odpowiedź 3";
        //
        // buttonDalej
        //
        buttonDalej.BackColor = Color.WhiteSmoke;
        buttonDalej.Location = new Point(20, 400);
        buttonDalej.Name = "buttonDalej";
        buttonDalej.Size = new Size(120, 32);
        buttonDalej.TabIndex = 3;
        buttonDalej.Text = "DALEJ";
        buttonDalej.UseVisualStyleBackColor = false;
        buttonDalej.Click += buttonDalej_Click;
        //
        // labelPunkty
        //
        labelPunkty.AutoSize = true;
        labelPunkty.ForeColor = Color.White;
        labelPunkty.Location = new Point(160, 408);
        labelPunkty.Name = "labelPunkty";
        labelPunkty.Size = new Size(55, 15);
        labelPunkty.TabIndex = 4;
        labelPunkty.Text = "Punkty: 0";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.DarkSlateGray;
        ClientSize = new Size(440, 450);
        Controls.Add(pictureBoxObraz);
        Controls.Add(labelPytanie);
        Controls.Add(groupBoxOdpowiedzi);
        Controls.Add(buttonDalej);
        Controls.Add(labelPunkty);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quiz. Wykonał: 00000000000";
        ((System.ComponentModel.ISupportInitialize)pictureBoxObraz).EndInit();
        groupBoxOdpowiedzi.ResumeLayout(false);
        groupBoxOdpowiedzi.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox pictureBoxObraz;
    private Label labelPytanie;
    private GroupBox groupBoxOdpowiedzi;
    private RadioButton radioButtonOdpowiedz1;
    private RadioButton radioButtonOdpowiedz2;
    private RadioButton radioButtonOdpowiedz3;
    private Button buttonDalej;
    private Label labelPunkty;
}
