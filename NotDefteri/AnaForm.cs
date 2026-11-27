using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NotDefteri
{
    public partial class AnaForm : Form
    {
        private static readonly string[] Kategoriler = { "Genel", "Okul", "Kişisel", "İş", "Fikir" };

        private readonly NotDeposu depo = new NotDeposu(NotDeposu.VarsayilanDosyaYolu());
        private readonly Font listeBaslikFontu = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        private readonly Font listeKucukFont = new Font("Segoe UI", 8.75f);
        private Not seciliNot;
        private bool ekranDolduruluyor;
        private bool degisiklikVar;

        public AnaForm()
        {
            InitializeComponent();

            cmbKategori.Items.AddRange(Kategoriler);
            cmbKategoriFiltre.Items.Add("Tümü");
            cmbKategoriFiltre.Items.AddRange(Kategoriler);
            cmbKategoriFiltre.SelectedIndex = 0;

            btnRenkSari.Tag = NotRengi.Sari;
            btnRenkPembe.Tag = NotRengi.Pembe;
            btnRenkMavi.Tag = NotRengi.Mavi;
            btnRenkYesil.Tag = NotRengi.Yesil;
            btnRenkMor.Tag = NotRengi.Mor;

            Load += AnaForm_Load;
            FormClosing += AnaForm_FormClosing;

            lstNotlar.DrawItem += LstNotlar_DrawItem;
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            txtBaslik.TextChanged += Editor_TextChanged;
            txtIcerik.TextChanged += Editor_TextChanged;
            cmbKategori.SelectedIndexChanged += CmbKategori_SelectedIndexChanged;
            chkSabitle.CheckedChanged += ChkSabitle_CheckedChanged;
            tmrOtomatikKayit.Tick += TmrOtomatikKayit_Tick;

            foreach (Button renkButonu in new[] { btnRenkSari, btnRenkPembe, btnRenkMavi, btnRenkYesil, btnRenkMor })
                renkButonu.Click += RenkButonu_Click;

            btnYeniNot.Click += YeniNot_Click;
            mnuYeniNot.Click += YeniNot_Click;
            btnKaydet.Click += Kaydet_Click;
            mnuKaydet.Click += Kaydet_Click;
            btnSil.Click += BtnSil_Click;
            mnuYenidenYukle.Click += MnuYenidenYukle_Click;
            mnuCikis.Click += MnuCikis_Click;

        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            NotlariYukle();
            ListeyiYenile(null);
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DegisiklikleriKaydet();
        }

        private void NotlariYukle()
        {
            try
            {
                YuklemeSonucu sonuc = depo.Yukle();
                if (sonuc == YuklemeSonucu.DosyaYok)
                {
                    HosGeldinNotuOlustur();
                    DiskeKaydet();
                }
                else if (sonuc == YuklemeSonucu.DosyaBozuk)
                {
                    MessageBox.Show("Not dosyası bozuk olduğu için okunamadı.\n\nEski dosya \"notlar.json.bozuk\" adıyla yedeklendi, boş bir defterle devam ediliyor.",
                        "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show("Notlar yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Not dosyasını okuma izni yok.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HosGeldinNotuOlustur()
        {
            Not not = depo.YeniNot("Renkli Not Defteri'ne hoş geldin!",
                "Burası senin not defterin.\r\n\r\n" +
                "• \"+ Yeni Not\" ile yeni not ekleyebilirsin.\r\n" +
                "• Üstten notuna bir renk ve kategori seçebilirsin.\r\n" +
                "• Önemli notlarını ★ Sabitle ile en üstte tutabilirsin.\r\n" +
                "• Yazdıkların birkaç saniye içinde otomatik kaydedilir.\r\n" +
                "• Bir notu TXT olarak dışa aktarabilirsin.");
            not.Sabitlendi = true;
        }

        private void ListeyiYenile(Not secilecek)
        {
            List<Not> liste = depo.Listele();

            ekranDolduruluyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in liste)
                lstNotlar.Items.Add(not);
            lstNotlar.EndUpdate();

            Not hedef = secilecek != null && liste.Contains(secilecek) ? secilecek : (liste.Count > 0 ? liste[0] : null);
            if (hedef != null) lstNotlar.SelectedItem = hedef;
            ekranDolduruluyor = false;

            seciliNot = hedef;
            EditoruDoldur();
            DurumuGuncelle();
        }

        private void EditoruDoldur()
        {
            bool notVar = seciliNot != null;
            panelEditor.Visible = notVar;
            lblBos.Visible = !notVar;
            if (!notVar) return;

            ekranDolduruluyor = true;
            txtBaslik.Text = seciliNot.Baslik;
            txtIcerik.Text = seciliNot.Icerik;
            if (!cmbKategori.Items.Contains(seciliNot.Kategori)) cmbKategori.Items.Add(seciliNot.Kategori);
            cmbKategori.SelectedItem = seciliNot.Kategori;
            chkSabitle.Checked = seciliNot.Sabitlendi;
            ekranDolduruluyor = false;

            NotRenginiUygula();
            TarihleriGoster();
        }

        private void NotRenginiUygula()
        {
            Color renk = RenkPaleti.Arkaplan(seciliNot.Renk);
            panelNot.BackColor = renk;
            txtIcerik.BackColor = renk;

            foreach (Button buton in new[] { btnRenkSari, btnRenkPembe, btnRenkMavi, btnRenkYesil, btnRenkMor })
            {
                bool secili = (NotRengi)buton.Tag == seciliNot.Renk;
                buton.FlatAppearance.BorderSize = secili ? 3 : 0;
                buton.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
            }
        }

        private void TarihleriGoster()
        {
            lblTarih.Text = string.Format("Oluşturma: {0:dd.MM.yyyy HH:mm}   •   Son düzenleme: {1:dd.MM.yyyy HH:mm}",
                seciliNot.OlusturmaTarihi, seciliNot.DuzenlemeTarihi);
        }

        private void DurumuGuncelle()
        {
            lblDurum.Text = depo.Notlar.Count + " not";
        }

        private void LstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ekranDolduruluyor) return;
            DegisiklikleriKaydet();
            seciliNot = lstNotlar.SelectedItem as Not;
            EditoruDoldur();
        }

        private void Editor_TextChanged(object sender, EventArgs e)
        {
            if (ekranDolduruluyor || seciliNot == null) return;
            degisiklikVar = true;
            lblKayit.Text = "Kaydedilmemiş değişiklik var...";
            tmrOtomatikKayit.Stop();
            tmrOtomatikKayit.Start();
        }

        private void TmrOtomatikKayit_Tick(object sender, EventArgs e)
        {
            tmrOtomatikKayit.Stop();
            DegisiklikleriKaydet();
        }

        private void DegisiklikleriKaydet()
        {
            tmrOtomatikKayit.Stop();
            if (!degisiklikVar || seciliNot == null) return;

            string baslik = txtBaslik.Text.Trim();
            seciliNot.Baslik = baslik.Length == 0 ? "Başlıksız not" : baslik;
            seciliNot.Icerik = txtIcerik.Text;
            seciliNot.DuzenlemeTarihi = DateTime.Now;
            degisiklikVar = false;

            DiskeKaydet();
            TarihleriGoster();
            lstNotlar.Invalidate();
        }

        private void DiskeKaydet()
        {
            try
            {
                depo.Kaydet();
                lblKayit.Text = "Kaydedildi " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (IOException ex)
            {
                lblKayit.Text = "Kaydedilemedi!";
                MessageBox.Show("Notlar kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                lblKayit.Text = "Kaydedilemedi!";
                MessageBox.Show("Not dosyasına yazma izni yok.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void YeniNot_Click(object sender, EventArgs e)
        {
            DegisiklikleriKaydet();
            Not yeni = depo.YeniNot("Yeni not", "");
            DiskeKaydet();
            ListeyiYenile(yeni);
            txtBaslik.Focus();
            txtBaslik.SelectAll();
        }

        private void Kaydet_Click(object sender, EventArgs e)
        {
            if (degisiklikVar) DegisiklikleriKaydet();
            else DiskeKaydet();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null) return;

            DialogResult cevap = MessageBox.Show("\"" + seciliNot.Baslik + "\" notu silinsin mi?", "Notu Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            tmrOtomatikKayit.Stop();
            degisiklikVar = false;
            depo.Sil(seciliNot);
            seciliNot = null;
            DiskeKaydet();
            ListeyiYenile(null);
        }

        private void RenkButonu_Click(object sender, EventArgs e)
        {
            if (seciliNot == null) return;
            seciliNot.Renk = (NotRengi)((Button)sender).Tag;
            NotRenginiUygula();
            DiskeKaydet();
            lstNotlar.Invalidate();
        }

        private void ChkSabitle_CheckedChanged(object sender, EventArgs e)
        {
            if (ekranDolduruluyor || seciliNot == null) return;
            DegisiklikleriKaydet();
            seciliNot.Sabitlendi = chkSabitle.Checked;
            DiskeKaydet();
            ListeyiYenile(seciliNot);
        }

        private void CmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ekranDolduruluyor || seciliNot == null) return;
            DegisiklikleriKaydet();
            seciliNot.Kategori = (string)cmbKategori.SelectedItem;
            DiskeKaydet();
            ListeyiYenile(seciliNot);
        }

        private void MnuYenidenYukle_Click(object sender, EventArgs e)
        {
            DegisiklikleriKaydet();
            NotlariYukle();
            ListeyiYenile(null);
            lblKayit.Text = "Notlar dosyadan yeniden yüklendi";
        }

        private void MnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LstNotlar_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            Not not = (Not)lstNotlar.Items[e.Index];
            bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Graphics g = e.Graphics;

            using (var arkaPlan = new SolidBrush(lstNotlar.BackColor))
                g.FillRectangle(arkaPlan, e.Bounds);

            var kart = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 4, e.Bounds.Width - 6, e.Bounds.Height - 8);
            Color vurgu = RenkPaleti.Vurgu(not.Renk);

            using (var firca = new SolidBrush(RenkPaleti.Arkaplan(not.Renk)))
                g.FillRectangle(firca, kart);
            using (var serit = new SolidBrush(vurgu))
                g.FillRectangle(serit, kart.X, kart.Y, 6, kart.Height);
            if (secili)
            {
                using (var kalem = new Pen(vurgu, 2))
                    g.DrawRectangle(kalem, kart.X + 1, kart.Y + 1, kart.Width - 2, kart.Height - 2);
            }

            string baslik = (not.Sabitlendi ? "★ " : "") + not.Baslik;
            var duz = TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(g, baslik, listeBaslikFontu, new Rectangle(kart.X + 14, kart.Y + 6, kart.Width - 92, 22), Color.FromArgb(45, 45, 45), duz);
            TextRenderer.DrawText(g, not.Kategori, listeKucukFont, new Rectangle(kart.Right - 80, kart.Y + 8, 72, 18), Color.FromArgb(90, 90, 90),
                TextFormatFlags.Right | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, not.Onizleme, listeKucukFont, new Rectangle(kart.X + 14, kart.Y + 29, kart.Width - 24, 18), Color.FromArgb(85, 85, 85), duz);
            TextRenderer.DrawText(g, not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"), listeKucukFont, new Rectangle(kart.X + 14, kart.Y + 46, kart.Width - 24, 16),
                Color.FromArgb(130, 130, 130), duz);
        }
    }
}
