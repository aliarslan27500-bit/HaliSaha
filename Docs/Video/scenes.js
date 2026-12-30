/* =====================================================================
   HALI SAHA YÖNETİM SİSTEMİ – REKLAM VİDEOSU SAHNELERİ (en fazla 1:30)
   cap   : seslendirilen ve altyazıda görünen cümle
   head  : ekrandaki büyük başlık (*yıldızlı* kısım yeşil vurgulanır)
   pose  : sunucunun hareketi -> wave | worried | point | present | thumbs
   Uygulama sahneleri (type: "shot"):
     ui   : canlı çizilen uygulama ekranı (resim değil!)
            dash   -> Ana Sayfa: sayaçlar, saha durumu, bugünkü maçlar
            resOk  -> Yeni Rezervasyon: alanlar yazılır, ücret hesaplanır, kaydedilir
            resErr -> Dolu saate kayıt denemesi: sistem engeller
            cal    -> Renkli takvim: boş saate çift tıklama
            pay    -> Ödemeler: "Tahsil Et" tıklanır, sayaçlar güncellenir
            rep    -> Raporlar: grafikler, Excel'e aktarma
     tone : "red" ise başlık kırmızı vurgulanır
   Metni değiştirip VIDEO_OLUSTUR.ps1'i çalıştırmanız yeterli.
   video.html dosyasını tarayıcıda açarsanız sessiz önizleme oynar.
   ===================================================================== */
window.SCENES = [
  { "type": "hook", "pose": "wave",
    "head": "Halı sahanız *hâlâ defterde* mi?",
    "steps": [ { "cap": "Halı sahanızı hâlâ defterle mi yönetiyorsunuz?" } ] },

  { "type": "pain", "pose": "worried",
    "steps": [
      { "stamp": false, "cap": "Çakışan rezervasyonlar, unutulan ödemeler, kaybolan gelirler..." },
      { "stamp": true, "pose": "thumbs", "cap": "Artık hepsine son!" }
    ] },

  { "type": "reveal", "pose": "present",
    "head": "Tüm işletmeniz *tek ekranda*",
    "steps": [ { "cap": "Karşınızda Halı Saha Yönetim Sistemi! Tüm işletmeniz, tek bir ekranda." } ] },

  { "type": "shot", "pose": "point", "head": "Her şey *bir bakışta*", "ui": "dash",
    "steps": [ { "cap": "Günün özeti, sahaların anlık durumu ve günlük gelir; hepsi bir bakışta." } ] },

  { "type": "shot", "pose": "point", "head": "Saniyeler içinde *rezervasyon*", "ui": "resOk",
    "steps": [ { "cap": "Yeni rezervasyon saniyeler içinde hazır, ücret otomatik hesaplanır." } ] },

  { "type": "shot", "pose": "point", "tone": "red", "head": "Çift rezervasyona *son!*", "ui": "resErr",
    "steps": [ { "cap": "Dolu saate kayıt mı? Sistem anında uyarır. Çift rezervasyon tarihe karışıyor!" } ] },

  { "type": "shot", "pose": "point", "head": "Renkli *akıllı takvim*", "ui": "cal",
    "steps": [ { "cap": "Hangi saha ne zaman boş, tek bakışta görün. Çift tıklayın, rezervasyon hazır." } ] },

  { "type": "shot", "pose": "point", "head": "Tek tıkla *tahsilat*", "ui": "pay",
    "steps": [ { "cap": "Bekleyen ödemeleri tek tıkla tahsil edin, hiçbir alacak kaçmasın." } ] },

  { "type": "shot", "pose": "point", "head": "Grafikli *raporlar*", "ui": "rep",
    "steps": [ { "cap": "Gelirinizi ve saha doluluğunu grafiklerle takip edin, raporları Excel'e aktarın." } ] },

  { "type": "grid", "pose": "present", "head": "Hepsi *tek panelde*",
    "steps": [ { "cap": "Sahalar, müşteriler, takımlar ve gelir takibi; hepsi tek panelde." } ] },

  { "type": "end", "pose": "thumbs",
    "steps": [ { "cap": "Halı Saha Yönetim Sistemi. Sahanız sizde, gerisi bizde!" } ] }
];
