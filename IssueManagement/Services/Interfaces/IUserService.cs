using IssueManagement.ViewModels;

namespace IssueManagement.Services.Interfaces;

public interface IUserService
{
    Task<List<UserOptionViewModel>> GetUserOptionsAsync(CancellationToken ct = default);
}
