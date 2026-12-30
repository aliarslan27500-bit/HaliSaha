# Halı Saha Yönetim Sistemi — Proje Dokümanı

**Teknoloji:** C# • Windows Forms • .NET Framework 4.8 • Visual Studio 2019 / 2022
**Aşama:** 2. aşama → Arayüz + SQL Server (LocalDB) + ADO.NET

---

## 1. Hızlı Başlangıç

1. `HaliSahaYonetim.sln` dosyasını Visual Studio ile açın.
2. **F5** ile çalıştırın. NuGet paketi veya ek kütüphane gerekmez.
3. Giriş: **admin / admin123**
4. Formları tasarım ekranında açmak için Solution Explorer'da `Forms` klasöründeki forma çift tıklayın.

> .NET Framework 4.8 hedef paketi yoksa: Proje → Özellikler → Hedef çerçeve → 4.7.2 seçebilirsiniz.

---

## 2. Klasör Yapısı

```
HaliSaha/
│  HaliSahaYonetim.sln
├─ Docs/
│     PROJE_DOKUMANI.md          ← Bu dosya
│     KONTROL_LISTESI.md         ← Tüm formlardaki kontrol isimleri
├─ Database/
│     HaliSahaDB.sql             ← Tablolar (program ilk açılışta kurar)
└─ HaliSahaYonetim/
   │  Program.cs                 ← Başlangıç: FrmLogin açılır, Türkçe tarih/para biçimi
   │  App.config                 ← SQL Server bağlantı cümlesi
   ├─ Forms/                     ← 17 form (.cs + .Designer.cs + .resx)
   ├─ Controls/                  ← Kod ile oluşturulan kart kontrolleri
   │     FieldCard.cs            ← Sahalar sayfasındaki saha kartı (çizilmiş halı saha görseli)
   │     FieldStatusCard.cs      ← Dashboard saha durum kartı
   │     TeamCard.cs             ← Takım kartı
   │     NotificationItem.cs     ← Bildirim satırı
   ├─ Models/                    ← Veri sınıfları (ileride tabloların karşılığı)
   │     Field, Customer, Team, Reservation, Payment, Notification, AppUser, BusinessSettings, Statuses
   ├─ Data/
   │     SampleData.cs           ← İlk kurulumda eklenen örnek kayıtlar
   │     Db.cs                   ← ADO.NET yardımcısı (bağlantı, parametreli komut, transaction)
   │     DbInitializer.cs        ← Veritabanını ve tabloları ilk açılışta kurar
   │     DataService.cs          ← Formların veriye ulaştığı TEK sınıf
   ├─ Helpers/
   │     UiTheme.cs              ← Renk paleti
   │     UiHelper.cs             ← Yuvarlak köşe, modern tablo, durum rozetleri, placeholder
   │     ChartHelper.cs          ← Kütüphanesiz grafik çizimi (sütun, çizgi, yatay çubuk)
   │     PageNavigator.cs        ← Sayfa geçişleri
   ├─ Images/                    ← (Boş) logo / fotoğraf eklemek için
   └─ Resources/                 ← (Boş) ek kaynaklar için
```

**Katmanlar:**

```
 FORM (arayüz)  ──►  DataService  ──►  Db (ADO.NET)  ──►  SQL Server (HaliSahaDB)
```

Formlar veriye doğrudan dokunmaz, sadece `DataService` metotlarını çağırır. SQL sorguları formlarda değil bu sınıftadır.

---

## 3. Formlar

| Form | Tür | Görevi |
|---|---|---|
| **FrmLogin** | Pencere | Giriş ekranı. Solda çizilmiş halı saha + marka, sağda giriş formu |
| **FrmMain** | Ana pencere (kabuk) | Sidebar menü + üst bar + içerik alanı. Diğer sayfalar bunun içinde açılır |
| FrmDashboard | Sayfa | 4 istatistik kartı, saha durum kartları, bugünkü rezervasyonlar, bildirimler |
| FrmReservations | Sayfa | Filtreler + rezervasyon tablosu, 👁 ✏ 🗑 işlemleri |
| **FrmAddReservation** | Diyalog | Yeni / düzenle / görüntüle. Sağda canlı "Rezervasyon Özeti" ve müsaitlik kontrolü |
| FrmCalendar *(ek)* | Sayfa | Saat × saha takvimi. Yeşil müsait, kırmızı dolu, sarı bakımda, gri geçmiş |
| FrmFields | Sayfa | Saha kartları (Rezervasyon Yap / Detay) |
| FrmCustomers | Sayfa | Müşteri arama, filtre, tablo, düzenle / sil |
| FrmAddCustomer *(ek)* | Diyalog | Yeni müşteri / müşteri düzenle |
| FrmAddField *(ek)* | Diyalog | Yeni saha ekleme |
| FrmTeams | Sayfa | Takım kartları, arama, sıralama |
| FrmAddTeam *(ek)* | Diyalog | Yeni takım ekleme |
| FrmPayments | Sayfa | Ödeme kartları, filtreler, ödeme hareketleri, "Tahsil Et", CSV |
| FrmReports | Sayfa | Filtreler, 4 rapor kartı, 3 grafik, CSV |
| FrmIncome | Sayfa | Günlük / Haftalık / Aylık / Yıllık gelir, grafik, dönem tablosu |
| FrmSettings | Sayfa | İşletme bilgileri, çalışma saatleri, saha ücretleri, bildirim ayarları |
| FrmProfile *(ek)* | Sayfa | Sağ üst profil menüsündeki "Profilim" |

*(ek)* ile işaretliler isteğinizde listelenmeyen ama menü / buton karşılığı olan formlardır.

Tüm kontrol isimleri için: **`Docs/KONTROL_LISTESI.md`**

---

## 4. Ekran Düzeni

```
┌────────────┬──────────────────────────────────────────────────────────┐
│ ⚽ HALI SAHA│ Sayfa Başlığı            29 Eylül 2026   🔔(4)  (A) Admin ▾│ ← pnlTopBar (Dock=Top, 64px)
│ YÖNETİM SİS├──────────────────────────────────────────────────────────┤
│ ANA MENÜ   │                                                          │
│▌🏠 Ana Sayfa│                                                          │
│ 📅 Rezerv.  │          pnlContent (Dock=Fill, Padding=20)              │
│ 🗓 Takvim   │          Seçilen sayfa formu burada açılır               │
│ ⚽ Sahalar  │                                                          │
│ ...        │                                                          │
│ 🚪 Çıkış    │                                                          │
└────────────┴──────────────────────────────────────────────────────────┘
 pnlSidebar (Dock=Left, 240px)
```

- Seçili menü: daha açık lacivert arka plan + kalın yazı + solda **yeşil çizgi** (`pnlMenuIndicator`). Kullanıcı hangi sayfada olduğunu hemen görür.
- Üst barda sayfa başlığı ve "Halı Saha / Sayfa" yol bilgisi (breadcrumb) bulunur.
- Sağ üstteki profil alanına tıklanınca **Profilim / Ayarlar / Çıkış** menüsü (`cmsProfile`) açılır.
- 🔔 zile tıklanınca son bildirimler açılır menü olarak gelir.
- Ana form ekranı kaplayacak şekilde (Maximized) açılır. Küçültüldüğünde **MinimumSize 1150×680** sayesinde kontroller taşmaz.

### Renk paleti (`Helpers/UiTheme.cs`)

| Renk | RGB | Kullanım |
|---|---|---|
| Koyu lacivert | 15, 23, 42 | Sidebar, diyalog başlığı, özet kartı |
| Koyu gri | 31, 41, 55 | Başlık ve metinler |
| Açık gri | 243, 244, 246 | İçerik arka planı |
| Beyaz | 255, 255, 255 | Kartlar, tablolar |
| **Yeşil** | 22, 163, 74 | Müsait, Onaylandı, Ödendi, ana butonlar |
| **Kırmızı** | 220, 38, 38 | Dolu, İptal, Ödenmedi, Ödeme Bekliyor |
| **Sarı** | 234, 179, 8 | Bakımda, Bekliyor, Kısmi ödeme |
| Mavi | 37, 99, 235 | Tamamlandı, bilgi |

Durum metni → renk eşleşmesi tek yerde: `UiHelper.GetStatusColors()`.

### Kartlar, hizalama ve boşluklar
- İstatistik kartları **TableLayoutPanel** içindedir (4 sütun × %25). Pencere büyüse de kartlar **her zaman aynı genişlikte ve aynı hizada** kalır.
- Sayfalardaki bölümler Dock ile yerleştirilmiştir: araç çubuğu `Top`, tablo `Fill`, yan panel `Right`. Bölümler arasındaki 15 px boşluk `pnlGap...` adlı boş panellerle verilir.
- Panel içindeki sağa yaslı butonlar `Anchor = Top, Right`, büyüyen tablolar `Anchor = Top, Bottom, Left, Right`.
- Kart / saha / takım listeleri **FlowLayoutPanel** ile yapılır: pencere daralınca kartlar alt satıra geçer, dışarı taşmaz.

### Yuvarlak köşeler (Designer'ı bozmadan)
Designer'da bir panelin **Tag** özelliğine `card` yazılır. Sayfa açılınca `UiHelper.ApplyRoundedCorners()` bu panelleri yuvarlatır (Region). Aynı metot düz (Flat) butonları da yuvarlatır. `badge` yazılan etiketler hap / daire şeklini alır. Tasarım koduna hiçbir özel kod eklenmez.

### Modern tablolar (`UiHelper.StyleGrid`)
Açık gri başlık, 42 px satır, sadece yatay çizgiler, **satır üzerine gelince yeşilimsi hover**, "Onaylandı / Bekliyor / İptal" gibi değerler **renkli rozet** olarak çizilir (CellPainting). İşlem kolonları (👁 ✏ 🗑) üzerinde el imleci çıkar.

### Hover efektleri
Butonlarda `FlatAppearance.MouseOverBackColor` (Designer özelliği), menüde açık lacivert, tabloda satır hover, profil alanında arka plan değişimi.

### Grafikler (`Helpers/ChartHelper.cs`)
Ek kütüphane kullanılmadı. Grafikler bir Panel'in **Paint** olayında GDI+ ile çizilir: sütun grafiği, dolgulu çizgi grafiği, yatay yüzde çubukları. Pencere boyutu değişince yeniden çizilir.

### İkonlar
Emoji kullanıldı (⚽ 📅 👥 💳 📊 ...). Windows 10/11'de Segoe UI Emoji yazı tipiyle tek renk görünür. Görseller (saha, takım logosu, avatar) kod ile çizildiği için projede resim dosyası yoktur.

---

## 5. Visual Studio Designer Uyumluluğu

- Tüm tasarım `*.Designer.cs` → `InitializeComponent()` içindedir; standart Designer biçimindedir. Formlar tasarım ekranında açılır, sürükle-bırak ile düzenlenebilir.
- **Designer'a özel kontrol (UserControl) konmadı.** Özel kontroller proje derlenmeden tasarım ekranında hata verebilir. `Controls` klasöründeki kartlar sadece **çalışma anında kod ile** oluşturulur.
- Veri yükleme, stil verme ve kart oluşturma yapıcı metotta değil **`Load` olayında** yapılır (Designer `Load`'u çalıştırmaz).
- Dinamik bölümler (saha kartları, takım kartları, takvim sütunları) tasarım ekranında boş görünür; bu normaldir, veri geldiğinde dolar.
- Bir kontrolü seçmekte zorlanırsanız Belge Anahattı'nı kullanın: Görünüm → Diğer Pencereler → Document Outline.

---

## 6. Sayfa Geçişleri

```
FrmLogin ──(admin/admin123)──► FrmMain
                                 │
   Menü butonu        ─► OpenPage(new FrmXxx())  → pnlContent içinde açılır
   Sayfadan sayfaya   ─► PageNavigator.Open(new FrmXxx())
   Yeni / düzenle     ─► new FrmAddReservation().ShowDialog()  → OK dönerse liste yenilenir
                                 │
   Çıkış / Profil ▾ Çıkış  ─► onay → FrmLogin tekrar görünür
   Pencere X               ─► onay → uygulama kapanır
```

Örnek akışlar:
- Dashboard **+ Yeni Rezervasyon** → FrmAddReservation → kaydet → kartlar ve tablo güncellenir.
- Takvimde **müsait hücreye çift tıkla** → saha, tarih ve saat hazır gelmiş FrmAddReservation.
- Sahalar → müsait sahada **Rezervasyon Yap** → o saha seçili rezervasyon formu.
- Ödemeler → **Tahsil Et** → ödeme yöntemi seç → ödeme "Ödendi" olur, rezervasyonun ödeme durumu güncellenir.

---

## 7. Şu An Çalışan Özellikler

| Özellik | Durum |
|---|---|
| Giriş / çıkış, profil menüsü, bildirim menüsü, canlı saat | ✔ |
| Rezervasyon ekleme, düzenleme, görüntüleme, silme | ✔ (SQL Server) |
| Saat çakışması ve bakımdaki saha kontrolü | ✔ |
| Rezervasyon filtreleri (tarih, saha, saat, durum, arama) | ✔ |
| Takvim görünümü + çift tıkla rezervasyon | ✔ |
| Müşteri ekle / düzenle / sil / ara | ✔ (SQL Server) |
| Takım arama ve sıralama | ✔ |
| Ödeme tahsil etme, filtreler, CSV dışa aktarma | ✔ |
| Raporlar ve gelir takibi (grafikler dahil) | ✔ |
| Ayarları kaydetme (saatler, ücretler, bildirimler) | ✔ (SQL Server) |
| Saha ekle / takım ekle | ✔ (SQL Server) |
| SQL Server bağlantısı | ✔ |

> Kayıtlar SQL Server veritabanında kalıcıdır; uygulama kapanınca kaybolmaz.

---

## 8. Veritabanı

- Sunucu: `(localdb)\MSSQLLocalDB`, veritabanı: `HaliSahaDB` (SSMS'te Windows kimlik doğrulamasıyla açılır).
- İlk açılışta veritabanı yoksa `DbInitializer` oluşturur, `Database/HaliSahaDB.sql` tablolarını kurar, örnek kayıtları bir kez ekler.
- Başka sunucu için `App.config` içindeki `Data Source` değiştirilir.
- Tablolar: Rezervasyonlar, Musteriler, Sahalar, Takimlar, Odemeler, Kullanicilar, Ayarlar, Bildirimler.
- Tüm sorgular parametrelidir; birlikte kaydedilmesi gereken işlemler transaction içindedir.

---

## 9. Sunumda Anlatılabilecek Noktalar

- **Tek pencere mimarisi:** FrmMain kabuk, sayfalar `TopLevel = false` ile içerik paneline yerleşiyor.
- **Katmanlı yapı:** Form → DataService → SQL Server. Sorgular tek yerde.
- **Designer dostu tasarım:** Görsel iyileştirmeler (yuvarlak köşe, rozet, hover) Designer koduna dokunmadan `Load` sırasında uygulanıyor.
- **Kütüphanesiz grafikler:** GDI+ ile Paint olayında çizim.
- **İş kuralları:** Saat çakışması, bakımdaki saha, geçmiş saate rezervasyon engeli, kısmi ödeme.
