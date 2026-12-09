using IssueManagement.Data;
using IssueManagement.Services;
using IssueManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IIssueService, IssueService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

var app = builder.Build();

// 印出實際連線目標（Server + Database），避免 user-secrets 未載入時誤以為寫到遠端
var conn = app.Configuration.GetConnectionString("DefaultConnection") ?? "";
var connParts = conn.Split(';');
var connServer = connParts.FirstOrDefault(p => p.Trim().StartsWith("Server=", StringComparison.OrdinalIgnoreCase))?.Split('=', 2)[1].Trim() ?? "(unknown)";
var connDatabase = connParts.FirstOrDefault(p => p.Trim().StartsWith("Database=", StringComparison.OrdinalIgnoreCase))?.Split('=', 2)[1].Trim() ?? "(unknown)";
app.Logger.LogWarning("=== DB Target: Server={Server} / Database={Database} ===", connServer, connDatabase);

// 確保資料庫存在一筆管理員使用者（帳密依設定檔指定值就地更新，不刪除重建，保留既有外鍵參照）
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var seedEmail = app.Configuration["SeedAdmin:Email"] ?? "kelly@example.com";
    var seedPassword = app.Configuration["SeedAdmin:Password"] ?? "1234";
    await DbInitializer.EnsureSeedUserAsync(db, seedEmail, seedPassword);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
