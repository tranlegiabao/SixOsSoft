using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;
using SixOsSoft.Models;

namespace SixOsSoft.Controllers
{
    public class LienHeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LienHeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Liên Hệ - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "LienHe";
            return View(new LienHe());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiLienHe(LienHe model)
        {
            ViewData["Title"] = "Liên Hệ - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "LienHe";

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Vui lòng kiểm tra lại họ tên, số điện thoại và nội dung liên hệ.";
                return View("Index", model);
            }

            model.NgayGui = DateTime.Now;
            model.DaXuLy = false;

            _context.LienHes.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cảm ơn bạn đã gửi liên hệ! Thông tin đã được lưu và phòng khám sẽ phản hồi sớm nhất.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("/api/ban-tin/dang-ky")]
        public async Task<IActionResult> DangKyBanTin([FromBody] DangKyBanTinRequest? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new { success = false, message = "Vui lòng nhập địa chỉ email hợp lệ." });
            }

            var email = request.Email.Trim().ToLowerInvariant();
            if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
            {
                return BadRequest(new { success = false, message = "Địa chỉ email không đúng định dạng." });
            }

            var exists = await _context.DangKyBanTins.AnyAsync(x => x.Email == email);
            if (exists)
            {
                return Ok(new { success = true, message = "Email này đã được đăng ký nhận bản tin trước đó." });
            }

            _context.DangKyBanTins.Add(new DangKyBanTin
            {
                Email = email,
                NgayDangKy = DateTime.Now,
                TrangThai = true
            });
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Đăng ký nhận bản tin y khoa thành công!" });
        }

        public class DangKyBanTinRequest
        {
            public string? Email { get; set; }
        }
    }
}
