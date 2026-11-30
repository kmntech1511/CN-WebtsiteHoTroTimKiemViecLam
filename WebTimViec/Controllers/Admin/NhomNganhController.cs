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
public class NhomNganhController(AppDbContext context) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var groups = await context.NhomNganhs
            .Include(x => x.NganhNghes)
            .OrderBy(x => x.ThuTuHienThi)
            .ThenBy(x => x.TenNhomNganh)
            .ToListAsync();

        return View(groups);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new NhomNganhAdminViewModel
        {
            ThuTuHienThi = 1,
            TrangThai = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NhomNganhAdminViewModel model)
    {
        if (await context.NhomNganhs.AnyAsync(x => x.TenNhomNganh == model.TenNhomNganh.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenNhomNganh), "Tên nhóm ngành đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        context.NhomNganhs.Add(new NhomNganh
        {
            TenNhomNganh = model.TenNhomNganh.Trim(),
            MoTa = string.IsNullOrWhiteSpace(model.MoTa) ? null : model.MoTa.Trim(),
            HinhAnhSmall = string.IsNullOrWhiteSpace(model.HinhAnhSmall) ? null : model.HinhAnhSmall.Trim(),
            HinhAnhMedium = string.IsNullOrWhiteSpace(model.HinhAnhMedium) ? null : model.HinhAnhMedium.Trim(),
            HinhAnhLarge = string.IsNullOrWhiteSpace(model.HinhAnhLarge) ? null : model.HinhAnhLarge.Trim(),
            ThuTuHienThi = model.ThuTuHienThi,
            TrangThai = model.TrangThai,
            NgayTao = DateTime.Now
        });

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã thêm nhóm ngành.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var group = await context.NhomNganhs.FindAsync(id);

        if (group is null)
        {
            return NotFound();
        }

        return View(new NhomNganhAdminViewModel
        {
            MaNhomNganh = group.MaNhomNganh,
            TenNhomNganh = group.TenNhomNganh,
            MoTa = group.MoTa,
            HinhAnhSmall = group.HinhAnhSmall,
            HinhAnhMedium = group.HinhAnhMedium,
            HinhAnhLarge = group.HinhAnhLarge,
            ThuTuHienThi = group.ThuTuHienThi,
            TrangThai = group.TrangThai
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(NhomNganhAdminViewModel model)
    {
        var group = await context.NhomNganhs.FindAsync(model.MaNhomNganh);

        if (group is null)
        {
            return NotFound();
        }

        if (await context.NhomNganhs.AnyAsync(x => x.MaNhomNganh != model.MaNhomNganh && x.TenNhomNganh == model.TenNhomNganh.Trim()))
        {
            ModelState.AddModelError(nameof(model.TenNhomNganh), "Tên nhóm ngành đã tồn tại.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        group.TenNhomNganh = model.TenNhomNganh.Trim();
        group.MoTa = string.IsNullOrWhiteSpace(model.MoTa) ? null : model.MoTa.Trim();
        group.HinhAnhSmall = string.IsNullOrWhiteSpace(model.HinhAnhSmall) ? null : model.HinhAnhSmall.Trim();
        group.HinhAnhMedium = string.IsNullOrWhiteSpace(model.HinhAnhMedium) ? null : model.HinhAnhMedium.Trim();
        group.HinhAnhLarge = string.IsNullOrWhiteSpace(model.HinhAnhLarge) ? null : model.HinhAnhLarge.Trim();
        group.ThuTuHienThi = model.ThuTuHienThi;
        group.TrangThai = model.TrangThai;

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đã cập nhật nhóm ngành.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var group = await context.NhomNganhs.FindAsync(id);

        if (group is null)
        {
            return NotFound();
        }

        group.TrangThai = !group.TrangThai;
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = group.TrangThai
            ? "Đã bật nhóm ngành."
            : "Đã ẩn nhóm ngành.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var group = await context.NhomNganhs
            .Include(x => x.NganhNghes)
            .FirstOrDefaultAsync(x => x.MaNhomNganh == id);

        if (group is null)
        {
            return NotFound();
        }

        if (group.NganhNghes.Count > 0)
        {
            TempData["ErrorMessage"] = "Không thể xóa nhóm ngành đang có ngành nghề. Bạn hãy xóa hoặc chuyển các ngành nghề trước.";
            return RedirectToAction(nameof(Index));
        }

        context.NhomNganhs.Remove(group);
        await context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa nhóm ngành.";
        return RedirectToAction(nameof(Index));
    }
}
