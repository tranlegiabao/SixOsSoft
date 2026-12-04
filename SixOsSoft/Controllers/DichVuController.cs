using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;

namespace SixOsSoft.Controllers
{
    public class DichVuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DichVuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dịch Vụ - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "DichVu";

            var dichVus = await _context.DichVus
                .Where(x => x.HienThi)
                .OrderBy(x => x.ThuTu)
                .ToListAsync();

            return View(dichVus);
        }
    }
}
