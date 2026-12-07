-- ============================================================
-- PuckMaster - Professional Ice Hockey Club Management System
-- Sample Seed Data Script (MS SQL Server)
-- Strictly conforms to all CHECK, UNIQUE, PK, FK, and Trigger rules
-- ============================================================

USE PuckMasterDB;
GO

-- 1. Person (11 rows: 7 Players [1-6, 10], 3 Coaches [7-9], 1 Unassigned Staff [11])
INSERT INTO Person (National_ID, Full_Name, Contact_Details, Date_of_Birth) VALUES
('10000000001', N'Ahmet Yıldırım', N'0532-111-0001 | ahmet.yildirim@puckmaster.org',  '2012-03-15'),
('10000000002', N'Elif Kaya',       N'0533-222-0002 | elif.kaya@puckmaster.org',       '2010-06-22'),
('10000000003', N'Burak Demir',     N'0534-333-0003 | burak.demir@puckmaster.org',     '2012-01-10'),
('10000000004', N'Zeynep Arslan',   N'0535-444-0004 | zeynep.arslan@puckmaster.org',   '2008-11-30'),
('10000000005', N'Can Öztürk',      N'0536-555-0005 | can.ozturk@puckmaster.org',      '2012-05-18'),
('10000000006', N'Selin Çelik',     N'0537-666-0006 | selin.celik@puckmaster.org',     '2010-09-25'),
('10000000007', N'Mehmet Koç',      N'0538-777-0007 | mehmet.koc@puckmaster.org',      '1985-04-12'),
('10000000008', N'Ayşe Şahin',      N'0539-888-0008 | ayse.sahin@puckmaster.org',      '1990-08-03'),
('10000000009', N'Hakan Erdoğan',   N'0530-999-0009 | hakan.erdogan@puckmaster.org',   '1982-12-01'),
('10000000010', N'Deniz Aydın',     N'0531-000-0010 | deniz.aydin@puckmaster.org',     '2001-07-07'),
('10000000011', N'Emre Karahan',    N'0542-123-0011 | emre.karahan@puckmaster.org',    '1994-02-19');
GO

-- 2. Team (4 rows -> Team_ID 1..4)
INSERT INTO Team (Team_Name, Age_Group, Division) VALUES
(N'PuckMaster U14 Beyaz',   'U14',    N'1. Lig'),
(N'PuckMaster U16 Mavi',    'U16',    N'2. Lig'),
(N'PuckMaster U18 Kırmızı', 'U18',    N'Süper Lig'),
(N'PuckMaster Senior A',    'Senior', N'Süper Lig');
GO

-- 3. Coach (3 rows -> Person_ID 7, 8, 9)
INSERT INTO Coach (Person_ID, Coaching_Level, Specialisation, Contract_Start_Date) VALUES
(7, N'Level-3', N'Tactics & Power Play',   '2024-09-01'),
(8, N'Level-2', N'Skating & Conditioning', '2025-01-15'),
(9, N'Master',  N'Goaltending & Defense',  '2023-06-01');
GO

-- 4. Player (7 rows -> Person_ID 1, 2, 3, 4, 5, 6, 10)
-- Note: Position uses 'Goalie' per CHECK constraint; 2 players have Medical_Clearance = 0
INSERT INTO Player (Person_ID, Jersey_Number, Position, Stick_Hand, Licence_Number, Medical_Clearance, Team_ID) VALUES
(1,  10, 'Center',     'Right', 'LIC-2026-001', 1, 1),
(2,  22, 'Left Wing',  'Left',  'LIC-2026-002', 1, 2),
(3,   5, 'Defenseman', 'Right', 'LIC-2026-003', 0, 1),
(4,  17, 'Right Wing', 'Left',  'LIC-2026-004', 1, 3),
(5,  31, 'Goalie',     'Left',  'LIC-2026-005', 1, 1),
(6,   8, 'Defenseman', 'Right', 'LIC-2026-006', 0, 2),
(10, 14, 'Center',     'Left',  'LIC-2026-007', 1, 4);
GO

-- 5. Ice_Rink (4 rows -> Rink_ID 1..4)
INSERT INTO Ice_Rink (Arena_Name, Size_of_Rink, Capacity, Cost_Per_Hour) VALUES
(N'Ankara Buz Pateni Sarayı',     '60x30m', 3000, 1500.00),
(N'İstanbul Ice Arena',           '60x30m', 5000, 2500.00),
(N'Erzurum Kış Sporları Merkezi', '56x26m', 2000, 1000.00),
(N'Antalya Buzul Pisti',          '40x20m', 1200,  800.00);
GO

-- 6. Training_Session (8 rows; Coach_ID strictly references Coach.Person_ID 7, 8, or 9)
INSERT INTO Training_Session (Rink_ID, Training_Date, Start_Time, Training_Title, End_Time, Training_Type, Team_ID, Coach_ID) VALUES
(1, '2026-12-08', '09:00', N'Temel Kayma Teknikleri',  '10:30', 'Skating',      1, 8),
(1, '2026-12-10', '10:00', N'Şut ve Pas Çalışması',    '11:30', 'Shooting',     1, 7),
(2, '2026-12-09', '14:00', N'Güç Oyunu Taktikleri',    '15:30', 'Power Play',   2, 7),
(3, '2026-12-11', '08:00', N'Kaleci Refleks Antrenmanı','09:30','Goalkeeping',  3, 9),
(2, '2026-12-12', '16:00', N'Penaltı Öldürme Savunması','17:30','Penalty Kill', 3, 7),
(1, '2026-12-13', '18:00', N'Tam Saha Maç Simülasyonu','20:00','Scrimmage',    4, 9),
(3, '2026-12-14', '11:00', N'Hız ve Çeviklik Parkuru', '12:30', 'Conditioning', 2, 8),
(4, '2026-12-15', '15:00', N'Haftalık Hazırlık Maçı',  '16:30', 'Scrimmage',    1, 7);
GO

-- 7. Equipment (10 rows; Condition strictly in ('New', 'Good', 'Worn', 'Damaged'); 2 rows in club storage NULL)
INSERT INTO Equipment (Serial_Number, Equipment_Type, Purchase_Date, Condition, Player_ID) VALUES
('HLM-2024-001', 'Helmet', '2024-09-01', 'Good',    1),
('STK-2024-002', 'Stick',  '2024-09-01', 'Good',    1),
('SKT-2024-003', 'Skates', '2025-01-10', 'New',     2),
('PAD-2024-004', 'Pads',   '2024-03-15', 'Worn',    3),
('GLV-2024-005', 'Gloves', '2024-06-20', 'Good',    4),
('HLM-2024-006', 'Helmet', '2024-08-01', 'Good',    5),
('PAD-2024-007', 'Pads',   '2025-02-01', 'New',     5),
('STK-2025-008', 'Stick',  '2025-05-10', 'New',     NULL),
('JRS-2025-009', 'Jersey', '2025-05-10', 'New',     NULL),
('SKT-2024-010', 'Skates', '2023-11-01', 'Damaged', 6);
GO

PRINT '=== Sample seed data inserted successfully into PuckMasterDB. ===';
GO
