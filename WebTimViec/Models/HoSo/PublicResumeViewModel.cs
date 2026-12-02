namespace WebTimViec.Models.HoSo;

public class PublicResumeViewModel
{
    public int Id { get; init; }
    public string HoTen { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public string TieuDe { get; init; } = string.Empty;
    public string? DiaDiem { get; init; }
    public string? HinhThuc { get; init; }
    public string? GioiThieu { get; init; }
    public List<string> KyNangs { get; init; } = [];
    public string? TruongDaoTao { get; init; }
    public List<string> ChungChiTomTat { get; init; } = [];
}

public class PublicResumeSections
{
    public string? MucTieuNgheNghiep { get; init; }
    public List<ExperienceDetailViewModel> KinhNghiems { get; init; } = [];
    public List<SkillDetailViewModel> KyNangs { get; init; } = [];
    public List<CredentialDetailViewModel> BangCaps { get; init; } = [];
    public List<CredentialDetailViewModel> ChungChis { get; init; } = [];
    public List<string> NganhNghes { get; init; } = [];
}
