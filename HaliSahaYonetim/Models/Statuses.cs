namespace HaliSahaYonetim.Models
{
    /// <summary>
    /// Durum metinleri tek yerde tutulur. Veritabanına geçildiğinde
    /// bu değerler NVARCHAR kolonlarda aynen saklanabilir.
    /// </summary>
    public static class ReservationStatus
    {
        public const string Onaylandi = "Onaylandı";
        public const string Bekliyor = "Bekliyor";
        public const string Iptal = "İptal";
        public const string Tamamlandi = "Tamamlandı";

        public static readonly string[] All = { Onaylandi, Bekliyor, Tamamlandi, Iptal };
    }

    public static class PaymentStatus
    {
        public const string Odendi = "Ödendi";
        public const string Odenmedi = "Ödenmedi";
        public const string Kismi = "Kısmi";

        public static readonly string[] All = { Odendi, Odenmedi, Kismi };
    }

    public static class PaymentMethods
    {
        public const string Nakit = "Nakit";
        public const string KrediKarti = "Kredi Kartı";
        public const string BankaKarti = "Banka Kartı";
        public const string HavaleEft = "Havale/EFT";

        public static readonly string[] All = { Nakit, KrediKarti, BankaKarti, HavaleEft };
    }

    public static class PaymentRecordStatus
    {
        public const string Tamamlandi = "Ödendi";
        public const string Bekliyor = "Ödeme Bekliyor";
        public const string Iade = "İade Edildi";

        public static readonly string[] All = { Tamamlandi, Bekliyor, Iade };
    }

    public static class FieldStatus
    {
        public const string Musait = "Müsait";
        public const string Dolu = "Dolu";
        public const string Bakimda = "Bakımda";
    }
}
