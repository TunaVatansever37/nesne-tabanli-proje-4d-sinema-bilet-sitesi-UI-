using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace _4DsinemaUI
{
    public partial class Form1 : Form
    {
        double toplamTutar = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ComboBox'a filmleri otomatik ekle ve ilkini seç
            cmbFilm.Items.Add("Interstellar (4DX Özel)");
            cmbFilm.Items.Add("Dune: Çöl Gezegeni");
            cmbFilm.Items.Add("Avatar: Suyun Yolu");
            cmbFilm.Items.Add("Hızlı ve Öfkeli 10");
            cmbFilm.SelectedIndex = 0;

            char[] siralar = { 'A', 'B', 'C', 'D', 'E', 'F', 'G' };
            int butonBoyut = 28;
            int bosluk = 3;

            for (int i = 0; i < siralar.Length; i++)
            {
                int koridorKaymasi = 0;

                for (int j = 1; j <= 30; j++)
                {
                    if (j == 11 || j == 21)
                    {
                        koridorKaymasi += 18;
                    }

                    Button koltuk = new Button();
                    koltuk.Width = butonBoyut;
                    koltuk.Height = butonBoyut;
                    koltuk.Text = siralar[i].ToString() + j.ToString();
                    koltuk.Font = new Font("Arial", 6.5f, FontStyle.Bold);
                    koltuk.FlatStyle = FlatStyle.Flat;

                    // X ve aşağı kaydırılmış Y konumu (+55)
                    int x = (j - 1) * (butonBoyut + bosluk) + koridorKaymasi + 15;
                    int y = i * (butonBoyut + 12) + 55;
                    koltuk.Location = new Point(x, y);

                    // 4DX Bölge Renkleri ve Efekt Bilgileri
                    if (siralar[i] == 'A' || siralar[i] == 'B')
                    {
                        koltuk.BackColor = Color.LightSkyBlue;
                        koltuk.Tag = "200|Ön Bölge: Rüzgar + Su Püskürtme + Hafif Titreşim";
                    }
                    else if (siralar[i] == 'C' || siralar[i] == 'D' || siralar[i] == 'E')
                    {
                        koltuk.BackColor = Color.MediumPurple;
                        koltuk.ForeColor = Color.White;
                        koltuk.Tag = "300|Ultra 4DX: Tam Hareket + Rüzgar + Su + Koku + Flaş";
                    }
                    else
                    {
                        koltuk.BackColor = Color.LightGreen;
                        koltuk.Tag = "150|Arka Bölge: Sadece Rüzgar + Filme Göre Hafif Sallantı";
                    }

                    koltuk.Click += Koltuk_Click;
                    koltuk.MouseEnter += Koltuk_MouseEnter;

                    pnlSalon.Controls.Add(koltuk);
                }
            }
        }

        private void Koltuk_MouseEnter(object sender, EventArgs e)
        {
            Button uzerineGelinen = (Button)sender;
            string[] bilgiler = uzerineGelinen.Tag.ToString().Split('|');
            string fiyat = bilgiler[0];
            string efekt = bilgiler[1];

            lblEfektBilgi.Text = $"Koltuk: {uzerineGelinen.Text}\nFiyat: {fiyat} TL\nÖzellik: {efekt}";
        }

        private void Koltuk_Click(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;
            string[] bilgiler = tiklanan.Tag.ToString().Split('|');
            double fiyat = Convert.ToDouble(bilgiler[0]);

            if (chkOgrenci.Checked)
            {
                fiyat = fiyat * 0.80;
            }

            if (tiklanan.BackColor != Color.Gold)
            {
                tiklanan.BackColor = Color.Gold;
                tiklanan.ForeColor = Color.Black;
                lstSecilenler.Items.Add($"{tiklanan.Text} - {fiyat} TL");
                toplamTutar += fiyat;
            }
            else
            {
                char sira = tiklanan.Text[0];
                if (sira == 'A' || sira == 'B') tiklanan.BackColor = Color.LightSkyBlue;
                else if (sira == 'C' || sira == 'D' || sira == 'E')
                {
                    tiklanan.BackColor = Color.MediumPurple;
                    tiklanan.ForeColor = Color.White;
                }
                else tiklanan.BackColor = Color.LightGreen;

                for (int i = 0; i < lstSecilenler.Items.Count; i++)
                {
                    if (lstSecilenler.Items[i].ToString().StartsWith(tiklanan.Text + " "))
                    {
                        lstSecilenler.Items.RemoveAt(i);
                        break;
                    }
                }
                toplamTutar -= fiyat;
            }

            lblToplamTutar.Text = "Toplam: " + toplamTutar + " TL";
        }

        private void btnSatinAl_Click(object sender, EventArgs e)
        {
            if (lstSecilenler.Items.Count == 0 || txtAdSoyad.Text == "")
            {
                MessageBox.Show("Lütfen en az bir koltuk seçin ve Ad Soyad girin!", "Uyarı");
                return;
            }

            foreach (Control arac in pnlSalon.Controls)
            {
                if (arac is Button && arac.BackColor == Color.Gold)
                {
                    arac.BackColor = Color.Crimson;
                    arac.ForeColor = Color.White;
                    arac.Enabled = false;
                }
            }

            MessageBox.Show($"Sayın {txtAdSoyad.Text},\n{cmbFilm.Text} filmi için biletiniz kesildi!\nToplam Tutar: {toplamTutar} TL", "4DX Bilet Onayı");

            lstSecilenler.Items.Clear();
            txtAdSoyad.Clear();
            toplamTutar = 0;
            lblToplamTutar.Text = "Toplam: 0 TL";
        }

        private void btnSatınAl_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Biletiniz başarıyla alındı");
        }
    }
}