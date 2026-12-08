namespace _4DsinemaUI
{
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
            pnlSalon = new Panel();
            lblperde = new Label();
            btnSatınAl = new Button();
            lblToplamTutar = new Label();
            lstSecilenler = new ListBox();
            lblEfektBilgi = new Label();
            chkOgrenci = new CheckBox();
            txtAdSoyad = new TextBox();
            cmbFilm = new ComboBox();
            pnlSalon.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSalon
            // 
            pnlSalon.Controls.Add(lblperde);
            pnlSalon.Location = new Point(0, 12);
            pnlSalon.Name = "pnlSalon";
            pnlSalon.Size = new Size(980, 480);
            pnlSalon.TabIndex = 0;
            // 
            // lblperde
            // 
            lblperde.BackColor = Color.DarkRed;
            lblperde.ForeColor = SystemColors.ButtonHighlight;
            lblperde.Location = new Point(0, -3);
            lblperde.Name = "lblperde";
            lblperde.Size = new Size(980, 35);
            lblperde.TabIndex = 0;
            lblperde.Text = "PERDE";
            lblperde.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSatınAl
            // 
            btnSatınAl.Location = new Point(1022, 465);
            btnSatınAl.Name = "btnSatınAl";
            btnSatınAl.Size = new Size(94, 29);
            btnSatınAl.TabIndex = 7;
            btnSatınAl.Text = "Bileti Kes";
            btnSatınAl.UseVisualStyleBackColor = true;
            btnSatınAl.Click += btnSatınAl_Click;
            // 
            // lblToplamTutar
            // 
            lblToplamTutar.AutoSize = true;
            lblToplamTutar.Location = new Point(1019, 442);
            lblToplamTutar.Name = "lblToplamTutar";
            lblToplamTutar.Size = new Size(97, 20);
            lblToplamTutar.TabIndex = 6;
            lblToplamTutar.Text = "Toplam Tutar";
            // 
            // lstSecilenler
            // 
            lstSecilenler.FormattingEnabled = true;
            lstSecilenler.Location = new Point(987, 179);
            lstSecilenler.Name = "lstSecilenler";
            lstSecilenler.Size = new Size(150, 104);
            lstSecilenler.TabIndex = 5;
            // 
            // lblEfektBilgi
            // 
            lblEfektBilgi.AutoSize = true;
            lblEfektBilgi.Location = new Point(987, 41);
            lblEfektBilgi.Name = "lblEfektBilgi";
            lblEfektBilgi.Size = new Size(50, 20);
            lblEfektBilgi.TabIndex = 4;
            lblEfektBilgi.Text = "label1";
            // 
            // chkOgrenci
            // 
            chkOgrenci.AutoSize = true;
            chkOgrenci.Location = new Point(1001, 415);
            chkOgrenci.Name = "chkOgrenci";
            chkOgrenci.Size = new Size(134, 24);
            chkOgrenci.TabIndex = 3;
            chkOgrenci.Text = "Öğrenci İndirim";
            chkOgrenci.UseVisualStyleBackColor = true;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(1001, 370);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(125, 27);
            txtAdSoyad.TabIndex = 2;
            txtAdSoyad.Text = "Müşteri Adı";
            txtAdSoyad.TextAlign = HorizontalAlignment.Center;
            // 
            // cmbFilm
            // 
            cmbFilm.FormattingEnabled = true;
            cmbFilm.Items.AddRange(new object[] { "İnstellar(4DX özel) ", "Avatar: Suyun Yolu", "Dune: Çöl gezegeni", "Hızlı ve Öfkeli 10" });
            cmbFilm.Location = new Point(987, 336);
            cmbFilm.Name = "cmbFilm";
            cmbFilm.Size = new Size(151, 28);
            cmbFilm.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1332, 603);
            Controls.Add(lblEfektBilgi);
            Controls.Add(lblToplamTutar);
            Controls.Add(btnSatınAl);
            Controls.Add(pnlSalon);
            Controls.Add(chkOgrenci);
            Controls.Add(cmbFilm);
            Controls.Add(lstSecilenler);
            Controls.Add(txtAdSoyad);
            Name = "Form1";
            Text = "4DX Akıllı Sinema Otomasyonu";
            Load += Form1_Load;
            pnlSalon.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSalon;
        private TextBox txtAdSoyad;
        private ComboBox cmbFilm;
        private Label lblperde;
        private Button btnSatınAl;
        private Label lblToplamTutar;
        private ListBox lstSecilenler;
        private Label lblEfektBilgi;
        private CheckBox chkOgrenci;
    }
}
