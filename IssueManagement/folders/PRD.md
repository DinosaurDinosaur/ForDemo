# 後端工程師議題管理系統

## 完整產品規格書 v1.0

---

## 文件資訊

| 項目    | 內容                                       |
| ----- | ---------------------------------------- |
| 產品名稱  | 後端工程師議題管理系統                              |
| 英文名稱  | Backend Engineer Issue Management System |
| 文件名稱  | 完整產品規格書                                  |
| 文件版本  | v1.0                                     |
| 系統類型  | Web Application                          |
| 開發框架  | ASP.NET Core MVC                         |
| 主要使用者 | 後端工程師                                    |
| 核心功能  | 登入、首頁、議題管理                               |
| 核心操作  | Create / Read / Update / Delete          |
| 文件目的  | 作為產品設計、系統設計及後續開發依據                       |

---

# 1. 產品概述

## 1.1 產品定位

「後端工程師議題管理系統」是一個提供後端工程師使用的 Web-based 議題管理平台。

系統主要目的為：

> 讓後端工程師可以在同一個平台中，清楚掌握目前有哪些議題，並對議題進行新增、查詢、更新與刪除。

系統第一階段以「議題管理」為核心，不追求一次加入所有可能功能，而是建立一個穩定、清楚且容易擴充的系統基礎。

---

# 2. 產品背景

後端工程開發過程中，通常會同時存在許多需要處理的議題。

例如：

* 系統問題
* API 問題
* Database 問題
* 程式異常
* 功能問題
* 維護工作
* 開發事項
* 其他工程相關事項

如果沒有統一的議題管理平台，工程師可能無法快速掌握目前有哪些議題，以及每個議題目前處於什麼狀態、由誰負責處理。

因此，本產品希望建立一個集中式的 Issue Management System，讓工程師能夠透過網站管理議題。

---

# 3. 產品願景

建立一個：

> **簡單、清楚、可維護、可擴充的後端工程師議題管理平台。**

第一階段先完成基本 Issue CRUD。

未來再依實際需求逐步增加：

* 搜尋
* 篩選
* 分頁
* 議題詳細資訊
* 議題歷程
* 留言
* 附件
* 使用者管理
* 權限
* 通知
* Dashboard
* 報表
* API

未來功能不得直接破壞第一階段既有功能。

---

# 4. 產品目標

## 4.1 主要目標

使用者登入系統後，可以：

1. 進入網站首頁
2. 查看左側功能選單
3. 進入議題管理
4. 查看目前議題
5. 新增議題
6. 修改議題
7. 刪除議題

---

## 4.2 技術目標

本系統必須使用：

> ASP.NET Core MVC

並遵循 MVC 架構精神。

系統設計需要考慮未來擴充，因此不能將所有商業邏輯全部寫在 Controller 中。

---

# 5. 產品使用者

## 5.1 目前確認的主要使用者

目前需求明確指定：

> 後端工程師

---

## 5.2 使用者角色

v1.0 暫不強制定義複雜的 Role / Permission 系統。

目前先保留：

```text
User
```

未來如果需要，可以擴充：

```text
User
Admin
Manager
Viewer
Developer
```

實際角色及權限規則於未來版本另行定義。

---

# 6. 使用情境

## 6.1 查看目前有哪些議題

工程師登入系統後：

```text
登入
 ↓
首頁
 ↓
議題管理
 ↓
查看議題列表
```

可以看到目前系統有哪些議題。

---

## 6.2 建立新議題

工程師發現一個新的問題：

```text
進入議題管理
 ↓
新增議題
 ↓
輸入標題
 ↓
輸入詳細說明
 ↓
選擇狀態
 ↓
選擇分配人員
 ↓
儲存
```

---

## 6.3 更新議題

工程師處理議題後：

```text
議題列表
 ↓
選擇議題
 ↓
修改
 ↓
更新狀態 / 詳細說明 / 分配人員
 ↓
儲存
```

---

## 6.4 刪除議題

如果議題不再需要：

```text
議題列表
 ↓
刪除
 ↓
確認
 ↓
刪除資料
```

---

# 7. 系統功能總覽

v1.0：

```text
後端工程師議題管理系統
│
├── 登入
│
├── 首頁
│
└── 議題管理
    │
    ├── 議題查詢
    ├── 新增議題
    ├── 更新議題
    └── 刪除議題
```

---

# 8. Sitemap

網站資訊架構：

```text
/
│
├── /Account/Login
│
├── /Home/Index
│
└── /Issue
    │
    ├── /Issue/Index
    ├── /Issue/Create
    ├── /Issue/Edit/{id}
    └── /Issue/Delete/{id}
```

實際 Routing 可以依 ASP.NET Core MVC 的 Routing 設計進行調整。

---

# 9. 頁面總覽

| 頁面   | Controller | Action | 目的    |
| ---- | ---------- | ------ | ----- |
| 登入   | Account    | Login  | 使用者登入 |
| 首頁   | Home       | Index  | 系統首頁  |
| 議題查詢 | Issue      | Index  | 查看議題  |
| 新增議題 | Issue      | Create | 建立議題  |
| 更新議題 | Issue      | Edit   | 修改議題  |
| 刪除議題 | Issue      | Delete | 刪除議題  |

---

# 10. 登入頁面規格

## 10.1 頁面目的

提供使用者登入系統。

---

## 10.2 頁面內容

```text
┌──────────────────────────────┐
│                              │
│       議題管理系統            │
│                              │
│  帳號                         │
│  [______________________]    │
│                              │
│  密碼                         │
│  [______________________]    │
│                              │
│         [ 登入 ]              │
│                              │
└──────────────────────────────┘
```

---

## 10.3 登入流程

```text
使用者
 ↓
Login Page
 ↓
輸入帳號
 ↓
輸入密碼
 ↓
Submit
 ↓
Authentication
 ↓
成功 → Home
失敗 → Login + Error Message
```

---

## 10.4 登入成功

登入成功後：

```text
/Account/Login
       ↓
/Home/Index
```

---

## 10.5 登入失敗

登入失敗時：

* 留在登入頁
* 顯示錯誤訊息
* 不進入系統主要功能

---

# 11. 首頁規格

## 11.1 頁面目的

首頁是使用者登入後看到的主要系統頁面。

---

## 11.2 Layout

首頁採：

```text
┌──────────────────────────────────────────┐
│                 Header                   │
├──────────────┬───────────────────────────┤
│              │                           │
│    Sidebar   │                           │
│              │       Content Area        │
│              │                           │
│              │                           │
└──────────────┴───────────────────────────┘
```

---

## 11.3 左側選單

v1.0：

```text
首頁

議題管理
 └── 議題查詢
```

新增議題可以從議題查詢頁進入。

未來可以增加：

```text
使用者管理
系統設定
報表
通知
Dashboard
```

---

## 11.4 首頁右側內容

v1.0 右側內容區可以保持空白。

不需要在第一階段加入 Dashboard。

---

# 12. 議題管理功能

議題管理為本產品的核心模組。

功能：

```text
Issue Management
│
├── Read
├── Create
├── Update
└── Delete
```

---

# 13. 議題資料規格

## 13.1 Issue Entity

每一筆議題包含以下資料：

| 欄位   | 說明        |
| ---- | --------- |
| 序號   | 議題唯一識別碼   |
| 標題   | 議題標題      |
| 詳細說明 | 議題詳細內容    |
| 狀態   | 議題目前狀態    |
| 分配人員 | 負責處理議題的人員 |
| 建立者  | 建立議題的人員   |
| 建立時間 | 建立議題的時間   |
| 更新者  | 最後修改議題的人員 |
| 更新時間 | 最後修改議題的時間 |

---

# 14. Database Schema

建議資料表：

```text
Issues
```

欄位：

| Database Column | Type 建議       | Null | 說明          |
| --------------- | ------------- | ---- | ----------- |
| Id              | int / bigint  | No   | Primary Key |
| Title           | nvarchar(200) | No   | 議題標題        |
| Description     | nvarchar(max) | No   | 詳細說明        |
| Status          | varchar / int | No   | 議題狀態        |
| AssignedUserId  | int / bigint  | Yes  | 分配人員        |
| CreatedBy       | int / bigint  | No   | 建立者         |
| CreatedAt       | datetime2     | No   | 建立時間        |
| UpdatedBy       | int / bigint  | Yes  | 更新者         |
| UpdatedAt       | datetime2     | Yes  | 更新時間        |

> 實際資料型態於 Database 設計階段確認。

---

# 15. 序號規格

序號：

```text
Id
```

用途：

* 唯一識別議題
* Primary Key
* 用於 Edit / Delete 等操作

序號由 Database / ORM 自動產生。

使用者不可自行輸入。

---

# 16. 標題規格

欄位：

```text
Title
```

用途：

簡短描述議題內容。

建議：

```text
Required
Maximum Length = 200
```

範例：

```text
API 回傳 500 Error
```

---

# 17. 詳細說明規格

欄位：

```text
Description
```

用途：

提供完整議題內容。

例如：

```text
呼叫 /api/user 時，
當 UserId 不存在時，
API 回傳 HTTP 500。
```

第一版建議使用多行文字輸入區。

---

# 18. 狀態規格

v1.0 包含：

```text
New
Active
Resolved
Closed
```

---

## 18.1 New

新建立的議題。

代表：

> 尚未開始處理。

---

## 18.2 Active

正在處理中的議題。

---

## 18.3 Resolved

議題已經完成處理或解決。

等待確認或關閉。

---

## 18.4 Closed

議題正式結束。

---

# 19. 狀態生命週期

基本流程：

```text
New
 ↓
Active
 ↓
Resolved
 ↓
Closed
```

目前 v1.0 不強制限制每個狀態只能往下一個狀態移動。

狀態轉換規則可在後續版本再明確定義。

例如未來可以制定：

```text
New → Active
Active → Resolved
Resolved → Closed
Resolved → Active
```

等規則。

---

# 20. 分配人員規格

欄位：

```text
AssignedUserId
```

用途：

指定負責處理該議題的工程師。

第一版建議從系統使用者資料中選擇。

例如：

```text
分配人員：

[ 請選擇 ▼ ]

王小明
Amy
John
Mary
```

不建議讓使用者直接輸入自由文字。

原因是未來若增加使用者管理，可以直接建立 User 與 Issue 的關聯。

---

# 21. 建立者規格

欄位：

```text
CreatedBy
```

建立議題時：

> 不由使用者手動輸入。

系統應從目前登入使用者資訊取得。

例如：

```text
目前登入者 = Amy

建立議題

CreatedBy = Amy
```

---

# 22. 建立時間規格

欄位：

```text
CreatedAt
```

由系統自動產生。

使用者不可自行輸入。

---

# 23. 更新者規格

欄位：

```text
UpdatedBy
```

當使用者修改議題時：

```text
目前登入者
      ↓
UpdatedBy
```

---

# 24. 更新時間規格

欄位：

```text
UpdatedAt
```

每次成功更新議題時由系統自動更新。

---

# 25. 議題查詢頁

URL：

```text
/Issue/Index
```

頁面：

```text
議題管理

[+ 新增議題]

┌────┬────────────┬──────────┬──────────┬──────────┬──────────┐
│序號│ 標題       │ 狀態     │ 分配人員 │ 建立時間 │ 操作     │
├────┼────────────┼──────────┼──────────┼──────────┼──────────┤
│ 1  │ API Error  │ New      │ Amy      │ ...      │ 修改 刪除 │
│ 2  │ DB 問題    │ Active   │ John     │ ...      │ 修改 刪除 │
└────┴────────────┴──────────┴──────────┴──────────┴──────────┘
```

第一版可以先不加入：

* 分頁
* 搜尋
* 排序
* Filter

這些保留給後續 Phase。

---

# 26. 新增議題頁

URL：

```text
/Issue/Create
```

畫面：

```text
新增議題

標題
[____________________________]

詳細說明
[____________________________]
[____________________________]
[____________________________]

狀態
[ New ▼ ]

分配人員
[ 請選擇 ▼ ]

[儲存] [取消]
```

系統自動產生：

```text
Id
CreatedBy
CreatedAt
```

---

# 27. 更新議題頁

URL：

```text
/Issue/Edit/{id}
```

例如：

```text
/Issue/Edit/15
```

頁面會先載入 Issue Id = 15 的資料。

使用者可以修改：

* 標題
* 詳細說明
* 狀態
* 分配人員

系統自動更新：

* UpdatedBy
* UpdatedAt

---

# 28. 刪除議題

刪除操作可以由列表直接執行。

流程：

```text
點擊刪除
 ↓
確認
 ↓
Delete
 ↓
Database
 ↓
Redirect to Index
```

刪除前必須確認。

---

# 29. Validation 規格

## Title

```text
Required
Maximum 200 characters
```

## Description

```text
Required
```

## Status

```text
Required
必須為系統允許的狀態
```

## AssignedUser

第一版可以允許未分配。

若未來產品需求改為必須指定負責人，再修改規則。

---

# 30. ASP.NET Core MVC 架構

本系統必須遵循 ASP.NET Core MVC 架構。

核心：

```text
Browser
   ↓
HTTP Request
   ↓
Middleware
   ↓
Controller
   ↓
ViewModel
   ↓
Service
   ↓
Data Access
   ↓
Database
```

返回：

```text
Database
   ↓
Data Access
   ↓
Service
   ↓
ViewModel
   ↓
Controller
   ↓
Razor View
   ↓
HTML
   ↓
Browser
```

---

# 31. Controller 設計原則

Controller 主要負責：

* 接收 Request
* Model Binding
* 呼叫 Service
* 處理 ViewModel
* Redirect
* 回傳 View

Controller 不應該：

* 直接撰寫大量 SQL
* 包含大量 Business Logic
* 負責複雜資料處理
* 把所有系統邏輯塞在 Action 裡

---

# 32. IssueController

預計：

```text
IssueController
```

主要 Action：

```text
Index()
Create()
Create(POST)
Edit()
Edit(POST)
Delete()
Delete(POST)
```

概念：

```text
IssueController
│
├── Index()
│
├── Create()
│
├── Create(IssueCreateViewModel)
│
├── Edit(id)
│
├── Edit(IssueEditViewModel)
│
└── Delete(id)
```

實際 HTTP Verb 應明確區分 GET / POST。

---

# 33. ViewModel 設計

不建議所有 View 直接使用 Database Entity。

建議建立：

```text
ViewModels
│
├── LoginViewModel
├── IssueListViewModel
├── IssueCreateViewModel
└── IssueEditViewModel
```

例如：

```text
IssueCreateViewModel
```

只包含新增頁面真正需要的資料。

---

# 34. Service Layer

建議建立：

```text
IssueService
```

負責：

* 查詢 Issue
* 建立 Issue
* 更新 Issue
* 刪除 Issue
* Issue Business Logic
* 狀態處理
* 建立者 / 更新者處理

概念：

```text
IssueController
       ↓
IssueService
       ↓
ApplicationDbContext
       ↓
SQL Server
```

這樣未來增加其他功能時，可以重複使用 Service。

---

# 35. Data Access

第一版可以使用：

```text
Entity Framework Core
```

透過：

```text
ApplicationDbContext
```

與 SQL Server 溝通。

View 不得直接操作 DbContext。

---

# 36. Entity 與 ViewModel 分離原則

系統中：

```text
Entity
```

代表：

> Database / Domain Data

而：

```text
ViewModel
```

代表：

> UI 所需要的資料

兩者不應無條件混用。

這是為了讓未來 UI 或 Database 改變時，可以降低彼此的耦合。

---

# 37. 建議專案結構

```text
IssueManagement
│
├── Controllers
│   ├── AccountController.cs
│   ├── HomeController.cs
│   └── IssueController.cs
│
├── Models
│   ├── Issue.cs
│   └── User.cs
│
├── ViewModels
│   ├── LoginViewModel.cs
│   ├── IssueListViewModel.cs
│   ├── IssueCreateViewModel.cs
│   └── IssueEditViewModel.cs
│
├── Services
│   ├── Interfaces
│   │   └── IIssueService.cs
│   │
│   └── IssueService.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── Views
│   ├── Account
│   │   └── Login.cshtml
│   │
│   ├── Home
│   │   └── Index.cshtml
│   │
│   ├── Issue
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   └── Edit.cshtml
│   │
│   └── Shared
│       ├── _Layout.cshtml
│       └── _ValidationScriptsPartial.cshtml
│
├── wwwroot
│   ├── css
│   ├── js
│   └── images
│
├── appsettings.json
└── Program.cs
```

---

# 38. Routing 規格

使用 ASP.NET Core MVC Routing。

建議：

```text
/Account/Login

/Home/Index

/Issue/Index
/Issue/Create
/Issue/Edit/{id}
/Issue/Delete/{id}
```

未來可以再使用 Attribute Routing 或其他 Routing Strategy 進行調整。

---

# 39. Authentication

登入功能需要 Authentication 機制。

第一階段需確認：

* 使用者是否已登入
* 未登入者不得進入受保護頁面
* 登入後才能進入 Home / Issue

例如：

```text
未登入
 ↓
/Issue
 ↓
Redirect
 ↓
/Account/Login
```

實際 Authentication 技術方案於開發階段決定。

若未來需要完整使用者、角色、權限管理，可考慮導入 ASP.NET Core Identity。

---

# 40. Authorization

v1.0 暫不建立複雜角色權限。

但架構需要保留未來加入 Authorization 的可能。

未來可以支援：

```text
Admin
 ↓
所有功能

Engineer
 ↓
Issue Management

Viewer
 ↓
只能查看
```

實際權限規則不在 v1.0 定義。

---

# 41. Security

系統至少需要遵守：

* Authentication
* Authorization 基礎架構
* Anti-Forgery Token
* Model Validation
* HTTPS
* 不信任使用者輸入
* 避免 SQL Injection
* 不直接顯示內部 Exception
* Password 不以明文保存
* Sensitive Information 不放入前端

---

# 42. Error Handling

系統發生錯誤時，不直接將完整 Exception 顯示給使用者。

使用者看到：

```text
系統處理發生錯誤，
請稍後再試。
```

開發環境可以提供較詳細的錯誤資訊。

Production Environment 則不應暴露：

* Stack Trace
* Connection String
* SQL Statement
* Server Information
* Secret
* Password

---

# 43. Logging

系統應預留 Logging。

主要記錄：

* Application Error
* Database Error
* Authentication Error
* Important System Event

未來可以擴充：

```text
Serilog
Application Insights
ELK
其他 Log Platform
```

v1.0 不強制指定第三方 Logging Framework。

---

# 44. 非功能需求

## 44.1 可維護性

程式碼需要：

* 模組化
* 清楚命名
* 避免重複程式碼
* Controller 與 Business Logic 分離

---

## 44.2 可擴充性

未來增加：

```text
Comment
Attachment
History
Notification
User Management
Permission
```

不應需要重新設計整個系統。

---

## 44.3 可測試性

Service Layer 應能獨立測試。

Controller 不應包含大量難以測試的 Business Logic。

---

## 44.4 RWD

網站 UI 原則上應考慮 Desktop 與基本 Responsive Design。

但 v1.0 的主要使用情境為：

> Desktop / Notebook

Mobile 完整最佳化可以於後續版本處理。

---

# 45. Browser 支援

第一階段以現代瀏覽器為主：

* Google Chrome
* Microsoft Edge
* Firefox

Internet Explorer 不列入支援範圍。

---

# 46. Database 設計原則

Database 設計需要考慮未來擴充。

例如目前：

```text
Issues
```

未來可能增加：

```text
Users
IssueComments
IssueAttachments
IssueHistory
Notifications
```

因此 Issue 不應把：

```text
AssignedUser
CreatedBy
UpdatedBy
```

全部設計成自由文字。

建議預留與 User Entity 關聯的設計。

---

# 47. 未來資料模型

目前：

```text
User
   │
   └──── Issue
```

未來可以擴充：

```text
User
 │
 ├── Issue
 │
 ├── IssueComment
 │
 └── IssueHistory

Issue
 │
 ├── Comment
 ├── Attachment
 └── History
```

這樣可以逐步發展成完整的 Issue Management Platform。

---

# 48. Phase 1－系統基礎建置

## 目標

建立可以運作的 ASP.NET Core MVC 基礎網站。

## 工作項目

* 建立 ASP.NET Core MVC Project
* 建立 Solution / Project Structure
* 設定 Program.cs
* 建立 MVC Routing
* 建立 `_Layout.cshtml`
* 建立 Header
* 建立 Sidebar
* 建立基本 CSS
* 建立 Home Page

## 驗收

```text
網站可以啟動
 ↓
可以看到 Login
 ↓
可以進入基本 Layout
 ↓
左側有 Sidebar
 ↓
右側有 Content Area
```

---

# 49. Phase 2－登入

## 目標

建立基本 Authentication。

## 工作項目

* Login Page
* Login ViewModel
* AccountController
* Authentication
* Login Validation
* Logout
* Protected Route

## 驗收

```text
未登入
 ↓
無法進入 Issue
 ↓
Redirect Login

登入成功
 ↓
Home
```

---

# 50. Phase 3－Issue Database

## 目標

建立 Issue 核心資料模型。

## 工作項目

* Issue Entity
* User Entity 基礎模型
* ApplicationDbContext
* Database Connection
* Migration
* Issues Table

## 驗收

Database 可以正常建立：

```text
Issues
```

並可以新增測試資料。

---

# 51. Phase 4－Issue Read

## 目標

完成議題查詢。

## 工作項目

* IssueController
* IssueService
* IssueListViewModel
* Issue Index View
* Database Query

## 驗收

登入後：

```text
Issue Management
 ↓
Issue List
```

可以看到 Database 中的 Issue。

---

# 52. Phase 5－Issue Create

## 目標

完成新增議題。

## 工作項目

* Create View
* IssueCreateViewModel
* Validation
* Controller
* Service
* Database Insert

## 驗收

使用者可以建立：

```text
Title
Description
Status
AssignedUser
```

並且系統自動建立：

```text
CreatedBy
CreatedAt
```

---

# 53. Phase 6－Issue Update

## 目標

完成議題修改。

## 工作項目

* Edit View
* IssueEditViewModel
* Validation
* Database Update
* UpdatedBy
* UpdatedAt

## 驗收

使用者可以修改：

```text
Title
Description
Status
AssignedUser
```

並且：

```text
UpdatedBy
UpdatedAt
```

正確更新。

---

# 54. Phase 7－Issue Delete

## 目標

完成議題刪除。

## 工作項目

* Delete Action
* Delete Confirmation
* Database Delete
* Redirect

## 驗收

使用者：

```text
選擇 Issue
 ↓
Delete
 ↓
Confirm
 ↓
資料刪除
```

列表中不再出現該 Issue。

---

# 55. Phase 8－整體驗收

完整流程：

```text
Login
 ↓
Home
 ↓
Issue List
 ↓
Create
 ↓
Read
 ↓
Edit
 ↓
Read
 ↓
Delete
 ↓
Read
```

所有流程成功後，v1.0 核心功能完成。

---

# 56. v1.0 功能範圍

v1.0 必須完成：

```text
┌─────────────────────────────┐
│ Login                       │
├─────────────────────────────┤
│ Home                        │
├─────────────────────────────┤
│ Issue Management             │
│                             │
│  ├── Read                   │
│  ├── Create                 │
│  ├── Update                 │
│  └── Delete                 │
└─────────────────────────────┘
```

---

# 57. v1.0 明確不包含

以下功能目前不列入 v1.0：

* Issue Search
* Issue Filter
* Pagination
* Sorting
* Issue Comment
* Issue Attachment
* Issue History
* Email Notification
* Dashboard
* Chart
* Report
* User Management
* Role Management
* Permission Management
* API
* Mobile Application
* Excel Export
* PDF Export

這些功能只能作為未來版本候選項目。

---

# 58. 未來 Phase 規劃

## Phase 9－Issue 查詢強化

可能增加：

* 關鍵字搜尋
* Status Filter
* Assigned User Filter
* Date Range
* Pagination
* Sorting

---

## Phase 10－Issue Detail

增加：

```text
/Issue/Details/{id}
```

顯示完整 Issue：

* 基本資料
* 詳細說明
* 建立者
* 更新者
* 狀態
* 分配人員

---

## Phase 11－Issue History

記錄：

```text
誰
什麼時間
修改了什麼
```

例如：

```text
Amy
2026/09/30 10:30

Status:
New → Active
```

---

## Phase 12－Issue Comment

讓工程師可以在 Issue 下留言。

---

## Phase 13－Attachment

允許 Issue 上傳附件。

---

## Phase 14－User Management

建立：

* User
* User List
* Create User
* Edit User
* Disable User

---

## Phase 15－Role / Permission

建立：

```text
Role
Permission
UserRole
RolePermission
```

---

## Phase 16－Notification

未來可以加入：

* 系統通知
* Email
* Issue Assigned Notification
* Issue Status Changed Notification

---

# 59. 測試規格

## 59.1 Login Test

### Case

輸入正確帳密。

### Expected

成功進入 Home。

---

## 59.2 Login Failure

輸入錯誤帳密。

### Expected

顯示錯誤訊息，不進入 Home。

---

## 59.3 Create Issue

輸入：

```text
Title = API Error
Description = API 回傳 500
Status = New
AssignedUser = Amy
```

### Expected

成功建立 Issue。

---

## 59.4 Read Issue

進入 Issue List。

### Expected

可以看到新增資料。

---

## 59.5 Update Issue

將：

```text
Status = New
```

修改：

```text
Status = Active
```

### Expected

資料更新成功。

---

## 59.6 Delete Issue

刪除 Issue。

### Expected

資料從列表消失。

---

# 60. Definition of Done

一個功能只有在以下條件全部符合時，才視為完成：

* Code 完成
* 可以正常編譯
* 沒有 Build Error
* 可以正常執行
* UI 可以操作
* Database 操作正常
* Validation 正常
* Error Handling 正常
* 基本 Security 機制存在
* 功能測試完成
* 驗收條件全部通過

---

# 61. v1.0 驗收標準

## Login

* [ ] 可以顯示 Login Page
* [ ] 可以輸入帳號
* [ ] 可以輸入密碼
* [ ] 正確帳密可以登入
* [ ] 錯誤帳密無法登入
* [ ] 未登入使用者無法進入受保護頁面

## Home

* [ ] 登入後進入 Home
* [ ] 左側有 Sidebar
* [ ] 右側有 Content Area
* [ ] Layout 可以共用

## Issue Read

* [ ] 可以進入 Issue Management
* [ ] 可以看到 Issue List
* [ ] Database 資料可以正確顯示

## Issue Create

* [ ] 可以建立 Issue
* [ ] Title 驗證正常
* [ ] Description 驗證正常
* [ ] Status 正常
* [ ] Assigned User 正常
* [ ] CreatedBy 自動建立
* [ ] CreatedAt 自動建立

## Issue Update

* [ ] 可以載入既有 Issue
* [ ] 可以修改 Issue
* [ ] UpdatedBy 正確
* [ ] UpdatedAt 正確

## Issue Delete

* [ ] 可以刪除 Issue
* [ ] 刪除前有確認
* [ ] Database 資料確實刪除
* [ ] List 不再顯示資料

---

# 62. 產品成功條件

v1.0 的成功條件不是功能越多越好，而是：

> **使用者可以從登入開始，完整地完成一個 Issue 的建立、查看、修改與刪除。**

完整流程：

```text
       ┌─────────┐
       │  Login  │
       └────┬────┘
            ↓
       ┌─────────┐
       │  Home   │
       └────┬────┘
            ↓
       ┌─────────────┐
       │ Issue List  │
       └──────┬──────┘
              ↓
       ┌─────────────┐
       │ Create Issue│
       └──────┬──────┘
              ↓
       ┌─────────────┐
       │ Read Issue  │
       └──────┬──────┘
              ↓
       ┌─────────────┐
       │ Edit Issue  │
       └──────┬──────┘
              ↓
       ┌─────────────┐
       │ Read Again  │
       └──────┬──────┘
              ↓
       ┌─────────────┐
       │ Delete Issue│
       └──────┬──────┘
              ↓
       ┌─────────────┐
       │ Verify Gone │
       └─────────────┘
```

---

# 63. 可擴充性設計原則

本產品最重要的非功能要求之一，就是：

> **未來可以持續增加功能，而不需要重新推翻整個系統。**

因此：

### Controller

只負責 HTTP / MVC 流程。

### ViewModel

負責畫面資料。

### Service

負責 Business Logic。

### Data Access

負責資料存取。

### Entity

負責 Domain / Database 資料模型。

### View

負責 UI。

架構：

```text
                    Browser
                       │
                       ↓
                  MVC Controller
                       │
                       ↓
                   ViewModel
                       │
                       ↓
                     Service
                       │
                       ↓
                  Data Access
                       │
                       ↓
                    Database
```

未來增加功能時，可以沿用相同模式。

---

# 64. 系統長期發展方向

產品未來可以逐步發展成：

```text
                 Issue Management
                        │
       ┌────────────────┼────────────────┐
       ↓                ↓                ↓
    Issue CRUD       History          Comment
       │                │                │
       ↓                ↓                ↓
    Search           Audit Log        Attachment
       │
       ↓
   Dashboard
       │
       ↓
   Notification
       │
       ↓
 User / Role / Permission
```

因此 v1.0 的設計重點不是「一次做完」，而是：

> **先建立正確的系統骨架，再逐步增加功能。**

---

# 65. 最終產品架構概念

最終希望形成：

```text
┌──────────────────────────────────────────────┐
│                  Web Browser                 │
└──────────────────────┬───────────────────────┘
                       ↓
┌──────────────────────────────────────────────┐
│             ASP.NET Core MVC                 │
│                                              │
│  Controller                                  │
│       ↓                                      │
│  ViewModel                                   │
│       ↓                                      │
│  Service / Business Logic                    │
│       ↓                                      │
│  Data Access                                 │
│       ↓                                      │
│  Entity Framework Core                       │
└──────────────────────┬───────────────────────┘
                       ↓
┌──────────────────────────────────────────────┐
│                  SQL Server                  │
│                                              │
│  Users                                       │
│  Issues                                      │
│  IssueHistory                                │
│  IssueComments                               │
│  Attachments                                 │
│  ...                                         │
└──────────────────────────────────────────────┘
```

其中 v1.0 實際建立的核心資料主要為：

```text
Users
Issues
```

其他資料表依未來功能需求逐步增加。

---

# 66. v1.0 最終範圍總結

## 必須完成

```text
Login
  ↓
Home
  ↓
Issue Management
  ├── Read
  ├── Create
  ├── Update
  └── Delete
```

## 必須符合

```text
ASP.NET Core MVC
Entity Framework Core
SQL Server
MVC Separation
Authentication
Validation
基本 Security
可維護性
可擴充性
```

## 不要求第一版完成

```text
Search
Dashboard
Comment
Attachment
Notification
Permission
Report
API
Mobile
```

---

# 67. Product Specification v1.0 結論

「後端工程師議題管理系統 v1.0」的核心任務，是建立一個以 ASP.NET Core MVC 為基礎的 Issue Management Web Application。

第一階段不追求大量功能，而是建立穩定的基礎：

```text
Login
   ↓
Home
   ↓
Issue Management
   ↓
CRUD
   ↓
Database
```

在架構上，系統需要從第一天就考慮未來擴充，因此採取：

```text
Controller
    ↓
ViewModel
    ↓
Service
    ↓
Data Access
    ↓
Entity Framework Core
    ↓
SQL Server
```

的設計方向。

後續功能應以 Phase 方式逐步增加，每個 Phase 都需要有：

1. 明確功能範圍
2. 明確開發項目
3. 明確驗收條件
4. 不影響既有功能

最終目標不是只建立一個「可以 CRUD 的 Demo」，而是建立一個：

> **可以從 v1.0 開始，逐步發展成完整後端工程師議題管理平台的 ASP.NET Core MVC 系統。**

---

# 68. 文件版本紀錄

| 版本   | 日期         | 說明        |
| ---- | ---------- | --------- |
| v1.0 | 2026-09-30 | 初版完整產品規格書 |

**文件結束**
