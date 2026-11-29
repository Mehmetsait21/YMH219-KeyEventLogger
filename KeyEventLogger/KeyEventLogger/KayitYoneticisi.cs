namespace KeyEventLogger
{
    // Kayıt durumunu, kayıt listesini, istatistikleri ve dosyaya yazmayı yönetir
    public class KayitYoneticisi
    {
        private readonly List<TusKaydi> kayitlar = new List<TusKaydi>();

        public IReadOnlyList<TusKaydi> Kayitlar => kayitlar;
        public bool KayitAktif { get; private set; }

        public void Baslat() => KayitAktif = true;
        public void Durdur() => KayitAktif = false;
        public void Temizle() => kayitlar.Clear();

        // Kayıt açıksa yeni kaydı ekleyip döndürür; kapalıysa null döndürür
        public TusKaydi? Ekle(string olayTuru, Keys tus, Keys degistiriciler)
        {
            if (!KayitAktif) return null;

            var kayit = new TusKaydi(DateTime.Now, olayTuru, TusAdiOlustur(tus, degistiriciler));
            kayitlar.Add(kayit);
            return kayit;
        }

        // Toplam tuş basımı (yalnızca KeyDown olayları sayılır)
        public int ToplamTus => kayitlar.Count(k => k.OlayTuru == "KeyDown");

        // En sık basılan tuşlar
        public IEnumerable<(string Tus, int Adet)> EnSikKullanilanlar(int adet) =>
            kayitlar.Where(k => k.OlayTuru == "KeyDown")
                    .GroupBy(k => k.TusAdi)
                    .OrderByDescending(g => g.Count())
                    .Take(adet)
                    .Select(g => (g.Key, g.Count()));

        // Kayıtları .txt dosyasına yazar
        public void DosyayaKaydet(string yol)
        {
            using var yazici = new StreamWriter(yol);
            yazici.WriteLine("Key Event Logger - Tuş Kayıtları");
            yazici.WriteLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            yazici.WriteLine($"Toplam tuş basımı: {ToplamTus}");
            yazici.WriteLine(new string('-', 60));
            foreach (var kayit in kayitlar)
                yazici.WriteLine(kayit);
        }

        // Ctrl/Alt/Shift ile basılan tuşları "Ctrl+Shift+A" biçiminde yazar
        private static string TusAdiOlustur(Keys tus, Keys degistiriciler)
        {
            var parcalar = new List<string>();
            bool sadeceDegistirici = tus is Keys.ControlKey or Keys.ShiftKey or Keys.Menu;

            if (!sadeceDegistirici)
            {
                if (degistiriciler.HasFlag(Keys.Control)) parcalar.Add("Ctrl");
                if (degistiriciler.HasFlag(Keys.Alt)) parcalar.Add("Alt");
                if (degistiriciler.HasFlag(Keys.Shift)) parcalar.Add("Shift");
            }

            parcalar.Add(tus switch
            {
                Keys.ControlKey => "Ctrl",
                Keys.ShiftKey => "Shift",
                Keys.Menu => "Alt",
                Keys.Enter => "Enter",
                Keys.Space => "Boşluk",
                Keys.Back => "Backspace",
                >= Keys.D0 and <= Keys.D9 => ((int)tus - (int)Keys.D0).ToString(),
                _ => tus.ToString()
            });

            return string.Join("+", parcalar);
        }
    }
}