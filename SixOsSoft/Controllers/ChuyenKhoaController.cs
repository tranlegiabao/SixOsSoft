using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;

namespace SixOsSoft.Controllers
{
    public class ChuyenKhoaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ChuyenKhoaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Chuyên Khoa - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "ChuyenKhoa";

            var chuyenKhoas = await _context.ChuyenKhoas
                .Where(x => x.HienThi)
                .OrderBy(x => x.ThuTu)
                .ToListAsync();

            return View(chuyenKhoas);
        }
    }
}
