using IssueManagement.Data;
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
}
