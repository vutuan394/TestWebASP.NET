using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K23CNT3_PhamVanLuc_2310900059.Data;
using K23CNT3_PhamVanLuc_2310900059.Models;

namespace K23CNT3_PhamVanLuc_2310900059.Controllers
{
    public class TinTucController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TinTucController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Hiển thị danh sách tin tức (Xem tất cả tin tức)
        public async Task<IActionResult> Index(int page = 1, int pageSize = 6)
        {
            var totalItems = await _context.TinTuc
                .Where(t => t.TrangThai)
                .CountAsync();

            var tinTuc = await _context.TinTuc
                .Where(t => t.TrangThai)
                .OrderByDescending(t => t.NgayDang)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.TotalItems = totalItems;

            return View(tinTuc);
        }

        // GET: Chi tiết tin tức (Khi click Đọc tiếp)
        public async Task<IActionResult> ChiTiet(int id)
        {
            var tinTuc = await _context.TinTuc
                .FirstOrDefaultAsync(t => t.MaTinTuc == id && t.TrangThai);

            if (tinTuc == null)
            {
                return NotFound();
            }

            // Tăng lượt xem
            tinTuc.LuotXem++;
            _context.Update(tinTuc);
            await _context.SaveChangesAsync();

            // Lấy tin tức liên quan (cùng thể loại hoặc mới nhất)
            var tinTucLienQuan = await _context.TinTuc
                .Where(t => t.MaTinTuc != id && t.TrangThai)
                .OrderByDescending(t => t.NgayDang)
                .Take(3)
                .ToListAsync();

            ViewBag.TinTucLienQuan = tinTucLienQuan;

            return View(tinTuc);
        }
    }
}