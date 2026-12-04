using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;
using SixOsSoft.Models;

namespace SixOsSoft.Controllers
{
    public class GioiThieuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GioiThieuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Giới Thiệu - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "GioiThieu";

            var gioiThieu = await _context.GioiThieus
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync() ?? new GioiThieu();

            return View(gioiThieu);
        }
    }
}
