-- ============================================================
-- PuckMaster - Buz Hokeyi Spor Kulübü Yönetim Sistemi
-- Veritabanı Oluşturma Betiği (MS SQL Server 2025 Developer)
-- ============================================================

-- 1) Veritabanını oluştur
IF DB_ID('PuckMasterDB') IS NOT NULL
BEGIN
    ALTER DATABASE PuckMasterDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PuckMasterDB;
END
GO

CREATE DATABASE PuckMasterDB;
GO

USE PuckMasterDB;
GO

-- ============================================================
-- 2) Tabloları Oluştur
-- ============================================================

-- ── Person ──────────────────────────────────────────────────
CREATE TABLE Person (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    FullName        NVARCHAR(120)   NOT NULL,
    NationalId      NVARCHAR(11)    NOT NULL UNIQUE,   -- TC Kimlik No
    BirthDate       DATE            NOT NULL,
    Phone           NVARCHAR(20)    NULL,
    LastModifiedDate DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

-- ── Player  (IS-A  Person) ─────────────────────────────────
CREATE TABLE Player (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    PersonId        INT             NOT NULL UNIQUE,
    JerseyNumber    INT             NOT NULL,
    Position        NVARCHAR(30)    NOT NULL,          -- Center, Left Wing, Right Wing, Defenseman, Goaltender
    StickHand       NVARCHAR(10)    NOT NULL,          -- Left, Right
    MedicalClearance BIT            NOT NULL DEFAULT 1,
    LastModifiedDate DATETIME       NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Player_Person
        FOREIGN KEY (PersonId) REFERENCES Person(Id)
        ON DELETE CASCADE
);
GO

-- ── Coach   (IS-A  Person) ─────────────────────────────────
CREATE TABLE Coach (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    PersonId        INT             NOT NULL UNIQUE,
    CertificationLevel NVARCHAR(30) NOT NULL,          -- Level-1, Level-2, Level-3, Master
    Specialization  NVARCHAR(60)    NOT NULL,          -- Skating, Shooting, Goalkeeping, Fitness, Tactics
    ContractStartDate DATE          NOT NULL,
    LastModifiedDate DATETIME       NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Coach_Person
        FOREIGN KEY (PersonId) REFERENCES Person(Id)
        ON DELETE CASCADE
);
GO

-- ── Team ────────────────────────────────────────────────────
CREATE TABLE Team (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    TeamName        NVARCHAR(80)    NOT NULL,
    AgeCategory     NVARCHAR(20)    NOT NULL,          -- U12, U14, U16, U18, Senior
    Division        NVARCHAR(30)    NOT NULL,          -- 1. Lig, 2. Lig, Süper Lig
    LastModifiedDate DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

-- ── IceRink ─────────────────────────────────────────────────
CREATE TABLE IceRink (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    FacilityName    NVARCHAR(100)   NOT NULL,
    RinkCode        NVARCHAR(10)    NOT NULL UNIQUE,
    Dimensions      NVARCHAR(30)    NOT NULL,          -- ör. 60x30m
    Capacity        INT             NOT NULL,
    HourlyCost      DECIMAL(10,2)   NOT NULL,
    LastModifiedDate DATETIME       NOT NULL DEFAULT GETDATE()
);
GO

-- ── TrainingSession  (Ternary: Team ↔ Coach ↔ IceRink) ────
CREATE TABLE TrainingSession (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    TeamId          INT             NOT NULL,
    CoachId         INT             NOT NULL,
    RinkId          INT             NOT NULL,
    SessionTitle    NVARCHAR(120)   NOT NULL,
    SessionDate     DATE            NOT NULL,
    StartTime       TIME            NOT NULL,
    EndTime         TIME            NOT NULL,
    FocusArea       NVARCHAR(60)    NOT NULL,          -- Skating, Shooting, Power Play, Penalty Kill, Scrimmage
    LastModifiedDate DATETIME       NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Training_Team
        FOREIGN KEY (TeamId) REFERENCES Team(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Training_Coach
        FOREIGN KEY (CoachId) REFERENCES Coach(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Training_Rink
        FOREIGN KEY (RinkId) REFERENCES IceRink(Id)
        ON DELETE CASCADE,

    CONSTRAINT CK_Training_TimeOrder
        CHECK (EndTime > StartTime)
);
GO

-- ── Equipment ───────────────────────────────────────────────
CREATE TABLE Equipment (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    PlayerId        INT             NULL,              -- Nullable: atanmamış ekipman
    SerialNumber    NVARCHAR(50)    NOT NULL UNIQUE,
    EquipmentType   NVARCHAR(40)    NOT NULL,          -- Helmet, Stick, Skates, Pads, Gloves, Jersey
    ConditionStatus NVARCHAR(20)    NOT NULL DEFAULT 'New', -- New, Good, Fair, NeedsRepair, Retired
    PurchaseDate    DATE            NOT NULL,
    LastModifiedDate DATETIME       NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Equipment_Player
        FOREIGN KEY (PlayerId) REFERENCES Player(Id)
        ON DELETE SET NULL
);
GO

-- ============================================================
-- 3) LastModifiedDate Otomatik Güncelleme Trigger'ları
-- ============================================================

-- Genel bir trigger şablonu: Her tablo için UPDATE trigger'ı
-- Person
CREATE TRIGGER trg_Person_LastModified ON Person
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Person
    SET LastModifiedDate = GETDATE()
    FROM Person p
    INNER JOIN inserted i ON p.Id = i.Id;
END
GO

-- Player
CREATE TRIGGER trg_Player_LastModified ON Player
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Player
    SET LastModifiedDate = GETDATE()
    FROM Player p
    INNER JOIN inserted i ON p.Id = i.Id;
END
GO

-- Coach
CREATE TRIGGER trg_Coach_LastModified ON Coach
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Coach
    SET LastModifiedDate = GETDATE()
    FROM Coach c
    INNER JOIN inserted i ON c.Id = i.Id;
END
GO

-- Team
CREATE TRIGGER trg_Team_LastModified ON Team
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Team
    SET LastModifiedDate = GETDATE()
    FROM Team t
    INNER JOIN inserted i ON t.Id = i.Id;
END
GO

-- IceRink
CREATE TRIGGER trg_IceRink_LastModified ON IceRink
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE IceRink
    SET LastModifiedDate = GETDATE()
    FROM IceRink r
    INNER JOIN inserted i ON r.Id = i.Id;
END
GO

-- TrainingSession
CREATE TRIGGER trg_TrainingSession_LastModified ON TrainingSession
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE TrainingSession
    SET LastModifiedDate = GETDATE()
    FROM TrainingSession ts
    INNER JOIN inserted i ON ts.Id = i.Id;
END
GO

-- Equipment
CREATE TRIGGER trg_Equipment_LastModified ON Equipment
AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Equipment
    SET LastModifiedDate = GETDATE()
    FROM Equipment e
    INNER JOIN inserted i ON e.Id = i.Id;
END
GO

-- ============================================================
-- 4) Örnek Test Verileri
-- ============================================================

-- ── Person (10 kişi: 6 sporcu + 3 antrenör + 1 yedek) ─────
INSERT INTO Person (FullName, NationalId, BirthDate, Phone) VALUES
('Ahmet Yıldırım',   '10000000001', '2008-03-15', '0532-111-0001'),
('Elif Kaya',         '10000000002', '2007-06-22', '0533-222-0002'),
('Burak Demir',       '10000000003', '2009-01-10', '0534-333-0003'),
('Zeynep Arslan',     '10000000004', '2006-11-30', '0535-444-0004'),
('Can Öztürk',        '10000000005', '2010-05-18', '0536-555-0005'),
('Selin Çelik',       '10000000006', '2008-09-25', '0537-666-0006'),
('Mehmet Koç',        '10000000007', '1985-04-12', '0538-777-0007'),
('Ayşe Şahin',        '10000000008', '1990-08-03', '0539-888-0008'),
('Hakan Erdoğan',     '10000000009', '1982-12-01', '0530-999-0009'),
('Deniz Aydın',       '10000000010', '2007-07-07', '0531-000-0010');
GO

-- ── Player (PersonId 1-6 ve 10) ─────────────────────────────
INSERT INTO Player (PersonId, JerseyNumber, Position, StickHand, MedicalClearance) VALUES
(1,  10, 'Center',       'Right', 1),
(2,  22, 'Left Wing',    'Left',  1),
(3,   5, 'Defenseman',   'Right', 1),
(4,  17, 'Right Wing',   'Left',  1),
(5,  31, 'Goaltender',   'Left',  1),
(6,   8, 'Defenseman',   'Right', 0),  -- Sağlık izni yok
(10, 14, 'Center',       'Left',  1);
GO

-- ── Coach (PersonId 7, 8, 9) ───────────────────────────────
INSERT INTO Coach (PersonId, CertificationLevel, Specialization, ContractStartDate) VALUES
(7, 'Level-3', 'Tactics',      '2024-09-01'),
(8, 'Level-2', 'Skating',      '2025-01-15'),
(9, 'Master',  'Goalkeeping',  '2023-06-01');
GO

-- ── Team ────────────────────────────────────────────────────
INSERT INTO Team (TeamName, AgeCategory, Division) VALUES
('PuckMaster U14 Beyaz', 'U14', '1. Lig'),
('PuckMaster U16 Mavi',  'U16', '2. Lig'),
('PuckMaster U18 Kırmızı','U18','Süper Lig'),
('PuckMaster Senior A',  'Senior','Süper Lig');
GO

-- ── IceRink ─────────────────────────────────────────────────
INSERT INTO IceRink (FacilityName, RinkCode, Dimensions, Capacity, HourlyCost) VALUES
('Ankara Buz Pateni Sarayı',   'ANK-01', '60x30m', 3000, 1500.00),
('İstanbul Ice Arena',          'IST-01', '60x30m', 5000, 2500.00),
('Erzurum Kış Sporları Merkezi','ERZ-01', '56x26m', 2000, 1000.00),
('Antalya Buzul Pisti',         'ANT-01', '40x20m', 1200,  800.00);
GO

-- ── TrainingSession ─────────────────────────────────────────
INSERT INTO TrainingSession (TeamId, CoachId, RinkId, SessionTitle, SessionDate, StartTime, EndTime, FocusArea) VALUES
(1, 1, 1, 'Temel Kayak Teknikleri',     '2026-11-02', '09:00', '10:30', 'Skating'),
(1, 2, 1, 'Şut Atışı Çalışması',        '2026-11-04', '10:00', '11:30', 'Shooting'),
(2, 1, 2, 'Güç Oyunu Taktikleri',        '2026-11-03', '14:00', '15:30', 'Power Play'),
(3, 3, 3, 'Kaleci Antrenmanı',           '2026-11-05', '08:00', '09:30', 'Skating'),
(3, 1, 2, 'Penaltı Defansı',             '2026-11-06', '16:00', '17:30', 'Penalty Kill'),
(4, 3, 1, 'Maç Simülasyonu',             '2026-11-07', '18:00', '20:00', 'Scrimmage'),
(2, 2, 3, 'Hız ve Çeviklik',             '2026-11-08', '11:00', '12:30', 'Skating'),
(1, 1, 4, 'Mini Maç',                    '2026-11-09', '15:00', '16:30', 'Scrimmage');
GO

-- ── Equipment ───────────────────────────────────────────────
INSERT INTO Equipment (PlayerId, SerialNumber, EquipmentType, ConditionStatus, PurchaseDate) VALUES
(1, 'HLM-2024-001', 'Helmet',  'Good',        '2024-09-01'),
(1, 'STK-2024-002', 'Stick',   'Good',        '2024-09-01'),
(2, 'SKT-2024-003', 'Skates',  'New',         '2025-01-10'),
(3, 'PAD-2024-004', 'Pads',    'Fair',        '2024-03-15'),
(4, 'GLV-2024-005', 'Gloves',  'Good',        '2024-06-20'),
(5, 'HLM-2024-006', 'Helmet',  'Good',        '2024-08-01'),
(5, 'PAD-2024-007', 'Pads',    'New',         '2025-02-01'),
(NULL, 'STK-2025-008', 'Stick',   'New',      '2025-05-10'),  -- Atanmamış
(NULL, 'JRS-2025-009', 'Jersey',  'New',      '2025-05-10'),  -- Atanmamış
(6, 'SKT-2024-010', 'Skates',  'NeedsRepair', '2023-11-01');
GO

PRINT '=== PuckMasterDB başarıyla oluşturuldu. ===';
GO

