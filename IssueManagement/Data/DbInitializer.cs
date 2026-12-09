using IssueManagement.Models;
using IssueManagement.Services;
using Microsoft.EntityFrameworkCore;

namespace IssueManagement.Data;

public static class DbInitializer
{
    /// <summary>
    /// 確保資料庫存在一筆管理員使用者，帳密依設定檔指定值「就地更新」（同一個 Id，不刪除重建），
    /// 以保留既有 Issues.CreatedBy/UpdatedBy/AssignedUserId 的外鍵參照。
    /// </summary>
    public static async Task EnsureSeedUserAsync(ApplicationDbContext db, string email, string password)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == email)
                   ?? await db.Users.OrderBy(u => u.Id).FirstOrDefaultAsync();

        var hash = PasswordHasher.Hash(password);

        if (user is null)
        {
            db.Users.Add(new User
            {
                Username = email,
                PasswordHash = hash,
                DisplayName = email,
                CreatedAt = DateTime.Now
            });
        }
        else
        {
            user.Username = email;
            user.PasswordHash = hash;
            user.DisplayName = email;
        }

        await db.SaveChangesAsync();
    }
}
