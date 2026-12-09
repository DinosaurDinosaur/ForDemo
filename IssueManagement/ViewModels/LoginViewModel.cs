using System.ComponentModel.DataAnnotations;

namespace IssueManagement.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "請輸入帳號")]
    [EmailAddress(ErrorMessage = "帳號需為 Email 格式")]
    [Display(Name = "帳號")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "請輸入密碼")]
    [StringLength(10, ErrorMessage = "密碼長度不可超過 {1} 個字元")]
    [DataType(DataType.Password)]
    [Display(Name = "密碼")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
