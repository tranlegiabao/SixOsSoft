using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixOsSoft.Data;

namespace SixOsSoft.Controllers
{
    public class TinTucController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TinTucController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, string? danhMuc = null)
        {
            ViewData["Title"] = "Tin Tức - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "TinTuc";

            const int pageSize = 6;
            if (page < 1) page = 1;

            var query = _context.TinTucs.Where(x => x.HienThi);
            if (!string.IsNullOrWhiteSpace(danhMuc))
            {
                query = query.Where(x => x.DanhMuc == danhMuc);
            }

            var totalItems = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
            if (page > totalPages) page = totalPages;

            var items = await query
                .OrderByDescending(x => x.NgayDang)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SelectedCategory = danhMuc;
            ViewBag.Categories = await _context.TinTucs
                .Where(x => x.HienThi)
                .Select(x => x.DanhMuc)
                .Distinct()
                .ToListAsync();

            return View(items);
        }

        [HttpGet("chi-tiet-tin-tuc/{slug?}")]
        public async Task<IActionResult> ChiTiet(string? slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return RedirectToAction(nameof(Index));
            }

            var baiViet = await _context.TinTucs
                .FirstOrDefaultAsync(x => x.Slug == slug && x.HienThi);

            if (baiViet == null)
            {
                return RedirectToAction(nameof(Index));
            }

            baiViet.LuotXem += 1;
            await _context.SaveChangesAsync();

            ViewData["Title"] = $"{baiViet.TieuDe} - Phòng Khám Đa Khoa MINDLAB BẾN TRE";
            ViewData["ActiveNav"] = "TinTuc";

            ViewBag.RelatedPosts = await _context.TinTucs
                .Where(x => x.HienThi && x.Id != baiViet.Id)
                .OrderByDescending(x => x.NgayDang)
                .Take(3)
                .ToListAsync();

            return View(baiViet);
        }
    }
}
