namespace WebTimViec.Models.Admin;

public sealed record ChungChiListItem(
    int MaChungChi, string TenChungChi, string? LoaiChungChi, string? MoTa, int SoHoSo, bool TrangThai);
