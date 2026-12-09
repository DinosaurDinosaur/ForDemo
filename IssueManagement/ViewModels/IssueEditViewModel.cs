using System.ComponentModel.DataAnnotations;
using IssueManagement.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IssueManagement.ViewModels;

public class IssueEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "請輸入標題")]
    [StringLength(200, ErrorMessage = "標題長度不可超過 {1} 個字元")]
    [Display(Name = "標題")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入詳細說明")]
    [StringLength(4000, ErrorMessage = "詳細說明長度不可超過 {1} 個字元")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "詳細說明")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "請選擇狀態")]
    [Display(Name = "狀態")]
    public IssueStatus? Status { get; set; }

    [Display(Name = "分配人員")]
    public int? AssignedUserId { get; set; }

    [Display(Name = "分配人員")]
    public SelectList? AssignedUserOptions { get; set; }

    // 唯讀審核資訊
    public string CreatorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? UpdaterName { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
