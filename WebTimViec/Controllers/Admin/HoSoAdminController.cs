using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class HoSoAdminController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? tuKhoa, bool? trangThai)
    {
        var query = context.NguoiDungs
            .Include(x => x.MaVaiTroNavigation)
            .Include(x => x.HoSoTimViecs)
            .Where(x => x.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            string keyword = tuKhoa.Trim();
            query = query.Where(x => x.HoTen.Contains(keyword)
                || x.TenDangNhap.Contains(keyword)
                || x.Email.Contains(keyword));
        }

        if (trangThai.HasValue)
        {
            query = query.Where(x => x.TrangThai == trangThai.Value);
        }

        var users = await query
            .OrderByDescending(x => x.NgayDangKy)
            .Select(x => new NguoiTimViecItemViewModel
            {
                MaNguoiDung = x.MaNguoiDung,
                TenDangNhap = x.TenDangNhap,
                HoTen = x.HoTen,
                Email = x.Email,
                Sdt = x.Sdt,
                NgayDangKy = x.NgayDangKy,
                LanDangNhapCuoi = x.LanDangNhapCuoi,
                TrangThai = x.TrangThai,
                SoLuongHoSo = x.HoSoTimViecs.Count
            })
            .ToListAsync();

        return View(new NguoiTimViecAdminViewModel
        {
            TuKhoa = tuKhoa,
            TrangThai = trangThai,
            NguoiDung = users
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, string? tuKhoa, bool? trangThai)
    {
        var user = await context.NguoiDungs
            .Include(x => x.MaVaiTroNavigation)
            .FirstOrDefaultAsync(x => x.MaNguoiDung == id && x.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec");

        if (user is null)
        {
            return NotFound();
        }

        user.TrangThai = !user.TrangThai;
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = user.TrangThai ? "Đã mở khóa tài khoản." : "Đã khóa tài khoản.";

        return RedirectToAction(nameof(Index), new { tuKhoa, trangThai });
    }
}
