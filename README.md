# 🏒 PuckMaster – Professional Ice Hockey Club Management System

> **TED University — CMPE 232 Database Systems Term Project (Group 8)**  
> **Tech Stack:** C# · Windows Forms (.NET Framework 4.8) · Entity Framework 6.5.1 (Database-First `.edmx`) · LINQ · MS SQL Server / LocalDB

---

## 📁 Folder & File Structure

```
ice-hokey-club-training-management-system/
├── .gitignore
├── PuckMaster.sln                         ← Visual Studio 2022 solution
├── README.md                              ← Project documentation
├── .vscode/
│   ├── settings.json
│   └── tasks.json                         ← Antigravity / VS Code MSBuild & Run tasks
├── Database/
│   ├── create_tables.sql                  ← DDL: 8 tables, constraints, 4 indices, 2 views, 4 triggers
│   └── seed_data.sql                      ← Sample data + SHA-256 test accounts
└── PuckMaster/
    ├── PuckMaster.csproj                  ← .NET Framework 4.8 WinForms project
    ├── App.config                         ← EF6 SqlClient config & (localdb)\MSSQLLocalDB connection
    ├── packages.config                    ← EntityFramework 6.5.1
    ├── Program.cs                         ← Entry point (launches LoginForm)
    ├── Model1.edmx (+ .Context.cs, POCOs) ← EF6 Database-First model (8 tables + 2 views)
    ├── Security/
    │   ├── SecurityHelper.cs              ← SHA-256 password hashing & verification
    │   ├── SessionManager.cs              ← Static session state (Role, User_ID, Person_ID)
    │   └── DbErrorHelper.cs               ← Friendly SQL/EF6 constraint error formatting
    └── Forms/
        ├── LoginForm.cs                   ← Login & Staff Account Signup
        ├── MainDashboardForm.cs           ← Start Page (4 stat cards, 3 charts, Quick Roster filter)
        ├── AdminDashboardForm.cs          ← Admin Control Panel hub
        ├── ManageAccountForm.cs           ← Update Contact_Details & Password_Hash
        ├── ManagePersonnelForm.cs         ← Register Person (Disjoint IS-A), Players & Medical, Coaches
        ├── ManageTeamsRinksForm.cs        ← Teams & Ice Rinks CRUD (with cascade warnings)
        ├── TrainingSessionForm.cs         ← Ternary scheduling CRUD + conflict & clearance checks
        ├── ManageEquipmentForm.cs         ← Equipment inventory + Assign / Return to Storage
        └── PresetQueriesSqlForm.cs        ← Preset Reports (JSON persisted) & Admin SQL Console
```

---

## 🗄️ Database Architecture (MS SQL Server)

### Entity-Relationship Schema (8 Tables)

```mermaid
erDiagram
    Person ||--o| Player : "Disjoint IS-A (1:0..1)"
    Person ||--o| Coach : "Disjoint IS-A (1:0..1)"
    Person ||--o{ App_User : "Auth Link (SET NULL)"
    Team ||--o{ Player : "Plays_For (1:N CASCADE)"
    Team ||--o{ Training_Session : "Attends (1:N CASCADE)"
    Ice_Rink ||--o{ Training_Session : "Hosts Identifying (1:N CASCADE)"
    Coach ||--o{ Training_Session : "Leads (1:N)"
    Player ||--o{ Equipment : "Allocated_To (1:N SET NULL)"

    Person {
        int Person_ID PK
        varchar National_ID UK
        nvarchar Full_Name
        nvarchar Contact_Details
        date Date_of_Birth
        datetime Last_Modified
    }
    Team {
        int Team_ID PK
        nvarchar Team_Name UK
        varchar Age_Group
        nvarchar Division
        datetime Last_Modified
    }
    Player {
        int Person_ID PK_FK
        int Jersey_Number
        varchar Position
        varchar Stick_Hand
        varchar Licence_Number UK
        bit Medical_Clearance
        int Team_ID FK
        datetime Last_Modified
    }
    Coach {
        int Person_ID PK_FK
        nvarchar Coaching_Level
        nvarchar Specialisation
        date Contract_Start_Date
        datetime Last_Modified
    }
    Ice_Rink {
        int Rink_ID PK
        nvarchar Arena_Name
        varchar Size_of_Rink
        int Capacity
        decimal Cost_Per_Hour
        datetime Last_Modified
    }
    Training_Session {
        int Rink_ID PK_FK
        date Training_Date PK
        time Start_Time PK
        nvarchar Training_Title
        time End_Time
        varchar Training_Type
        int Team_ID FK
        int Coach_ID FK
        datetime Last_Modified
    }
    Equipment {
        varchar Serial_Number PK
        varchar Equipment_Type
        date Purchase_Date
        varchar Condition
        int Player_ID FK_NULL
        datetime Last_Modified
    }
    App_User {
        int User_ID PK
        varchar Username UK
        varchar Password_Hash
        varchar Role
        int Person_ID FK_NULL
        datetime Last_Modified
    }
```

### Views, Triggers, and Non-Clustered Indices

| Object Type | Name | Purpose |
| :--- | :--- | :--- |
| **View** | `vw_ActivePlayerRoster` | Joins `Person`, `Player`, and `Team`; dynamically computes derived `Age` (`DATEDIFF(YEAR, Date_of_Birth, GETDATE())`). |
| **View** | `vw_TrainingScheduleDetails` | Joins `Training_Session`, `Ice_Rink`, `Team`, `Coach`, and `Person` for human-readable schedule reporting. |
| **Trigger** | `trg_Enforce_Disjoint_Player` | `INSTEAD OF INSERT ON Player` — prevents a `Person` already registered as a `Coach` from being added as a `Player`. |
| **Trigger** | `trg_Enforce_Disjoint_Coach` | `INSTEAD OF INSERT ON Coach` — prevents a `Person` already registered as a `Player` from being added as a `Coach`. |
| **Trigger** | `trg_Update_Player_Modified` | `AFTER UPDATE ON Player` — automatically refreshes `Last_Modified = GETDATE()`. |
| **Trigger** | `trg_Update_Session_Modified` | `AFTER UPDATE ON Training_Session` — automatically refreshes `Last_Modified = GETDATE()` via composite PK. |
| **Index** | `IX_Player_TeamID` | Non-clustered index on `Player(Team_ID)` for fast team roster lookups. |
| **Index** | `IX_Equipment_PlayerID` | Non-clustered index on `Equipment(Player_ID)` for player gear queries. |
| **Index** | `IX_Session_Team_Date` | Non-clustered index on `Training_Session(Team_ID, Training_Date)` for team schedule lookups. |
| **Index** | `IX_Session_Coach_Date` | Non-clustered index on `Training_Session(Coach_ID, Training_Date)` for coach schedule lookups. |

---

## 🖥️ Application Modules

1. **Login & Staff Registration (`LoginForm.cs`):** Role-based authentication (`Admin` → `AdminDashboardForm`, `Coach` → `MainDashboardForm`) and transactional `Staff Account Signup` (`Person` + `App_User`).
2. **Start Page / Dashboard (`MainDashboardForm.cs`):** Live stat cards (`Total Players`, `Scheduled Sessions`, `Active Ice Rinks`, `Cleared Players`), 3 statistical charts (Rink Occupancy Pie, Players by Age Group Column, Medical Clearance Status Doughnut), and `Quick Roster Search` (`vw_ActivePlayerRoster` with Search, Age Group, and Division filters).
3. **Admin Control Panel (`AdminDashboardForm.cs`):** Master navigation hub with live entity counts and direct access to all management modules, `Regular Dashboard`, `Preset Reports`, and `SQL Console`.
4. **Manage Account (`ManageAccountForm.cs`):** Updates signed-in user's `Contact_Details` and verifies/updates `Password_Hash` (SHA-256).
5. **Manage Personnel (`ManagePersonnelForm.cs`):**
   * *Register Person (Disjoint IS-A)*: Atomic transaction creating `Person` + either `Player` or `Coach`.
   * *Players & Medical Clearance*: Edit roster details, one-click `Toggle Clearance`, or delete player (gear returns to storage `NULL`).
   * *Coaches*: Edit coach details or delete (guarded against active `Training_Session` references).
6. **Manage Teams & Ice Rinks (`ManageTeamsRinksForm.cs`):** Full CRUD for `Team` and `Ice_Rink` with explicit `ON DELETE CASCADE` impact warnings.
7. **Manage Training Sessions (`TrainingSessionForm.cs`):** Ternary CRUD with dynamic `Team`/`Coach`/`Ice_Rink` ComboBoxes, composite PK `(Rink_ID, Training_Date, Start_Time)` update support, rink overlap prevention, and medical clearance warnings for high-intensity sessions.
8. **Manage Equipment Inventory (`ManageEquipmentForm.cs`):** Natural PK `Serial_Number` CRUD, `"In Storage (Unassigned)"` (`NULL`) support, and quick `Assign to Player` / `Return to Storage` actions.
9. **Preset Reports & SQL Console (`PresetQueriesSqlForm.cs`):**
   * *Preset Reports (Coach & Admin)*: 5 built-in reports + add/delete/run custom `SELECT` reports persisted in `preset_queries.json`.
   * *Run SQL Commands (Admin Only)*: Execute arbitrary `SELECT` queries (`SqlDataAdapter`) or DML commands (`ExecuteNonQuery`) and save queries as preset reports.

---

## 🚀 Setup & Run Instructions

### 1. Create & Seed the Database

Run both SQL scripts in order against your local SQL Server instance (or `(localdb)\MSSQLLocalDB`):

```powershell
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -b -i "Database\create_tables.sql"
sqlcmd -S "(localdb)\MSSQLLocalDB" -f 65001 -b -i "Database\seed_data.sql"
```

*(If using SSMS with a full SQL Server instance such as `localhost` or `.\SQLEXPRESS`, execute `create_tables.sql` then `seed_data.sql` in SSMS and update the `data source` in `PuckMaster\App.config`.)*

### 2. Build & Run

* **Option A — Antigravity / VS Code:**
  * Press `Ctrl + Shift + P` → **Tasks: Run Task** → **Build & Run PuckMaster** (defined in `.vscode/tasks.json`), or run directly from PowerShell:
    ```powershell
    sqllocaldb start MSSQLLocalDB
    .\PuckMaster\bin\Debug\PuckMaster.exe
    ```
* **Option B — Visual Studio 2022:**
  * Open `PuckMaster.sln` → right-click Solution → **Restore NuGet Packages** (if needed) → press **F5**.

---

## 🔑 Demo Login Accounts

| Role | Username | Password | Linked Person | Landing Screen |
| :--- | :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `admin123` | Emre Karahan (`Person_ID = 11`) | `AdminDashboardForm` |
| **Coach** | `coach1` | `coach123` | Mehmet Koç (`Person_ID = 7`) | `MainDashboardForm` |
| **Coach** | `coach2` | `coach123` | Ayşe Şahin (`Person_ID = 8`) | `MainDashboardForm` |
