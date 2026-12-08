# 後端工程師議題管理系統 — 開發文件

## Development Document v1.0

---

## 文件資訊

| 項目     | 內容                                       |
| -------- | ------------------------------------------ |
| 產品名稱 | 後端工程師議題管理系統                     |
| 英文名稱 | Backend Engineer Issue Management System   |
| 文件名稱 | 開發文件(Development Document)            |
| 文件版本 | v1.0                                       |
| 依據文件 | PRD.md(完整產品規格書 v1.0)               |
| 系統類型 | Web Application(ASP.NET Core MVC)         |
| 目標讀者 | 後端開發工程師                             |
| 文件目的 | 將產品規格轉為可實作的技術設計與開發依據   |

---

## 目錄

1. 文件目的與開發決策總覽
2. 技術棧與版本
3. 系統架構
4. 資料庫設計
5. Entity 與 Enum 定義
6. ViewModel 定義
7. Service Layer 設計
8. Authentication 設計
9. Controller 與路由規格
10. View 設計
11. Validation 規則
12. Security 實作
13. Error Handling 與 Logging
14. Program.cs 設定
15. 開發環境建置步驟
16. Phase 1–8 開發順序
17. 測試計畫
18. v1.0 驗收檢查清單
19. 文件版本紀錄

---

# 1. 文件目的與開發決策總覽

## 1.1 目的

本文件依據 PRD.md v1.0,將產品規格轉換為具體技術設計,做為 Phase 1–8 開發的唯一依據。PRD 未定案、需在開發階段決定的事項,於本文件做成決策並記錄理由。

## 1.2 開發決策總覽(ADR 摘要)

| # | 決策項     | 決策                                                           | 理由                                                                 |
| - | ---------- | -------------------------------------------------------------- | -------------------------------------------------------------------- |
| D1 | 目標框架   | .NET 8 LTS                                                     | 長期支援,適合內部企業系統                                            |
| D2 | 認證方案   | Cookie Authentication 自建(Users 表 + PBKDF2 雜湊)           | PRD §39 明言「實際方案於開發階段決定、Identity 為未來選項」;v1.0 不做使用者管理,自建最輕量且可完整掌控 |
| D3 | 密碼雜湊   | PBKDF2(Rfc2898,SHA-256,100,000 次迭代,128-bit salt)        | .NET 內建,符合「密碼不以明文保存」(PRD §41)                        |
| D4 | ORM / 資料庫 | Entity Framework Core 8 + SQL Server(開發環境 LocalDB)    | PRD §35、§65 指定                                                    |
| D5 | Status 儲存 | `int` + Enum(`IssueStatus`)                                  | PRD §14 允許 varchar 或 int;int + enum 有型別安全、排序、擴充優勢    |
| D6 | 時間儲存   | 伺服器本地時間(`DateTime.Now`,部署環境統一 Asia/Taipei)     | v1.0 單一時區使用情境最直覺;多時區需求出現時再改 UTC                 |
| D7 | 刪除流程   | 列表「刪除」連結 → GET 確認頁 → POST 實際刪除                 | 符合 PRD §28「刪除前必須確認」與 §32「明確區分 GET / POST」          |
| D8 | Service 契約 | Service 直接以 ViewModel 作為輸入/輸出契約(Application Service 風格) | 保持 Controller 輕量、Service 可獨立測試(PRD §44.3);未來加 API 層再抽 DTO |
| D9 | 前端 UI    | 沿用 MVC 範本之 Bootstrap 5 + jQuery Validation(用戶端驗證) | 降低 v1.0 開發成本,符合「簡單、清楚」願景                            |
| D10 | 種子資料  | 啟動時 `DbInitializer.SeedAsync`(自動 Migrate + 建立預設使用者) | 免手動 SQL,驗收流程可直接開始                                        |

---

# 2. 技術棧與版本

| 類別         | 技術 / 套件                                        | 版本      |
| ------------ | -------------------------------------------------- | --------- |
| 執行環境     | .NET                                               | 8.0(LTS) |
| Web 框架     | ASP.NET Core MVC                                   | 8.0       |
| ORM          | Microsoft.EntityFrameworkCore.SqlServer            | 8.x       |
| Migration 工具 | Microsoft.EntityFrameworkCore.Design / dotnet-ef | 8.x       |
| 資料庫       | SQL Server(開發:LocalDB `MSSQLLocalDB`)          | 2019+     |
| 認證         | Microsoft.AspNetCore.Authentication.Cookies(框架內建) | 8.0    |
| 前端 CSS     | Bootstrap                                          | 5.x(範本內建) |
| 用戶端驗證   | jquery-validation + jquery-validation-unobtrusive  | 範本內建  |
| 開發工具     | Visual Studio 2022 或 VS Code + C# Dev Kit 或 dotnet CLI | —    |

密碼雜湊使用 .NET 內建 `System.Security.Cryptography`(無需額外套件)。

---

# 3. 系統架構

## 3.1 分層架構

```text
Browser
   ↓ HTTP Request
Middleware(Exception Handling / HTTPS / Static Files / Auth)
   ↓
Controller(Account / Home / Issue)
   ↓ Model Binding + ViewModel 驗證
Service(IssueService / UserService → Business Logic)
   ↓
Data Access(ApplicationDbContext / EF Core)
   ↓
SQL Server(Users / Issues)
```

回傳路徑:Database → EF Core → Service(組 ViewModel)→ Controller → Razor View → HTML → Browser。

## 3.2 分層職責(對應 PRD §31、§63)

| 層          | 職責                                                       | 禁止事項                       |
| ----------- | ---------------------------------------------------------- | ------------------------------ |
| Controller  | 接收 Request、Model Binding、呼叫 Service、Redirect、回傳 View | 直接寫 SQL、包含商業邏輯       |
| ViewModel   | 畫面所需資料 + DataAnnotations 驗證                        | 直接綁定 Entity                |
| Service     | CRUD 編排、狀態處理、建立者/更新者/時間維護、Entity↔VM 轉換 | 直接操作 HttpContext           |
| Data Access | DbContext、EF Core 設定、Migration                         | 被 View 直接操作(PRD §35)     |
| Entity      | Domain / Database 資料模型                                 | 出現在 View                    |

## 3.3 專案結構

```text
IssueManagement/
│
├── Controllers/
│   ├── AccountController.cs
│   ├── HomeController.cs
│   └── IssueController.cs
│
├── Models/
│   ├── Issue.cs
│   ├── User.cs
│   └── Enums/
│       └── IssueStatus.cs
│
├── ViewModels/
│   ├── LoginViewModel.cs
│   ├── IssueListItemViewModel.cs
│   ├── IssueListViewModel.cs
│   ├── IssueCreateViewModel.cs
│   ├── IssueEditViewModel.cs
│   ├── IssueDeleteViewModel.cs
│   └── UserOptionViewModel.cs
│
├── Services/
│   ├── Interfaces/
│   │   ├── IIssueService.cs
│   │   └── IUserService.cs
│   ├── IssueService.cs
│   ├── UserService.cs
│   └── PasswordHasher.cs
│
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
│
├── Views/
│   ├── Account/
│   │   └── Login.cshtml
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Error.cshtml
│   ├── Issue/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       ├── _ValidationScriptsPartial.cshtml
│       └── Error.cshtml
│
├── wwwroot/
│   ├── css/(site.css,含狀態 badge 樣式)
│   ├── js/
│   └── images/
│
├── Migrations/(EF Core 產生)
├── appsettings.json
├── appsettings.Development.json
└── Program.cs
```

---

# 4. 資料庫設計

## 4.1 資料表總覽

v1.0 建立兩張表(對應 PRD §65):

```text
Users(使用者)
Issues(議題)
```

## 4.2 Users

| 欄位         | 型別           | Null | 說明                     |
| ------------ | -------------- | ---- | ------------------------ |
| Id           | int identity   | No   | Primary Key              |
| Username     | nvarchar(50)   | No   | 登入帳號(唯一索引)      |
| PasswordHash | nvarchar(500)  | No   | PBKDF2 雜湊值,非明文    |
| DisplayName  | nvarchar(100)  | No   | 顯示名稱(如:王小明)    |
| CreatedAt    | datetime2      | No   | 建立時間                 |

- `Username` 建立 Unique Index(防止重複帳號)。
- v1.0 不啟用 / 停用欄位;User Management 為 Phase 14。

## 4.3 Issues

| 欄位            | 型別          | Null | 說明                                    |
| --------------- | ------------- | ---- | --------------------------------------- |
| Id              | int identity  | No   | Primary Key(序號,自動產生,PRD §15)   |
| Title           | nvarchar(200) | No   | 標題                                    |
| Description     | nvarchar(max) | No   | 詳細說明                                |
| Status          | int           | No   | 狀態(0=New, 1=Active, 2=Resolved, 3=Closed) |
| AssignedUserId  | int           | Yes  | 分配人員,FK → Users.Id(可未分配)     |
| CreatedBy       | int           | No   | 建立者,FK → Users.Id                   |
| CreatedAt       | datetime2     | No   | 建立時間                                |
| UpdatedBy       | int           | Yes  | 最後更新者,FK → Users.Id               |
| UpdatedAt       | datetime2     | Yes  | 最後更新時間                            |

## 4.4 外鍵與索引

- 三個 FK(AssignedUserId、CreatedBy、UpdatedBy)皆指向 `Users.Id`,統一 `ON DELETE NO ACTION`(EF Core `DeleteBehavior.Restrict`)。
  - 理由:① 避免 SQL Server「多個串聯路徑」錯誤;② v1.0 沒有刪除使用者功能,保留關聯完整性。
- 非 PK 索引(為 Phase 9 查詢強化預留,建立成本極低):

```text
IX_Issues_Status          (Status)
IX_Issues_AssignedUserId  (AssignedUserId)
IX_Issues_CreatedBy       (CreatedBy)
```

## 4.5 種子資料計畫(D10)

`DbInitializer.SeedAsync` 於網站啟動時執行:

1. `db.Database.MigrateAsync()`(自動套用 Migration)。
2. 若 `Users` 為空,建立預設使用者(密碼僅供開發/驗收環境使用):

| Username | DisplayName | 密碼(開發環境) |
| -------- | ----------- | ---------------- |
| amy      | Amy         | P@ssw0rd         |
| john     | John        | P@ssw0rd         |
| mary     | Mary        | P@ssw0rd         |
| wang     | 王小明       | P@ssw0rd         |

3. 若 `Issues` 為空,建立 2 筆範例議題供列表頁驗收(範例:建立者 amy,一筆 New 未分配、一筆 Active 分配給 john)。

---

# 5. Entity 與 Enum 定義

## 5.1 IssueStatus Enum(D5)

```csharp
namespace IssueManagement.Models.Enums;

public enum IssueStatus
{
    New = 0,
    Active = 1,
    Resolved = 2,
    Closed = 3
}
```

狀態語意與生命週期依 PRD §18、§19:v1.0 不強制限制狀態轉換方向,任一狀態可切換至任一狀態;轉換規則保留給後續版本於 Service 層實作。

顯示用擴充方法(供 View 使用):

```csharp
namespace IssueManagement.Models.Enums;

public static class IssueStatusExtensions
{
    public static string ToDisplayText(this IssueStatus status) => status switch
    {
        IssueStatus.New => "New",
        IssueStatus.Active => "Active",
        IssueStatus.Resolved => "Resolved",
        IssueStatus.Closed => "Closed",
        _ => status.ToString()
    };
}
```

## 5.2 User Entity

```csharp
namespace IssueManagement.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

## 5.3 Issue Entity

```csharp
using IssueManagement.Models.Enums;

namespace IssueManagement.Models;

public class Issue
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueStatus Status { get; set; } = IssueStatus.New;
    public int? AssignedUserId { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    public User? AssignedUser { get; set; }
    public User Creator { get; set; } = null!;
    public User? Updater { get; set; }
}
```

## 5.4 ApplicationDbContext

```csharp
using IssueManagement.Models;
using IssueManagement.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace IssueManagement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Issue> Issues => Set<Issue>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(u => u.DisplayName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Issue>(e =>
        {
            e.Property(i => i.Title).HasMaxLength(200).IsRequired();
            e.Property(i => i.Description).IsRequired();
            e.Property(i => i.Status).HasConversion<int>();

            e.HasIndex(i => i.Status);
            e.HasIndex(i => i.AssignedUserId);
            e.HasIndex(i => i.CreatedBy);

            e.HasOne(i => i.AssignedUser)
             .WithMany()
             .HasForeignKey(i => i.AssignedUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(i => i.Creator)
             .WithMany()
             .HasForeignKey(i => i.CreatedBy)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(i => i.Updater)
             .WithMany()
             .HasForeignKey(i => i.UpdatedBy)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
```

---

# 6. ViewModel 定義

所有 View 一律使用 ViewModel,不直接使用 Entity(PRD §33、§36)。驗證屬性即 PRD §29 的伺服器端規則。

## 6.1 LoginViewModel

```csharp
using System.ComponentModel.DataAnnotations;

namespace IssueManagement.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "請輸入帳號")]
    [StringLength(50, ErrorMessage = "帳號長度不可超過 {1} 個字元")]
    [Display(Name = "帳號")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入密碼")]
    [DataType(DataType.Password)]
    [Display(Name = "密碼")]
    public string Password { get; set; } = string.Empty;
}
```

## 6.2 IssueListItemViewModel / IssueListViewModel

```csharp
using IssueManagement.Models.Enums;

namespace IssueManagement.ViewModels;

public class IssueListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public IssueStatus Status { get; set; }
    public string? AssignedUserName { get; set; }   // null = 未分配
    public DateTime CreatedAt { get; set; }
}

public class IssueListViewModel
{
    public IList<IssueListItemViewModel> Items { get; set; } = new List<IssueListItemViewModel>();
}
```

## 6.3 IssueCreateViewModel

```csharp
using System.ComponentModel.DataAnnotations;
using IssueManagement.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IssueManagement.ViewModels;

public class IssueCreateViewModel
{
    [Required(ErrorMessage = "請輸入標題")]
    [StringLength(200, ErrorMessage = "標題長度不可超過 {1} 個字元")]
    [Display(Name = "標題")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入詳細說明")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "詳細說明")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "請選擇狀態")]
    [Display(Name = "狀態")]
    public IssueStatus? Status { get; set; } = IssueStatus.New;

    [Display(Name = "分配人員")]
    public int? AssignedUserId { get; set; }

    [Display(Name = "分配人員")]
    public SelectList? AssignedUserOptions { get; set; }
}
```

> `Status` 宣告為 `IssueStatus?` 並預設 `New`:未選時 Model Binding 會產生「請選擇狀態」錯誤,符合 PRD §29「必須為系統允許的狀態」。

## 6.4 IssueEditViewModel

```csharp
using System.ComponentModel.DataAnnotations;
using IssueManagement.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IssueManagement.ViewModels;

public class IssueEditViewModel
{
    public int Id { get; set; }   // hidden field

    [Required(ErrorMessage = "請輸入標題")]
    [StringLength(200, ErrorMessage = "標題長度不可超過 {1} 個字元")]
    [Display(Name = "標題")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入詳細說明")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "詳細說明")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "請選擇狀態")]
    [Display(Name = "狀態")]
    public IssueStatus? Status { get; set; }

    [Display(Name = "分配人員")]
    public int? AssignedUserId { get; set; }

    public SelectList? AssignedUserOptions { get; set; }

    // 唯讀審核資訊(顯示用,不可編輯)
    public string CreatorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? UpdaterName { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
```

## 6.5 IssueDeleteViewModel(刪除確認頁)

```csharp
using IssueManagement.Models.Enums;

namespace IssueManagement.ViewModels;

public class IssueDeleteViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueStatus Status { get; set; }
    public string? AssignedUserName { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

## 6.6 UserOptionViewModel(下拉選單)

```csharp
namespace IssueManagement.ViewModels;

public class UserOptionViewModel
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}
```

---

# 7. Service Layer 設計

## 7.1 設計原則

- Service 為商業邏輯唯一進入點(PRD §34):查詢、建立、更新、刪除、狀態處理、建立者/更新者維護全部在 Service 內。
- Controller 取得目前登入者 Id 後「以參數傳入」Service(而非 Service 內讀 HttpContext),維持可獨立測試性(PRD §44.3)。
- Entity 絕不離開 Service 層;對 Controller 只暴露 ViewModel(D8)。

## 7.2 IIssueService

```csharp
using IssueManagement.ViewModels;

namespace IssueManagement.Services.Interfaces;

public interface IIssueService
{
    Task<IssueListViewModel> GetAllAsync(CancellationToken ct = default);

    Task<IssueEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);

    Task<int> CreateAsync(IssueCreateViewModel model, int currentUserId, CancellationToken ct = default);

    Task<bool> UpdateAsync(IssueEditViewModel model, int currentUserId, CancellationToken ct = default);

    Task<IssueDeleteViewModel?> GetForDeleteAsync(int id, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
```

## 7.3 IssueService 實作重點

```csharp
using IssueManagement.Data;
using IssueManagement.Models;
using IssueManagement.Services.Interfaces;
using IssueManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace IssueManagement.Services;

public class IssueService : IIssueService
{
    private readonly ApplicationDbContext _db;

    public IssueService(ApplicationDbContext db) => _db = db;

    public async Task<IssueListViewModel> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _db.Issues
            .AsNoTracking()
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new IssueListItemViewModel
            {
                Id = i.Id,
                Title = i.Title,
                Status = i.Status,
                AssignedUserName = i.AssignedUser != null ? i.AssignedUser.DisplayName : null,
                CreatedAt = i.CreatedAt
            })
            .ToListAsync(ct);

        return new IssueListViewModel { Items = items };
    }

    public async Task<int> CreateAsync(
        IssueCreateViewModel model, int currentUserId, CancellationToken ct = default)
    {
        var now = DateTime.Now;   // D6
        var issue = new Issue
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Status = model.Status!.Value,
            AssignedUserId = model.AssignedUserId,
            CreatedBy = currentUserId,   // PRD §21:系統自動帶入
            CreatedAt = now              // PRD §22:系統自動產生
        };

        _db.Issues.Add(issue);
        await _db.SaveChangesAsync(ct);
        return issue.Id;
    }

    public async Task<bool> UpdateAsync(
        IssueEditViewModel model, int currentUserId, CancellationToken ct = default)
    {
        var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == model.Id, ct);
        if (issue is null) return false;

        issue.Title = model.Title.Trim();
        issue.Description = model.Description.Trim();
        issue.Status = model.Status!.Value;
        issue.AssignedUserId = model.AssignedUserId;
        issue.UpdatedBy = currentUserId;   // PRD §23
        issue.UpdatedAt = DateTime.Now;    // PRD §24

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (issue is null) return false;

        _db.Issues.Remove(issue);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    // GetForEditAsync / GetForDeleteAsync:查無資料回傳 null,由 Controller 回 404
}
```

商業規則備註:

- 建立時 `UpdatedBy` / `UpdatedAt` 保持 null(首次更新才產生)。
- v1.0 不限制狀態轉換(PRD §19);未來狀態機規則實作在 `UpdateAsync` 內,不影響 Controller。

## 7.4 IUserService

```csharp
using IssueManagement.Models;
using IssueManagement.ViewModels;

namespace IssueManagement.Services.Interfaces;

public interface IUserService
{
    /// <summary>驗證帳密;成功回傳 User,失敗回傳 null。</summary>
    Task<User?> ValidateCredentialsAsync(string username, string password, CancellationToken ct = default);

    /// <summary>提供「分配人員」下拉選單選項。</summary>
    Task<List<UserOptionViewModel>> GetUserOptionsAsync(CancellationToken ct = default);
}
```

```csharp
using IssueManagement.Data;
using IssueManagement.Services;
using IssueManagement.Services.Interfaces;
using IssueManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace IssueManagement.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;

    // 預先產生的固定雜湊:使用者不存在時仍執行一次 Verify,避免Timing Attack
    private const string DummyHash = "PBKDF2.100000.AQIDBAUGBwgJCg==.AQIDBAUGBwgJCg==";

    public UserService(ApplicationDbContext db) => _db = db;

    public async Task<User?> ValidateCredentialsAsync(
        string username, string password, CancellationToken ct = default)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Username == username, ct);

        if (user is null)
        {
            PasswordHasher.Verify(password, DummyHash);
            return null;
        }

        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    public async Task<List<UserOptionViewModel>> GetUserOptionsAsync(CancellationToken ct = default)
        => await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.DisplayName)
            .Select(u => new UserOptionViewModel { Id = u.Id, DisplayName = u.DisplayName })
            .ToListAsync(ct);
}
```

## 7.5 PasswordHasher(D3)

```csharp
using System.Security.Cryptography;

namespace IssueManagement.Services;

/// <summary>PBKDF2-SHA256;雜湊格式:PBKDF2.{iterations}.{saltBase64}.{hashBase64}</summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;          // 128-bit salt
    private const int KeySize = 32;           // 256-bit key
    private const int Iterations = 100_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
        return $"PBKDF2.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public static bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split('.', 4);
        if (parts.Length != 4 || parts[0] != "PBKDF2") return false;

        var iterations = int.Parse(parts[1]);
        var salt = Convert.FromBase64String(parts[2]);
        var expectedKey = Convert.FromBase64String(parts[3]);

        var actualKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expectedKey.Length);
        return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
    }
}
```

---

# 8. Authentication 設計

## 8.1 方案(D2)

- 使用 Cookie Authentication(`Microsoft.AspNetCore.Authentication.Cookies`,ASP.NET Core 內建)。
- 不使用 ASP.NET Core Identity:v1.0 無使用者管理 / 角色 / 密碼找回需求;自建 `Users` 表 + PBKDF2 已滿足 PRD §39 的三項第一階段要求(確認是否登入、未登入擋下、登入後才可進 Home / Issue)。未來導入 Identity 時可整表移植。

## 8.2 Cookie 設定

```csharp
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";       // 未登入自動導向(PRD §39)
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });
```

## 8.3 登入流程

```text
POST /Account/Login
  ↓ ModelState 驗證
UserService.ValidateCredentialsAsync(username, password)
  ↓ 成功                          ↓ 失敗
建立 Claims:                     ModelState 加錯誤訊息
  NameIdentifier = User.Id        「帳號或密碼錯誤。」
  Name = Username                 留在 Login 頁(PRD §10.5)
  DisplayName = DisplayName
  ↓
HttpContext.SignInAsync(...)
  ↓
Redirect → returnUrl(僅限本機 URL)或 /Home/Index(PRD §10.4)
```

登入程式碼重點:

```csharp
var claims = new List<Claim>
{
    new(ClaimTypes.NameIdentifier, user.Id.ToString()),
    new(ClaimTypes.Name, user.Username),
    new("DisplayName", user.DisplayName)
};
var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
await HttpContext.SignInAsync(
    CookieAuthenticationDefaults.AuthenticationScheme,
    new ClaimsPrincipal(identity));
```

## 8.4 受保護路由

- `HomeController`、`IssueController` 整顆掛 `[Authorize]`。
- `AccountController` 掛 `[AllowAnonymous]`(Login 頁匿名可進)。
- 未登入存取 `/` 或 `/Issue` → Cookie Auth 中介層自動 302 至 `/Account/Login`(符合 PRD §39 流程)。
- `Logout` 一律走 POST 表單(掛 `[Authorize]` + `[ValidateAntiForgeryToken]`),避免 GET 即登出。

## 8.5 密碼處理規則

- 儲存:只有 `PasswordHasher.Hash` 的輸出(`PBKDF2.100000.{salt}.{hash}`)會寫入 DB。
- 驗證:一律 `CryptographicOperations.FixedTimeEquals` 常數時間比較。
- 禁止:明文儲存、Log 記錄密碼、密碼回傳前端。

---

# 9. Controller 與路由規格

Routing 採慣例路由 `"{controller=Home}/{action=Index}/{id?}"`,實際 URL 與 PRD §38 一致。

## 9.1 AccountController

| Action   | HTTP | 路由            | 參數                                   | 成功回傳                     | 失敗回傳                       |
| -------- | ---- | --------------- | -------------------------------------- | ---------------------------- | ------------------------------ |
| Login    | GET  | /Account/Login  | `string? returnUrl`                    | Login View(已登入則 → Home) | —                              |
| Login    | POST | /Account/Login  | `LoginViewModel`, `string? returnUrl` | SignIn + Redirect Home       | ModelState 錯誤 + 回 Login View |
| Logout   | POST | /Account/Logout | —                                      | SignOut + Redirect Login     | —                              |

## 9.2 HomeController

| Action | HTTP | 路由        | 參數 | 回傳        |
| ------ | ---- | ----------- | ---- | ----------- |
| Index  | GET  | / , /Home/Index | — | Index View([Authorize]) |
| Error  | GET  | /Home/Error | —   | Error View(見 §13) |

## 9.3 IssueController(整顆 `[Authorize]`)

| Action | HTTP  | 路由                 | 參數                  | 成功回傳                        | 失敗/例外回傳                          |
| ------ | ----- | -------------------- | --------------------- | ------------------------------- | -------------------------------------- |
| Index  | GET   | /Issue, /Issue/Index | —                     | List View                       | —                                      |
| Create | GET   | /Issue/Create        | —                     | Create View(空表單 + 下拉選單) | —                                      |
| Create | POST  | /Issue/Create        | `IssueCreateViewModel`| Redirect Index(Toast 訊息)     | ModelState 無效 → 回 View(重載下拉)  |
| Edit   | GET   | /Issue/Edit/{id}     | `int id`              | Edit View(載入既有資料)        | 查無 → `NotFound()`                    |
| Edit   | POST  | /Issue/Edit/{id}     | `IssueEditViewModel`  | Redirect Index                  | id 不符 → `NotFound()`;無效 → 回 View |
| Delete | GET   | /Issue/Delete/{id}   | `int id`              | Delete 確認頁                   | 查無 → `NotFound()`                    |
| Delete | POST  | /Issue/Delete/{id}   | `int id`              | Redirect Index                  | 查無 → `NotFound()`                    |

- 所有 POST Action 加 `[ValidateAntiForgeryToken]`。
- 路由 id 用 `int` Model Binding:非數字 id 自動 404。
- 「目前登入者 Id」由 Controller 讀 Claim 後傳入 Service:

```csharp
private int CurrentUserId =>
    int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
```

- 操作成功訊息以 `TempData["SuccessMessage"]` 傳遞,列表頁顯示。

---

# 10. View 設計

## 10.1 _Layout.cshtml(共用版面,PRD §11.2)

```text
┌──────────────────────────────────────────────────┐
│ Header:議題管理系統 | {DisplayName} [登出(POST)] │
├──────────────┬───────────────────────────────────┤
│ Sidebar      │ Content Area                      │
│  首頁        │  @RenderBody()                    │
│  議題管理    │                                   │
│   └ 議題查詢 │                                   │
└──────────────┴───────────────────────────────────┘
```

- Sidebar 選單項目(PRD §11.3):`首頁` → `/Home/Index`;`議題管理 > 議題查詢` → `/Issue/Index`。目前所在的 Action 加 active 樣式。
- Header 右側顯示 `User.FindFirst("DisplayName")`(fallback `User.Identity.Name`)與登出按鈕(`asp-action="Logout"` 的 POST 表單)。
- 登入頁不套此 Layout(`Layout = null`),改用獨立置中卡片。

## 10.2 Login.cshtml(PRD §10.2)

- 置中卡片:系統名稱、帳號、密碼、`@Html.ValidationSummary` 錯誤區、[登入] 按鈕。
- Tag Helpers:`<input asp-for="...">` + `<span asp-validation-for="...">`。

## 10.3 Home/Index.cshtml(PRD §11.4)

- 歡迎文字 + 簡介(例:「歡迎使用議題管理系統,請由左側選單進入議題查詢」)。v1.0 不做 Dashboard,右側內容保持簡單。

## 10.4 Issue/Index.cshtml(PRD §25)

- 標題「議題管理」+ 右上 `[+ 新增議題]` 按鈕 → `/Issue/Create`。
- `TempData["SuccessMessage"]` 成功訊息列(建立/更新/刪除後顯示)。
- 表格欄位與順序:`序號 │ 標題 │ 狀態 │ 分配人員 │ 建立時間 │ 操作`。

  | 欄位     | 內容格式                                    |
  | -------- | ------------------------------------------- |
  | 序號     | `Id`                                        |
  | 標題     | `Title`                                     |
  | 狀態     | `Status.ToDisplayText()` + 色 badge         |
  | 分配人員 | `AssignedUserName ?? "未分配"`              |
  | 建立時間 | `CreatedAt.ToString("yyyy-MM-dd HH:mm")`    |
  | 操作     | [修改] → Edit/{id}、[刪除] → Delete/{id}    |

- 狀態 badge 樣式(site.css):New=灰、Active=藍、Resolved=綠、Closed=深灰。
- 無資料時顯示「目前沒有議題」。
- v1.0 不加分頁 / 搜尋 / 排序(PRD §25)。

## 10.5 Issue/Create.cshtml(PRD §26)

```text
新增議題
標題     [__________________________]        (input,驗證訊息)
詳細說明 [多行 textarea]                     (驗證訊息)
狀態     [New ▼](預設 New)
分配人員 [請選擇 ▼](Users 下拉,可空白)
[儲存] [取消](取消 → /Issue/Index)
```

- 分配人員下拉:`AssignedUserOptions`(`SelectList`,第一項 value 空 = 請選擇,對應 `int?` 可未分配)。

## 10.6 Issue/Edit.cshtml(PRD §27)

- 同 Create 欄位 + `Id` hidden field。
- 下方唯讀區塊顯示:建立者、建立時間、更新者、更新時間(資料來源 `IssueEditViewModel` 唯讀屬性)。

## 10.7 Issue/Delete.cshtml(D7,PRD §28)

- 唯讀顯示:序號、標題、詳細說明、狀態、分配人員、建立者、建立時間。
- 警告文字:「刪除後資料將無法復原,確定要刪除嗎?」
- `[確認刪除]`(POST 表單 → `Delete/{id}`)與 `[取消]`(回 Index)。
- 列表頁的「刪除」僅是連結到此確認頁,真正刪除只發生在 POST。

## 10.8 共用 Partial

- `_ValidationScriptsPartial.cshtml`:jquery-validation(unobtrusive),供 Create / Edit 用戶端驗證。
- `Views/_ViewImports.cshtml`:

```text
@using IssueManagement
@using IssueManagement.ViewModels
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

---

# 11. Validation 規則

## 11.1 規則對照(PRD §29)

| 欄位         | 規則                          | 伺服器端(DataAnnotations)                    | 用戶端(jQuery Validation) |
| ------------ | ----------------------------- | ---------------------------------------------- | --------------------------- |
| Username     | 必填,≤ 50 字                 | `[Required]` + `[StringLength(50)]`            | 自動同步                    |
| Password     | 必填                          | `[Required]` + `[DataType(Password)]`          | 自動同步                    |
| Title        | 必填,≤ 200 字                | `[Required]` + `[StringLength(200)]`           | 自動同步                    |
| Description  | 必填(多行)                  | `[Required]` + `[DataType(MultilineText)]`     | 自動同步                    |
| Status       | 必填,須為列舉內值(0–3)      | `IssueStatus?` + `[Required]`(綁定失敗即錯誤) | select 限定四選項           |
| AssignedUser | 可未分配(v1.0)              | `int?`(可 null)                              | 選項來自系統使用者          |

## 11.2 其他驗證細節

- 錯誤訊息一律繁體中文,於 ViewModel `ErrorMessage` 指定。
- `Title` / `Description` 於 Service 儲存前 `Trim()`(去除頭尾空白)。
- Server 端永遠以 `ModelState.IsValid` 為最後防線;用戶端驗證僅是體驗優化,不可作為唯一驗證。
- 登入失敗訊息固定為「帳號或密碼錯誤。」(不明確提示是帳號還是密碼錯,避免帳號枚舉)。

---

# 12. Security 實作

對應 PRD §41 檢核項:

| PRD 要求                 | 本設計的落實方式                                                              |
| ------------------------ | ----------------------------------------------------------------------------- |
| Authentication           | Cookie Auth + ClaimsPrincipal(§8)                                             |
| Authorization 基礎架構   | `[Authorize]` 保護;未來以 Policy/Role 擴充,不需改架構                        |
| Anti-Forgery Token       | Tag Helper 表單自動帶 token;所有 POST Action 加 `[ValidateAntiForgeryToken]` |
| Model Validation         | DataAnnotations + `ModelState.IsValid`(§11)                                  |
| HTTPS                    | `UseHsts()` + `UseHttpsRedirection()`;Cookie `SecurePolicy.Always`            |
| 不信任使用者輸入         | Razor 預設 HTML encode;EF Core 參數化查詢                                    |
| 避免 SQL Injection       | 全程 EF Core LINQ,無組字串 SQL                                              |
| 不直接顯示內部 Exception | 例外處理中介層 + 友善錯誤頁(§13)                                            |
| Password 不明文保存      | PBKDF2 雜湊(§7.5)                                                            |
| 敏感資訊不進前端         | ConnectionString 走設定檔/環境變數;密碼欄位不回傳 View;Log 不記密碼        |

連線字串管理:

- 開發:`appsettings.Development.json` 或 `dotnet user-secrets`。
- 正式:環境變數 `ConnectionStrings__DefaultConnection`。
- `appsettings.json` 只留 LocalDB 開發值,不提交正式連線字串。

---

# 13. Error Handling 與 Logging

## 13.1 Error Handling(PRD §42)

中介層設定(順序見 §14):

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();      // 開發環境:完整錯誤資訊
}
else
{
    app.UseExceptionHandler("/Home/Error"); // 正式環境:友善錯誤頁
    app.UseHsts();
}
```

- `HomeController.Error()` + `Views/Shared/Error.cshtml`:顯示「系統處理發生錯誤,請稍後再試。」,不暴露 Stack Trace / Connection String / SQL / Server 資訊。
- 查無資料一律 `return NotFound()`(404),不丟例外。
- 404 / 其他狀態碼:以 `app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}")` 導到同一友善頁。

## 13.2 Logging(PRD §43)

使用內建 `ILogger<T>`(v1.0 不引第三方 Framework,留擴充介面):

| 記錄點                    | Level   | 內容(不含密碼/敏感資料)               |
| ------------------------- | ------- | --------------------------------------- |
| `AccountController` 登入失敗 | Warning | `登入失敗: {Username}, IP: {RemoteIp}` |
| `AccountController` 登入成功 | Information | `使用者登入: {Username}`           |
| Service CRUD 撞 DbException | Error  | 例外訊息 + StackTrace(僅進 Log)       |
| `Program.cs` 啟動         | Information | 應用程式啟動、Migration 完成          |

未來擴充:Serilog / Application Insights(PRD §43),因一律經 `ILogger` 抽象,替換不動商業邏輯。

---

# 14. Program.cs 設定

```csharp
using IssueManagement.Data;
using IssueManagement.Services;
using IssueManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. MVC
builder.Services.AddControllersWithViews();

// 2. EF Core + SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Services(DI:Scoped,對應 DbContext 生命週期)
builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<IUserService, UserService>();

// 4. Authentication(§8.2)
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

var app = builder.Build();

// 5. Pipeline(順序不可隨意調換)
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // 先驗證
app.UseAuthorization();    // 再授權

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 6. 種子資料(D10)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DbInitializer.SeedAsync(db);
}

app.Run();
```

`appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=IssueManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

---

# 15. 開發環境建置步驟

## 15.1 前置需求

- .NET 8 SDK(`dotnet --version` 驗證 ≥ 8.0)
- SQL Server LocalDB(隨 Visual Studio 安裝)或 SQL Server Express
- (選用)dotnet-ef 全域工具

## 15.2 建立專案

```powershell
dotnet new mvc -n IssueManagement
cd IssueManagement

dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef
```

## 15.3 建立資料夾與檔案

依 §3.3 結構建立 `Models/`、`Models/Enums/`、`ViewModels/`、`Services/`、`Services/Interfaces/`、`Data/`,並加入各檔案(§5–§7、§14)。

## 15.4 Connection String

- `appsettings.Development.json` 設定 LocalDB 連線字串(見 §14),正式環境改環境變數。

## 15.5 建立 Migration

```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
```

> `DbInitializer.SeedAsync` 會在啟動時自動 `MigrateAsync()`,因此 `dotnet ef database update` 可省略;保留指令供手動驗證資料庫結構。

## 15.6 執行與驗證

```powershell
dotnet run
```

驗證順序(PRD §48 驗收):

```text
瀏覽 https://localhost:{port}
 ↓
自動導向 /Account/Login(未登入)
 ↓
以 amy / P@ssw0rd 登入
 ↓
進入 Home(Layout + Sidebar + Content)
 ↓
左側選單 → 議題查詢 → 看到種子議題
```

---

# 16. Phase 1–8 開發順序

對應 PRD §48–§55,每個 Phase 結束都必須通過該 Phase 驗收後才進入下一個。

## Phase 1 — 系統基礎建置

- 工作項目:`dotnet new mvc`、專案資料夾結構(§3.3)、`Program.cs` 基礎管線、`_Layout.cshtml`(Header + Sidebar + Content)、site.css、Home/Index。
- 驗收:網站可啟動、看到基本 Layout、左側 Sidebar、右側 Content Area。

## Phase 2 — 登入

- 工作項目:`User` Entity、`ApplicationDbContext`、Migration(含 Users)、`PasswordHasher`、`UserService.ValidateCredentialsAsync`、Cookie Auth 設定、`LoginViewModel`、`AccountController`(GET/POST Login、POST Logout)、Login View、`[Authorize]` 保護 Home/Issue、`DbInitializer`(種子使用者)。
- 驗收:未登入進 `/Issue` → Redirect Login;正確帳密 → Home;錯誤帳密 → 錯誤訊息留原地;登出後再進 Home → Redirect Login。

## Phase 3 — Issue Database

- 工作項目:`Issue` Entity + Enum、EF 設定(FK / 索引 / Restrict)、`InitialCreate` Migration(或增量 Migration)、種子議題資料。
- 驗收:`Issues` 表正確建立(欄位、FK 如 §4),可寫入測試資料。

## Phase 4 — Issue Read

- 工作項目:`IIssueService.GetAllAsync` / `IssueService`、`IssueListViewModel` / `IssueListItemViewModel`、`IssueController.Index`、`Issue/Index.cshtml`(表格 + badge)。
- 驗收:登入後 議題管理 → 議題查詢,可看到 DB 中的 Issue(含未分配顯示)。

## Phase 5 — Issue Create

- 工作項目:`CreateAsync`、`IssueCreateViewModel`、`GetUserOptionsAsync` 下拉、GET/POST `Create` Action、Create View、驗證(Title/Description/Status)、CreatedBy/CreatedAt 自動填入、成功訊息。
- 驗收:可建立 Issue;驗證錯誤有提示;CreatedBy/CreatedAt 由系統產生;建立後列表看得到。

## Phase 6 — Issue Update

- 工作項目:`GetForEditAsync` / `UpdateAsync`、`IssueEditViewModel`(含唯讀審核欄位)、GET/POST `Edit/{id}`、Edit View、UpdatedBy/UpdatedAt 自動更新。
- 驗收:可載入既有 Issue 修改 Title/Description/Status/AssignedUser;UpdatedBy/UpdatedAt 正確;查無 id → 404。

## Phase 7 — Issue Delete

- 工作項目:`GetForDeleteAsync` / `DeleteAsync`、`IssueDeleteViewModel`、GET/POST `Delete/{id}`、Delete 確認頁、列表刪除連結、Redirect + 成功訊息。
- 驗收:列表 → 刪除 → 確認頁 → 確認刪除 → 資料消失。

## Phase 8 — 整體驗收

- 工作項目:完整流程串測(PRD §55):Login → Home → List → Create → Read → Edit → Read → Delete → Read;Security 檢查(§12);錯誤處理檢查(§13)。
- 驗收:§18 檢查清單全數通過,v1.0 完成。

---

# 17. 測試計畫

## 17.1 功能測試案例(手動,對應 PRD §59)

| #    | 案例                | 步驟                                                     | 預期結果                                   |
| ---- | ------------------- | -------------------------------------------------------- | ------------------------------------------ |
| T1   | 登入成功            | amy / P@ssw0rd 登入                                       | 進入 /Home/Index                           |
| T2   | 登入失敗            | amy / 錯誤密碼                                            | 顯示「帳號或密碼錯誤。」,停留登入頁        |
| T3   | 未授權存取          | 登出後直接開 `/Issue`                                     | 302 → `/Account/Login`                     |
| T4   | 建立議題            | Title=API Error、Description=API 回傳 500、Status=New、分配 Amy | 建立成功,列表出現該筆,CreatedBy=Amy、CreatedAt=系統時間 |
| T5   | 讀取議題            | 進入 /Issue/Index                                         | 看到 T4 建立的資料                         |
| T6   | 更新議題            | 編輯 T4 該筆,Status New → Active,儲存                   | 更新成功,UpdatedBy=登入者、UpdatedAt 更新  |
| T7   | 刪除議題            | 刪除 T4 該筆 → 確認                                       | 列表不再顯示                               |
| T8   | Title 超長          | 輸入 201 字標題                                           | 驗證失敗:「標題長度不可超過 200 個字元」   |
| T9   | Description 空白    | 詳細說明留空                                              | 驗證失敗:「請輸入詳細說明」                |
| T10  | 未分配人員          | 建立議題不選分配人員                                      | 建立成功,列表顯示「未分配」                |
| T11  | 不存在的議題        | 開 /Issue/Edit/99999                                      | 404 頁面                                   |
| T12  | 登出                | 點 Header 登出                                            | 回登入頁,Session Cookie 清除               |

## 17.2 單元測試(建議項目,對應 PRD §44.3)

- 專案:`IssueManagement.Tests`(xunit)。
- 對象:`IssueService`(用 SQLite In-Memory 或 EF InMemory 替換 DbContext)、`PasswordHasher`、`UserService.ValidateCredentialsAsync`。
- 關鍵案例:
  - `CreateAsync` 正確填 CreatedBy/CreatedAt、UpdatedBy 為 null。
  - `UpdateAsync` 資料不存在回 false;存在時正確更新欄位與審核欄位。
  - `PasswordHasher.Hash` → `Verify` 往返正確;錯誤密碼 false;雜湊格式錯誤 false。
- v1.0 至少完成 Service 層測試專案建置與上述案例;正式 CI 匯入可於後續 Phase。

---

# 18. v1.0 驗收檢查清單

對應 PRD §61,逐項通過後 v1.0 視為完成(PRD §60 Definition of Done:可編譯、可執行、UI 可操作、DB 正常、驗證正常、錯誤處理正常、基本安全機制存在)。

## Login

- [ ] 可以顯示 Login Page
- [ ] 可以輸入帳號
- [ ] 可以輸入密碼
- [ ] 正確帳密可以登入(T1)
- [ ] 錯誤帳密無法登入(T2)
- [ ] 未登入使用者無法進入受保護頁面(T3)

## Home

- [ ] 登入後進入 Home
- [ ] 左側有 Sidebar
- [ ] 右側有 Content Area
- [ ] Layout 可以共用(_Layout 套用於 Home / Issue 各頁)

## Issue Read

- [ ] 可以進入 Issue Management
- [ ] 可以看到 Issue List
- [ ] Database 資料可以正確顯示

## Issue Create

- [ ] 可以建立 Issue
- [ ] Title 驗證正常(必填、≤200)
- [ ] Description 驗證正常(必填)
- [ ] Status 正常(預設 New、四狀態可選)
- [ ] Assigned User 正常(下拉、可未分配)
- [ ] CreatedBy 自動建立
- [ ] CreatedAt 自動建立

## Issue Update

- [ ] 可以載入既有 Issue
- [ ] 可以修改 Issue(標題/說明/狀態/分配人員)
- [ ] UpdatedBy 正確
- [ ] UpdatedAt 正確

## Issue Delete

- [ ] 可以刪除 Issue
- [ ] 刪除前有確認(GET 確認頁)
- [ ] Database 資料確實刪除
- [ ] List 不再顯示資料

---

# 19. 文件版本紀錄

| 版本 | 日期       | 說明                          |
| ---- | ---------- | ----------------------------- |
| v1.0 | 2026-10-02 | 初版開發文件(依 PRD v1.0)  |

**文件結束**
