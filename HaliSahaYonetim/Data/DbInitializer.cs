using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using HaliSahaYonetim.Models;

namespace HaliSahaYonetim.Data
{
    /// <summary>
    /// VERİTABANI KURULUMU
    /// Program açılırken çalışır. Veritabanı yoksa oluşturur, Database/HaliSahaDB.sql
    /// dosyasındaki tabloları kurar ve SampleData'daki örnek kayıtları BİR KEZ ekler.
    /// Tablolar zaten varsa hiçbir şeye dokunmaz.
    /// </summary>
    public static class DbInitializer
    {
        public static void EnsureCreated()
        {
            CreateDatabase();

            Db.InTransaction(() =>
            {
                // Program aynı anda iki kez açılırsa kurulum bir kez yapılsın
                Db.Execute("EXEC sp_getapplock @Resource='HaliSahaKurulum', @LockMode='Exclusive', @LockTimeout=60000");
                if (Db.ScalarInt("SELECT COUNT(*) FROM sys.tables WHERE name='Rezervasyonlar'") > 0) return;

                Db.Execute(ReadSchema());
                Seed();
            });

            Db.KeepAlive();
        }

        private static void CreateDatabase()
        {
            SqlConnectionStringBuilder cs = new SqlConnectionStringBuilder(Db.ConnectionString);
            string name = cs.InitialCatalog;
            cs.InitialCatalog = "master";

            using (SqlConnection con = new SqlConnection(cs.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT DB_ID(@Name)", con))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                con.Open();
                if (cmd.ExecuteScalar() != DBNull.Value) return;

                // Veritabanı adı parametre olamaz; ad App.config'den gelir, kullanıcıdan değil
                cmd.CommandText = "CREATE DATABASE [" + name.Replace("]", "]]") + "] COLLATE Turkish_CI_AS";
                cmd.ExecuteNonQuery();
            }
            SqlConnection.ClearAllPools();
        }

        private static string ReadSchema()
        {
            using (Stream s = typeof(DbInitializer).Assembly.GetManifestResourceStream("HaliSahaDB.sql"))
            using (StreamReader r = new StreamReader(s, Encoding.UTF8))
                return r.ReadToEnd();
        }

        /// <summary>Örnek kayıtları tablolara yazar.</summary>
        private static void Seed()
        {
            foreach (AppUser u in SampleData.Users)
                Db.Execute("INSERT INTO Kullanicilar (Username, Password, FullName, Role, Email, Phone) VALUES (@U, @P, @N, @R, @E, @T)",
                    "@U", u.Username, "@P", u.Password, "@N", u.FullName, "@R", u.Role, "@E", u.Email, "@T", u.Phone);

            Db.Execute("INSERT INTO Ayarlar VALUES (1, '', '', '', '', 10, 24, 1, 1, 1, 1, 1, 1, 0, 60)");
            DataService.SaveSettings(SampleData.Settings);

            foreach (Field f in SampleData.Fields) DataService.InsertField(f);
            foreach (Team t in SampleData.Teams) DataService.InsertTeam(t);

            Dictionary<string, int> customers = new Dictionary<string, int>();
            foreach (Customer c in SampleData.Customers)
            {
                DataService.AddCustomer(c);
                customers[c.FullName] = c.Id;
            }

            Dictionary<int, int> reservations = new Dictionary<int, int>();   // örnek Id -> tablodaki Id
            foreach (Reservation r in SampleData.Reservations)
                reservations[r.Id] = DataService.InsertReservation(r, customers[r.CustomerName]);

            foreach (Payment p in SampleData.Payments)
                DataService.InsertPayment(reservations[p.ReservationId], p.Amount, p.Status, p.Method, p.Date);

            foreach (Notification n in SampleData.Notifications)
                DataService.InsertNotification(n);
        }
    }
}
