namespace WebTimViec.Models.Admin;

public sealed record BangCapListItem(
    int MaBangCap, string TenBangCap, string? CapDo, string? MoTa, int SoHoSo, bool TrangThai);
