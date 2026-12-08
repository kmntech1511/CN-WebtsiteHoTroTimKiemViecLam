namespace WebTimViec.Models.Admin;

public sealed record KyNangListItem(
    int MaKyNang, string TenKyNang, string? LoaiKyNang, string? MoTa, int SoHoSo, bool TrangThai);
