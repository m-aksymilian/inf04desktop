namespace GraWKosci;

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
        pictureBoxKosc1 = new PictureBox();
        pictureBoxKosc2 = new PictureBox();
        pictureBoxKosc3 = new PictureBox();
        pictureBoxKosc4 = new PictureBox();
        pictureBoxKosc5 = new PictureBox();
        buttonRzut = new Button();
        labelWynik = new Label();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc3).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc4).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc5).BeginInit();
        SuspendLayout();
        //
        // pictureBoxKosc1
        //
        pictureBoxKosc1.Location = new Point(20, 20);
        pictureBoxKosc1.Name = "pictureBoxKosc1";
        pictureBoxKosc1.Padding = new Padding(5);
        pictureBoxKosc1.Size = new Size(90, 90);
        pictureBoxKosc1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxKosc1.TabIndex = 0;
        pictureBoxKosc1.TabStop = false;
        pictureBoxKosc1.Click += pictureBoxKosc_Click;
        //
        // pictureBoxKosc2
        //
        pictureBoxKosc2.Location = new Point(120, 20);
        pictureBoxKosc2.Name = "pictureBoxKosc2";
        pictureBoxKosc2.Padding = new Padding(5);
        pictureBoxKosc2.Size = new Size(90, 90);
        pictureBoxKosc2.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxKosc2.TabIndex = 1;
        pictureBoxKosc2.TabStop = false;
        pictureBoxKosc2.Click += pictureBoxKosc_Click;
        //
        // pictureBoxKosc3
        //
        pictureBoxKosc3.Location = new Point(220, 20);
        pictureBoxKosc3.Name = "pictureBoxKosc3";
        pictureBoxKosc3.Padding = new Padding(5);
        pictureBoxKosc3.Size = new Size(90, 90);
        pictureBoxKosc3.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxKosc3.TabIndex = 2;
        pictureBoxKosc3.TabStop = false;
        pictureBoxKosc3.Click += pictureBoxKosc_Click;
        //
        // pictureBoxKosc4
        //
        pictureBoxKosc4.Location = new Point(320, 20);
        pictureBoxKosc4.Name = "pictureBoxKosc4";
        pictureBoxKosc4.Padding = new Padding(5);
        pictureBoxKosc4.Size = new Size(90, 90);
        pictureBoxKosc4.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxKosc4.TabIndex = 3;
        pictureBoxKosc4.TabStop = false;
        pictureBoxKosc4.Click += pictureBoxKosc_Click;
        //
        // pictureBoxKosc5
        //
        pictureBoxKosc5.Location = new Point(420, 20);
        pictureBoxKosc5.Name = "pictureBoxKosc5";
        pictureBoxKosc5.Padding = new Padding(5);
        pictureBoxKosc5.Size = new Size(90, 90);
        pictureBoxKosc5.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxKosc5.TabIndex = 4;
        pictureBoxKosc5.TabStop = false;
        pictureBoxKosc5.Click += pictureBoxKosc_Click;
        //
        // buttonRzut
        //
        buttonRzut.BackColor = Color.Black;
        buttonRzut.ForeColor = Color.White;
        buttonRzut.Location = new Point(205, 130);
        buttonRzut.Name = "buttonRzut";
        buttonRzut.Size = new Size(120, 35);
        buttonRzut.TabIndex = 5;
        buttonRzut.Text = "RZUT";
        buttonRzut.UseVisualStyleBackColor = false;
        buttonRzut.Click += buttonRzut_Click;
        //
        // labelWynik
        //
        labelWynik.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        labelWynik.Location = new Point(20, 175);
        labelWynik.Name = "labelWynik";
        labelWynik.Size = new Size(490, 55);
        labelWynik.TabIndex = 6;
        labelWynik.Text = "0";
        labelWynik.TextAlign = ContentAlignment.MiddleCenter;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(530, 245);
        Controls.Add(pictureBoxKosc1);
        Controls.Add(pictureBoxKosc2);
        Controls.Add(pictureBoxKosc3);
        Controls.Add(pictureBoxKosc4);
        Controls.Add(pictureBoxKosc5);
        Controls.Add(buttonRzut);
        Controls.Add(labelWynik);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gra w kości. Wykonał: 00000000000";
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc2).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc3).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc4).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBoxKosc5).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private PictureBox pictureBoxKosc1;
    private PictureBox pictureBoxKosc2;
    private PictureBox pictureBoxKosc3;
    private PictureBox pictureBoxKosc4;
    private PictureBox pictureBoxKosc5;
    private Button buttonRzut;
    private Label labelWynik;
}
