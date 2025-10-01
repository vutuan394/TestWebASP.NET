using K23CNT3_PhamVanLuc_2310900059.Data;
using K23CNT3_PhamVanLuc_2310900059.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K23CNT3_PhamVanLuc_2310900059.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sanPhams = await _context.SanPham
                .Include(sp => sp.Loai)
                .Include(sp => sp.NhaCungCap)
                .Where(sp => sp.TinhTrang == true && (sp.SoLuongTon ?? 0) > 0)
                .Take(8)
                .ToListAsync();

            return View(sanPhams);
        }

        public async Task<IActionResult> SanPham(int? categoryId, string search)
        {
            var sanPhams = _context.SanPham
                .Include(sp => sp.Loai)
                .Include(sp => sp.NhaCungCap)
                .Where(sp => sp.TinhTrang == true && (sp.SoLuongTon ?? 0) > 0)
                .AsQueryable();

            // Lọc theo danh mục
            if (categoryId.HasValue)
            {
                sanPhams = sanPhams.Where(sp => sp.MaLoai == categoryId);
            }

            // Tìm kiếm - FIXED: Add null checks
            if (!string.IsNullOrEmpty(search))
            {
                sanPhams = sanPhams.Where(sp =>
                    (sp.TenSP != null && sp.TenSP.Contains(search)) ||
                    (sp.MoTa != null && sp.MoTa.Contains(search)));
            }

            var danhMuc = await _context.Loai.ToListAsync();
            ViewBag.DanhMuc = danhMuc;
            ViewBag.CategoryId = categoryId;
            ViewBag.Search = search;

            return View(await sanPhams.ToListAsync());
        }

        // GET: Chi tiết sản phẩm
        public async Task<IActionResult> ChiTietSanPham(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var sanPham = await _context.SanPham
                .Include(sp => sp.Loai)
                .Include(sp => sp.NhaCungCap)
                .FirstOrDefaultAsync(sp => sp.MaSP == id);

            if (sanPham == null)
            {
                return NotFound();
            }

            // Lấy sản phẩm cùng loại (gợi ý)
            var sanPhamCungLoai = await _context.SanPham
                .Include(sp => sp.Loai)
                .Where(sp => sp.MaLoai == sanPham.MaLoai && sp.MaSP != id && sp.TinhTrang == true && sp.SoLuongTon > 0)
                .Take(4)
                .ToListAsync();

            ViewBag.SanPhamCungLoai = sanPhamCungLoai;
            return View(sanPham);
        }
    }
}