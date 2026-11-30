using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Admin;

public class BangCapAdminViewModel
{
    public int MaBangCap { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên bằng cấp.")]
    [StringLength(150, ErrorMessage = "Tên bằng cấp không được vượt quá 150 ký tự.")]
    [Display(Name = "Tên bằng cấp")]
    public string TenBangCap { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Cấp độ không được vượt quá 100 ký tự.")]
    [Display(Name = "Cấp độ")]
    public string? CapDo { get; set; }

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool TrangThai { get; set; } = true;
}
