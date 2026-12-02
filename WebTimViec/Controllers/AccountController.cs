using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using WebTimViec.Data;
using WebTimViec.Models.Account;
using WebTimViec.Models.Entities;
using WebTimViec.Services;

namespace WebTimViec.Controllers;

public class AccountController(AppDbContext context, IWebHostEnvironment environment) : Controller
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> EditProfile()
    {
        var user = await FindProfileUserAsync();
        if (user is null)
        {
            return Challenge();
        }

        return View(new PersonalProfileViewModel
        {
            HoTen = user.HoTen,
            Sdt = user.Sdt,
            NgaySinh = user.NgaySinh?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            AvatarUrl = user.AnhDaiDienSmall,
            GioiTinh = user.GioiTinh,
            TenDangNhap = user.TenDangNhap,
            Email = user.Email
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> EditProfile(PersonalProfileViewModel model)
    {
        var user = await FindProfileUserAsync();
        if (user is null)
        {
            return Challenge();
        }

        DateOnly? birthDate = null;
        if (!string.IsNullOrWhiteSpace(model.NgaySinh))
        {
            if (!DateOnly.TryParseExact(model.NgaySinh.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var parsedDate))
            {
                ModelState.AddModelError(nameof(model.NgaySinh), "Nhập ngày sinh theo định dạng dd/MM/yyyy.");
            }
            else if (parsedDate > DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(nameof(model.NgaySinh), "Ngày sinh không được ở tương lai.");
            }
            else
            {
                birthDate = parsedDate;
            }
        }

        string? extension = null;
        if (model.Avatar is { } avatar)
        {
            extension = await GetAvatarExtensionAsync(avatar);
            if (extension is null)
            {
                ModelState.AddModelError(nameof(model.Avatar), "Chọn ảnh PNG, JPEG hoặc WebP tối đa 2 MB.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.TenDangNhap = user.TenDangNhap;
            model.Email = user.Email;
            model.AvatarUrl = user.AnhDaiDienSmall;
            return View(model);
        }

        string? savedPath = null;
        if (model.Avatar is { } upload && extension is not null)
        {
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var directory = Path.Combine(environment.WebRootPath, "uploads", "avatars");
            Directory.CreateDirectory(directory);
            savedPath = Path.Combine(directory, fileName);
            await using var output = System.IO.File.Create(savedPath);
            await upload.CopyToAsync(output);
            user.AnhDaiDienSmall = $"/uploads/avatars/{fileName}";
        }

        user.HoTen = model.HoTen.Trim();
        user.Sdt = model.Sdt?.Trim();
        user.NgaySinh = birthDate;
        user.GioiTinh = model.GioiTinh;
        try
        {
            await context.SaveChangesAsync();
        }
        catch
        {
            if (savedPath is not null)
            {
                System.IO.File.Delete(savedPath);
            }

            throw;
        }

        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var session = await HttpContext.AuthenticateAsync(scheme);
        if (session.Principal?.Identity is ClaimsIdentity identity &&
            (identity.Name != user.HoTen || savedPath is not null))
        {
            var principal = session.Principal.Clone();
            var updatedIdentity = (ClaimsIdentity)principal.Identity!;
            var nameClaim = updatedIdentity.FindFirst(updatedIdentity.NameClaimType);
            if (nameClaim is not null)
            {
                updatedIdentity.RemoveClaim(nameClaim);
            }

            updatedIdentity.AddClaim(new Claim(updatedIdentity.NameClaimType, user.HoTen));
            var avatarClaim = updatedIdentity.FindFirst("ProfileAvatar");
            if (avatarClaim is not null)
            {
                updatedIdentity.RemoveClaim(avatarClaim);
            }

            if (!string.IsNullOrEmpty(user.AnhDaiDienSmall))
            {
                updatedIdentity.AddClaim(new Claim("ProfileAvatar", user.AnhDaiDienSmall));
            }

            await HttpContext.SignInAsync(scheme, principal, session.Properties);
        }

        TempData["ProfileSuccess"] = "Đã lưu thông tin cá nhân.";
        return RedirectToAction(nameof(EditProfile));
    }

    private static async Task<string?> GetAvatarExtensionAsync(IFormFile file)
    {
        if (file.Length < 8 || file.Length > 2 * 1024 * 1024)
        {
            return null;
        }

        await using var stream = file.OpenReadStream();
        byte[] header = new byte[(int)Math.Min(file.Length, 16)];
        await stream.ReadExactlyAsync(header);
        if (header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
        {
            return ".png";
        }

        if (header[0] == 255 && header[1] == 216 && header[2] == 255)
        {
            return ".jpg";
        }

        if (header.Length == 16 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            header.AsSpan(8, 7).SequenceEqual("WEBPVP8"u8) &&
            header[15] is (byte)' ' or (byte)'L' or (byte)'X')
        {
            return ".webp";
        }

        return null;
    }

    private Task<NguoiDung?> FindProfileUserAsync()
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId)
            ? context.NguoiDungs.FirstOrDefaultAsync(user => user.MaNguoiDung == userId && user.TrangThai)
            : Task.FromResult<NguoiDung?>(null);
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string identifier = model.Identifier.Trim();
        NguoiDung? user = await context.NguoiDungs
            .Include(x => x.MaVaiTroNavigation)
            .FirstOrDefaultAsync(x => x.TenDangNhap == identifier || x.Email == identifier);

        if (user is null || !user.TrangThai || !PasswordService.Verify(model.MatKhau, user.MatKhau))
        {
            ModelState.AddModelError(string.Empty, "Thông tin đăng nhập không chính xác hoặc tài khoản đã bị khóa.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
            new(ClaimTypes.Name, user.HoTen),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.MaVaiTroNavigation.TenVaiTro)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        if (!string.IsNullOrEmpty(user.AnhDaiDienSmall))
        {
            identity.AddClaim(new Claim("ProfileAvatar", user.AnhDaiDienSmall));
        }

        var principal = new ClaimsPrincipal(identity);
        var properties = new AuthenticationProperties
        {
            IsPersistent = model.GhiNhoDangNhap,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(model.GhiNhoDangNhap ? 24 * 30 : 8)
        };

        user.LanDangNhapCuoi = DateTime.Now;
        await context.SaveChangesAsync();
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

        if (user.MaVaiTroNavigation.TenVaiTro == "QuanTri")
        {
            return Redirect("/Admin/Dashboard/Index");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string username = model.TenDangNhap.Trim();
        string email = model.Email.Trim();

        if (await context.NguoiDungs.AnyAsync(x => x.TenDangNhap == username))
        {
            ModelState.AddModelError(nameof(model.TenDangNhap), "Tên đăng nhập đã tồn tại.");
        }

        if (await context.NguoiDungs.AnyAsync(x => x.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng.");
        }

        VaiTro? role = await context.VaiTros.FirstOrDefaultAsync(x => x.TenVaiTro == "NguoiTimViec");
        if (role is null)
        {
            ModelState.AddModelError(string.Empty, "Chưa có vai trò Người tìm việc trong cơ sở dữ liệu.");
        }

        if (!ModelState.IsValid || role is null)
        {
            return View(model);
        }

        context.NguoiDungs.Add(new NguoiDung
        {
            MaVaiTro = role.MaVaiTro,
            TenDangNhap = username,
            MatKhau = PasswordService.Hash(model.MatKhau),
            HoTen = model.HoTen.Trim(),
            Email = email,
            NgayDangKy = DateTime.Now,
            TrangThai = true
        });

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Đăng ký tài khoản thành công. Bạn có thể đăng nhập ngay.";
        return RedirectToAction(nameof(Login));
    }
}
