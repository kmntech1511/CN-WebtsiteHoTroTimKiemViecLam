using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace WebTimViec.Models.Account;

public class PersonalProfileViewModel
{
    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [StringLength(100, ErrorMessage = "Họ và tên tối đa 100 ký tự.")]
    public string HoTen { get; set; } = string.Empty;

    [Display(Name = "Số điện thoại")]
    [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [RegularExpression(@"\+?[0-9][0-9 .-]*", ErrorMessage = "Số điện thoại không hợp lệ.")]
    public string? Sdt { get; set; }

    [Display(Name = "Ngày sinh")]
    public string? NgaySinh { get; set; }

    [Display(Name = "Ảnh đại diện")]
    public IFormFile? Avatar { get; set; }

    [BindNever]
    public string? AvatarUrl { get; set; }

    [Display(Name = "Giới tính")]
    [RegularExpression("Nam|Nữ|Khác", ErrorMessage = "Giới tính không hợp lệ.")]
    public string? GioiTinh { get; set; }

    [BindNever]
    public string TenDangNhap { get; set; } = string.Empty;

    [BindNever]
    public string Email { get; set; } = string.Empty;
}
