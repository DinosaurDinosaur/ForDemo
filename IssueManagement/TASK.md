# TASK：Phase 3-2 設定 EF Core 與 MySQL

## 目標
安裝 Pomelo MySQL provider、建立 ApplicationDbContext、Program.cs 註冊 DbContext、appsettings.json 預留連線字串。不連線、不建 DB、不跑 Migration。

## 驗收條件
- [x] csproj 恰好 1 個 PackageReference：Pomelo.EntityFrameworkCore.MySql 8.0.2（EF Core 8.0.2 為傳入依賴，版本一致）
- [x] `Data/ApplicationDbContext.cs` 建立：繼承 DbContext、建構子 base(options)、`DbSet<Issue> Issues`、namespace `IssueManagement.Data`、無 OnModelCreating（延後）
- [x] Program.cs 註冊 AddDbContext＋UseMySql＋明確 `MySqlServerVersion(8.0.36)`；無 AutoDetect；原 27 行全保留（verifier 對備份逐行比對）
- [x] appsettings.json 預留 DefaultConnection（placeholder 密碼 YOUR_PASSWORD）
- [x] dotnet build 0 警告 0 錯誤（實作＋verifier 各跑一次）
- [x] Issue Entity、Login/Home UI、Controllers、路由全未動；無 Migrations/、無 EnsureCreated、無 Service/Repository
- [x] 備份：Program.cs、appsettings.json、csproj → `.backup/20261110-Phase32/`

## 偏離與未來決策點（跨階段累積，後續必讀）
1. **DB 改 MySQL**（PRD §35／DEVELOPMENT.md D4 原定 SQL Server）——使用者決策，文件暫不改，MySQL 全線通後再一併更新
2. **MySQL 未安裝**：ServerVersion 寫死 8.0.36（MySQL 8.0）。Phase 3-3 前使用者須安裝 MySQL 8.0，或告知實際版本（改 Program.cs 一行即可；MariaDB 則要換 MariaDbServerVersion）
3. **Phase 3-3 migration 前必做**：①補 ApplicationDbContext.OnModelCreating（Title≤200、Description 必填、索引 Status/AssignedUserId/CreatedBy、FK Restrict——否則 MySQL 把 string 全建 longtext）②安裝 Microsoft.EntityFrameworkCore.Design＋dotnet-ef ③連線字串換使用者實際本機帳密
4. **Status 用 string** 偏離 D5（3-1 決策）：EF 階段可考慮 nvarchar＋四值檢查或改 Enum
5. **人員欄位 int FK**（3-1 決策，符合 PRD §46）：AssignedUserId/CreatedBy/UpdatedBy；navigation properties 等 User Entity 階段
6. Connection String 密碼用 placeholder；正式環境改環境變數或 user-secrets，不提交真實密碼

## 下一步
- 等使用者確認 Phase 3-2 後，進入 Phase 3-3（建立 MySQL Database 與 Issue Table；記得決策點 3 的三件事）
