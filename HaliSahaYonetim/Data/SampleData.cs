using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Data
{
    /// <summary>
    /// ÖRNEK VERİLER
    ///
    /// Veritabanı İLK KEZ kurulurken tablolara eklenecek örnek kayıtları hazırlar (DbInitializer).
    /// Program çalışırken veriler buradan değil, SQL Server tablolarından okunur.
    /// </summary>
    public static class SampleData
    {
        public static List<Field> Fields = new List<Field>();
        public static List<Customer> Customers = new List<Customer>();
        public static List<Team> Teams = new List<Team>();
        public static List<Reservation> Reservations = new List<Reservation>();
        public static List<Payment> Payments = new List<Payment>();
        public static List<Notification> Notifications = new List<Notification>();
        public static List<AppUser> Users = new List<AppUser>();
        public static BusinessSettings Settings;

        static SampleData()
        {
            SeedUsersAndSettings();
            SeedFields();
            SeedTeams();
            SeedCustomers();
            SeedReservations();
            SeedPayments();
            SeedNotifications();
        }

        private static void SeedUsersAndSettings()
        {
            Users.Add(new AppUser { Username = "admin", Password = "admin123", FullName = "Admin", Role = "Yönetici", Email = "admin@halisaha.com", Phone = "0362 000 00 00" });
            Users.Add(new AppUser { Username = "personel", Password = "1234", FullName = "Emre Şahin", Role = "Personel", Email = "emre@halisaha.com", Phone = "0532 000 00 01" });

            Settings = new BusinessSettings
            {
                BusinessName = "Yeşil Vadi Halı Saha",
                Phone = "0362 123 45 67",
                Email = "info@yesilvadihalisaha.com",
                Address = "Atakum Mah. Stadyum Cad. No:12\nAtakum / SAMSUN",
                OpenHour = 10,
                CloseHour = 24,
                OpenOnWeekends = true,
                OpenOnHolidays = true,
                DefaultDuration = 1,
                NotifyNewReservation = true,
                NotifyPendingPayment = true,
                NotifyMaintenance = true,
                SmsReminder = false,
                ReminderMinutes = 60
            };
        }

        private static void SeedFields()
        {
            Fields.Add(new Field { Id = 1, Name = "Saha 1", FieldType = "7+1 Kişilik", HourlyPrice = 750, IsIndoor = false, HasLighting = true, Description = "Açık saha, yeni nesil suni çim" });
            Fields.Add(new Field { Id = 2, Name = "Saha 2", FieldType = "7+1 Kişilik", HourlyPrice = 750, IsIndoor = true, HasLighting = true, Description = "Kapalı saha, ısıtmalı" });
            Fields.Add(new Field { Id = 3, Name = "Saha 3", FieldType = "6+1 Kişilik", HourlyPrice = 650, IsIndoor = false, HasLighting = true, Description = "Açık saha, tribünlü" });
            Fields.Add(new Field { Id = 4, Name = "Saha 4", FieldType = "5+1 Kişilik", HourlyPrice = 550, IsIndoor = true, HasLighting = true, IsUnderMaintenance = true, Description = "Kapalı mini saha (çim yenileniyor)" });

            foreach (Field f in Fields) f.NightPrice = f.HourlyPrice + 100;
        }

        private static void SeedTeams()
        {
            AddTeam("Şimşekler FC", "Ahmet Yılmaz", 10, 24, 16, Color.FromArgb(234, 179, 8));
            AddTeam("FC Samsun", "Mehmet Kaya", 12, 31, 18, Color.FromArgb(220, 38, 38));
            AddTeam("Yıldızlar Spor", "Burak Demir", 9, 18, 7, Color.FromArgb(37, 99, 235));
            AddTeam("Kartallar", "Emre Çelik", 11, 27, 15, Color.FromArgb(31, 41, 55));
            AddTeam("Mahalle United", "Can Öztürk", 8, 14, 9, Color.FromArgb(22, 163, 74));
            AddTeam("Gençlik Gücü", "Oğuz Arslan", 10, 20, 11, Color.FromArgb(147, 51, 234));
            AddTeam("Atakum Spor", "Serkan Aydın", 13, 35, 22, Color.FromArgb(234, 88, 12));
            AddTeam("Karadeniz Fırtınası", "Hakan Koç", 9, 12, 4, Color.FromArgb(8, 145, 178));
        }

        private static void AddTeam(string name, string captain, int players, int matches, int wins, Color color)
        {
            Teams.Add(new Team
            {
                Id = Teams.Count + 1,
                Name = name,
                CaptainName = captain,
                CaptainPhone = "05" + (30 + Teams.Count) + " 4" + Teams.Count + "2 1" + Teams.Count + " 5" + Teams.Count,
                PlayerCount = players,
                TotalMatches = matches,
                Wins = wins,
                JerseyColor = color
            });
        }

        private static void SeedCustomers()
        {
            string[,] list =
            {
                { "Ahmet Yılmaz", "0532 111 22 33", "ahmet.yilmaz@mail.com", "Şimşekler FC" },
                { "Mehmet Kaya", "0533 222 33 44", "mehmet.kaya@mail.com", "FC Samsun" },
                { "Burak Demir", "0534 333 44 55", "burak.demir@mail.com", "Yıldızlar Spor" },
                { "Emre Çelik", "0535 444 55 66", "emre.celik@mail.com", "Kartallar" },
                { "Can Öztürk", "0536 555 66 77", "can.ozturk@mail.com", "Mahalle United" },
                { "Oğuz Arslan", "0537 666 77 88", "oguz.arslan@mail.com", "Gençlik Gücü" },
                { "Serkan Aydın", "0538 777 88 99", "serkan.aydin@mail.com", "Atakum Spor" },
                { "Hakan Koç", "0539 888 99 00", "hakan.koc@mail.com", "Karadeniz Fırtınası" },
                { "Murat Güneş", "0541 123 45 67", "murat.gunes@mail.com", "Şimşekler FC" },
                { "Kerem Yıldız", "0542 234 56 78", "kerem.yildiz@mail.com", "FC Samsun" },
                { "Tolga Kurt", "0543 345 67 89", "tolga.kurt@mail.com", "-" },
                { "Yusuf Polat", "0544 456 78 90", "yusuf.polat@mail.com", "-" }
            };

            for (int i = 0; i < list.GetLength(0); i++)
            {
                Customers.Add(new Customer
                {
                    Id = i + 1,
                    FullName = list[i, 0],
                    Phone = list[i, 1],
                    Email = list[i, 2],
                    TeamName = list[i, 3],
                    IsActive = i != 11,
                    CreatedDate = DateTime.Today.AddDays(-200 + i * 12)
                });
            }
        }

        /// <summary>
        /// Son 35 gün + önümüzdeki 7 gün için rastgele (ama her açılışta aynı) rezervasyonlar üretir.
        /// Akşam saatleri ve hafta sonu daha dolu olacak şekilde ayarlanmıştır.
        /// </summary>
        private static void SeedReservations()
        {
            Random rnd = new Random(7);
            DateTime now = DateTime.Now;
            List<Customer> active = Customers.Where(c => c.IsActive).ToList();

            for (int day = -35; day <= 7; day++)
            {
                DateTime date = DateTime.Today.AddDays(day);
                bool weekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;

                foreach (Field field in Fields)
                {
                    // Bakımdaki saha bugünden itibaren kiralanamaz
                    if (field.IsUnderMaintenance && day >= 0) continue;

                    int hour = Settings.OpenHour;
                    while (hour < Settings.CloseHour)
                    {
                        double chance = hour >= 18 ? 0.65 : 0.18;
                        if (weekend) chance += 0.15;

                        if (rnd.NextDouble() < chance)
                        {
                            int duration = (rnd.NextDouble() < 0.15 && hour + 2 <= Settings.CloseHour) ? 2 : 1;
                            Customer c = active[rnd.Next(active.Count)];
                            Reservation r = CreateReservation(date, hour, hour + duration, field, c);
                            SetStatus(r, rnd, now);
                            Reservations.Add(r);
                            hour += duration;
                        }
                        else
                        {
                            hour++;
                        }
                    }
                }
            }

            // Dashboard'da "Dolu" saha görünsün diye: şu anki saatte Saha 2 dolu olsun
            int currentHour = now.Hour;
            if (currentHour >= Settings.OpenHour && currentHour < Settings.CloseHour)
            {
                Reservations.RemoveAll(r => r.Date == DateTime.Today && r.FieldId == 2 && r.Covers(currentHour));
                Reservations.RemoveAll(r => r.Date == DateTime.Today && r.FieldId == 1 && r.Covers(currentHour));
                Reservation busy = CreateReservation(DateTime.Today, currentHour, currentHour + 1, Fields[1], Customers[1]);
                busy.Status = ReservationStatus.Onaylandi;
                busy.PaymentStatus = PaymentStatus.Odendi;
                Reservations.Add(busy);
            }

            // Tarih ve saate göre sırala, ID'leri sırayla ver
            Reservations = Reservations.OrderBy(r => r.Date).ThenBy(r => r.StartHour).ThenBy(r => r.FieldId).ToList();
            for (int i = 0; i < Reservations.Count; i++) Reservations[i].Id = 1000 + i + 1;
        }

        private static Reservation CreateReservation(DateTime date, int start, int end, Field field, Customer c)
        {
            return new Reservation
            {
                Date = date,
                StartHour = start,
                EndHour = end,
                FieldId = field.Id,
                FieldName = field.Name,
                CustomerName = c.FullName,
                TeamName = c.TeamName,
                Phone = c.Phone,
                HourlyPrice = field.PriceAt(start),
                Note = ""
            };
        }

        private static void SetStatus(Reservation r, Random rnd, DateTime now)
        {
            DateTime start = r.Date.AddHours(r.StartHour);
            double x = rnd.NextDouble();

            if (start < now)
            {
                // Geçmiş rezervasyonlar
                r.Status = x < 0.06 ? ReservationStatus.Iptal : ReservationStatus.Tamamlandi;
                r.PaymentStatus = r.Status == ReservationStatus.Iptal ? PaymentStatus.Odenmedi
                                : (rnd.NextDouble() < 0.9 ? PaymentStatus.Odendi : PaymentStatus.Odenmedi);
            }
            else
            {
                // Gelecek rezervasyonlar
                r.Status = x < 0.05 ? ReservationStatus.Iptal : (x < 0.35 ? ReservationStatus.Bekliyor : ReservationStatus.Onaylandi);
                double p = rnd.NextDouble();
                if (r.Status == ReservationStatus.Onaylandi)
                    r.PaymentStatus = p < 0.45 ? PaymentStatus.Odendi : (p < 0.6 ? PaymentStatus.Kismi : PaymentStatus.Odenmedi);
                else
                    r.PaymentStatus = PaymentStatus.Odenmedi;
            }
        }

        private static void SeedPayments()
        {
            Random rnd = new Random(11);
            foreach (Reservation r in Reservations)
            {
                if (r.IsCancelled)
                {
                    if (rnd.NextDouble() < 0.3) AddPayment(r, r.TotalPrice, PaymentRecordStatus.Iade, rnd);
                    continue;
                }

                if (r.PaymentStatus == PaymentStatus.Odendi)
                    AddPayment(r, r.TotalPrice, PaymentRecordStatus.Tamamlandi, rnd);
                else if (r.PaymentStatus == PaymentStatus.Kismi)
                {
                    AddPayment(r, r.TotalPrice / 2, PaymentRecordStatus.Tamamlandi, rnd);
                    AddPayment(r, r.TotalPrice / 2, PaymentRecordStatus.Bekliyor, rnd);
                }
                else
                    AddPayment(r, r.TotalPrice, PaymentRecordStatus.Bekliyor, rnd);
            }
        }

        public static Payment AddPayment(Reservation r, decimal amount, string status, Random rnd)
        {
            // Geçmiş maçlar maçtan sonra, gelecek maçlar son 3 gün içinde (ön ödeme) ödenmiş gibi
            DateTime start = r.Date.AddHours(r.StartHour);
            DateTime date = start <= DateTime.Now ? start.AddMinutes(50) : DateTime.Now.AddHours(-(1 + rnd.Next(72)));
            if (date > DateTime.Now) date = DateTime.Now.AddMinutes(-5);

            Payment p = new Payment
            {
                Id = Payments.Count == 0 ? 1 : Payments[Payments.Count - 1].Id + 1,   // silme sonrası numara tekrar etmesin
                Date = date,
                ReservationId = r.Id,
                CustomerName = r.CustomerName,
                ReservationText = r.FieldName + " • " + r.Date.ToString("dd.MM") + " " + Reservation.HourText(r.StartHour),
                Amount = amount,
                Method = PaymentMethods.All[rnd.Next(PaymentMethods.All.Length)],
                Status = status
            };
            p.TransactionNo = "ODM-" + p.Date.ToString("yyMMdd") + "-" + p.Id.ToString("D4");
            Payments.Add(p);
            return p;
        }

        private static void SeedNotifications()
        {
            DateTime now = DateTime.Now;
            Reservation last = Reservations.LastOrDefault(r => r.Date == DateTime.Today && !r.IsCancelled);
            if (last != null)
                Notifications.Add(new Notification { Type = NotificationType.Success, Message = "Yeni rezervasyon oluşturuldu: " + last.FieldName + " " + last.TimeText, Time = now.AddMinutes(-5) });

            Reservation pending = Reservations.FirstOrDefault(r => r.Date == DateTime.Today && r.PaymentStatus == PaymentStatus.Odenmedi && !r.IsCancelled);
            if (pending != null)
                Notifications.Add(new Notification { Type = NotificationType.Error, Message = pending.FieldName + " için ödeme bekleniyor (" + pending.TimeText + ").", Time = now.AddMinutes(-18) });

            foreach (Field f in Fields.Where(f => f.IsUnderMaintenance))
                Notifications.Add(new Notification { Type = NotificationType.Warning, Message = f.Name + " bakımda. Rezervasyona kapalı.", Time = now.AddHours(-2) });

            int todayCount = Reservations.Count(r => r.Date == DateTime.Today && !r.IsCancelled);
            Notifications.Add(new Notification { Type = NotificationType.Info, Message = "Bugün " + todayCount + " rezervasyon bulunuyor.", Time = DateTime.Today.AddHours(9) });
        }
    }
}
