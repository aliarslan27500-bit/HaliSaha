-- HALI SAHA YÖNETİM SİSTEMİ - Sunumda gösterilecek sorgular
-- Kullanım: göstermek istediğin sorguyu fareyle seç, F5'e bas. (Hepsi sadece okur, veriyi değiştirmez.)
USE HaliSahaDB;

-- 1) Veritabanındaki tablolar
SELECT name AS Tablo FROM sys.tables ORDER BY name;

-- 2) Son eklenen rezervasyonlar (adlar JOIN ile diğer tablolardan geliyor)
SELECT TOP 10 r.ReservationId, r.ReservationDate, r.StartHour, r.EndHour,
       f.Name AS Saha, c.FullName AS Musteri, r.Status, r.PaymentStatus
FROM Rezervasyonlar r
INNER JOIN Sahalar f    ON f.FieldId = r.FieldId
INNER JOIN Musteriler c ON c.CustomerId = r.CustomerId
ORDER BY r.ReservationId DESC;

-- 3) Sahalar ve ücretleri
SELECT FieldId, Name, FieldType, HourlyPrice, NightPrice, IsUnderMaintenance FROM Sahalar;

-- 4) Tablolar arasındaki ilişkiler (foreign key)
SELECT OBJECT_NAME(parent_object_id) AS Tablo, OBJECT_NAME(referenced_object_id) AS BagliOlduguTablo
FROM sys.foreign_keys;
