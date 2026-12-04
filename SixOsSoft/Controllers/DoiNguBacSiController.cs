using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;

namespace SixOsSoft.Controllers
{
    public class DoiNguBacSiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoiNguBacSiController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Đội Ngũ Bác Sĩ - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "DoiNguBacSi";

            var bacSis = await _context.BacSis
                .Where(x => x.HienThi)
                .OrderBy(x => x.ThuTu)
                .ToListAsync();

            return View(bacSis);
        }
    }
}
