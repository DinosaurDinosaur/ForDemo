using IssueManagement.Models;
using IssueManagement.ViewModels;

namespace IssueManagement.Services.Interfaces;

public interface IUserService
{
    Task<List<UserOptionViewModel>> GetUserOptionsAsync(CancellationToken ct = default);
    Task<User?> ValidateCredentialsAsync(string username, string password, CancellationToken ct = default);
}
