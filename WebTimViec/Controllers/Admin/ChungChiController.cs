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
public class ChungChiController(AppDbContext context) : Controller
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? tuKhoa, bool? trangThai, bool ketQua, CancellationToken cancellationToken)
    {
        string? keyword = tuKhoa?.Trim();
        var query = context.ChungChis.AsNoTracking();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(certificate => certificate.TenChungChi.Contains(keyword));
        }

        if (trangThai.HasValue)
        {
            query = query.Where(certificate => certificate.TrangThai == trangThai.Value);
        }

        var certificates = await query
            .OrderBy(x => x.TenChungChi)
            .Select(x => new ChungChiListItem(
                x.MaChungChi, x.TenChungChi, x.LoaiChungChi, x.MoTa, x.DatChungChis.Count, x.TrangThai))
            .ToListAsync(cancellationToken);

        ViewData["TuKhoa"] = keyword;
        ViewData["TrangThai"] = trangThai;
        return ketQua ? PartialView("_CertificateRows", certificates) : View(certificates);
    }

    [HttpGet]
    public IActionResult Create() => View(new ChungChiAdminViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ChungChiAdminViewModel model)
    {
        if (ModelState.IsValid && await context.ChungChis.AnyAsync(x => x.TenChungChi == model.TenChungChi.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenChungChi), "Tên chứng chỉ đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        context.ChungChis.Add(new ChungChi
        {
            TenChungChi = model.TenChungChi.Trim(),
            LoaiChungChi = Clean(model.LoaiChungChi),
            MoTa = Clean(model.MoTa),
            TrangThai = model.TrangThai,
            NgayTao = DateTime.Now
        });

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã thêm chứng chỉ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var certificate = await context.ChungChis.FindAsync(id);

        if (certificate is null)
        {
            return NotFound();
        }

        return View(ToViewModel(certificate));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ChungChiAdminViewModel model)
    {
        var certificate = await context.ChungChis.FindAsync(model.MaChungChi);

        if (certificate is null)
        {
            return NotFound();
        }

        if (await context.ChungChis.AnyAsync(x => x.MaChungChi != model.MaChungChi && x.TenChungChi == model.TenChungChi.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenChungChi), "Tên chứng chỉ đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        certificate.TenChungChi = model.TenChungChi.Trim();
        certificate.LoaiChungChi = Clean(model.LoaiChungChi);
        certificate.MoTa = Clean(model.MoTa);
        certificate.TrangThai = model.TrangThai;

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật chứng chỉ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var certificate = await context.ChungChis.FindAsync(id);

        if (certificate is null)
        {
            return NotFound();
        }

        certificate.TrangThai = !certificate.TrangThai;
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = certificate.TrangThai ? "Đã bật chứng chỉ." : "Đã ẩn chứng chỉ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var certificate = await context.ChungChis
            .Include(x => x.DatChungChis)
            .FirstOrDefaultAsync(x => x.MaChungChi == id);

        if (certificate is null)
        {
            return NotFound();
        }

        if (certificate.DatChungChis.Count > 0)
        {
            TempData["ErrorMessage"] = "Không thể xóa chứng chỉ đang được sử dụng trong hồ sơ.";
            return RedirectToAction(nameof(Index));
        }

        context.ChungChis.Remove(certificate);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã xóa chứng chỉ.";
        return RedirectToAction(nameof(Index));
    }

    private static ChungChiAdminViewModel ToViewModel(ChungChi certificate) => new()
    {
        MaChungChi = certificate.MaChungChi,
        TenChungChi = certificate.TenChungChi,
        LoaiChungChi = certificate.LoaiChungChi,
        MoTa = certificate.MoTa,
        TrangThai = certificate.TrangThai
    };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
