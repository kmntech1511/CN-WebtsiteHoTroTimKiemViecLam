using System.ComponentModel.DataAnnotations;

namespace WebTimViec.Models.Admin;

public class NhomNganhAdminViewModel
{
    public int MaNhomNganh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên nhóm ngành.")]
    [StringLength(150, ErrorMessage = "Tên nhóm ngành không được vượt quá 150 ký tự.")]
    [Display(Name = "Tên nhóm ngành")]
    public string TenNhomNganh { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh kích thước nhỏ")]
    public string? HinhAnhSmall { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh kích thước vừa")]
    public string? HinhAnhMedium { get; set; }

    [StringLength(500)]
    [Display(Name = "Ảnh kích thước lớn")]
    public string? HinhAnhLarge { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Thứ tự hiển thị không hợp lệ.")]
    [Display(Name = "Thứ tự hiển thị")]
    public int ThuTuHienThi { get; set; }

    [Display(Name = "Đang hoạt động")]
    public bool TrangThai { get; set; } = true;
}
