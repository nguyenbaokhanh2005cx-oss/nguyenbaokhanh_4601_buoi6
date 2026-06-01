using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace nguyenbaokhanh_4601_buoi6.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
    [DisplayName("Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    [DataType(DataType.Password)]
    [DisplayName("Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [DisplayName("Ghi nhớ đăng nhập")]
    public bool RememberMe { get; set; }
}
