using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class ThongKeController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var jobSeekerQuery = context.NguoiDungs
            .Where(x => x.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec");

        var groupStatistics = await context.NhomNganhs
            .Select(group => new ThongKeNhomNganhItemViewModel
            {
                TenNhomNganh = group.TenNhomNganh,
                SoLuongHoSo = group.NganhNghes
                    .SelectMany(industry => industry.MaHoSos)
                    .Select(resume => resume.MaHoSo)
                    .Distinct()
                    .Count()
            })
            .OrderByDescending(x => x.SoLuongHoSo)
            .ThenBy(x => x.TenNhomNganh)
            .ToListAsync();

        var model = new ThongKeAdminViewModel
        {
            TongNguoiTimViec = await jobSeekerQuery.CountAsync(),
            NguoiDangHoatDong = await jobSeekerQuery.CountAsync(x => x.TrangThai),
            NguoiDaKhoa = await jobSeekerQuery.CountAsync(x => !x.TrangThai),
            TongHoSo = await context.HoSoTimViecs.CountAsync(),
            HoSoDangHienThi = await context.HoSoTimViecs.CountAsync(x => x.TrangThai),
            TongNhomNganh = await context.NhomNganhs.CountAsync(),
            TongNganhNghe = await context.NganhNghes.CountAsync(),
            TongKyNang = await context.KyNangs.CountAsync(),
            TongBangCap = await context.BangCaps.CountAsync(),
            TongChungChi = await context.ChungChis.CountAsync(),
            HoSoTheoNhomNganh = groupStatistics
        };

        return View(model);
    }
}
