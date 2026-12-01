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
    public List<ThongKeNguoiTimViecTheoNamViewModel> NguoiTimViecTheoNam { get; set; } = [];
    public List<ThongKeNguoiTimViecTheoThangViewModel> NguoiTimViecTheoThang { get; set; } = [];
}

public class ThongKeNhomNganhItemViewModel
{
    public string TenNhomNganh { get; set; } = string.Empty;
    public int SoLuongHoSo { get; set; }
}

public class ThongKeNguoiTimViecTheoNamViewModel
{
    public int Nam { get; set; }
    public int SoLuong { get; set; }
}

public class ThongKeNguoiTimViecTheoThangViewModel
{
    public int Nam { get; set; }
    public int Thang { get; set; }
    public int SoLuong { get; set; }
}
