using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;
using SixOsSoft.Models;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace SixOsSoft.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==================== ĐĂNG NHẬP / ĐĂNG XUẤT ====================
        [AllowAnonymous]
        [HttpGet("dang-nhap")]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true && User.IsInRole("Admin"))
            {
                return Redirect(!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/admin");
            }
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [AllowAnonymous]
        [HttpPost("dang-nhap")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(string tenDangNhap, string matKhau, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.TenDangNhap = tenDangNhap;

            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View();
            }

            var account = await _context.TaiKhoanAdmins
                .FirstOrDefaultAsync(x => x.TenDangNhap == tenDangNhap.Trim() && x.DangHoatDong);

            if (account == null)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return View();
            }

            var hasher = new PasswordHasher<TaiKhoanAdmin>();
            var verifyResult = PasswordVerificationResult.Failed;
            try
            {
                verifyResult = hasher.VerifyHashedPassword(account, account.MatKhauHash, matKhau);
            }
            catch (FormatException)
            {
                verifyResult = PasswordVerificationResult.Failed;
            }

            // Hỗ trợ trường hợp sửa trực tiếp mật khẩu dạng text trong SQL Server (SSMS)
            if (verifyResult == PasswordVerificationResult.Failed && account.MatKhauHash == matKhau)
            {
                verifyResult = PasswordVerificationResult.SuccessRehashNeeded;
            }

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return View();
            }

            if (verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                account.MatKhauHash = hasher.HashPassword(account, matKhau);
                await _context.SaveChangesAsync();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
                new Claim(ClaimTypes.Name, account.TenDangNhap),
                new Claim("HoTen", account.HoTen),
                new Claim(ClaimTypes.Role, account.VaiTro)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = true });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet("tai-khoan")]
        public async Task<IActionResult> TaiKhoan()
        {
            var list = await _context.TaiKhoanAdmins.OrderBy(x => x.Id).ToListAsync();
            return View(list);
        }

        [HttpPost("tai-khoan/trang-thai/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleTaiKhoan(int id)
        {
            var item = await _context.TaiKhoanAdmins.FindAsync(id);
            if (item != null)
            {
                if (item.TenDangNhap == User.Identity?.Name)
                {
                    TempData["AdminMessage"] = "Không thể tự khóa tài khoản đang đăng nhập.";
                }
                else
                {
                    item.DangHoatDong = !item.DangHoatDong;
                    await _context.SaveChangesAsync();
                    TempData["AdminMessage"] = "Đã cập nhật trạng thái tài khoản.";
                }
            }
            return RedirectToAction(nameof(TaiKhoan));
        }

        [HttpPost("tai-khoan/xoa/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTaiKhoan(int id)
        {
            var item = await _context.TaiKhoanAdmins.FindAsync(id);
            if (item != null)
            {
                if (item.TenDangNhap == User.Identity?.Name)
                {
                    TempData["AdminMessage"] = "Không thể xóa tài khoản đang đăng nhập.";
                }
                else
                {
                    _context.TaiKhoanAdmins.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["AdminMessage"] = "Đã xóa tài khoản.";
                }
            }
            return RedirectToAction(nameof(TaiKhoan));
        }

        [AllowAnonymous]
        [HttpPost("dang-xuat")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }

        [HttpGet("doi-mat-khau")]
        public IActionResult DoiMatKhau()
        {
            return View();
        }

        [HttpPost("doi-mat-khau")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            if (string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới.";
                return View();
            }
            if (matKhauMoi != xacNhanMatKhau)
            {
                ViewBag.Error = "Mật khẩu mới và xác nhận mật khẩu không khớp.";
                return View();
            }
            if (matKhauMoi.Length < 4)
            {
                ViewBag.Error = "Mật khẩu mới phải có ít nhất 4 ký tự.";
                return View();
            }

            var username = User.Identity?.Name;
            var account = await _context.TaiKhoanAdmins.FirstOrDefaultAsync(x => x.TenDangNhap == username);
            if (account == null) return RedirectToAction(nameof(DangNhap));

            var hasher = new PasswordHasher<TaiKhoanAdmin>();
            if (hasher.VerifyHashedPassword(account, account.MatKhauHash, matKhauCu) == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Mật khẩu hiện tại không chính xác.";
                return View();
            }

            account.MatKhauHash = hasher.HashPassword(account, matKhauMoi);
            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã đổi mật khẩu thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            ViewBag.CountBacSi = await _context.BacSis.CountAsync();
            ViewBag.CountChuyenKhoa = await _context.ChuyenKhoas.CountAsync();
            ViewBag.CountDichVu = await _context.DichVus.CountAsync();
            ViewBag.CountTinTuc = await _context.TinTucs.CountAsync();
            ViewBag.CountLienHeChuaXuLy = await _context.LienHes.CountAsync(x => !x.DaXuLy);
            ViewBag.CountBanTin = await _context.DangKyBanTins.CountAsync();
            ViewBag.RecentLienHe = await _context.LienHes
                .OrderByDescending(x => x.NgayGui)
                .Take(5)
                .ToListAsync();
            return View();
        }

        // ==================== TRANG CHỦ ====================
        [HttpGet("trang-chu")]
        public async Task<IActionResult> TrangChu()
        {
            var model = await _context.TrangChus.OrderBy(x => x.Id).FirstOrDefaultAsync() ?? new TrangChu();
            return View(model);
        }

        [HttpPost("trang-chu")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTrangChu(TrangChu model)
        {
            if (!ModelState.IsValid) return View("TrangChu", model);

            model.NgayCapNhat = DateTime.Now;
            if (model.Id == 0)
                _context.TrangChus.Add(model);
            else
                _context.TrangChus.Update(model);

            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã cập nhật nội dung Trang chủ.";
            return RedirectToAction(nameof(TrangChu));
        }

        // ==================== GIỚI THIỆU ====================
        [HttpGet("gioi-thieu")]
        public async Task<IActionResult> GioiThieu()
        {
            var model = await _context.GioiThieus.OrderBy(x => x.Id).FirstOrDefaultAsync() ?? new GioiThieu();
            return View(model);
        }

        [HttpPost("gioi-thieu")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveGioiThieu(GioiThieu model)
        {
            if (!ModelState.IsValid) return View("GioiThieu", model);

            model.NgayCapNhat = DateTime.Now;
            if (model.Id == 0)
                _context.GioiThieus.Add(model);
            else
                _context.GioiThieus.Update(model);

            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã cập nhật nội dung trang Giới thiệu.";
            return RedirectToAction(nameof(GioiThieu));
        }

        // ==================== BÁC SĨ ====================
        [HttpGet("bac-si")]
        public async Task<IActionResult> BacSi()
        {
            var list = await _context.BacSis.OrderBy(x => x.ThuTu).ThenBy(x => x.Id).ToListAsync();
            return View(list);
        }

        [HttpGet("bac-si/tao-moi")]
        public IActionResult CreateBacSi() => View("EditBacSi", new BacSi());

        [HttpGet("bac-si/sua/{id:int}")]
        public async Task<IActionResult> EditBacSi(int id)
        {
            var item = await _context.BacSis.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost("bac-si/luu")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveBacSi(BacSi model)
        {
            if (!ModelState.IsValid) return View("EditBacSi", model);

            if (string.IsNullOrWhiteSpace(model.HinhAnh))
                model.HinhAnh = "/images/doctor/doctor-default.png";

            if (model.Id == 0)
                _context.BacSis.Add(model);
            else
                _context.BacSis.Update(model);

            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã lưu thông tin bác sĩ thành công.";
            return RedirectToAction(nameof(BacSi));
        }

        [HttpPost("bac-si/xoa/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBacSi(int id)
        {
            var item = await _context.BacSis.FindAsync(id);
            if (item != null)
            {
                _context.BacSis.Remove(item);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã xóa bác sĩ.";
            }
            return RedirectToAction(nameof(BacSi));
        }

        // ==================== CHUYÊN KHOA ====================
        [HttpGet("chuyen-khoa")]
        public async Task<IActionResult> ChuyenKhoa()
        {
            var list = await _context.ChuyenKhoas.OrderBy(x => x.ThuTu).ThenBy(x => x.Id).ToListAsync();
            return View(list);
        }

        [HttpGet("chuyen-khoa/tao-moi")]
        public IActionResult CreateChuyenKhoa() => View("EditChuyenKhoa", new ChuyenKhoa());

        [HttpGet("chuyen-khoa/sua/{id:int}")]
        public async Task<IActionResult> EditChuyenKhoa(int id)
        {
            var item = await _context.ChuyenKhoas.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost("chuyen-khoa/luu")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveChuyenKhoa(ChuyenKhoa model)
        {
            if (!ModelState.IsValid) return View("EditChuyenKhoa", model);

            if (string.IsNullOrWhiteSpace(model.HinhAnh))
                model.HinhAnh = "/images/icon/icon-khoa-noi-tong-quat.png";

            if (model.Id == 0)
                _context.ChuyenKhoas.Add(model);
            else
                _context.ChuyenKhoas.Update(model);

            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã lưu chuyên khoa thành công.";
            return RedirectToAction(nameof(ChuyenKhoa));
        }

        [HttpPost("chuyen-khoa/xoa/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteChuyenKhoa(int id)
        {
            var item = await _context.ChuyenKhoas.FindAsync(id);
            if (item != null)
            {
                _context.ChuyenKhoas.Remove(item);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã xóa chuyên khoa.";
            }
            return RedirectToAction(nameof(ChuyenKhoa));
        }

        // ==================== DỊCH VỤ ====================
        [HttpGet("dich-vu")]
        public async Task<IActionResult> DichVu()
        {
            var list = await _context.DichVus.OrderBy(x => x.ThuTu).ThenBy(x => x.Id).ToListAsync();
            return View(list);
        }

        [HttpGet("dich-vu/tao-moi")]
        public IActionResult CreateDichVu() => View("EditDichVu", new DichVu());

        [HttpGet("dich-vu/sua/{id:int}")]
        public async Task<IActionResult> EditDichVu(int id)
        {
            var item = await _context.DichVus.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost("dich-vu/luu")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDichVu(DichVu model)
        {
            if (!ModelState.IsValid) return View("EditDichVu", model);

            if (string.IsNullOrWhiteSpace(model.HinhAnh))
                model.HinhAnh = "/images/banner/kham-benh-cac-chuyen-khoa.png";
            if (string.IsNullOrWhiteSpace(model.IconAnh))
                model.IconAnh = "/images/icon/icon-ong-nghe.png";

            if (model.Id == 0)
                _context.DichVus.Add(model);
            else
                _context.DichVus.Update(model);

            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã lưu dịch vụ thành công.";
            return RedirectToAction(nameof(DichVu));
        }

        [HttpPost("dich-vu/xoa/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDichVu(int id)
        {
            var item = await _context.DichVus.FindAsync(id);
            if (item != null)
            {
                _context.DichVus.Remove(item);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã xóa dịch vụ.";
            }
            return RedirectToAction(nameof(DichVu));
        }

        // ==================== TIN TỨC ====================
        [HttpGet("tin-tuc")]
        public async Task<IActionResult> TinTuc()
        {
            var list = await _context.TinTucs.OrderByDescending(x => x.NgayDang).ToListAsync();
            return View(list);
        }

        [HttpGet("tin-tuc/tao-moi")]
        public IActionResult CreateTinTuc() => View("EditTinTuc", new TinTuc());

        [HttpGet("tin-tuc/sua/{id:int}")]
        public async Task<IActionResult> EditTinTuc(int id)
        {
            var item = await _context.TinTucs.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost("tin-tuc/luu")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveTinTuc(TinTuc model)
        {
            if (string.IsNullOrWhiteSpace(model.Slug) && !string.IsNullOrWhiteSpace(model.TieuDe))
            {
                model.Slug = GenerateSlug(model.TieuDe);
                ModelState.Remove(nameof(model.Slug));
            }

            if (!ModelState.IsValid) return View("EditTinTuc", model);

            if (string.IsNullOrWhiteSpace(model.HinhAnh))
                model.HinhAnh = "/images/banner/hero-slide-1-tiep-don.jpg";

            // Ensure slug uniqueness
            var slugConflict = await _context.TinTucs.AnyAsync(x => x.Slug == model.Slug && x.Id != model.Id);
            if (slugConflict)
            {
                model.Slug = $"{model.Slug}-{DateTime.Now:yyyyMMddHHmmss}";
            }

            if (model.Id == 0)
            {
                model.NgayDang = DateTime.Now;
                _context.TinTucs.Add(model);
            }
            else
            {
                _context.TinTucs.Update(model);
            }

            await _context.SaveChangesAsync();
            TempData["AdminMessage"] = "Đã lưu bài viết thành công.";
            return RedirectToAction(nameof(TinTuc));
        }

        [HttpPost("tin-tuc/xoa/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTinTuc(int id)
        {
            var item = await _context.TinTucs.FindAsync(id);
            if (item != null)
            {
                _context.TinTucs.Remove(item);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã xóa bài viết.";
            }
            return RedirectToAction(nameof(TinTuc));
        }

        // ==================== LIÊN HỆ & BẢN TIN ====================
        [HttpGet("lien-he")]
        public async Task<IActionResult> LienHe()
        {
            ViewBag.BanTins = await _context.DangKyBanTins.OrderByDescending(x => x.NgayDangKy).ToListAsync();
            var list = await _context.LienHes.OrderByDescending(x => x.NgayGui).ToListAsync();
            return View(list);
        }

        [HttpPost("lien-he/trang-thai/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLienHe(int id, string? ghiChu)
        {
            var item = await _context.LienHes.FindAsync(id);
            if (item != null)
            {
                item.DaXuLy = !item.DaXuLy;
                if (ghiChu != null) item.GhiChuNoiBo = ghiChu;
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã cập nhật trạng thái liên hệ.";
            }
            return RedirectToAction(nameof(LienHe));
        }

        [HttpPost("lien-he/xoa/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteLienHe(int id)
        {
            var item = await _context.LienHes.FindAsync(id);
            if (item != null)
            {
                _context.LienHes.Remove(item);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = "Đã xóa liên hệ.";
            }
            return RedirectToAction(nameof(LienHe));
        }

        private static string GenerateSlug(string text)
        {
            var normalized = text.ToLowerInvariant()
                .Replace("đ", "d");
            normalized = System.Text.NormalizationForm.FormD is var formD
                ? string.Concat(normalized.Normalize(formD)
                    .Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark))
                : normalized;
            normalized = Regex.Replace(normalized, @"[^a-z0-9\s-]", "");
            normalized = Regex.Replace(normalized, @"\s+", "-").Trim('-');
            return string.IsNullOrEmpty(normalized) ? $"bai-viet-{DateTime.Now:yyyyMMddHHmmss}" : normalized;
        }
    }
}
