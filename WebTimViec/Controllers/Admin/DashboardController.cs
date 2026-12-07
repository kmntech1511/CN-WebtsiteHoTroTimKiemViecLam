using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class DashboardController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new DashboardViewModel
        {
            TongNguoiTimViec = await context.NguoiDungs.CountAsync(
                user => user.MaVaiTroNavigation.TenVaiTro == "NguoiTimViec", cancellationToken),
            TongHoSo = await context.HoSoTimViecs.CountAsync(cancellationToken),
            HoSoCongKhai = await context.HoSoTimViecs.CountAsync(
                resume => resume.CongKhai && resume.TrangThai && resume.MaNguoiDungNavigation.TrangThai,
                cancellationToken),
            TongNhomNganh = await context.NhomNganhs.CountAsync(cancellationToken),
            TongNganhNghe = await context.NganhNghes.CountAsync(cancellationToken)
        };

        return View(model);
    }
}
