using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace HaliSahaYonetim.Data
{
    /// <summary>
    /// VERİTABANI YARDIMCISI (ADO.NET)
    /// Bağlantıyı açar, komutu PARAMETRELİ çalıştırır ve kapatır.
    /// Parametreler sırayla ad - değer şeklinde verilir:
    ///     Db.Execute("DELETE FROM Sahalar WHERE FieldId=@Id", "@Id", 5);
    /// </summary>
    public static class Db
    {
        private static SqlTransaction transaction;   // InTransaction çalışırken dolu
        private static SqlConnection keepAlive;      // LocalDB boşta kalınca kapanmasın

        /// <summary>App.config içindeki HaliSahaDb bağlantı cümlesi.</summary>
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["HaliSahaDb"];
                return cs != null ? cs.ConnectionString
                    : @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HaliSahaDB;Integrated Security=True;Connect Timeout=60";
            }
        }

        /// <summary>SELECT: her satırı map ile nesneye çevirir ve liste döndürür.</summary>
        public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, params object[] parameters)
        {
            return Run(sql, parameters, cmd =>
            {
                List<T> list = new List<T>();
                using (SqlDataReader dr = cmd.ExecuteReader())
                    while (dr.Read()) list.Add(map(dr));
                return list;
            });
        }

        /// <summary>INSERT / UPDATE / DELETE: etkilenen satır sayısını döndürür.</summary>
        public static int Execute(string sql, params object[] parameters)
        {
            return Run(sql, parameters, cmd => cmd.ExecuteNonQuery());
        }

        /// <summary>Tek değer döndüren sorgu (COUNT, SCOPE_IDENTITY ...). Sonuç yoksa 0.</summary>
        public static int ScalarInt(string sql, params object[] parameters)
        {
            return Run(sql, parameters, cmd =>
            {
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
            });
        }

        /// <summary>İçindeki komutların ya hepsi kaydedilir ya da hata olursa hiçbiri kaydedilmez.</summary>
        public static void InTransaction(Action work)
        {
            if (transaction != null) { work(); return; }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();
                using (SqlTransaction t = con.BeginTransaction())
                {
                    transaction = t;
                    try
                    {
                        work();
                        t.Commit();
                    }
                    finally
                    {
                        transaction = null;   // Commit edilmediyse Dispose geri alır
                    }
                }
            }
        }

        /// <summary>Program açık kaldığı sürece bir bağlantıyı açık tutar.</summary>
        public static void KeepAlive()
        {
            if (keepAlive != null) return;
            keepAlive = new SqlConnection(ConnectionString);
            keepAlive.Open();
        }

        private static T Run<T>(string sql, object[] parameters, Func<SqlCommand, T> work)
        {
            if (transaction != null)
            {
                using (SqlCommand cmd = new SqlCommand(sql, transaction.Connection, transaction))
                {
                    AddParameters(cmd, parameters);
                    return work(cmd);
                }
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                AddParameters(cmd, parameters);
                con.Open();
                return work(cmd);
            }
        }

        private static void AddParameters(SqlCommand cmd, object[] parameters)
        {
            for (int i = 0; i < parameters.Length; i += 2)
                cmd.Parameters.AddWithValue((string)parameters[i], parameters[i + 1] ?? DBNull.Value);
        }
    }
}
