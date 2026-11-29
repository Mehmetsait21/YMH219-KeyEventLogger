namespace KeyEventLogger
{
    // Tek bir klavye olayını (zaman, olay türü, tuş adı) temsil eder
    public class TusKaydi
    {
        public DateTime Zaman { get; }
        public string OlayTuru { get; }   // "KeyDown" veya "KeyUp"
        public string TusAdi { get; }

        public TusKaydi(DateTime zaman, string olayTuru, string tusAdi)
        {
            Zaman = zaman;
            OlayTuru = olayTuru;
            TusAdi = tusAdi;
        }

        // Liste ve dosyada görünecek kayıt biçimi
        public override string ToString() =>
            $"[{Zaman:dd.MM.yyyy HH:mm:ss.fff}]  {OlayTuru,-7}  {TusAdi}";
    }
}
