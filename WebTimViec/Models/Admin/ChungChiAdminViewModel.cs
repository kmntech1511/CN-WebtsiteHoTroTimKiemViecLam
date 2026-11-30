using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Admin;

public class ChungChiAdminViewModel
{
    public int MaChungChi { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên chứng chỉ.")]
    [StringLength(150, ErrorMessage = "Tên chứng chỉ không được vượt quá 150 ký tự.")]
    [Display(Name = "Tên chứng chỉ")]
    public string TenChungChi { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Loại chứng chỉ không được vượt quá 100 ký tự.")]
    [Display(Name = "Loại chứng chỉ")]
    public string? LoaiChungChi { get; set; }

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool TrangThai { get; set; } = true;
}
