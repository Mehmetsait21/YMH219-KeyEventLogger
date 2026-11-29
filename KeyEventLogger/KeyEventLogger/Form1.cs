namespace KeyEventLogger
{
    public partial class Form1 : Form
    {
        private readonly KayitYoneticisi yonetici = new KayitYoneticisi();

        public Form1()
        {
            InitializeComponent();

            // KeyPreview = true olduğu için hangi kontrol odakta olursa olsun
            // tuş olayları önce forma gelir. Yalnızca bu pencere aktifken çalışır.
            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Click += BtnKaydet_Click;

            DurumuGuncelle();
            IstatistikGuncelle();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e) => OlayiIsle("KeyDown", e);

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if (chkKeyUp.Checked) OlayiIsle("KeyUp", e);
        }

        private void OlayiIsle(string olayTuru, KeyEventArgs e)
        {
            var kayit = yonetici.Ekle(olayTuru, e.KeyCode, e.Modifiers);
            if (kayit == null) return;   // Kayıt kapalıysa hiçbir şey yapma

            lstKayitlar.Items.Add(kayit);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;   // En son kayda kaydır
            IstatistikGuncelle();
        }

        private void BtnBaslat_Click(object? sender, EventArgs e)
        {
            yonetici.Baslat();
            DurumuGuncelle();
            txtDeneme.Focus();   // Boşluk/Enter butona basmasın diye odağı deneme alanına ver
        }

        private void BtnDurdur_Click(object? sender, EventArgs e)
        {
            yonetici.Durdur();
            DurumuGuncelle();
            txtDeneme.Focus();
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            if (yonetici.Kayitlar.Count == 0)
            {
                MessageBox.Show("Temizlenecek kayıt yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cevap = MessageBox.Show("Ekrandaki tüm kayıtlar silinsin mi?", "Temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            yonetici.Temizle();
            lstKayitlar.Items.Clear();
            txtDeneme.Clear();
            IstatistikGuncelle();
            txtDeneme.Focus();
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (yonetici.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"tus_kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                yonetici.DosyayaKaydet(dialog.FileName);
                MessageBox.Show("Kayıtlar dosyaya kaydedildi:\n" + dialog.FileName, "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kayıt durumunu gösteren göstergeyi ve butonları günceller
        private void DurumuGuncelle()
        {
            bool aktif = yonetici.KayitAktif;
            lblDurum.Text = aktif ? "● KAYIT AÇIK" : "■ KAYIT KAPALI";
            lblDurum.ForeColor = aktif ? Color.Red : Color.Gray;
            btnBaslat.Enabled = !aktif;
            btnDurdur.Enabled = aktif;
            Text = aktif ? "Key Event Logger — Kayıt yapılıyor" : "Key Event Logger";
        }

        private void IstatistikGuncelle()
        {
            string enSik = string.Join(", ",
                yonetici.EnSikKullanilanlar(5).Select(x => $"{x.Tus} ({x.Adet})"));

            lblIstatistik.Text = $"Toplam tuş basımı: {yonetici.ToplamTus}" +
                                 (enSik == "" ? "" : $"     |     En sık: {enSik}");
        }
    }
}