/* =====================================================================
   HALI SAHA YÖNETİM SİSTEMİ - VERİTABANI TABLOLARI (SQL Server)
   ---------------------------------------------------------------------
   Program ilk açılışta HaliSahaDB veritabanını oluşturur ve bu dosyadaki
   tabloları kurar (Data/DbInitializer.cs). Elle çalıştırmaya gerek yoktur.
   SSMS ile bakmak için sunucu adı: (localdb)\MSSQLLocalDB
   ===================================================================== */

CREATE TABLE Kullanicilar (
    UserId    INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL UNIQUE,
    Password  NVARCHAR(100) NOT NULL,
    FullName  NVARCHAR(100) NOT NULL,
    Role      NVARCHAR(20)  NOT NULL,           -- Yönetici / Personel
    Email     NVARCHAR(100) NULL,
    Phone     NVARCHAR(30)  NULL
);

CREATE TABLE Ayarlar (
    SettingsId           INT PRIMARY KEY CHECK (SettingsId = 1),   -- tek satır
    BusinessName         NVARCHAR(100) NOT NULL,
    Phone                NVARCHAR(30)  NULL,
    Email                NVARCHAR(100) NULL,
    Address              NVARCHAR(500) NULL,
    OpenHour             INT NOT NULL,
    CloseHour            INT NOT NULL,           -- 24 => 00:00
    OpenOnWeekends       BIT NOT NULL,
    OpenOnHolidays       BIT NOT NULL,
    DefaultDuration      INT NOT NULL,
    NotifyNewReservation BIT NOT NULL,
    NotifyPendingPayment BIT NOT NULL,
    NotifyMaintenance    BIT NOT NULL,
    SmsReminder          BIT NOT NULL,
    ReminderMinutes      INT NOT NULL
);

CREATE TABLE Sahalar (
    FieldId            INT IDENTITY(1,1) PRIMARY KEY,
    Name               NVARCHAR(50)  NOT NULL UNIQUE,
    FieldType          NVARCHAR(30)  NOT NULL,   -- 7+1 Kişilik ...
    HourlyPrice        DECIMAL(10,2) NOT NULL,   -- gündüz
    NightPrice         DECIMAL(10,2) NOT NULL,   -- 18:00 ve sonrası
    IsIndoor           BIT NOT NULL DEFAULT 0,
    HasLighting        BIT NOT NULL DEFAULT 1,
    IsUnderMaintenance BIT NOT NULL DEFAULT 0,
    Description        NVARCHAR(250) NULL
);

CREATE TABLE Takimlar (
    TeamId       INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL UNIQUE,
    CaptainName  NVARCHAR(100) NULL,
    CaptainPhone NVARCHAR(30)  NULL,
    PlayerCount  INT NOT NULL DEFAULT 0,
    TotalMatches INT NOT NULL DEFAULT 0,
    Wins         INT NOT NULL DEFAULT 0,
    JerseyColor  NVARCHAR(9) NULL                -- #16A34A
);

CREATE TABLE Musteriler (
    CustomerId  INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(100) NOT NULL,
    Phone       NVARCHAR(30)  NOT NULL,
    Email       NVARCHAR(100) NULL,
    TeamId      INT NULL REFERENCES Takimlar(TeamId),
    IsActive    BIT NOT NULL DEFAULT 1,
    IsDeleted   BIT NOT NULL DEFAULT 0,          -- silinen müşterinin eski rezervasyonları bozulmasın
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Rezervasyonlar (
    ReservationId   INT IDENTITY(1001,1) PRIMARY KEY,
    ReservationDate DATE NOT NULL,
    StartHour       INT  NOT NULL,               -- 19 => 19:00
    EndHour         INT  NOT NULL,               -- 24 => 00:00
    FieldId         INT  NOT NULL REFERENCES Sahalar(FieldId),
    CustomerId      INT  NOT NULL REFERENCES Musteriler(CustomerId),
    TeamId          INT  NULL REFERENCES Takimlar(TeamId),
    Phone           NVARCHAR(30)  NOT NULL,
    HourlyPrice     DECIMAL(10,2) NOT NULL,
    PaymentStatus   NVARCHAR(20)  NOT NULL,      -- Ödendi / Ödenmedi / Kısmi
    Status          NVARCHAR(20)  NOT NULL,      -- Onaylandı / Bekliyor / Tamamlandı / İptal
    Note            NVARCHAR(MAX) NULL,
    CONSTRAINT CK_Reservation_Hours CHECK (EndHour > StartHour)
);
CREATE INDEX IX_Reservations_Date ON Rezervasyonlar (ReservationDate, FieldId);

CREATE TABLE Odemeler (
    PaymentId     INT IDENTITY(1,1) PRIMARY KEY,
    TransactionNo NVARCHAR(40) NOT NULL UNIQUE,  -- ODM-261230-0001
    PaymentDate   DATETIME NOT NULL,
    ReservationId INT NOT NULL REFERENCES Rezervasyonlar(ReservationId) ON DELETE CASCADE,
    Amount        DECIMAL(10,2) NOT NULL,
    Method        NVARCHAR(20) NOT NULL,         -- Nakit / Kredi Kartı / Banka Kartı / Havale/EFT
    Status        NVARCHAR(20) NOT NULL          -- Ödendi / Ödeme Bekliyor / İade Edildi
);
CREATE INDEX IX_Payments_Reservation ON Odemeler (ReservationId);

CREATE TABLE Bildirimler (
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,
    Type           INT NOT NULL,                 -- 0 Bilgi, 1 Başarılı, 2 Uyarı, 3 Hata
    Message        NVARCHAR(400) NOT NULL,
    CreatedAt      DATETIME NOT NULL
);
