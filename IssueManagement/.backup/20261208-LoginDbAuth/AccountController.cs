using System.Security.Claims;
using IssueManagement.Data;
using IssueManagement.Models;
using IssueManagement.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IssueManagement.Controllers;

public class AccountController : Controller
{
    // TEMP: 帳密寫死。正式版改為查 Users 表 + 密碼雜湊驗證（目前 Users 表僅供 FK 使用）。
    private const string ValidUsername = "KELLY";
    private const string ValidPassword = "1234";
    private const string PlaceholderPasswordHash = "N/A-HARDCODED-LOGIN";

    private readonly ApplicationDbContext _db;

    public AccountController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        // 帳號不分大小寫、密碼分大小寫
        bool ok = string.Equals(model.Username?.Trim(), ValidUsername, StringComparison.OrdinalIgnoreCase)
                  && string.Equals(model.Password, ValidPassword, StringComparison.Ordinal);

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "帳密錯誤請重新輸入！");
            return View(model);
        }

        // Issues.CreatedBy 為 NOT NULL FK → Users.Id，必須有一筆對應的使用者
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == ValidUsername);
        if (user is null)
        {
            user = new User
            {
                Username = ValidUsername,
                PasswordHash = PlaceholderPasswordHash,
                DisplayName = ValidUsername,
                CreatedAt = DateTime.Now
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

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

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
