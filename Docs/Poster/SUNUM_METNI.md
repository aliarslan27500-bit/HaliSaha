# Koridor Sunumu – 4 Dakikalık Konuşma Metni

> Hedef süre: **3,5 dakika** (4 dakikalık sınırın altında kalın, soru için zaman kalsın).
> Her bölümde posterdeki ilgili alanı **elinizle gösterin**. Ezberlemeyin, maddeleri kendi cümlelerinizle anlatın.

---

### 0:00 – 0:20 | Giriş (Başlık alanı)
"Merhaba, ben **Ali Arslan**. Projem **Halı Saha Yönetim Sistemi**. C# ve Windows Forms ile geliştirdiğim bir masaüstü uygulaması. Bir halı saha işletmesinin rezervasyon, saha, müşteri ve ödeme işlerini tek panelden yönetmesini sağlıyor."

### 0:20 – 1:00 | Problem ve Amaç (Bölüm 2)
"Halı sahaların çoğu hâlâ defter ve telefonla çalışıyor. Bunun sonucunda üç sorun çıkıyor:
- Aynı saate **iki takım birden** yazılabiliyor,
- **Ödemeler unutuluyor**, alacak kaçıyor,
- İşletmeci **ne kadar kazandığını** ve hangi sahanın ne kadar dolu olduğunu bilemiyor.

Benim sistemim bu sorunları çözüyor. Hedef kitle: halı saha işletmecileri ve personeli."

### 1:00 – 1:50 | Mimari ve Teknolojiler (Bölüm 3)
"Uygulama **katmanlı** bir yapıda:
- Kullanıcı giriş ekranından girince **FrmMain** adlı ana pencere açılıyor. Sol menüden seçilen sayfa bu pencerenin içinde açılıyor; yani uygulama tek pencerede çalışıyor.
- Formlar veriye doğrudan dokunmuyor. Hepsi **DataService** adlı tek bir sınıf üzerinden ilerliyor. Çakışma, bakım ve ödeme kuralları burada.
- Veriler **SQL Server** veritabanında tutuluyor. ADO.NET ile **parametreli sorgular** kullandım. SQL kodları formlarda değil, tek yerde: DataService sınıfında.

Teknoloji olarak C#, .NET Framework 4.8 ve Windows Forms kullandım. Grafikler için hiçbir ek kütüphane kullanmadım; **GDI+ ile kendim çizdim**."

### 1:50 – 2:40 | Arayüz (Bölüm 4)
"Burada üç ekran görüyorsunuz:
- **Ana sayfa:** bugünkü rezervasyon sayısı, şu an dolu ve müsait sahalar, günlük gelir ve bildirimler.
- **Takvim:** saatler ve sahalar tablo hâlinde. Yeşil müsait, kırmızı dolu, sarı bakımda. Yeşil bir hücreye çift tıklayınca o saat için rezervasyon formu hazır dolu açılıyor.
- **Raporlar:** seçilen tarih aralığında günlük rezervasyon sayısı, gelir grafiği ve saha kullanım oranı. Raporlar Excel'e CSV olarak aktarılabiliyor."

### 2:40 – 3:20 | Durum ve Çıktılar (Bölüm 5)
"Projede **17 form** ve yaklaşık **13 bin satır** kod. İş kurallarını test ettim:
- Dolu bir saate kayıt denediğimde sistem **engelliyor**,
- Bakımdaki sahaya ve geçmiş saate rezervasyon **yapılamıyor**,
- Ödeme tahsil edilince rezervasyonun ödeme durumu **otomatik güncelleniyor**.

Somut fayda: çift rezervasyon riski ortadan kalkıyor, kaçan ödeme kalmıyor ve işletmeci gelirini grafikle takip edebiliyor."

### 3:20 – 3:35 | Kapanış (Bölüm 6)
"Sağ alttaki QR kodları okutarak **tanıtım videosunu** izleyebilir, **kaynak koduma** GitHub'dan ulaşabilirsiniz. Dinlediğiniz için teşekkürler, sorularınızı alabilirim."

---

## Olası Sorular ve Kısa Cevaplar

| Soru | Cevap |
|---|---|
| Neden web değil de masaüstü? | İşletme tek bilgisayardan yönetiliyor. İnternet kesilse de çalışması gerekiyor. Ders kapsamında da WinForms öğrendik. |
| Çakışma kontrolü nasıl çalışıyor? | Aynı saha ve aynı günde, iptal edilmemiş bir kayıt varsa ve saat aralıkları kesişiyorsa (yeni başlangıç < eski bitiş **ve** yeni bitiş > eski başlangıç) kayda izin vermiyor. |
| Veriler kapanınca kayboluyor mu? | Hayır, SQL Server'daki HaliSahaDB veritabanında kalıcı olarak duruyor. |
| SQL'e nasıl bağlandın? | ADO.NET ile (SqlConnection, SqlCommand, SqlDataReader). SQL Injection'a karşı **parametreli sorgu** kullanıyorum. |
| Grafikleri nasıl çizdin? | Panel'in Paint olayında GDI+ ile sütunları ve çizgileri kendim çiziyorum. Hazır grafik kütüphanesi kullanmadım. |
| Projeyi nasıl geliştirirsin? | Şifreleri hash'leme, SMS ile maç hatırlatma, müşterilerin online rezervasyon yapabileceği bir web/mobil ekran. |
