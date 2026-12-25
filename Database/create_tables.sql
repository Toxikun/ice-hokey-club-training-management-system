-- 1) Recreate Database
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
-- 2) Table Structures
-- ============================================================

-- 1. Person (Superclass)
CREATE TABLE Person (
    Person_ID       INT IDENTITY(1,1) PRIMARY KEY,
    National_ID     VARCHAR(11)       NOT NULL UNIQUE,
    Full_Name       NVARCHAR(100)     NOT NULL,
    Contact_Details NVARCHAR(150)     NOT NULL,
    Date_of_Birth   DATE              NOT NULL,
    Last_Modified   DATETIME          NOT NULL DEFAULT GETDATE()
);
GO

-- 2. Team
CREATE TABLE Team (
    Team_ID       INT IDENTITY(1,1) PRIMARY KEY,
    Team_Name     NVARCHAR(100)     NOT NULL UNIQUE,
    Age_Group     VARCHAR(20)       NOT NULL,
    Division      NVARCHAR(50)      NOT NULL,
    Last_Modified DATETIME          NOT NULL DEFAULT GETDATE()
);
GO

-- 3. Player (Subclass of Person)
CREATE TABLE Player (
    Person_ID         INT          PRIMARY KEY,
    Jersey_Number     INT          NOT NULL CHECK (Jersey_Number BETWEEN 1 AND 99),
    Position          VARCHAR(30)  NOT NULL CHECK (Position IN ('Goalie', 'Defenseman', 'Left Wing', 'Right Wing', 'Center')),
    Stick_Hand        VARCHAR(10)  NOT NULL CHECK (Stick_Hand IN ('Left', 'Right')),
    Licence_Number    VARCHAR(30)  NOT NULL UNIQUE,
    Medical_Clearance BIT          NOT NULL DEFAULT 0,
    Team_ID           INT          NOT NULL,
    Last_Modified     DATETIME     NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Player_Person FOREIGN KEY (Person_ID) REFERENCES Person(Person_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Player_Team   FOREIGN KEY (Team_ID)   REFERENCES Team(Team_ID)     ON DELETE NO ACTION
);
GO

-- 4. Coach (Subclass of Person)
CREATE TABLE Coach (
    Person_ID           INT           PRIMARY KEY,
    Coaching_Level      NVARCHAR(50)  NOT NULL,
    Specialisation      NVARCHAR(100) NOT NULL,
    Contract_Start_Date DATE          NOT NULL,
    Last_Modified       DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Coach_Person FOREIGN KEY (Person_ID) REFERENCES Person(Person_ID) ON DELETE NO ACTION
);
GO

-- 5. Ice_Rink
CREATE TABLE Ice_Rink (
    Rink_ID       INT IDENTITY(1,1) PRIMARY KEY,
    Arena_Name    NVARCHAR(100)     NOT NULL,
    Size_of_Rink  VARCHAR(30)       NOT NULL,
    Capacity      INT               NOT NULL CHECK (Capacity > 0),
    Cost_Per_Hour DECIMAL(10,2)     NOT NULL CHECK (Cost_Per_Hour >= 0),
    Last_Modified DATETIME          NOT NULL DEFAULT GETDATE()
);
GO

-- 6. Training_Session (Weak & Ternary Associative Table)
CREATE TABLE Training_Session (
    Rink_ID        INT           NOT NULL,
    Training_Date  DATE          NOT NULL,
    Start_Time     TIME          NOT NULL,
    Training_Title NVARCHAR(100) NOT NULL,
    End_Time       TIME          NOT NULL,
    Training_Type  VARCHAR(50)   NOT NULL,
    Team_ID        INT           NOT NULL,
    Coach_ID       INT           NOT NULL,
    Last_Modified  DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_Training_Session PRIMARY KEY (Rink_ID, Training_Date, Start_Time),
    CONSTRAINT CK_Session_Time     CHECK (End_Time > Start_Time),
    CONSTRAINT FK_Session_Rink     FOREIGN KEY (Rink_ID)  REFERENCES Ice_Rink(Rink_ID) ON DELETE NO ACTION,
    CONSTRAINT FK_Session_Team     FOREIGN KEY (Team_ID)  REFERENCES Team(Team_ID)     ON DELETE NO ACTION,
    CONSTRAINT FK_Session_Coach    FOREIGN KEY (Coach_ID) REFERENCES Coach(Person_ID)
);
GO

-- 7. Equipment
CREATE TABLE Equipment (
    Serial_Number  VARCHAR(50) PRIMARY KEY,
    Equipment_Type VARCHAR(50) NOT NULL,
    Purchase_Date  DATE        NOT NULL,
    Condition      VARCHAR(30) NOT NULL CHECK (Condition IN ('New', 'Good', 'Worn', 'Damaged')),
    Player_ID      INT         NULL,
    Last_Modified  DATETIME    NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Equipment_Player FOREIGN KEY (Player_ID) REFERENCES Player(Person_ID) ON DELETE SET NULL
);
GO

-- 8. App_User (Authentication & Role-Based Access)
CREATE TABLE App_User (
    User_ID       INT IDENTITY(1,1) PRIMARY KEY,
    Username      VARCHAR(50)       NOT NULL UNIQUE,
    Password_Hash VARCHAR(255)      NOT NULL,
    Role          VARCHAR(20)       NOT NULL CHECK (Role IN ('Admin', 'Coach')),
    Person_ID     INT               NULL,
    Last_Modified DATETIME          NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_AppUser_Person FOREIGN KEY (Person_ID) REFERENCES Person(Person_ID) ON DELETE SET NULL
);
GO

-- ============================================================
-- 3) Non-Clustered Indices
-- ============================================================

-- Speed up team roster lookups
CREATE NONCLUSTERED INDEX IX_Player_TeamID ON Player(Team_ID);

-- Speed up equipment inventory queries per player
CREATE NONCLUSTERED INDEX IX_Equipment_PlayerID ON Equipment(Player_ID);

-- Speed up team and coach training schedule queries
CREATE NONCLUSTERED INDEX IX_Session_Team_Date ON Training_Session(Team_ID, Training_Date);
CREATE NONCLUSTERED INDEX IX_Session_Coach_Date ON Training_Session(Coach_ID, Training_Date);
GO

-- ============================================================
-- 4) Views
-- ============================================================

-- View 1: Active Player Roster with Dynamically Calculated Age
CREATE VIEW vw_ActivePlayerRoster AS
SELECT
    p.Person_ID,
    p.National_ID,
    p.Full_Name,
    DATEDIFF(YEAR, p.Date_of_Birth, GETDATE()) AS Age,
    pl.Jersey_Number,
    pl.Position,
    pl.Stick_Hand,
    pl.Licence_Number,
    pl.Medical_Clearance,
    t.Team_Name,
    t.Age_Group,
    t.Division
FROM Person p
INNER JOIN Player pl ON p.Person_ID = pl.Person_ID
INNER JOIN Team t ON pl.Team_ID = t.Team_ID;
GO

-- View 2: Complete Training Session Schedule with Arena, Team, and Coach Names
CREATE VIEW vw_TrainingScheduleDetails AS
SELECT
    ts.Training_Date,
    ts.Start_Time,
    ts.End_Time,
    ts.Training_Title,
    ts.Training_Type,
    ir.Arena_Name,
    ir.Cost_Per_Hour,
    t.Team_Name,
    p.Full_Name AS Coach_Name,
    c.Coaching_Level
FROM Training_Session ts
INNER JOIN Ice_Rink ir ON ts.Rink_ID = ir.Rink_ID
INNER JOIN Team t ON ts.Team_ID = t.Team_ID
INNER JOIN Coach c ON ts.Coach_ID = c.Person_ID
INNER JOIN Person p ON c.Person_ID = p.Person_ID;
GO

-- ============================================================
-- 5) Triggers
-- ============================================================

-- Trigger 1: Automatically update Last_Modified timestamp on Player updates
CREATE TRIGGER trg_Update_Player_Modified
ON Player
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Player
    SET Last_Modified = GETDATE()
    FROM Player pl
    INNER JOIN inserted i ON pl.Person_ID = i.Person_ID;
END;
GO

-- Trigger 2: Automatically update Last_Modified timestamp on Training_Session updates
CREATE TRIGGER trg_Update_Session_Modified
ON Training_Session
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Training_Session
    SET Last_Modified = GETDATE()
    FROM Training_Session ts
    INNER JOIN inserted i
        ON ts.Rink_ID = i.Rink_ID
       AND ts.Training_Date = i.Training_Date
       AND ts.Start_Time = i.Start_Time;
END;
GO

-- Trigger 3: Enforce Disjoint IS-A Specialization (A Coach cannot also be inserted as a Player)
CREATE TRIGGER trg_Enforce_Disjoint_Player
ON Player
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        INNER JOIN Coach c ON i.Person_ID = c.Person_ID
    )
    BEGIN
        RAISERROR ('Disjoint Constraint Violation: A Person registered as a Coach cannot be added as a Player.', 16, 1);
        RETURN;
    END

    INSERT INTO Player (Person_ID, Jersey_Number, Position, Stick_Hand, Licence_Number, Medical_Clearance, Team_ID, Last_Modified)
    SELECT Person_ID, Jersey_Number, Position, Stick_Hand, Licence_Number, Medical_Clearance, Team_ID, GETDATE()
    FROM inserted;
END;
GO

-- Trigger 4: Enforce Disjoint IS-A Specialization (A Player cannot also be inserted as a Coach)
CREATE TRIGGER trg_Enforce_Disjoint_Coach
ON Coach
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        INNER JOIN Player p ON i.Person_ID = p.Person_ID
    )
    BEGIN
        RAISERROR ('Disjoint Constraint Violation: A Person registered as a Player cannot be added as a Coach.', 16, 1);
        RETURN;
    END

    INSERT INTO Coach (Person_ID, Coaching_Level, Specialisation, Contract_Start_Date, Last_Modified)
    SELECT Person_ID, Coaching_Level, Specialisation, Contract_Start_Date, GETDATE()
    FROM inserted;
END;
GO

PRINT '=== PuckMasterDB schema, indices, views, and triggers created successfully. ===';
GO
