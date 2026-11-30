namespace WebTimViec.Models.Admin;

public class ThongKeAdminViewModel
{
    public int TongNguoiTimViec { get; set; }
    public int NguoiDangHoatDong { get; set; }
    public int NguoiDaKhoa { get; set; }
    public int TongHoSo { get; set; }
    public int HoSoDangHienThi { get; set; }
    public int TongNhomNganh { get; set; }
    public int TongNganhNghe { get; set; }
    public int TongKyNang { get; set; }
    public int TongBangCap { get; set; }
    public int TongChungChi { get; set; }
    public List<ThongKeNhomNganhItemViewModel> HoSoTheoNhomNganh { get; set; } = [];
}

public class ThongKeNhomNganhItemViewModel
{
    public string TenNhomNganh { get; set; } = string.Empty;
    public int SoLuongHoSo { get; set; }
}
