namespace RejestracjaKonta;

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
        labelEmail = new Label();
        textBoxEmail = new TextBox();
        labelHaslo = new Label();
        textBoxHaslo = new TextBox();
        labelPowtorzHaslo = new Label();
        textBoxPowtorzHaslo = new TextBox();
        buttonZatwierdz = new Button();
        labelKomunikat = new Label();
        SuspendLayout();
        //
        // labelTytul
        //
        labelTytul.AutoSize = true;
        labelTytul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        labelTytul.ForeColor = Color.Teal;
        labelTytul.Location = new Point(20, 15);
        labelTytul.Name = "labelTytul";
        labelTytul.Size = new Size(170, 30);
        labelTytul.TabIndex = 0;
        labelTytul.Text = "Rejestruj konto";
        //
        // labelEmail
        //
        labelEmail.AutoSize = true;
        labelEmail.Location = new Point(20, 65);
        labelEmail.Name = "labelEmail";
        labelEmail.Size = new Size(80, 15);
        labelEmail.TabIndex = 1;
        labelEmail.Text = "Podaj e-mail:";
        //
        // textBoxEmail
        //
        textBoxEmail.Location = new Point(130, 62);
        textBoxEmail.Name = "textBoxEmail";
        textBoxEmail.PlaceholderText = "email";
        textBoxEmail.Size = new Size(220, 23);
        textBoxEmail.TabIndex = 2;
        //
        // labelHaslo
        //
        labelHaslo.AutoSize = true;
        labelHaslo.Location = new Point(20, 100);
        labelHaslo.Name = "labelHaslo";
        labelHaslo.Size = new Size(76, 15);
        labelHaslo.TabIndex = 3;
        labelHaslo.Text = "Podaj hasło:";
        //
        // textBoxHaslo
        //
        textBoxHaslo.Location = new Point(130, 97);
        textBoxHaslo.Name = "textBoxHaslo";
        textBoxHaslo.PasswordChar = '*';
        textBoxHaslo.Size = new Size(220, 23);
        textBoxHaslo.TabIndex = 4;
        //
        // labelPowtorzHaslo
        //
        labelPowtorzHaslo.AutoSize = true;
        labelPowtorzHaslo.Location = new Point(20, 135);
        labelPowtorzHaslo.Name = "labelPowtorzHaslo";
        labelPowtorzHaslo.Size = new Size(88, 15);
        labelPowtorzHaslo.TabIndex = 5;
        labelPowtorzHaslo.Text = "Powtórz hasło:";
        //
        // textBoxPowtorzHaslo
        //
        textBoxPowtorzHaslo.Location = new Point(130, 132);
        textBoxPowtorzHaslo.Name = "textBoxPowtorzHaslo";
        textBoxPowtorzHaslo.PasswordChar = '*';
        textBoxPowtorzHaslo.Size = new Size(220, 23);
        textBoxPowtorzHaslo.TabIndex = 6;
        //
        // buttonZatwierdz
        //
        buttonZatwierdz.BackColor = Color.Teal;
        buttonZatwierdz.ForeColor = Color.White;
        buttonZatwierdz.Location = new Point(130, 172);
        buttonZatwierdz.Name = "buttonZatwierdz";
        buttonZatwierdz.Size = new Size(120, 30);
        buttonZatwierdz.TabIndex = 7;
        buttonZatwierdz.Text = "ZATWIERDŹ";
        buttonZatwierdz.UseVisualStyleBackColor = false;
        buttonZatwierdz.Click += buttonZatwierdz_Click;
        //
        // labelKomunikat
        //
        labelKomunikat.AutoSize = true;
        labelKomunikat.Location = new Point(130, 215);
        labelKomunikat.Name = "labelKomunikat";
        labelKomunikat.Size = new Size(115, 15);
        labelKomunikat.TabIndex = 8;
        labelKomunikat.Text = "Autor: 00000000000";
        //
        // Form1
        //
        AcceptButton = buttonZatwierdz;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(380, 250);
        Controls.Add(labelTytul);
        Controls.Add(labelEmail);
        Controls.Add(textBoxEmail);
        Controls.Add(labelHaslo);
        Controls.Add(textBoxHaslo);
        Controls.Add(labelPowtorzHaslo);
        Controls.Add(textBoxPowtorzHaslo);
        Controls.Add(buttonZatwierdz);
        Controls.Add(labelKomunikat);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Rejestracja konta. Wykonał: 00000000000";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelTytul;
    private Label labelEmail;
    private TextBox textBoxEmail;
    private Label labelHaslo;
    private TextBox textBoxHaslo;
    private Label labelPowtorzHaslo;
    private TextBox textBoxPowtorzHaslo;
    private Button buttonZatwierdz;
    private Label labelKomunikat;
}
