using IssueManagement.ViewModels;

namespace IssueManagement.Services.Interfaces;

public interface IIssueService
{
    Task<IList<IssueListItemViewModel>> GetAllAsync(CancellationToken ct = default);
    Task<IssueEditViewModel?> GetForEditAsync(int id, CancellationToken ct = default);
    Task<int> CreateAsync(IssueCreateViewModel model, int currentUserId, CancellationToken ct = default);
    Task<bool> UpdateAsync(IssueEditViewModel model, int currentUserId, CancellationToken ct = default);
    Task<IssueDeleteViewModel?> GetForDeleteAsync(int id, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
