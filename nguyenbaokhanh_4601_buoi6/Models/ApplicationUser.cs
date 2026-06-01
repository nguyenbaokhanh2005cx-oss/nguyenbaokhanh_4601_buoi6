using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace nguyenbaokhanh_4601_buoi6.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Họ tên là bắt buộc")]
    [StringLength(100)]
    [DisplayName("Họ tên")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(200)]
    [DisplayName("Địa chỉ")]
    public string? Address { get; set; }
}
