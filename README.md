# 🏒 PuckMaster – Buz Hokeyi Kulübü Yönetim Sistemi

> **CMPE232 Ders Projesi** — Windows Forms (.NET Framework 4.8) · Entity Framework 6 (Database-First / .edmx) · MS SQL Server

---

## 📁 Proje Dosya Yapısı

```
ice-hokey-club-training-management-system/
├── Database/
│   └── create_tables.sql          ← SQL Server betik dosyası
├── PuckMaster/
│   ├── Program.cs                 ← Ana giriş noktası
│   └── Forms/
│       ├── MainDashboardForm.cs   ← Dashboard + Grafikler
│       └── TrainingSessionForm.cs ← CRUD Modülü
└── README.md
```

---

## ADIM 1 – Veritabanını Oluştur (SSMS)

1. **SQL Server Management Studio (SSMS)** uygulamasını aç.
2. Yerel SQL Server örneğine bağlan (örn. `localhost` veya `.\SQLEXPRESS`).
3. **File → Open → File** ile `Database/create_tables.sql` dosyasını aç.
4. **Execute (F5)** ile betiği çalıştır.
5. Object Explorer'da `PuckMasterDB` veritabanının 7 tablosuyla birlikte oluştuğunu doğrula.

> **Not:** Betik `PuckMasterDB` zaten varsa önce siler ve tekrar oluşturur.

### Veritabanı ER Şeması

```mermaid
erDiagram
    Person ||--o| Player : "Disjoint IS-A"
    Person ||--o| Coach : "Disjoint IS-A"
    Team ||--o{ Player : "1:N (Plays_For)"
    Team ||--o{ TrainingSession : "1:N"
    Coach ||--o{ TrainingSession : "1:N"
    IceRink ||--o{ TrainingSession : "1:N"
    Player ||--o{ Equipment : "1:N (nullable)"

    Person {
        int Id PK
        nvarchar FullName
        nvarchar NationalId UK
        date BirthDate
        nvarchar Phone
        datetime LastModifiedDate
    }
    Player {
        int Id PK
        int PersonId FK_UK
        int TeamId FK
        nvarchar LicenceNumber UK
        int JerseyNumber
        nvarchar Position
        nvarchar StickHand
        bit MedicalClearance
        datetime LastModifiedDate
    }
    Coach {
        int Id PK
        int PersonId FK_UK
        nvarchar CertificationLevel
        nvarchar Specialization
        date ContractStartDate
        datetime LastModifiedDate
    }
    Team {
        int Id PK
        nvarchar TeamName
        nvarchar AgeCategory
        nvarchar Division
        datetime LastModifiedDate
    }
    IceRink {
        int Id PK
        nvarchar FacilityName
        nvarchar RinkCode UK
        nvarchar Dimensions
        int Capacity
        decimal HourlyCost
        datetime LastModifiedDate
    }
    TrainingSession {
        int Id PK
        int TeamId FK
        int CoachId FK
        int RinkId FK
        nvarchar SessionTitle
        date SessionDate
        time StartTime
        time EndTime
        nvarchar FocusArea
        datetime LastModifiedDate
    }
    Equipment {
        int Id PK
        int PlayerId FK_nullable
        nvarchar SerialNumber UK
        nvarchar EquipmentType
        nvarchar ConditionStatus
        date PurchaseDate
        datetime LastModifiedDate
    }
```

### Ternary Relationship Açıklaması

`TrainingSession` tablosu **Team**, **Coach** ve **IceRink** arasında **üçlü (ternary) ilişki** kurar:

```mermaid
flowchart LR
    T["Team"] -->|TeamId FK| TS["TrainingSession"]
    C["Coach"] -->|CoachId FK| TS
    R["IceRink"] -->|RinkId FK| TS
    TS -->|CASCADE DELETE| T
    TS -->|CASCADE DELETE| C
    TS -->|CASCADE DELETE| R
```

---

## ADIM 2 – Visual Studio'da Proje Oluştur

### 2.1 Yeni Proje

1. **Visual Studio 2022** → **Create a new project**
2. Şablonlar arasında **"Windows Forms App (.NET Framework)"** seç.

> ⚠️ **"Windows Forms App"** (yani .NET 6/7/8/9) DEĞİL — mutlaka **(.NET Framework)** yazan şablonu seç. Yoksa .edmx desteği olmaz.

3. Proje ayarları:

   | Alan | Değer |
   |------|-------|
   | **Project name** | `PuckMaster` |
   | **Location** | `.../ice-hokey-club-training-management-system/` |
   | **Framework** | `.NET Framework 4.8` |

4. **Create** butonuna bas.

### 2.2 Mevcut Dosyaları Projeye Ekle

1. Solution Explorer'da projeye sağ tık → **Add → Existing Item...**
2. Şu dosyaları ekle:
   - `Program.cs`
   - `Forms/MainDashboardForm.cs`
   - `Forms/TrainingSessionForm.cs`
3. Varsayılan `Form1.cs` ve `Form1.Designer.cs` dosyalarını projeden kaldır (Delete).
4. **Project → Properties → Application** sekmesinde **Startup object** alanını `PuckMaster.Program` olarak ayarla.

### 2.3 System.Windows.Forms.DataVisualization Referansı

Dashboard'daki grafik bileşeni için:

1. **Project → Add Reference → Assemblies → Framework**
2. Listeden **System.Windows.Forms.DataVisualization** seç ve **OK** ile ekle.

> **Not:** Bu assembly `.NET Framework 4.8` ile varsayılan olarak gelir, sadece referans olarak eklenmesi gerekir.

---

## ADIM 3 – NuGet'ten Entity Framework 6 Kur

1. **Tools → NuGet Package Manager → Package Manager Console**
2. Konsolda şu komutu çalıştır:

```powershell
Install-Package EntityFramework -Version 6.5.1
```

> **İpucu:** Alternatif olarak: **Tools → NuGet Package Manager → Manage NuGet Packages for Solution → Browse** sekmesinde "EntityFramework" ara ve en son 6.x sürümünü yükle.

---

## ADIM 4 – ADO.NET Entity Data Model (.edmx) Oluştur

Bu adım, veritabanındaki tabloları C# entity sınıflarına ve bir DbContext'e otomatik olarak çevirir.

### 4.1 .edmx Dosyasını Ekle

1. Solution Explorer'da projeye sağ tık → **Add → New Item...**
2. Sol panelden **Data** → **ADO.NET Entity Data Model** seç.
3. İsim olarak **`PuckMasterModel.edmx`** yaz → **Add**

### 4.2 Wizard – Model İçeriği

1. **"EF Designer from database"** (Database-First) seç → **Next**

### 4.3 Wizard – Bağlantı Ayarı

1. **New Connection** butonuna tıkla.
2. Bağlantı bilgileri:

   | Alan | Değer |
   |------|-------|
   | **Server name** | `localhost` veya `.\SQLEXPRESS` (kuruluma bağlı) |
   | **Authentication** | Windows Authentication (veya SQL Auth) |
   | **Database** | `PuckMasterDB` |

3. **Test Connection** → başarılı → **OK**
4. `App.config`'te saklanacak connection string adı: **`PuckMasterDBEntities`** → **Next**

### 4.4 Wizard – Tablo Seçimi

1. **Tables** node'unu genişlet.
2. **Tüm 7 tabloyu** işaretle:
   - ☑ Person
   - ☑ Player
   - ☑ Coach
   - ☑ Team
   - ☑ IceRink
   - ☑ TrainingSession
   - ☑ Equipment
3. **Model Namespace**: `PuckMasterModel`
4. **Finish** butonuna bas.

### 4.5 Sonuç

Visual Studio otomatik olarak şunları oluşturur:

```
PuckMaster/
├── PuckMasterModel.edmx
│   ├── PuckMasterModel.Context.tt
│   │   └── PuckMasterModel.Context.cs    ← PuckMasterDBEntities (DbContext)
│   ├── PuckMasterModel.tt
│   │   ├── Person.cs
│   │   ├── Player.cs
│   │   ├── Coach.cs
│   │   ├── Team.cs
│   │   ├── IceRink.cs
│   │   ├── TrainingSession.cs
│   │   └── Equipment.cs
│   └── PuckMasterModel.Designer.cs
└── App.config                            ← Connection string burada
```

> ⚠️ Kodda kullanılan `PuckMasterDBEntities` sınıf adı, wizard'da connection string adı olarak girdiğiniz isimle **aynı** olmalı. Farklı bir isim verdiyseniz, kod dosyalarındaki `new PuckMasterDBEntities()` çağrılarını güncelleyin.

---

## ADIM 5 – App.config Connection String Kontrolü

`.edmx` wizard'ı bunu otomatik oluşturur. Doğrulayın:

```xml
<connectionStrings>
  <add name="PuckMasterDBEntities"
       connectionString="metadata=res://*/PuckMasterModel.csdl|
                         res://*/PuckMasterModel.ssdl|
                         res://*/PuckMasterModel.msl;
                         provider=System.Data.SqlClient;
                         provider connection string=&quot;
                         data source=localhost;
                         initial catalog=PuckMasterDB;
                         integrated security=True;
                         MultipleActiveResultSets=True;
                         App=EntityFramework&quot;"
       providerName="System.Data.EntityClient" />
</connectionStrings>
```

---

## ADIM 6 – Derleme ve Çalıştırma

1. **Build → Build Solution** (Ctrl+Shift+B)
2. Hata yoksa **Debug → Start Debugging** (F5)
3. Dashboard açılır; grafikler veritabanındaki verilerle dolar.
4. Sol menüden **📋 Antrenmanlar** butonuna tıklayarak CRUD formuna geçin.

---

## 🏗️ Kod Mimarisi Özeti

### MainDashboardForm (Dashboard + Grafikler)

| Bileşen | Açıklama |
|---------|----------|
| **Chart 1 – Pie** | `TrainingSessions.GroupBy(ts => ts.IceRink.FacilityName)` → Pist başına antrenman sayısı |
| **Chart 2 – Column** | `Teams.GroupBy(t => t.AgeCategory)` → Yaş kategorisine göre takım dağılımı |
| **Stat Cards** | Toplam sporcu, bu ay antrenman sayısı, aktif pist sayısı |
| **Sidebar** | Modül navigasyonu (Antrenmanlar, Sporcular, Antrenörler, Takımlar, Pistler, Ekipman) |

### TrainingSessionForm (CRUD Modülü)

| İşlem | LINQ / EF Yöntemi |
|-------|-------------------|
| **Listeleme** | `db.TrainingSessions.Include(...).OrderByDescending().Select().ToList()` |
| **Ekleme** | `db.TrainingSessions.Add(entity); db.SaveChanges();` |
| **Güncelleme** | `db.TrainingSessions.Find(id)` → alan güncelle → `db.SaveChanges();` |
| **Silme** | `db.TrainingSessions.Remove(entity); db.SaveChanges();` |
| **Arama** | `query.Where(ts => ts.SessionTitle.Contains(term) \|\| ...)` |

#### ComboBox Doldurma Stratejisi

```
Team    → db.Teams.Select(t => new { Id, Display = TeamName + AgeCategory })
Coach   → db.Coaches.Include(c => c.Person).Select(...)   ← IS-A join
IceRink → db.IceRinks.Select(r => new { Id, Display = FacilityName + RinkCode })
```

> FK ID'leri asla kullanıcıya TextBox ile girdirtilmez; her zaman anlamlı ComboBox seçimleri kullanılır.

---

## ⚙️ Önemli Tasarım Kararları

| Konu | Karar |
|------|-------|
| **IS-A (Generalization)** | `Player` ve `Coach` tabloları `Person` tablosuna `PersonId FK` ile bağlı (concept hierarchy) |
| **Ternary Relationship** | `TrainingSession` → `TeamId + CoachId + RinkId` (üçlü ilişki) |
| **Cascade Delete** | `Person` silinince `Player`/`Coach` otomatik silinir; `Team`/`Coach`/`IceRink` silinince ilgili antrenmanlar silinir |
| **Nullable FK** | `Equipment.PlayerId` nullable: atanmamış ekipmanlar olabilir (SET NULL on delete) |
| **LastModifiedDate** | Her tabloda `DEFAULT GETDATE()` + `AFTER UPDATE` trigger'ı ile otomatik güncelleme |
| **IDENTITY(1,1)** | Tüm PK'lar auto-increment |

---

## 🔧 Sorun Giderme

| Sorun | Çözüm |
|-------|-------|
| `PuckMasterDBEntities` bulunamıyor | .edmx wizard'ını yeniden çalıştır veya connection string adını kontrol et |
| Chart boş görünüyor | Veritabanında test verisi var mı kontrol et (`SELECT * FROM TrainingSession`) |
| `System.Windows.Forms.DataVisualization` bulunamıyor | Add Reference → Assemblies → Framework → işaretle |
| `EntityFramework` namespace hatası | NuGet'ten EntityFramework paketinin yüklü olduğunu doğrula |
| Türkçe karakter sorunu | SQL Server collation'ının `Turkish_CI_AS` olduğundan emin ol |

---

## 📜 Lisans

Bu proje CMPE232 ders projesi kapsamında geliştirilmiştir.

