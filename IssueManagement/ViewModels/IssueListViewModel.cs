using IssueManagement.Models.Enums;

namespace IssueManagement.ViewModels;

public class IssueListViewModel
{
    public IList<IssueListItemViewModel> Items { get; set; } = new List<IssueListItemViewModel>();
}

public class IssueListItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueStatus Status { get; set; }
    public string? AssignedUserName { get; set; }   // null = 未分配
    public string CreatorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? UpdaterName { get; set; }       // null = 尚未更新
    public DateTime? UpdatedAt { get; set; }       // null = 尚未更新
}
