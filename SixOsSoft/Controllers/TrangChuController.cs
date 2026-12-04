using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;
using SixOsSoft.Models;

namespace SixOsSoft.Controllers
{
    public class TrangChuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrangChuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Phòng Khám Đa Khoa MINDLAB BẾN TRE - Trang chủ";
            ViewData["ActiveNav"] = "Index";

            var model = new TrangChuViewModel
            {
                CauHinh = await _context.TrangChus
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync() ?? new TrangChu(),
                ChuyenKhoas = await _context.ChuyenKhoas
                    .Where(x => x.HienThi)
                    .OrderBy(x => x.ThuTu)
                    .ToListAsync(),
                DichVus = await _context.DichVus
                    .Where(x => x.HienThi)
                    .OrderBy(x => x.ThuTu)
                    .ToListAsync(),
                BacSis = await _context.BacSis
                    .Where(x => x.HienThi)
                    .OrderBy(x => x.ThuTu)
                    .ToListAsync(),
                TinTucs = await _context.TinTucs
                    .Where(x => x.HienThi)
                    .OrderByDescending(x => x.NgayDang)
                    .Take(3)
                    .ToListAsync()
            };

            return View(model);
        }

        public IActionResult GioiThieu() => RedirectToAction("Index", "GioiThieu");
        public IActionResult ChuyenKhoa() => RedirectToAction("Index", "ChuyenKhoa");
        public IActionResult DoiNguBacSi() => RedirectToAction("Index", "DoiNguBacSi");
        public IActionResult DichVu() => RedirectToAction("Index", "DichVu");
        public IActionResult TinTuc() => RedirectToAction("Index", "TinTuc");
        public IActionResult LienHe() => RedirectToAction("Index", "LienHe");

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
