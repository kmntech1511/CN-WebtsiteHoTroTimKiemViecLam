using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Admin;

public class KyNangAdminViewModel
{
    public int MaKyNang { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên kỹ năng.")]
    [StringLength(100, ErrorMessage = "Tên kỹ năng không được vượt quá 100 ký tự.")]
    [Display(Name = "Tên kỹ năng")]
    public string TenKyNang { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Loại kỹ năng không được vượt quá 100 ký tự.")]
    [Display(Name = "Loại kỹ năng")]
    public string? LoaiKyNang { get; set; }

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool TrangThai { get; set; } = true;
}
