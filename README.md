# Key Event Logger (YMH219-KeyEventLogger)

Klavye olaylarının (KeyDown / KeyUp) nasıl yakalandığını ve işlendiğini gösteren
eğitsel bir Windows Forms uygulaması. Uygulama penceresi aktifken basılan tuşlar,
zaman bilgisiyle birlikte listelenir ve istenirse .txt dosyasına kaydedilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

> **Kapsam ve güvenlik:** Bu uygulama gerçek bir sistem keylogger'ı değildir.
> Yalnızca kendi penceresi odaktayken formun KeyDown/KeyUp olaylarını kullanır.
> Global keyboard hook, arka planda/gizli çalışma, başlangıçta otomatik açılma
> veya ağ üzerinden veri gönderme yoktur.

## Kullanılan Teknolojiler
- C# / .NET 9
- Windows Forms (KeyDown, KeyUp, KeyPreview)
- System.IO (StreamWriter) — dosyaya kaydetme
- LINQ — istatistik hesaplama
- Ek NuGet paketi kullanılmamıştır

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-KeyEventLogger.git`
3. `KeyEventLogger/KeyEventLogger.sln` dosyasını Visual Studio ile açın.
4. F5 ile çalıştırın.

## Özellikler
- Başlat / Durdur butonları ile kayıt kontrolü
- Kayıt durumunu gösteren renkli gösterge (● KAYIT AÇIK / ■ KAYIT KAPALI)
- Basılan tuşun adı ve milisaniye hassasiyetinde zaman bilgisi
- Ctrl / Alt / Shift kombinasyonlarının gösterimi (ör. `Ctrl+Shift+S`)
- Basılı tutulan tuşun tekrarlarının tek kayıt olarak sayılması
- İsteğe bağlı KeyUp olaylarının da kaydedilmesi
- Temizle butonu (onay sorularak)
- Kayıtları .txt dosyasına kaydetme
- Toplam tuş sayısı ve en sık kullanılan 5 tuşun istatistiği

## Ekran Görüntüleri

### Kayıt Açıkken
![Kayıt açık](screenshots/1.png)

### Kayıt Kapalı / KeyUp Olayları
![Kayıt kapalı](screenshots/2.png)

### Kaydedilen .txt Dosyası
![Kayıt dosyası](screenshots/3.png)

## Proje Yapısı
- `TusKaydi.cs` — Tek bir tuş olayını (zaman, olay türü, tuş adı) temsil eder
- `KayitYoneticisi.cs` — Kayıt durumu, kayıt listesi, istatistikler ve dosyaya yazma
- `Form1.cs` — Klavye olaylarının yakalanması ve arayüz güncellemeleri

## Bilinen Sınırlamalar / Geliştirme Notları
- Türkçe karakter tuşları (ğ, ü, ş, ı, ö, ç) klavye düzenine göre `Oem1`, `Oem7` gibi
  sistem adlarıyla görünebilir.
- Tab tuşu Windows Forms tarafından kontroller arası geçiş için kullanıldığından kaydedilmez.
- Tarih/saat aralığına göre filtreleme eklenmemiştir.

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541087
