using IssueManagement.Data;
using IssueManagement.Models;
using IssueManagement.Services.Interfaces;
using IssueManagement.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace IssueManagement.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;

    public UserService(ApplicationDbContext db) => _db = db;

    public async Task<List<UserOptionViewModel>> GetUserOptionsAsync(CancellationToken ct = default)
        => await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.DisplayName)
            .Select(u => new UserOptionViewModel { Id = u.Id, DisplayName = u.DisplayName })
            .ToListAsync(ct);

    public async Task<User?> ValidateCredentialsAsync(string username, string password, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
        if (user is null) return null;

        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }
}
