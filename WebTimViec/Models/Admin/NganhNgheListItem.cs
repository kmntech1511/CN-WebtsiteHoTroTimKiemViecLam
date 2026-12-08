namespace WebTimViec.Models.Admin;

public sealed record NganhNgheListItem(
    int MaNganh, string TenNganh, string TenNhomNganh, string? MoTa, int SoHoSo, bool TrangThai);
