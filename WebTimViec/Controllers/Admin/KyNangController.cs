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
public class KyNangController(AppDbContext context) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? tuKhoa, bool? trangThai, bool ketQua, CancellationToken cancellationToken)
    {
        string? keyword = tuKhoa?.Trim();
        var query = context.KyNangs.AsNoTracking();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(skill => skill.TenKyNang.Contains(keyword));
        }

        if (trangThai.HasValue)
        {
            query = query.Where(skill => skill.TrangThai == trangThai.Value);
        }

        var skills = await query
            .OrderBy(x => x.TenKyNang)
            .Select(x => new KyNangListItem(
                x.MaKyNang, x.TenKyNang, x.LoaiKyNang, x.MoTa, x.CoKyNangs.Count, x.TrangThai))
            .ToListAsync(cancellationToken);

        ViewData["TuKhoa"] = keyword;
        ViewData["TrangThai"] = trangThai;
        return ketQua ? PartialView("_SkillRows", skills) : View(skills);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new KyNangAdminViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KyNangAdminViewModel model)
    {
        if (ModelState.IsValid && await context.KyNangs.AnyAsync(x => x.TenKyNang == model.TenKyNang.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenKyNang), "Tên kỹ năng đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        context.KyNangs.Add(new KyNang
        {
            TenKyNang = model.TenKyNang.Trim(),
            LoaiKyNang = Clean(model.LoaiKyNang),
            MoTa = Clean(model.MoTa),
            TrangThai = model.TrangThai,
            NgayTao = DateTime.Now
        });

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã thêm kỹ năng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var skill = await context.KyNangs.FindAsync(id);

        if (skill is null)
        {
            return NotFound();
        }

        return View(ToViewModel(skill));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(KyNangAdminViewModel model)
    {
        var skill = await context.KyNangs.FindAsync(model.MaKyNang);

        if (skill is null)
        {
            return NotFound();
        }

        if (await context.KyNangs.AnyAsync(x => x.MaKyNang != model.MaKyNang && x.TenKyNang == model.TenKyNang.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenKyNang), "Tên kỹ năng đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        skill.TenKyNang = model.TenKyNang.Trim();
        skill.LoaiKyNang = Clean(model.LoaiKyNang);
        skill.MoTa = Clean(model.MoTa);
        skill.TrangThai = model.TrangThai;

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật kỹ năng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var skill = await context.KyNangs.FindAsync(id);

        if (skill is null)
        {
            return NotFound();
        }

        skill.TrangThai = !skill.TrangThai;
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = skill.TrangThai ? "Đã bật kỹ năng." : "Đã ẩn kỹ năng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var skill = await context.KyNangs
            .Include(x => x.CoKyNangs)
            .FirstOrDefaultAsync(x => x.MaKyNang == id);

        if (skill is null)
        {
            return NotFound();
        }

        if (skill.CoKyNangs.Count > 0)
        {
            TempData["ErrorMessage"] = "Không thể xóa kỹ năng đang được sử dụng trong hồ sơ.";
            return RedirectToAction(nameof(Index));
        }

        context.KyNangs.Remove(skill);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã xóa kỹ năng.";
        return RedirectToAction(nameof(Index));
    }

    private static KyNangAdminViewModel ToViewModel(KyNang skill) => new()
    {
        MaKyNang = skill.MaKyNang,
        TenKyNang = skill.TenKyNang,
        LoaiKyNang = skill.LoaiKyNang,
        MoTa = skill.MoTa,
        TrangThai = skill.TrangThai
    };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
