namespace WzornikRGB;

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
        panelDuzy = new Panel();
        labelOpis = new Label();
        labelR = new Label();
        trackBarR = new TrackBar();
        labelWartoscR = new Label();
        labelG = new Label();
        trackBarG = new TrackBar();
        labelWartoscG = new Label();
        labelB = new Label();
        trackBarB = new TrackBar();
        labelWartoscB = new Label();
        buttonPobierz = new Button();
        labelMaly = new Label();
        ((System.ComponentModel.ISupportInitialize)trackBarR).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trackBarG).BeginInit();
        ((System.ComponentModel.ISupportInitialize)trackBarB).BeginInit();
        SuspendLayout();
        //
        // panelDuzy
        //
        panelDuzy.BackColor = Color.White;
        panelDuzy.BorderStyle = BorderStyle.FixedSingle;
        panelDuzy.Location = new Point(20, 20);
        panelDuzy.Name = "panelDuzy";
        panelDuzy.Size = new Size(440, 160);
        panelDuzy.TabIndex = 0;
        //
        // labelOpis
        //
        labelOpis.AutoSize = true;
        labelOpis.Location = new Point(20, 195);
        labelOpis.Name = "labelOpis";
        labelOpis.Size = new Size(255, 15);
        labelOpis.TabIndex = 1;
        labelOpis.Text = "Dobierz kolor suwakami i zapisz przyciskiem:";
        //
        // labelR
        //
        labelR.AutoSize = true;
        labelR.Location = new Point(20, 230);
        labelR.Name = "labelR";
        labelR.Size = new Size(14, 15);
        labelR.TabIndex = 2;
        labelR.Text = "R";
        //
        // trackBarR
        //
        trackBarR.Location = new Point(45, 222);
        trackBarR.Maximum = 255;
        trackBarR.Name = "trackBarR";
        trackBarR.Size = new Size(360, 45);
        trackBarR.TabIndex = 3;
        trackBarR.TickFrequency = 15;
        trackBarR.Value = 255;
        trackBarR.ValueChanged += trackBarKolor_ValueChanged;
        //
        // labelWartoscR
        //
        labelWartoscR.AutoSize = true;
        labelWartoscR.Location = new Point(415, 230);
        labelWartoscR.Name = "labelWartoscR";
        labelWartoscR.Size = new Size(25, 15);
        labelWartoscR.TabIndex = 4;
        labelWartoscR.Text = "255";
        //
        // labelG
        //
        labelG.AutoSize = true;
        labelG.Location = new Point(20, 280);
        labelG.Name = "labelG";
        labelG.Size = new Size(15, 15);
        labelG.TabIndex = 5;
        labelG.Text = "G";
        //
        // trackBarG
        //
        trackBarG.Location = new Point(45, 272);
        trackBarG.Maximum = 255;
        trackBarG.Name = "trackBarG";
        trackBarG.Size = new Size(360, 45);
        trackBarG.TabIndex = 6;
        trackBarG.TickFrequency = 15;
        trackBarG.Value = 255;
        trackBarG.ValueChanged += trackBarKolor_ValueChanged;
        //
        // labelWartoscG
        //
        labelWartoscG.AutoSize = true;
        labelWartoscG.Location = new Point(415, 280);
        labelWartoscG.Name = "labelWartoscG";
        labelWartoscG.Size = new Size(25, 15);
        labelWartoscG.TabIndex = 7;
        labelWartoscG.Text = "255";
        //
        // labelB
        //
        labelB.AutoSize = true;
        labelB.Location = new Point(20, 330);
        labelB.Name = "labelB";
        labelB.Size = new Size(14, 15);
        labelB.TabIndex = 8;
        labelB.Text = "B";
        //
        // trackBarB
        //
        trackBarB.Location = new Point(45, 322);
        trackBarB.Maximum = 255;
        trackBarB.Name = "trackBarB";
        trackBarB.Size = new Size(360, 45);
        trackBarB.TabIndex = 9;
        trackBarB.TickFrequency = 15;
        trackBarB.Value = 255;
        trackBarB.ValueChanged += trackBarKolor_ValueChanged;
        //
        // labelWartoscB
        //
        labelWartoscB.AutoSize = true;
        labelWartoscB.Location = new Point(415, 330);
        labelWartoscB.Name = "labelWartoscB";
        labelWartoscB.Size = new Size(25, 15);
        labelWartoscB.TabIndex = 10;
        labelWartoscB.Text = "255";
        //
        // buttonPobierz
        //
        buttonPobierz.BackColor = Color.Peru;
        buttonPobierz.Location = new Point(20, 380);
        buttonPobierz.Name = "buttonPobierz";
        buttonPobierz.Size = new Size(120, 40);
        buttonPobierz.TabIndex = 11;
        buttonPobierz.Text = "Pobierz";
        buttonPobierz.UseVisualStyleBackColor = false;
        buttonPobierz.Click += buttonPobierz_Click;
        //
        // labelMaly
        //
        labelMaly.BackColor = Color.White;
        labelMaly.BorderStyle = BorderStyle.FixedSingle;
        labelMaly.Location = new Point(160, 380);
        labelMaly.Name = "labelMaly";
        labelMaly.Size = new Size(160, 40);
        labelMaly.TabIndex = 12;
        labelMaly.Text = "255, 255, 255";
        labelMaly.TextAlign = ContentAlignment.MiddleCenter;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.Cornsilk;
        ClientSize = new Size(480, 440);
        Controls.Add(panelDuzy);
        Controls.Add(labelOpis);
        Controls.Add(labelR);
        Controls.Add(trackBarR);
        Controls.Add(labelWartoscR);
        Controls.Add(labelG);
        Controls.Add(trackBarG);
        Controls.Add(labelWartoscG);
        Controls.Add(labelB);
        Controls.Add(trackBarB);
        Controls.Add(labelWartoscB);
        Controls.Add(buttonPobierz);
        Controls.Add(labelMaly);
        Name = "Form1";
        Text = "Wzornik kolorów RGB. Wykonał 00000000000";
        ((System.ComponentModel.ISupportInitialize)trackBarR).EndInit();
        ((System.ComponentModel.ISupportInitialize)trackBarG).EndInit();
        ((System.ComponentModel.ISupportInitialize)trackBarB).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel panelDuzy;
    private Label labelOpis;
    private Label labelR;
    private TrackBar trackBarR;
    private Label labelWartoscR;
    private Label labelG;
    private TrackBar trackBarG;
    private Label labelWartoscG;
    private Label labelB;
    private TrackBar trackBarB;
    private Label labelWartoscB;
    private Button buttonPobierz;
    private Label labelMaly;
}
