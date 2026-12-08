using IssueManagement.Models.Enums;

namespace IssueManagement.Models;

public class Issue
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueStatus Status { get; set; } = IssueStatus.New;
    public int? AssignedUserId { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    public User? AssignedUser { get; set; }
    public User Creator { get; set; } = null!;
    public User? Updater { get; set; }
}
