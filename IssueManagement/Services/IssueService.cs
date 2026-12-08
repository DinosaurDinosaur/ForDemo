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

    public async Task<IList<IssueListItemViewModel>> GetAllAsync(CancellationToken ct = default)
        => await _db.Issues
            .AsNoTracking()
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new IssueListItemViewModel
            {
                Id = i.Id,
                Title = i.Title,
                Description = i.Description,
                Status = i.Status,
                AssignedUserName = i.AssignedUser != null ? i.AssignedUser.DisplayName : null,
                CreatorName = i.Creator.DisplayName,
                CreatedAt = i.CreatedAt,
                UpdaterName = i.Updater != null ? i.Updater.DisplayName : null,
                UpdatedAt = i.UpdatedAt
            })
            .ToListAsync(ct);

    public async Task<IssueEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default)
    {
        var i = await _db.Issues
            .AsNoTracking()
            .Include(x => x.AssignedUser)
            .Include(x => x.Creator)
            .Include(x => x.Updater)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (i is null) return null;

        return new IssueEditViewModel
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            Status = i.Status,
            AssignedUserId = i.AssignedUserId,
            CreatorName = i.Creator.DisplayName,
            CreatedAt = i.CreatedAt,
            UpdaterName = i.Updater?.DisplayName,
            UpdatedAt = i.UpdatedAt
        };
    }

    public async Task<int> CreateAsync(IssueCreateViewModel model, int currentUserId, CancellationToken ct = default)
    {
        var issue = new Issue
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            Status = model.Status!.Value,
            AssignedUserId = model.AssignedUserId,
            CreatedBy = currentUserId,
            CreatedAt = DateTime.Now
        };

        _db.Issues.Add(issue);
        await _db.SaveChangesAsync(ct);
        return issue.Id;
    }

    public async Task<bool> UpdateAsync(IssueEditViewModel model, int currentUserId, CancellationToken ct = default)
    {
        var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == model.Id, ct);
        if (issue is null) return false;

        issue.Title = model.Title.Trim();
        issue.Description = model.Description.Trim();
        issue.Status = model.Status!.Value;
        issue.AssignedUserId = model.AssignedUserId;
        issue.UpdatedBy = currentUserId;
        issue.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IssueDeleteViewModel?> GetForDeleteAsync(int id, CancellationToken ct = default)
    {
        var i = await _db.Issues
            .AsNoTracking()
            .Include(x => x.AssignedUser)
            .Include(x => x.Creator)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (i is null) return null;

        return new IssueDeleteViewModel
        {
            Id = i.Id,
            Title = i.Title,
            Description = i.Description,
            Status = i.Status,
            AssignedUserName = i.AssignedUser?.DisplayName,
            CreatorName = i.Creator.DisplayName,
            CreatedAt = i.CreatedAt
        };
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var issue = await _db.Issues.FirstOrDefaultAsync(i => i.Id == id, ct);
        if (issue is null) return false;

        _db.Issues.Remove(issue);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
