using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4DsinemaUI
{
    public partial class Form1 : Form
    {
        class Koltuk
        {
            public string No, Efekt, Alan;
            public int Sira, Sutun, Skor;
            public double Fiyat;
            public Color Renk;
            public bool Secili;
            public bool Dolu => Alan != null;
        }

        readonly List<Button> koltuklar = new List<Button>();
        readonly Dictionary<string, Dictionary<string, string>> dolu = new Dictionary<string, Dictionary<string, string>>();
        readonly string dosya = Path.Combine(Application.StartupPath, "dolu_koltuklar.txt");
        Label lblPerde;
        bool isiHaritasi, efektCalisiyor;
        double toplamTutar;

        public Form1() => InitializeComponent();

        private void Form1_Load(object sender, EventArgs e)
        {
            TemaUygula();
            Yukle();

            cmbFilm.Items.AddRange(new[] { "Interstellar (4DX Özel)", "Dune: Çöl Gezegeni", "Avatar: Suyun Yolu", "Hızlı ve Öfkeli 10" });
            cmbFilm.SelectedIndexChanged += (s, ev) => SalonuGuncelle();
            chkOgrenci.CheckedChanged += (s, ev) => OzetGuncelle();

            SalonuKur();
            cmbFilm.SelectedIndex = 0;
        }

        void TemaUygula()
        {
            BackColor = Color.FromArgb(18, 18, 28);
            ForeColor = Color.WhiteSmoke;
            pnlSalon.BackColor = Color.FromArgb(26, 26, 40);
            lstSecilenler.BackColor = txtAdSoyad.BackColor = cmbFilm.BackColor = Color.FromArgb(36, 36, 54);
            lstSecilenler.ForeColor = txtAdSoyad.ForeColor = cmbFilm.ForeColor = Color.White;
            lblToplamTutar.ForeColor = Color.Gold;
            lblEfektBilgi.ForeColor = Color.FromArgb(165, 210, 255);

            foreach (var btn in Controls.OfType<Button>())
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.FromArgb(139, 92, 246);
                btn.ForeColor = Color.White;
                btn.Cursor = Cursors.Hand;
            }
        }

        void SalonuKur()
        {
            pnlSalon.SuspendLayout();
            lblPerde = new Label
            {
                Text = "━━━  4DX PERDE  ━━━",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 40, 62),
                ForeColor = Color.FromArgb(56, 189, 248),
                Bounds = new Rectangle(15, 6, 963, 21)
            };
            pnlSalon.Controls.Add(lblPerde);

            pnlSalon.Controls.Add(new Label
            {
                Text = "■ Ön 200₺  ■ Ultra 300₺  ■ Arka 150₺  ■ Seçili  ■ Dolu  |  Sağ Tık: 4DX Test / İptal",
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.Silver,
                Bounds = new Rectangle(15, 30, 540, 20)
            });

            MiniButonEkle("🎯 En İyi Koltuk", 565, Color.FromArgb(16, 185, 129), (s, e) => EnIyiKoltuguSec());
            MiniButonEkle("🔥 Isı Haritası", 703, Color.FromArgb(245, 158, 11), (s, e) => { isiHaritasi = !isiHaritasi; koltuklar.ForEach(Boyama); });
            MiniButonEkle("⚡ 4DX Test", 841, Color.FromArgb(139, 92, 246), (s, e) => EfektTestEt(9, Color.FromArgb(139, 92, 246), "⚡ Ultra 4DX Simülasyonu Aktif! (Hareket + Flaş + Rüzgar)"));

            char[] siralar = { 'A', 'B', 'C', 'D', 'E', 'F', 'G' };
            for (int i = 0; i < siralar.Length; i++)
            {
                int koridor = 0;
                for (int j = 1; j <= 30; j++)
                {
                    if (j == 11 || j == 21) koridor += 18;
                    char s = siralar[i];
                    double mesafe = Math.Sqrt(Math.Pow((i - 3) * 2.1, 2) + Math.Pow((j - 15.5) * 0.45, 2));
                    int skor = Math.Max(45, Math.Min(100, (int)Math.Round(100 - mesafe * 7.5)));

                    var k = s <= 'B'
                        ? new Koltuk { No = s + "" + j, Sira = i, Sutun = j, Skor = skor, Fiyat = 200, Renk = Color.FromArgb(56, 189, 248), Efekt = "Ön: Rüzgar + Su + Hafif Titreşim" }
                        : s <= 'E'
                            ? new Koltuk { No = s + "" + j, Sira = i, Sutun = j, Skor = skor, Fiyat = 300, Renk = Color.FromArgb(139, 92, 246), Efekt = "Ultra 4DX: Tam Hareket + Su + Koku + Flaş" }
                            : new Koltuk { No = s + "" + j, Sira = i, Sutun = j, Skor = skor, Fiyat = 150, Renk = Color.FromArgb(52, 211, 153), Efekt = "Arka: Rüzgar + Hafif Sallantı" };

                    var btn = new Button
                    {
                        Text = k.No,
                        Tag = k,
                        Font = new Font("Segoe UI", 6.5f, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Bounds = new Rectangle((j - 1) * 31 + koridor + 15, i * 40 + 55, 28, 28)
                    };
                    btn.MouseUp += Koltuk_MouseUp;
                    btn.MouseEnter += Koltuk_MouseEnter;
                    Boyama(btn);
                    pnlSalon.Controls.Add(btn);
                    koltuklar.Add(btn);
                }
            }
            pnlSalon.ResumeLayout();
        }

        void MiniButonEkle(string yazi, int x, Color renk, EventHandler tiklama)
        {
            var b = new Button
            {
                Text = yazi,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = renk,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Bounds = new Rectangle(x, 29, 134, 22)
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += tiklama;
            pnlSalon.Controls.Add(b);
        }

        Color IsiRengi(int skor) =>
            skor >= 90 ? Color.FromArgb(249, 115, 22) :
            skor >= 78 ? Color.FromArgb(234, 179, 8) :
            skor >= 65 ? Color.FromArgb(20, 184, 166) : Color.FromArgb(59, 130, 246);

        void Boyama(Button b)
        {
            var k = (Koltuk)b.Tag;
            b.BackColor = k.Dolu ? Color.FromArgb(225, 29, 72)
                : k.Secili ? Color.FromArgb(250, 204, 21)
                : isiHaritasi ? IsiRengi(k.Skor) : k.Renk;
            b.ForeColor = k.Dolu || (!k.Secili && !isiHaritasi && k.Fiyat == 300) ? Color.White : Color.FromArgb(15, 23, 42);
            b.FlatAppearance.BorderColor = k.Secili ? Color.White : Color.FromArgb(30, 30, 46);
            b.FlatAppearance.BorderSize = k.Secili ? 2 : 1;
            b.Cursor = k.Dolu ? Cursors.No : Cursors.Hand;
        }

        void EnIyiKoltuguSec()
        {
            var enIyi = koltuklar
                .Where(b => !((Koltuk)b.Tag).Dolu && !((Koltuk)b.Tag).Secili)
                .OrderByDescending(b =>
                {
                    var k = (Koltuk)b.Tag;
                    bool yaniDolu = koltuklar.Any(o => ((Koltuk)o.Tag).Dolu && ((Koltuk)o.Tag).Sira == k.Sira && Math.Abs(((Koltuk)o.Tag).Sutun - k.Sutun) == 1);
                    return k.Skor - (yaniDolu ? 8 : 0);
                })
                .FirstOrDefault();

            if (enIyi == null) { MessageBox.Show("Boş koltuk kalmadı!", "Salon Dolu"); return; }
            var bilgi = (Koltuk)enIyi.Tag;
            bilgi.Secili = true;
            Boyama(enIyi);
            OzetGuncelle();
            lblEfektBilgi.Text = $"🎯 Önerilen En İyi Koltuk: {bilgi.No} (4DX Skoru: {bilgi.Skor}/100)\n{bilgi.Efekt}";
        }

        async void EfektTestEt(int siddet, Color flasRenk, string mesaj)
        {
            if (efektCalisiyor) return;
            efektCalisiyor = true;
            var eski = Location;
            var rnd = new Random();
            lblEfektBilgi.Text = mesaj;
            for (int i = 0; i < 12; i++)
            {
                Location = new Point(eski.X + rnd.Next(-siddet, siddet + 1), eski.Y + rnd.Next(-siddet, siddet + 1));
                lblPerde.BackColor = i % 2 == 0 ? flasRenk : Color.FromArgb(40, 40, 62);
                await Task.Delay(25);
            }
            Location = eski;
            lblPerde.BackColor = Color.FromArgb(40, 40, 62);
            efektCalisiyor = false;
        }

        void SalonuGuncelle()
        {
            dolu.TryGetValue(cmbFilm.Text, out var filmDolu);
            foreach (var b in koltuklar)
            {
                var k = (Koltuk)b.Tag;
                k.Secili = false;
                k.Alan = (filmDolu != null && filmDolu.TryGetValue(k.No, out var ad)) ? ad : null;
                Boyama(b);
            }
            OzetGuncelle();
        }

        private void Koltuk_MouseEnter(object sender, EventArgs e)
        {
            var k = (Koltuk)((Button)sender).Tag;
            double fiyat = chkOgrenci.Checked ? k.Fiyat * 0.8 : k.Fiyat;
            lblEfektBilgi.Text = k.Dolu
                ? $"Koltuk: {k.No} [DOLU] | Satın Alan: {k.Alan}\n(İptal için sağ tıkla)"
                : $"Koltuk: {k.No} | {fiyat:0.##} TL | 4DX Skoru: {k.Skor}/100\n{k.Efekt} (Test için sağ tıkla)";
        }

        private void Koltuk_MouseUp(object sender, MouseEventArgs e)
        {
            var b = (Button)sender;
            var k = (Koltuk)b.Tag;

            if (e.Button == MouseButtons.Right)
            {
                if (k.Dolu)
                {
                    if (MessageBox.Show($"{k.No} ({k.Alan}) biletini iptal etmek istiyor musun?", "Bilet İptal", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        k.Alan = null;
                        if (dolu.ContainsKey(cmbFilm.Text)) dolu[cmbFilm.Text].Remove(k.No);
                        Boyama(b);
                        Kaydet();
                    }
                }
                else
                {
                    int siddet = k.Fiyat == 300 ? 10 : k.Fiyat == 200 ? 6 : 3;
                    EfektTestEt(siddet, k.Renk, $"⚡ {k.No} Koltuğu 4DX Testi: {k.Efekt}");
                }
                return;
            }

            if (k.Dolu) { MessageBox.Show($"{k.No} koltuğu dolu! ({k.Alan})", "Koltuk Dolu"); return; }
            k.Secili = !k.Secili;
            Boyama(b);
            OzetGuncelle();
        }

        void OzetGuncelle()
        {
            lstSecilenler.Items.Clear();
            toplamTutar = 0;
            foreach (var k in koltuklar.Select(b => (Koltuk)b.Tag).Where(x => x.Secili))
            {
                double f = chkOgrenci.Checked ? k.Fiyat * 0.8 : k.Fiyat;
                lstSecilenler.Items.Add($"{k.No} ({k.Skor}p) - {f:0.##} TL");
                toplamTutar += f;
            }
            lblToplamTutar.Text = $"Toplam: {toplamTutar:0.##} TL";
        }

        void SatinAl()
        {
            var secilenler = koltuklar.Where(b => ((Koltuk)b.Tag).Secili).ToList();
            string ad = txtAdSoyad.Text.Trim();
            if (secilenler.Count == 0 || string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Lütfen koltuk seçin ve Ad Soyad girin!", "Uyarı");
                return;
            }

            if (!dolu.ContainsKey(cmbFilm.Text)) dolu[cmbFilm.Text] = new Dictionary<string, string>();
            foreach (var b in secilenler)
            {
                var k = (Koltuk)b.Tag;
                k.Secili = false;
                k.Alan = ad;
                dolu[cmbFilm.Text][k.No] = ad;
                Boyama(b);
            }

            Kaydet();
            string noList = string.Join(", ", secilenler.Select(b => b.Text));
            BiletKartiGoster(ad, cmbFilm.Text, noList, toplamTutar);
            txtAdSoyad.Clear();
            OzetGuncelle();
        }

        void BiletKartiGoster(string ad, string film, string koltukList, double tutar)
        {
            string pnr = "4DX-" + Math.Abs((ad + film + koltukList + DateTime.Now.Ticks).GetHashCode() % 900000 + 100000);
            var f = new Form
            {
                Text = "Dijital 4DX Bilet",
                Size = new Size(370, 230),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(22, 22, 36),
                ForeColor = Color.White
            };
            f.Controls.Add(new Label
            {
                Text = $"🎬 4DX DİJİTAL BİLET\n\nFilm: {film}\nİsim: {ad}\nKoltuk: {koltukList}\nTutar: {tutar:0.##} TL\nPNR: #{pnr}",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Bounds = new Rectangle(16, 15, 225, 165)
            });

            var qr = new Panel { Bounds = new Rectangle(250, 35, 92, 92), BackColor = Color.White };
            qr.Paint += (s, ev) =>
            {
                var rnd = new Random(pnr.GetHashCode());
                for (int x = 0; x < 11; x++)
                    for (int y = 0; y < 11; y++)
                        if (rnd.Next(2) == 0) ev.Graphics.FillRectangle(Brushes.Black, 2 + x * 8, 2 + y * 8, 8, 8);
            };
            f.Controls.Add(qr);
            f.ShowDialog(this);
        }

        private void btnSatinAl_Click(object sender, EventArgs e) => SatinAl();
        private void btnSatınAl_Click(object sender, EventArgs e) => SatinAl();

        void Kaydet()
        {
            try
            {
                var satirlar = dolu.SelectMany(f => f.Value.Select(k => $"{f.Key}|{k.Key}|{k.Value.Replace("|", "")}"));
                File.WriteAllLines(dosya, satirlar);
            }
            catch { }
        }

        void Yukle()
        {
            if (!File.Exists(dosya)) return;
            foreach (var p in File.ReadAllLines(dosya).Select(s => s.Split('|')).Where(p => p.Length >= 3))
            {
                if (!dolu.ContainsKey(p[0])) dolu[p[0]] = new Dictionary<string, string>();
                dolu[p[0]][p[1]] = p[2];
            }
        }
    }
}