using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models;
using WebTimViec.Models.HoSo;
using WebTimViec.Models.ViewModels;

namespace WebTimViec.Controllers;

public class HomeController(AppDbContext context) : Controller
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(int? nhomNganh, int trang = 1, CancellationToken cancellationToken = default)
    {
        const int pageSize = 3;
        var groups = await context.NhomNganhs.AsNoTracking()
            .Where(group => group.TrangThai)
            .OrderBy(group => group.TenNhomNganh)
            .Select(group => new HomeIndustryGroup(group.MaNhomNganh, group.TenNhomNganh, group.MoTa))
            .ToListAsync(cancellationToken);

        var selectedGroup = groups.Find(group => group.Id == nhomNganh);
        var query = PublicResumes(selectedGroup?.Id);
        int resultCount = await query.CountAsync(cancellationToken);
        int pageCount = (int)Math.Ceiling(resultCount / (double)pageSize);
        int page = Math.Clamp(trang, 1, Math.Max(1, pageCount));
        var resumes = await query
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return View(new HomeIndexViewModel(groups, selectedGroup, resumes, page, pageCount));
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> PublicResume(int id)
    {
        var resume = await PublicResumes().SingleOrDefaultAsync(x => x.Id == id);
        if (resume is null)
        {
            return NotFound();
        }

        var sections = await VisibleResumes()
            .Where(x => x.MaHoSo == id && x.CongKhaiChiTiet)
            .AsSplitQuery()
            .Select(x => new PublicResumeSections
            {
                MucTieuNgheNghiep = x.MucTieuNgheNghiep,
                KinhNghiems = x.KinhNghiemLamViecs.OrderByDescending(e => e.TuNgay)
                    .Select(e => new ExperienceDetailViewModel
                    {
                        ChucDanh = e.ChucDanh,
                        TenCongTy = e.TenCongTy,
                        DiaDiem = e.DiaDiemLamViec,
                        TuNgay = e.TuNgay,
                        DenNgay = e.DenNgay,
                        MoTa = e.MoTaCongViec
                    }).ToList(),
                KyNangs = x.CoKyNangs.Where(s => s.MaKyNangNavigation.TrangThai)
                    .OrderBy(s => s.MaKyNangNavigation.TenKyNang)
                    .Select(s => new SkillDetailViewModel
                    {
                        TenKyNang = s.MaKyNangNavigation.TenKyNang,
                        MucDo = s.MucDo,
                        SoNamSuDung = s.SoNamSuDung
                    }).ToList(),
                BangCaps = x.CoBangCaps.Where(d => d.MaBangCapNavigation.TrangThai)
                    .OrderByDescending(d => d.NamTotNghiep)
                    .Select(d => new CredentialDetailViewModel
                    {
                        Ten = d.MaBangCapNavigation.TenBangCap,
                        NoiCap = d.TruongDaoTao,
                        ChuyenNganh = d.ChuyenNganh,
                        NamTotNghiep = d.NamTotNghiep
                    }).ToList(),
                ChungChis = x.DatChungChis.Where(c => c.MaChungChiNavigation.TrangThai)
                    .OrderByDescending(c => c.NgayCap)
                    .Select(c => new CredentialDetailViewModel
                    {
                        Ten = c.MaChungChiNavigation.TenChungChi,
                        NoiCap = c.NoiCap,
                        NgayCap = c.NgayCap,
                        NgayHetHan = c.NgayHetHan
                    }).ToList(),
                NganhNghes = x.MaNganhs.Where(n => n.TrangThai)
                    .OrderBy(n => n.TenNganh).Select(n => n.TenNganh).ToList()
            }).SingleOrDefaultAsync();

        return View("~/Views/HoSo/Details.cshtml", new HoSoDetailViewModel
        {
            MaHoSo = resume.Id,
            IsPublicView = true,
            ShowAdditionalSections = sections is not null,
            HoTen = resume.HoTen,
            AvatarUrl = resume.AvatarUrl,
            TieuDe = resume.TieuDe,
            GioiThieuBanThan = resume.GioiThieu,
            MucTieuNgheNghiep = sections?.MucTieuNgheNghiep,
            DiaDiemMongMuon = resume.DiaDiem,
            HinhThucLamViec = resume.HinhThuc,
            KinhNghiems = sections?.KinhNghiems ?? [],
            KyNangs = sections?.KyNangs ?? resume.KyNangs
                .Select(name => new SkillDetailViewModel { TenKyNang = name }).ToList(),
            BangCaps = sections?.BangCaps ?? [],
            ChungChis = sections?.ChungChis ?? [],
            NganhNghes = sections?.NganhNghes ?? []
        });
    }

    private IQueryable<WebTimViec.Models.Entities.HoSoTimViec> VisibleResumes()
    {
        return context.HoSoTimViecs.AsNoTracking()
            .Where(x => x.CongKhai && x.TrangThai && x.MaNguoiDungNavigation.TrangThai);
    }

    private IQueryable<PublicResumeViewModel> PublicResumes(int? groupId = null)
    {
        var resumes = VisibleResumes();
        if (groupId is int id)
        {
            resumes = resumes.Where(resume => resume.CongKhaiChiTiet &&
                resume.MaNganhs.Any(industry => industry.TrangThai &&
                    industry.MaNhomNganh == id && industry.MaNhomNganhNavigation.TrangThai));
        }

        return resumes
            .Select(x => new PublicResumeViewModel
            {
                Id = x.MaHoSo,
                HoTen = x.MaNguoiDungNavigation.HoTen,
                AvatarUrl = x.MaNguoiDungNavigation.AnhDaiDienSmall,
                TieuDe = x.TieuDe,
                DiaDiem = x.DiaDiemMongMuon,
                HinhThuc = x.HinhThucLamViec,
                GioiThieu = x.GioiThieuBanThan,
                TruongDaoTao = x.CoBangCaps
                    .Where(d => x.CongKhaiChiTiet && d.MaBangCapNavigation.TrangThai &&
                        d.TruongDaoTao != null && d.TruongDaoTao.Trim() != "")
                    .OrderByDescending(d => d.NamTotNghiep)
                    .ThenBy(d => d.MaBangCap)
                    .Select(d => d.TruongDaoTao)
                    .FirstOrDefault(),
                ChungChiTomTat = x.DatChungChis
                    .Where(c => x.CongKhaiChiTiet && c.MaChungChiNavigation.TrangThai)
                    .OrderByDescending(c => c.NgayCap)
                    .ThenBy(c => c.MaChungChi)
                    .Select(c => c.MaChungChiNavigation.TenChungChi)
                    .Take(2)
                    .ToList(),
                KyNangs = x.CoKyNangs
                    .Where(skill => skill.MaKyNangNavigation.TrangThai)
                    .OrderBy(skill => skill.MaKyNangNavigation.TenKyNang)
                    .Select(skill => skill.MaKyNangNavigation.TenKyNang)
                    .ToList()
            });
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
