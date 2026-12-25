USE PuckMasterDB;
GO

-- 1. Person 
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
('10000000011', N'Emre Karahan',    N'0542-123-0011 | emre.karahan@puckmaster.org',    '1994-02-19'),
('10000000012', N'Kerem Yavuz',     N'0543-201-0012 | kerem.yavuz@puckmaster.org',     '2014-04-05'),
('10000000013', N'Defne Kurt',      N'0544-202-0013 | defne.kurt@puckmaster.org',      '2012-08-14'),
('10000000014', N'Mert Aksoy',      N'0545-203-0014 | mert.aksoy@puckmaster.org',      '2010-10-28'),
('10000000015', N'Serkan Polat',    N'0546-301-0015 | serkan.polat@puckmaster.org',    '1987-01-19'),
('10000000016', N'Gülşen Özkan',    N'0547-302-0016 | gulsen.ozkan@puckmaster.org',    '1991-06-08'),
('10000000017', N'Tolga Aslan',     N'0548-303-0017 | tolga.aslan@puckmaster.org',     '1984-09-23'),
('10000000018', N'Berna Tekin',     N'0549-304-0018 | berna.tekin@puckmaster.org',     '1992-11-11'),
('10000000019', N'Oğuzhan Şen',     N'0551-305-0019 | oguzhan.sen@puckmaster.org',     '1980-03-27'),
('10000000020', N'Pınar Güneş',     N'0552-306-0020 | pinar.gunes@puckmaster.org',     '1989-07-16'),
('10000000021', N'Volkan Kaplan',   N'0553-307-0021 | volkan.kaplan@puckmaster.org',   '1986-12-04'),
('10000000022', N'İrem Yalçın',     N'0554-401-0022 | irem.yalcin@puckmaster.org',     '1995-05-30');
GO

-- 2. Team 
INSERT INTO Team (Team_Name, Age_Group, Division) VALUES
(N'PuckMaster U14 Beyaz',   'U14',    N'1. Lig'),
(N'PuckMaster U16 Mavi',    'U16',    N'2. Lig'),
(N'PuckMaster U18 Kırmızı', 'U18',    N'Süper Lig'),
(N'PuckMaster Senior A',    'Senior', N'Süper Lig'),
(N'PuckMaster U12 Yıldız',  'U12',    N'2. Lig'),
(N'PuckMaster U14 Siyah',   'U14',    N'2. Lig'),
(N'PuckMaster U16 Gri',     'U16',    N'1. Lig'),
(N'PuckMaster U18 Lacivert','U18',    N'1. Lig'),
(N'PuckMaster Senior B',    'Senior', N'1. Lig'),
(N'PuckMaster Akademi A',   'U12',    N'1. Lig');
GO

-- 3. Coach 
INSERT INTO Coach (Person_ID, Coaching_Level, Specialisation, Contract_Start_Date) VALUES
(7, N'Level-3', N'Tactics & Power Play',   '2024-09-01'),
(8, N'Level-2', N'Skating & Conditioning', '2025-01-15'),
(9,  N'Master',  N'Goaltending & Defense',  '2023-06-01'),
(15, N'Level-2', N'Shooting & Puck Handling','2024-02-10'),
(16, N'Level-1', N'Youth Skating Basics',    '2025-03-01'),
(17, N'Level-3', N'Penalty Kill & Forecheck','2023-10-15'),
(18, N'Level-2', N'Strength & Conditioning', '2024-08-20'),
(19, N'Master',  N'Head Coach Tactics',      '2022-05-01'),
(20, N'Level-1', N'Player Development',      '2025-06-01'),
(21, N'Level-3', N'Defensive Systems',       '2023-11-12');
GO

-- 4. Player 
INSERT INTO Player (Person_ID, Jersey_Number, Position, Stick_Hand, Licence_Number, Medical_Clearance, Team_ID) VALUES
(1,  10, 'Center',     'Right', 'LIC-2026-001', 1, 1),
(2,  22, 'Left Wing',  'Left',  'LIC-2026-002', 1, 2),
(3,   5, 'Defenseman', 'Right', 'LIC-2026-003', 0, 1),
(4,  17, 'Right Wing', 'Left',  'LIC-2026-004', 1, 3),
(5,  31, 'Goalie',     'Left',  'LIC-2026-005', 1, 1),
(6,   8, 'Defenseman', 'Right', 'LIC-2026-006', 0, 2),
(10, 14, 'Center',     'Left',  'LIC-2026-007', 1, 4),
(12, 19, 'Right Wing', 'Right', 'LIC-2026-008', 1, 5),
(13, 27, 'Goalie',     'Left',  'LIC-2026-009', 1, 6),
(14, 44, 'Left Wing',  'Right', 'LIC-2026-010', 0, 7);
GO

-- 5. Ice_Rink
INSERT INTO Ice_Rink (Arena_Name, Size_of_Rink, Capacity, Cost_Per_Hour) VALUES
(N'Ankara Buz Pateni Sarayı',     '60x30m', 3000, 1500.00),
(N'İstanbul Ice Arena',           '60x30m', 5000, 2500.00),
(N'Erzurum Kış Sporları Merkezi', '56x26m', 2000, 1000.00),
(N'Antalya Buzul Pisti',          '40x20m', 1200,  800.00),
(N'İzmir Bornova Buz Pisti',      '60x30m', 2800, 1600.00),
(N'Kocaeli Olimpik Buz Sporları', '60x30m', 3500, 1800.00),
(N'Bursa Osmangazi Ice Hall',     '56x26m', 1800, 1100.00),
(N'Eskişehir Anadolu Arena',      '56x26m', 1600,  950.00),
(N'Samsun Karadeniz Buz Merkezi', '60x30m', 2200, 1250.00),
(N'Kayseri Erciyes Ice Arena',    '60x30m', 3200, 1400.00);
GO

-- 6. Training_Session
INSERT INTO Training_Session (Rink_ID, Training_Date, Start_Time, Training_Title, End_Time, Training_Type, Team_ID, Coach_ID) VALUES
(1, '2026-12-08', '09:00', N'Temel Kayma Teknikleri',  '10:30', 'Skating',      1, 8),
(1, '2026-12-10', '10:00', N'Şut ve Pas Çalışması',    '11:30', 'Shooting',     1, 7),
(2, '2026-12-09', '14:00', N'Güç Oyunu Taktikleri',    '15:30', 'Power Play',   2, 7),
(3, '2026-12-11', '08:00', N'Kaleci Refleks Antrenmanı','09:30','Goalkeeping',  3, 9),
(2, '2026-12-12', '16:00', N'Penaltı Öldürme Savunması','17:30','Penalty Kill', 3, 7),
(1, '2026-12-13', '18:00', N'Tam Saha Maç Simülasyonu','20:00','Scrimmage',    4, 9),
(3, '2026-12-14', '11:00', N'Hız ve Çeviklik Parkuru', '12:30', 'Conditioning', 2, 8),
(4, '2026-12-15', '15:00', N'Haftalık Hazırlık Maçı',  '16:30', 'Scrimmage',    1, 7),
(5, '2026-12-16', '09:30', N'Minikler Denge Çalışması', '11:00', 'Skating',      5, 16),
(6, '2026-12-17', '13:00', N'Kaleci Pozisyon Alma',     '14:30', 'Goalkeeping',  6, 17),
(7, '2026-12-18', '15:30', N'Hücum Çıkış Taktikleri',   '17:00', 'Power Play',   7, 15),
(8, '2026-12-19', '17:00', N'Dayanıklılık & Kondisyon', '18:30', 'Conditioning', 8, 18);
GO

-- 7. Equipment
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

-- 8. App_User (2 Admins linked to Staff Persons 11 and 22; 8 Coaches linked to Coach Persons 7-9 and 15-19)
INSERT INTO App_User (Username, Password_Hash, Role, Person_ID) VALUES
('admin',  LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)), 'Admin', 11),
('coach1', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 7),
('coach2', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 8),
('admin2', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)), 'Admin', 22),
('coach3', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 9),
('coach4', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 15),
('coach5', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 16),
('coach6', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 17),
('coach7', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 18),
('coach8', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'coach123'), 2)), 'Coach', 19);
GO

PRINT '=== Sample seed data inserted successfully into PuckMasterDB. ===';
GO
