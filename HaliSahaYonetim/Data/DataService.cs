using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Data
{
    /// <summary>
    /// VERİ SERVİSİ (SQL Server + ADO.NET)
    ///
    /// Formlar veriye SADECE bu sınıf üzerinden ulaşır, SQL bilmezler.
    /// Tüm sorgular PARAMETRELİDİR (@Id, @Name ...), bu sayede SQL Injection yapılamaz.
    /// Bağlantı ve komut çalıştırma: Data/Db.cs
    /// </summary>
    public static class DataService
    {
        public static AppUser CurrentUser { get; private set; }

        private static BusinessSettings settings;   // Ayarlar sık okunduğu için bir kez okunup saklanır

        #region Kullanıcı / Ayarlar

        public static AppUser Login(string username, string password)
        {
            // Şifrede büyük / küçük harf ayrımı için CS (Case Sensitive) karşılaştırma
            CurrentUser = Db.Query(
                "SELECT * FROM Kullanicilar WHERE Username COLLATE Latin1_General_CI_AS = @U AND Password COLLATE Latin1_General_BIN2 = @P",
                dr => new AppUser
                {
                    Username = Text(dr, "Username"),
                    Password = Text(dr, "Password"),
                    FullName = Text(dr, "FullName"),
                    Role = Text(dr, "Role"),
                    Email = Text(dr, "Email"),
                    Phone = Text(dr, "Phone")
                },
                "@U", username.Trim(), "@P", password).FirstOrDefault();
            return CurrentUser;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        /// <summary>Profil sayfasındaki bilgileri kaydeder.</summary>
        public static void SaveUser(AppUser u)
        {
            Db.Execute("UPDATE Kullanicilar SET FullName=@N, Email=@E, Phone=@T, Password=@P WHERE Username=@U",
                "@N", Cut(u.FullName, 100), "@E", Cut(u.Email, 100), "@T", Cut(u.Phone, 30), "@P", u.Password, "@U", u.Username);
        }

        public static BusinessSettings GetSettings()
        {
            if (settings == null)
                settings = Db.Query("SELECT * FROM Ayarlar WHERE SettingsId=1", dr => new BusinessSettings
                {
                    BusinessName = Text(dr, "BusinessName"),
                    Phone = Text(dr, "Phone"),
                    Email = Text(dr, "Email"),
                    Address = Text(dr, "Address"),
                    OpenHour = (int)dr["OpenHour"],
                    CloseHour = (int)dr["CloseHour"],
                    OpenOnWeekends = (bool)dr["OpenOnWeekends"],
                    OpenOnHolidays = (bool)dr["OpenOnHolidays"],
                    DefaultDuration = (int)dr["DefaultDuration"],
                    NotifyNewReservation = (bool)dr["NotifyNewReservation"],
                    NotifyPendingPayment = (bool)dr["NotifyPendingPayment"],
                    NotifyMaintenance = (bool)dr["NotifyMaintenance"],
                    SmsReminder = (bool)dr["SmsReminder"],
                    ReminderMinutes = (int)dr["ReminderMinutes"]
                }).First();
            return settings;
        }

        public static void SaveSettings(BusinessSettings s)
        {
            Db.Execute(@"UPDATE Ayarlar SET BusinessName=@Name, Phone=@Phone, Email=@Email, Address=@Address,
                                OpenHour=@Open, CloseHour=@Close, OpenOnWeekends=@Weekend, OpenOnHolidays=@Holiday,
                                DefaultDuration=@Duration, NotifyNewReservation=@N1, NotifyPendingPayment=@N2,
                                NotifyMaintenance=@N3, SmsReminder=@Sms, ReminderMinutes=@Minutes
                         WHERE SettingsId=1",
                "@Name", Cut(s.BusinessName, 100), "@Phone", Cut(s.Phone, 30), "@Email", Cut(s.Email, 100), "@Address", Cut(s.Address, 500),
                "@Open", s.OpenHour, "@Close", s.CloseHour, "@Weekend", s.OpenOnWeekends, "@Holiday", s.OpenOnHolidays,
                "@Duration", s.DefaultDuration, "@N1", s.NotifyNewReservation, "@N2", s.NotifyPendingPayment,
                "@N3", s.NotifyMaintenance, "@Sms", s.SmsReminder, "@Minutes", s.ReminderMinutes);
            settings = null;   // sonraki okumada tablodan tazelensin
        }

        /// <summary>İşletme o gün kapalıysa nedenini, açıksa null döndürür (Ayarlar: hafta sonu / resmi tatil).</summary>
        public static string GetClosedReason(DateTime date)
        {
            BusinessSettings s = GetSettings();
            bool weekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
            if (weekend && !s.OpenOnWeekends) return "İşletme hafta sonu kapalı.";

            // Tarihi sabit olan resmi tatiller (dini bayramlar her yıl değiştiği için dahil değil)
            string[] holidays = { "01.01", "23.04", "01.05", "19.05", "15.07", "30.08", "29.10" };
            if (!s.OpenOnHolidays && holidays.Contains(date.Day.ToString("00") + "." + date.Month.ToString("00")))
                return "İşletme resmi tatilde kapalı.";
            return null;
        }

        #endregion

        #region Sahalar

        public static List<Field> GetFields()
        {
            return Db.Query("SELECT * FROM Sahalar ORDER BY FieldId", ReadField);
        }

        public static Field GetField(int id)
        {
            return Db.Query("SELECT * FROM Sahalar WHERE FieldId=@Id", ReadField, "@Id", id).FirstOrDefault();
        }

        private static Field ReadField(SqlDataReader dr)
        {
            return new Field
            {
                Id = (int)dr["FieldId"],
                Name = Text(dr, "Name"),
                FieldType = Text(dr, "FieldType"),
                HourlyPrice = (decimal)dr["HourlyPrice"],
                NightPrice = (decimal)dr["NightPrice"],
                IsIndoor = (bool)dr["IsIndoor"],
                HasLighting = (bool)dr["HasLighting"],
                IsUnderMaintenance = (bool)dr["IsUnderMaintenance"],
                Description = Text(dr, "Description")
            };
        }

        public static void AddField(Field f)
        {
            InsertField(f);
            AddNotification(NotificationType.Info, "Yeni saha eklendi: " + f.Name);
        }

        internal static void InsertField(Field f)
        {
            f.Id = Db.ScalarInt(@"INSERT INTO Sahalar (Name, FieldType, HourlyPrice, NightPrice, IsIndoor, HasLighting, IsUnderMaintenance, Description)
                                  VALUES (@Name, @Type, @Day, @Night, @Indoor, @Light, @Maint, @Desc);
                                  SELECT SCOPE_IDENTITY();",
                "@Name", Cut(f.Name, 50), "@Type", f.FieldType, "@Day", f.HourlyPrice, "@Night", f.NightPrice,
                "@Indoor", f.IsIndoor, "@Light", f.HasLighting, "@Maint", f.IsUnderMaintenance, "@Desc", Cut(f.Description, 250));
        }

        /// <summary>Ayarlar sayfasındaki saha ücretlerini kaydeder.</summary>
        public static void UpdateFieldPrices(Field f)
        {
            Db.Execute("UPDATE Sahalar SET HourlyPrice=@Day, NightPrice=@Night WHERE FieldId=@Id",
                "@Day", f.HourlyPrice, "@Night", f.NightPrice, "@Id", f.Id);
        }

        /// <summary>Sahanın ŞU ANKİ durumu: Bakımda / Dolu / Müsait</summary>
        public static string GetFieldStatusNow(Field field)
        {
            if (field.IsUnderMaintenance) return FieldStatus.Bakimda;
            return GetReservationAt(field.Id, DateTime.Today, DateTime.Now.Hour) != null ? FieldStatus.Dolu : FieldStatus.Musait;
        }

        public static int GetTodayReservationCount(int fieldId)
        {
            return Db.ScalarInt("SELECT COUNT(*) FROM Rezervasyonlar WHERE FieldId=@F AND ReservationDate=@D AND Status<>@Iptal",
                "@F", fieldId, "@D", DateTime.Today, "@Iptal", ReservationStatus.Iptal);
        }

        #endregion

        #region Rezervasyonlar

        // Rezervasyon tablosunda sadece Id'ler durur; adlar JOIN ile ilgili tablolardan gelir
        private const string ReservationSelect =
            @"SELECT r.*, f.Name AS FieldName, c.FullName AS CustomerName, ISNULL(t.Name, '-') AS TeamName
              FROM Rezervasyonlar r
              INNER JOIN Sahalar f    ON f.FieldId = r.FieldId
              INNER JOIN Musteriler c ON c.CustomerId = r.CustomerId
              LEFT  JOIN Takimlar t     ON t.TeamId = r.TeamId ";

        private static Reservation ReadReservation(SqlDataReader dr)
        {
            return new Reservation
            {
                Id = (int)dr["ReservationId"],
                Date = (DateTime)dr["ReservationDate"],
                StartHour = (int)dr["StartHour"],
                EndHour = (int)dr["EndHour"],
                FieldId = (int)dr["FieldId"],
                FieldName = Text(dr, "FieldName"),
                CustomerName = Text(dr, "CustomerName"),
                TeamName = Text(dr, "TeamName"),
                Phone = Text(dr, "Phone"),
                HourlyPrice = (decimal)dr["HourlyPrice"],
                PaymentStatus = Text(dr, "PaymentStatus"),
                Status = Text(dr, "Status"),
                Note = Text(dr, "Note")
            };
        }

        /// <summary>Filtrelere göre rezervasyon listesi. Null / boş filtreler dikkate alınmaz.</summary>
        public static List<Reservation> GetReservations(DateTime? date, int? fieldId, int? hour, string status, string search)
        {
            return Db.Query(ReservationSelect +
                @"WHERE (@Date IS NULL OR r.ReservationDate = @Date)
                    AND (@Field IS NULL OR r.FieldId = @Field)
                    AND (@Hour IS NULL OR (@Hour >= r.StartHour AND @Hour < r.EndHour))
                    AND (@Status = '' OR r.Status = @Status)
                    AND (@Search = '' OR CHARINDEX(@Search, c.FullName) > 0 OR CHARINDEX(@Search, t.Name) > 0
                         OR CHARINDEX(REPLACE(@Search, ' ', ''), REPLACE(r.Phone, ' ', '')) > 0)
                  ORDER BY r.ReservationDate DESC, r.StartHour, r.FieldId",
                ReadReservation,
                "@Date", date.HasValue ? (object)date.Value.Date : System.Data.SqlTypes.SqlDateTime.Null,
                "@Field", fieldId.HasValue ? (object)fieldId.Value : System.Data.SqlTypes.SqlInt32.Null,
                "@Hour", hour.HasValue ? (object)hour.Value : System.Data.SqlTypes.SqlInt32.Null,
                "@Status", status ?? "", "@Search", (search ?? "").Trim());
        }

        public static List<Reservation> GetTodayReservations()
        {
            return Db.Query(ReservationSelect + "WHERE r.ReservationDate=@D ORDER BY r.StartHour, r.FieldId",
                ReadReservation, "@D", DateTime.Today);
        }

        public static List<Reservation> GetReservationsBetween(DateTime start, DateTime end)
        {
            return Db.Query(ReservationSelect + "WHERE r.ReservationDate BETWEEN @S AND @E ORDER BY r.ReservationDate, r.StartHour, r.FieldId",
                ReadReservation, "@S", start.Date, "@E", end.Date);
        }

        /// <summary>Takvim için: belirli saha / gün / saatteki rezervasyon (yoksa null).</summary>
        public static Reservation GetReservationAt(int fieldId, DateTime date, int hour)
        {
            return Db.Query(ReservationSelect +
                "WHERE r.FieldId=@F AND r.ReservationDate=@D AND r.Status<>@Iptal AND @H >= r.StartHour AND @H < r.EndHour",
                ReadReservation, "@F", fieldId, "@D", date.Date, "@Iptal", ReservationStatus.Iptal, "@H", hour).FirstOrDefault();
        }

        /// <summary>
        /// SAAT ÇAKIŞMASI KONTROLÜ: aynı saha ve günde, iptal edilmemiş ve saatleri kesişen kayıt var mı?
        /// (Düzenlemede kaydın kendisi hariç tutulur.)
        /// </summary>
        public static bool IsSlotAvailable(int fieldId, DateTime date, int start, int end, int excludeReservationId)
        {
            int count = Db.ScalarInt(
                @"SELECT COUNT(*) FROM Rezervasyonlar
                  WHERE FieldId=@Field AND ReservationDate=@Date AND Status<>@Iptal AND ReservationId<>@Exclude
                    AND @Start < EndHour AND @End > StartHour",
                "@Field", fieldId, "@Date", date.Date, "@Iptal", ReservationStatus.Iptal,
                "@Exclude", excludeReservationId, "@Start", start, "@End", end);
            return count == 0;
        }

        public static void AddReservation(Reservation r)
        {
            // Rezervasyon, ödeme ve gerekiyorsa yeni müşteri birlikte kaydedilir
            Db.InTransaction(() =>
            {
                r.Id = InsertReservation(r, FindOrAddCustomer(r, 0));
                SyncPayments(r);
                AddNotification(NotificationType.Success, "Yeni rezervasyon oluşturuldu: " + r.FieldName + " " + r.TimeText);
            });
        }

        internal static int InsertReservation(Reservation r, int customerId)
        {
            return Db.ScalarInt(
                @"INSERT INTO Rezervasyonlar (ReservationDate, StartHour, EndHour, FieldId, CustomerId, TeamId, Phone, HourlyPrice, PaymentStatus, Status, Note)
                  VALUES (@Date, @Start, @End, @Field, @Customer, @Team, @Phone, @Price, @Payment, @Status, @Note);
                  SELECT SCOPE_IDENTITY();", ReservationParameters(r, customerId));
        }

        public static void UpdateReservation(Reservation r)
        {
            Db.InTransaction(() =>
            {
                int oldCustomer = Db.ScalarInt("SELECT CustomerId FROM Rezervasyonlar WHERE ReservationId=@Id", "@Id", r.Id);
                Db.Execute(@"UPDATE Rezervasyonlar SET ReservationDate=@Date, StartHour=@Start, EndHour=@End, FieldId=@Field,
                                    CustomerId=@Customer, TeamId=@Team, Phone=@Phone, HourlyPrice=@Price,
                                    PaymentStatus=@Payment, Status=@Status, Note=@Note
                             WHERE ReservationId=@Id", ReservationParameters(r, FindOrAddCustomer(r, oldCustomer)));
                SyncPayments(r);
                AddNotification(NotificationType.Info, "Rezervasyon güncellendi: #" + r.Id);
            });
        }

        private static object[] ReservationParameters(Reservation r, int customerId)
        {
            return new object[]
            {
                "@Id", r.Id, "@Date", r.Date.Date, "@Start", r.StartHour, "@End", r.EndHour, "@Field", r.FieldId,
                "@Customer", customerId, "@Team", FindOrAddTeam(r.TeamName, r.CustomerName, r.Phone), "@Phone", Cut(r.Phone, 30),
                "@Price", r.HourlyPrice, "@Payment", r.PaymentStatus, "@Status", r.Status, "@Note", r.Note ?? ""
            };
        }

        /// <summary>
        /// Ödeme kayıtlarını rezervasyonun son hâline (tutar, ödeme durumu, iptal) uydurur.
        /// İptalde alınmış ödeme "İade Edildi" olur, bekleyen ödeme silinir.
        /// </summary>
        private static void SyncPayments(Reservation r)
        {
            if (r.IsCancelled)
            {
                Db.Execute("DELETE FROM Odemeler WHERE ReservationId=@Id AND Status=@S", "@Id", r.Id, "@S", PaymentRecordStatus.Bekliyor);
                Db.Execute("UPDATE Odemeler SET Status=@New WHERE ReservationId=@Id AND Status=@Old",
                    "@New", PaymentRecordStatus.Iade, "@Id", r.Id, "@Old", PaymentRecordStatus.Tamamlandi);
                return;
            }

            List<Payment> list = Db.Query(PaymentSelect + "WHERE p.ReservationId=@Id AND p.Status<>@Iade", ReadPayment,
                "@Id", r.Id, "@Iade", PaymentRecordStatus.Iade);
            List<Payment> done = list.Where(p => p.Status == PaymentRecordStatus.Tamamlandi).ToList();

            decimal paid = r.PaymentStatus == PaymentStatus.Odendi ? r.TotalPrice
                         : (r.PaymentStatus == PaymentStatus.Kismi ? r.TotalPrice / 2 : 0);
            decimal pending = r.TotalPrice - paid;

            // Tutarlar zaten doğruysa kayıtlara dokunma
            if (list.Count > 0 && done.Sum(p => p.Amount) == paid && list.Sum(p => p.Amount) == r.TotalPrice) return;

            string method = done.Count > 0 ? done[0].Method : PaymentMethods.Nakit;
            DateTime date = done.Count > 0 ? done[0].Date : DateTime.Now;
            Db.Execute("DELETE FROM Odemeler WHERE ReservationId=@Id AND Status<>@Iade", "@Id", r.Id, "@Iade", PaymentRecordStatus.Iade);

            if (paid > 0) InsertPayment(r.Id, paid, PaymentRecordStatus.Tamamlandi, method, date);
            if (pending > 0) InsertPayment(r.Id, pending, PaymentRecordStatus.Bekliyor, method, DateTime.Now);
        }

        public static void DeleteReservation(int id)
        {
            // Ödemeleri de silinir: Odemeler tablosunda ON DELETE CASCADE var
            Db.Execute("DELETE FROM Rezervasyonlar WHERE ReservationId=@Id", "@Id", id);
            AddNotification(NotificationType.Error, "Rezervasyon silindi: #" + id);
        }

        #endregion

        #region Müşteriler ve Takımlar

        public static List<Customer> GetCustomers(string search)
        {
            return Db.Query(
                @"SELECT c.*, ISNULL(t.Name, '-') AS TeamName
                  FROM Musteriler c LEFT JOIN Takimlar t ON t.TeamId = c.TeamId
                  WHERE c.IsDeleted = 0
                    AND (@S = '' OR CHARINDEX(@S, c.FullName) > 0
                         OR CHARINDEX(REPLACE(@S, ' ', ''), REPLACE(c.Phone, ' ', '')) > 0)
                  ORDER BY c.CustomerId",
                dr => new Customer
                {
                    Id = (int)dr["CustomerId"],
                    FullName = Text(dr, "FullName"),
                    Phone = Text(dr, "Phone"),
                    Email = Text(dr, "Email"),
                    TeamName = Text(dr, "TeamName"),
                    IsActive = (bool)dr["IsActive"],
                    CreatedDate = (DateTime)dr["CreatedDate"]
                },
                "@S", (search ?? "").Trim());
        }

        public static void AddCustomer(Customer c)
        {
            Db.InTransaction(() =>
            {
                c.Id = Db.ScalarInt(@"INSERT INTO Musteriler (FullName, Phone, Email, TeamId, IsActive, CreatedDate)
                                      VALUES (@Name, @Phone, @Email, @Team, @Active, @Created);
                                      SELECT SCOPE_IDENTITY();", CustomerParameters(c));
            });
        }

        public static void UpdateCustomer(Customer c)
        {
            Db.InTransaction(() =>
            {
                Db.Execute("UPDATE Musteriler SET FullName=@Name, Phone=@Phone, Email=@Email, TeamId=@Team, IsActive=@Active WHERE CustomerId=@Id",
                    CustomerParameters(c));
                Db.Execute("UPDATE Rezervasyonlar SET Phone=@Phone WHERE CustomerId=@Id", "@Phone", Cut(c.Phone, 30), "@Id", c.Id);
            });
        }

        private static object[] CustomerParameters(Customer c)
        {
            return new object[]
            {
                "@Id", c.Id, "@Name", Cut(c.FullName, 100), "@Phone", Cut(c.Phone, 30), "@Email", Cut(c.Email, 100),
                "@Team", FindOrAddTeam(c.TeamName, c.FullName, c.Phone), "@Active", c.IsActive, "@Created", c.CreatedDate
            };
        }

        public static void DeleteCustomer(int id)
        {
            // Satır tamamen silinmez, gizlenir: eski rezervasyonları ve gelir raporları korunur
            Db.Execute("UPDATE Musteriler SET IsDeleted=1 WHERE CustomerId=@Id", "@Id", id);
        }

        /// <summary>Rezervasyondaki müşteriyi bulur; listede yoksa yeni müşteri olarak ekler.</summary>
        private static int FindOrAddCustomer(Reservation r, int currentCustomerId)
        {
            int id = Db.ScalarInt(
                @"SELECT TOP 1 CustomerId FROM Musteriler
                  WHERE FullName=@Name AND (IsDeleted=0 OR CustomerId=@Current)
                  ORDER BY CASE WHEN CustomerId=@Current THEN 0 WHEN Phone=@Phone THEN 1 ELSE 2 END, CustomerId",
                "@Name", Cut(r.CustomerName, 100), "@Current", currentCustomerId, "@Phone", Cut(r.Phone, 30));
            if (id > 0) return id;

            Customer c = new Customer { FullName = r.CustomerName, Phone = r.Phone, Email = "", TeamName = r.TeamName };
            AddCustomer(c);
            return c.Id;
        }

        /// <summary>Takım adının Id'si. "-" ise null, listede yoksa yeni takım olarak eklenir.</summary>
        private static object FindOrAddTeam(string name, string captain, string phone)
        {
            if (string.IsNullOrWhiteSpace(name) || name == "-") return System.Data.SqlTypes.SqlInt32.Null;

            int id = Db.ScalarInt("SELECT TeamId FROM Takimlar WHERE Name=@Name", "@Name", Cut(name, 100));
            if (id > 0) return id;

            Team t = new Team { Name = name, CaptainName = captain, CaptainPhone = phone, JerseyColor = Color.FromArgb(22, 163, 74) };
            InsertTeam(t);
            return t.Id;
        }

        /// <summary>Müşterinin rezervasyon sayısı, toplam harcaması ve son rezervasyon tarihi.</summary>
        public static void GetCustomerStats(Customer c, out int count, out decimal spent, out DateTime? last)
        {
            var row = Db.Query(
                @"SELECT COUNT(*) AS Adet,
                         ISNULL(SUM(CASE WHEN PaymentStatus=@Odendi THEN HourlyPrice * (EndHour - StartHour) END), 0) AS Harcama,
                         MAX(CASE WHEN ReservationDate <= @Today THEN ReservationDate END) AS SonTarih
                  FROM Rezervasyonlar WHERE CustomerId=@Id AND Status<>@Iptal",
                dr => new { Count = (int)dr["Adet"], Spent = Convert.ToDecimal(dr["Harcama"]), Last = dr["SonTarih"] as DateTime? },
                "@Odendi", PaymentStatus.Odendi, "@Today", DateTime.Today, "@Id", c.Id, "@Iptal", ReservationStatus.Iptal).First();
            count = row.Count;
            spent = row.Spent;
            last = row.Last;
        }

        public static void AddTeam(Team t)
        {
            InsertTeam(t);
            AddNotification(NotificationType.Info, "Yeni takım eklendi: " + t.Name);
        }

        internal static void InsertTeam(Team t)
        {
            t.Id = Db.ScalarInt(@"INSERT INTO Takimlar (Name, CaptainName, CaptainPhone, PlayerCount, TotalMatches, Wins, JerseyColor)
                                  VALUES (@Name, @Captain, @Phone, @Players, @Matches, @Wins, @Color);
                                  SELECT SCOPE_IDENTITY();",
                "@Name", Cut(t.Name, 100), "@Captain", Cut(t.CaptainName, 100), "@Phone", Cut(t.CaptainPhone, 30), "@Players", t.PlayerCount,
                "@Matches", t.TotalMatches, "@Wins", t.Wins,
                "@Color", "#" + t.JerseyColor.R.ToString("X2") + t.JerseyColor.G.ToString("X2") + t.JerseyColor.B.ToString("X2"));
        }

        public static List<Team> GetTeams(string search)
        {
            return Db.Query(
                @"SELECT t.*, (SELECT MAX(r.ReservationDate) FROM Rezervasyonlar r
                               WHERE r.TeamId = t.TeamId AND r.Status<>@Iptal AND r.ReservationDate <= @Today) AS SonTarih
                  FROM Takimlar t
                  WHERE @S = '' OR CHARINDEX(@S, t.Name) > 0 OR CHARINDEX(@S, t.CaptainName) > 0
                  ORDER BY t.TeamId",
                dr => new Team
                {
                    Id = (int)dr["TeamId"],
                    Name = Text(dr, "Name"),
                    CaptainName = Text(dr, "CaptainName"),
                    CaptainPhone = Text(dr, "CaptainPhone"),
                    PlayerCount = (int)dr["PlayerCount"],
                    TotalMatches = (int)dr["TotalMatches"],
                    Wins = (int)dr["Wins"],
                    JerseyColor = ColorTranslator.FromHtml(Text(dr, "JerseyColor")),
                    LastReservation = dr["SonTarih"] as DateTime?
                },
                "@Iptal", ReservationStatus.Iptal, "@Today", DateTime.Today, "@S", (search ?? "").Trim());
        }

        #endregion

        #region Ödemeler

        private const string PaymentSelect =
            @"SELECT p.*, c.FullName AS CustomerName, f.Name AS FieldName, r.ReservationDate, r.StartHour
              FROM Odemeler p
              INNER JOIN Rezervasyonlar r ON r.ReservationId = p.ReservationId
              INNER JOIN Musteriler c    ON c.CustomerId = r.CustomerId
              INNER JOIN Sahalar f       ON f.FieldId = r.FieldId ";

        private static Payment ReadPayment(SqlDataReader dr)
        {
            return new Payment
            {
                Id = (int)dr["PaymentId"],
                TransactionNo = Text(dr, "TransactionNo"),
                Date = (DateTime)dr["PaymentDate"],
                ReservationId = (int)dr["ReservationId"],
                CustomerName = Text(dr, "CustomerName"),
                ReservationText = Text(dr, "FieldName") + " • " + ((DateTime)dr["ReservationDate"]).ToString("dd.MM") + " " +
                                  Reservation.HourText((int)dr["StartHour"]),
                Amount = (decimal)dr["Amount"],
                Method = Text(dr, "Method"),
                Status = Text(dr, "Status")
            };
        }

        public static List<Payment> GetPayments(string method, string status, string search)
        {
            return Db.Query(PaymentSelect +
                @"WHERE (@Method = '' OR p.Method = @Method)
                    AND (@Status = '' OR p.Status = @Status)
                    AND (@S = '' OR CHARINDEX(@S, c.FullName) > 0 OR CHARINDEX(@S, p.TransactionNo) > 0)
                  ORDER BY p.PaymentDate DESC, p.PaymentId DESC",
                ReadPayment, "@Method", method ?? "", "@Status", status ?? "", "@S", (search ?? "").Trim());
        }

        public static List<Payment> GetAllPayments()
        {
            return Db.Query(PaymentSelect + "ORDER BY p.PaymentId", ReadPayment);
        }

        internal static void InsertPayment(int reservationId, decimal amount, string status, string method, DateTime date)
        {
            // İşlem numarası Id'den üretildiği için önce kayıt eklenir, sonra numara yazılır
            int id = Db.ScalarInt(@"INSERT INTO Odemeler (TransactionNo, PaymentDate, ReservationId, Amount, Method, Status)
                                    VALUES (CONVERT(NVARCHAR(40), NEWID()), @Date, @Res, @Amount, @Method, @Status);
                                    SELECT SCOPE_IDENTITY();",
                "@Date", date, "@Res", reservationId, "@Amount", amount, "@Method", method, "@Status", status);
            Db.Execute("UPDATE Odemeler SET TransactionNo=@No WHERE PaymentId=@Id",
                "@No", "ODM-" + date.ToString("yyMMdd") + "-" + id.ToString("D4"), "@Id", id);
        }

        /// <summary>Bekleyen ödemeyi tahsil edildi olarak işaretler, rezervasyonun ödeme durumunu günceller.</summary>
        public static void CompletePayment(Payment p, string method)
        {
            Db.InTransaction(() =>
            {
                Db.Execute("UPDATE Odemeler SET Status=@S, Method=@M, PaymentDate=@D WHERE PaymentId=@Id",
                    "@S", PaymentRecordStatus.Tamamlandi, "@M", method, "@D", DateTime.Now, "@Id", p.Id);

                int waiting = Db.ScalarInt("SELECT COUNT(*) FROM Odemeler WHERE ReservationId=@R AND Status=@S",
                    "@R", p.ReservationId, "@S", PaymentRecordStatus.Bekliyor);
                Db.Execute("UPDATE Rezervasyonlar SET PaymentStatus=@S WHERE ReservationId=@R",
                    "@S", waiting > 0 ? PaymentStatus.Kismi : PaymentStatus.Odendi, "@R", p.ReservationId);

                AddNotification(NotificationType.Success, "Ödeme alındı: " + p.CustomerName + " (" + p.Amount.ToString("N0") + " TL)");
            });
        }

        #endregion

        #region Bildirimler

        public static List<Notification> GetNotifications()
        {
            // Ayarlar sayfasında kapatılan bildirim türleri gösterilmez
            BusinessSettings s = GetSettings();
            return Db.Query("SELECT TOP 100 * FROM Bildirimler ORDER BY CreatedAt DESC, NotificationId DESC",
                    dr => new Notification { Type = (NotificationType)(int)dr["Type"], Message = Text(dr, "Message"), Time = (DateTime)dr["CreatedAt"] })
                .Where(n => s.NotifyNewReservation || !n.Message.StartsWith("Yeni rezervasyon"))
                .Where(n => s.NotifyPendingPayment || !n.Message.Contains("ödeme bekleniyor"))
                .Where(n => s.NotifyMaintenance || n.Type != NotificationType.Warning)
                .ToList();
        }

        public static void AddNotification(NotificationType type, string message)
        {
            InsertNotification(new Notification { Type = type, Message = message, Time = DateTime.Now });
        }

        internal static void InsertNotification(Notification n)
        {
            Db.Execute("INSERT INTO Bildirimler (Type, Message, CreatedAt) VALUES (@T, @M, @C)",
                "@T", (int)n.Type, "@M", Cut(n.Message, 400), "@C", n.Time);
        }

        #endregion

        #region Yardımcılar

        /// <summary>Kolonu metin olarak okur (NULL ise boş metin).</summary>
        private static string Text(SqlDataReader dr, string column)
        {
            return dr[column] == DBNull.Value ? "" : dr[column].ToString();
        }

        /// <summary>Metni kolonun uzunluğuna sığdırır.</summary>
        private static string Cut(string text, int max)
        {
            if (text == null) return "";
            return text.Length <= max ? text : text.Substring(0, max);
        }

        #endregion
    }
}
