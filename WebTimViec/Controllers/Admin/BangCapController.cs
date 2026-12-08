using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebTimViec.Data;
using WebTimViec.Models.Admin;
using WebTimViec.Models.Entities;

namespace WebTimViec.Controllers.Admin;

[Area("Admin")]
[Authorize(Roles = "QuanTri")]
[Route("Admin/[controller]/[action]")]
public class BangCapController(AppDbContext context) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? tuKhoa, bool? trangThai, bool ketQua, CancellationToken cancellationToken)
    {
        string? keyword = tuKhoa?.Trim();
        var query = context.BangCaps.AsNoTracking();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(degree => degree.TenBangCap.Contains(keyword));
        }

        if (trangThai.HasValue)
        {
            query = query.Where(degree => degree.TrangThai == trangThai.Value);
        }

        var degrees = await query
            .OrderBy(x => x.TenBangCap)
            .Select(x => new BangCapListItem(
                x.MaBangCap, x.TenBangCap, x.CapDo, x.MoTa, x.CoBangCaps.Count, x.TrangThai))
            .ToListAsync(cancellationToken);

        ViewData["TuKhoa"] = keyword;
        ViewData["TrangThai"] = trangThai;
        return ketQua ? PartialView("_DegreeRows", degrees) : View(degrees);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new BangCapAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BangCapAdminViewModel model)
    {
        if (ModelState.IsValid && await context.BangCaps.AnyAsync(x => x.TenBangCap == model.TenBangCap.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenBangCap), "Tên bằng cấp đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        context.BangCaps.Add(new BangCap
        {
            TenBangCap = model.TenBangCap.Trim(),
            CapDo = Clean(model.CapDo),
            MoTa = Clean(model.MoTa),
            TrangThai = model.TrangThai
        });

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã thêm bằng cấp.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var degree = await context.BangCaps.FindAsync(id);

        if (degree is null)
        {
            return NotFound();
        }

        return View(ToViewModel(degree));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BangCapAdminViewModel model)
    {
        var degree = await context.BangCaps.FindAsync(model.MaBangCap);

        if (degree is null)
        {
            return NotFound();
        }

        if (await context.BangCaps.AnyAsync(x => x.MaBangCap != model.MaBangCap && x.TenBangCap == model.TenBangCap.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenBangCap), "Tên bằng cấp đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        degree.TenBangCap = model.TenBangCap.Trim();
        degree.CapDo = Clean(model.CapDo);
        degree.MoTa = Clean(model.MoTa);
        degree.TrangThai = model.TrangThai;

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật bằng cấp.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var degree = await context.BangCaps.FindAsync(id);

        if (degree is null)
        {
            return NotFound();
        }

        degree.TrangThai = !degree.TrangThai;
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = degree.TrangThai ? "Đã bật bằng cấp." : "Đã ẩn bằng cấp.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var degree = await context.BangCaps
            .Include(x => x.CoBangCaps)
            .FirstOrDefaultAsync(x => x.MaBangCap == id);

        if (degree is null)
        {
            return NotFound();
        }

        if (degree.CoBangCaps.Count > 0)
        {
            TempData["ErrorMessage"] = "Không thể xóa bằng cấp đang được sử dụng trong hồ sơ.";
            return RedirectToAction(nameof(Index));
        }

        context.BangCaps.Remove(degree);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã xóa bằng cấp.";
        return RedirectToAction(nameof(Index));
    }

    private static BangCapAdminViewModel ToViewModel(BangCap degree) => new()
    {
        MaBangCap = degree.MaBangCap,
        TenBangCap = degree.TenBangCap,
        CapDo = degree.CapDo,
        MoTa = degree.MoTa,
        TrangThai = degree.TrangThai
    };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
