using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace nguyenbaokhanh_4601_buoi6.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
    [DisplayName("Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email là bắt buộc")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    [DisplayName("Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [StringLength(100)]
    [DisplayName("Họ tên")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(200)]
    [DisplayName("Địa chỉ")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự")]
    [DataType(DataType.Password)]
    [DisplayName("Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
    [DisplayName("Xác nhận mật khẩu")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
