using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Admin;

public class NganhNgheAdminViewModel
{
    public int MaNganh { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn nhóm ngành.")]
    [Display(Name = "Nhóm ngành")]
    public int MaNhomNganh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên ngành nghề.")]
    [StringLength(150, ErrorMessage = "Tên ngành nghề không được vượt quá 150 ký tự.")]
    [Display(Name = "Tên ngành nghề")]
    public string TenNganh { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh nhỏ")]
    public string? HinhAnhSmall { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh vừa")]
    public string? HinhAnhMedium { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh lớn")]
    public string? HinhAnhLarge { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool TrangThai { get; set; } = true;
}
