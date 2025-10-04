using K23CNT3_PhamVanLuc_2310900059.Data;
using K23CNT3_PhamVanLuc_2310900059.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K23CNT3_PhamVanLuc_2310900059.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Middleware kiểm tra admin
        private bool IsAdmin()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return userRole == "Adm";
        }

        // GET: Trang chủ admin
        public IActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var stats = new
            {
                TotalProducts = _context.SanPham.Count(),
                TotalOrders = _context.HoaDon.Count(),
                TotalCustomers = _context.KhachHang.Count(),
                TotalNews = _context.TinTuc.Count(), // Thêm thống kê tin tức
                Revenue = _context.HoaDon.Sum(hd => hd.TongTien) ?? 0
            };

            ViewBag.Stats = stats;
            return View();
        }

        // GET: Quản lý sản phẩm
        public async Task<IActionResult> Products(string search, int? categoryId)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var sanPhams = _context.SanPham
                .Include(sp => sp.Loai)
                .Include(sp => sp.NhaCungCap)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                sanPhams = sanPhams.Where(sp =>
                    (sp.TenSP != null && sp.TenSP.Contains(search)) ||
                    (sp.MaSP != null && sp.MaSP.Contains(search)));
            }

            if (categoryId.HasValue)
            {
                sanPhams = sanPhams.Where(sp => sp.MaLoai == categoryId);
            }

            ViewBag.DanhMuc = await _context.Loai.ToListAsync();
            ViewBag.NhaCungCap = await _context.NhaCungCap.ToListAsync();
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;

            return View(await sanPhams.ToListAsync());
        }

        // GET: Tạo sản phẩm mới
        public async Task<IActionResult> CreateProduct()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            ViewBag.DanhMuc = await _context.Loai.ToListAsync();
            ViewBag.NhaCungCap = await _context.NhaCungCap.ToListAsync();
            return View();
        }

        // POST: Tạo sản phẩm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(SanPham sanPham, IFormFile hinhAnh)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                try
                {
                    // Xử lý upload ảnh
                    if (hinhAnh != null && hinhAnh.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(hinhAnh.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await hinhAnh.CopyToAsync(stream);
                        }

                        sanPham.HinhAnh = fileName;
                    }
                    else
                    {
                        sanPham.HinhAnh = "default.jpg"; // Ảnh mặc định
                    }

                    sanPham.TinhTrang = true;
                    _context.SanPham.Add(sanPham);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Thêm sản phẩm thành công!";
                    return RedirectToAction("Products");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi thêm sản phẩm: " + ex.Message);
                }
            }

            ViewBag.DanhMuc = await _context.Loai.ToListAsync();
            ViewBag.NhaCungCap = await _context.NhaCungCap.ToListAsync();
            return View(sanPham);
        }

        // GET: Sửa sản phẩm
        public async Task<IActionResult> EditProduct(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var sanPham = await _context.SanPham.FindAsync(id);
            if (sanPham == null)
            {
                return NotFound();
            }

            ViewBag.DanhMuc = await _context.Loai.ToListAsync();
            ViewBag.NhaCungCap = await _context.NhaCungCap.ToListAsync();
            return View(sanPham);
        }

        // POST: Sửa sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(string id, SanPham sanPham, IFormFile hinhAnh)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (id != sanPham.MaSP)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingProduct = await _context.SanPham.FindAsync(id);
                    if (existingProduct == null)
                    {
                        return NotFound();
                    }

                    // Xử lý upload ảnh mới
                    if (hinhAnh != null && hinhAnh.Length > 0)
                    {
                        // Xóa ảnh cũ nếu có và không phải ảnh mặc định
                        if (!string.IsNullOrEmpty(existingProduct.HinhAnh) && existingProduct.HinhAnh != "default.jpg")
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", existingProduct.HinhAnh);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Lưu ảnh mới
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(hinhAnh.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await hinhAnh.CopyToAsync(stream);
                        }

                        existingProduct.HinhAnh = fileName;
                    }

                    // Cập nhật thông tin
                    existingProduct.TenSP = sanPham.TenSP;
                    existingProduct.MoTa = sanPham.MoTa;
                    existingProduct.DonGia = sanPham.DonGia;
                    existingProduct.SoLuongTon = sanPham.SoLuongTon;
                    existingProduct.MaLoai = sanPham.MaLoai;
                    existingProduct.MaNCC = sanPham.MaNCC;
                    existingProduct.KichThuoc = sanPham.KichThuoc;
                    existingProduct.MauSac = sanPham.MauSac;
                    existingProduct.ChatLieu = sanPham.ChatLieu;
                    existingProduct.XuatXu = sanPham.XuatXu;
                    existingProduct.DonVi = sanPham.DonVi;
                    existingProduct.ChuongTrinhApDung = sanPham.ChuongTrinhApDung;
                    existingProduct.GhiChu = sanPham.GhiChu;

                    _context.SanPham.Update(existingProduct);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật sản phẩm thành công!";
                    return RedirectToAction("Products");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SanPhamExists(sanPham.MaSP))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi cập nhật: {ex.Message}");
                }
            }

            ViewBag.DanhMuc = await _context.Loai.ToListAsync();
            ViewBag.NhaCungCap = await _context.NhaCungCap.ToListAsync();
            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            try
            {
                var sanPham = await _context.SanPham.FindAsync(id);
                if (sanPham == null)
                {
                    TempData["Error"] = "Không tìm thấy sản phẩm!";
                    return RedirectToAction("Products");
                }

                // Kiểm tra xem sản phẩm có trong đơn hàng nào không
                var existsInOrders = await _context.CTHoaDon.AnyAsync(ct => ct.MaSP == id);
                if (existsInOrders)
                {
                    TempData["Error"] = "Không thể xóa sản phẩm vì đã có trong đơn hàng!";
                    return RedirectToAction("Products");
                }

                // Xóa ảnh nếu có
                if (!string.IsNullOrEmpty(sanPham.HinhAnh) && sanPham.HinhAnh != "default.jpg")
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", sanPham.HinhAnh);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.SanPham.Remove(sanPham);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa sản phẩm thành công!";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Không thể xóa sản phẩm. Có thể sản phẩm đang được sử dụng trong đơn hàng.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi xóa sản phẩm: {ex.Message}";
            }

            return RedirectToAction("Products");
        }

        // GET: Quản lý khách hàng
        public async Task<IActionResult> Customers()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var khachHangs = await _context.KhachHang
                .Include(kh => kh.NhomNguoiDung)
                .OrderBy(kh => kh.MaKH)
                .ToListAsync();

            return View(khachHangs);
        }

        // POST: Cập nhật trạng thái khách hàng
        [HttpPost]
        public async Task<IActionResult> UpdateCustomerStatus(string maKH, string tinhTrang)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var khachHang = await _context.KhachHang.FindAsync(maKH);
            if (khachHang != null)
            {
                khachHang.TinhTrang = tinhTrang;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật trạng thái khách hàng thành công!";
            }

            return RedirectToAction("Customers");
        }

        // GET: Chi tiết khách hàng
        public async Task<IActionResult> CustomerDetail(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var khachHang = await _context.KhachHang
                .Include(kh => kh.NhomNguoiDung)
                .FirstOrDefaultAsync(kh => kh.MaKH == id);

            if (khachHang == null)
            {
                return NotFound();
            }

            // Lấy danh sách đơn hàng của khách hàng
            var donHang = await _context.HoaDon
                .Where(hd => hd.MaKH == id)
                .OrderByDescending(hd => hd.NgayLap)
                .ToListAsync();

            ViewBag.DonHang = donHang;

            return View(khachHang);
        }
        private async Task<bool> KhachHangExists(string id)
        {
            return await _context.KhachHang.AnyAsync(e => e.MaKH == id);
        }

        // POST: Xóa khách hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCustomer(string maKH)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            try
            {
                var khachHang = await _context.KhachHang.FindAsync(maKH);
                if (khachHang == null)
                {
                    TempData["Error"] = "Không tìm thấy khách hàng!";
                    return RedirectToAction("Customers");
                }

                // Kiểm tra xem khách hàng có đơn hàng không (chỉ cảnh báo, vẫn cho xóa)
                var hasOrders = await _context.HoaDon.AnyAsync(hd => hd.MaKH == maKH);
                if (hasOrders)
                {
                    TempData["Error"] = "Khách hàng có đơn hàng. Vui lòng xóa đơn hàng trước!";
                    return RedirectToAction("Customers");
                }

                _context.KhachHang.Remove(khachHang);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Đã xóa khách hàng {khachHang.HoTen} thành công!";
                return RedirectToAction("Customers"); // QUAY LẠI TRANG CUSTOMERS
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = $"Không thể xóa khách hàng. Có thể khách hàng đang được sử dụng trong đơn hàng. Chi tiết: {ex.Message}";
                return RedirectToAction("Customers");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi xóa khách hàng: {ex.Message}";
                return RedirectToAction("Customers");
            }
        }
        // GET: Chi tiết đơn hàng
        public async Task<IActionResult> OrderDetail(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            // Sửa lỗi nullability
            var hoaDon = await _context.HoaDon
                .Include(hd => hd.KhachHang)
                .Include(hd => hd.CTHoaDons)
                .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(hd => hd.MaHD == id);

            if (hoaDon == null)
            {
                return NotFound();
            }

            return View(hoaDon);
        }

        // GET: Quản lý đơn hàng
        public async Task<IActionResult> Orders()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var hoaDons = await _context.HoaDon
                .Include(hd => hd.KhachHang)
                .OrderByDescending(hd => hd.NgayLap)
                .ToListAsync();

            return View(hoaDons);
        }

        // POST: Cập nhật trạng thái đơn hàng
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(string maHD, bool tinhTrang)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var hoaDon = await _context.HoaDon.FindAsync(maHD);
            if (hoaDon != null)
            {
                hoaDon.TinhTrang = tinhTrang;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật trạng thái đơn hàng thành công!";
            }

            return RedirectToAction("Orders");
        }

        private async Task<bool> SanPhamExists(string id)
        {
            return await _context.SanPham.AnyAsync(e => e.MaSP == id);
        }

        // GET: Quản lý tin tức
        public async Task<IActionResult> News()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var tinTuc = await _context.TinTuc
                .OrderByDescending(t => t.NgayDang)
                .ToListAsync();

            return View(tinTuc);
        }

        // GET: Tạo tin tức mới
        public IActionResult CreateNews()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        // POST: Tạo tin tức mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNews(TinTuc tinTuc, IFormFile hinhAnh)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                try
                {
                    // Xử lý upload ảnh
                    if (hinhAnh != null && hinhAnh.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(hinhAnh.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/tintuc", fileName);

                        // Đảm bảo thư mục tồn tại
                        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await hinhAnh.CopyToAsync(stream);
                        }

                        tinTuc.HinhAnh = fileName;
                    }
                    else
                    {
                        tinTuc.HinhAnh = "default-news.jpg";
                    }

                    tinTuc.NgayDang = DateTime.Now;
                    tinTuc.LuotXem = 0;
                    tinTuc.TrangThai = true;

                    _context.TinTuc.Add(tinTuc);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Đăng tin tức thành công!";
                    return RedirectToAction("News");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi đăng tin tức: " + ex.Message);
                }
            }

            return View(tinTuc);
        }

        // GET: Sửa tin tức
        public async Task<IActionResult> EditNews(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var tinTuc = await _context.TinTuc.FindAsync(id);
            if (tinTuc == null)
            {
                return NotFound();
            }
            return View(tinTuc);
        }

        // POST: Sửa tin tức
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNews(int id, TinTuc tinTuc, IFormFile hinhAnh)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (id != tinTuc.MaTinTuc)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingTinTuc = await _context.TinTuc.FindAsync(id);
                    if (existingTinTuc == null)
                    {
                        return NotFound();
                    }

                    // Xử lý upload ảnh mới
                    if (hinhAnh != null && hinhAnh.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(hinhAnh.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/tintuc", fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await hinhAnh.CopyToAsync(stream);
                        }

                        // Xóa ảnh cũ nếu có và không phải ảnh mặc định
                        if (!string.IsNullOrEmpty(existingTinTuc.HinhAnh) && existingTinTuc.HinhAnh != "default-news.jpg")
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/tintuc", existingTinTuc.HinhAnh);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        existingTinTuc.HinhAnh = fileName;
                    }

                    // Cập nhật thông tin
                    existingTinTuc.TieuDe = tinTuc.TieuDe;
                    existingTinTuc.TomTat = tinTuc.TomTat;
                    existingTinTuc.NoiDung = tinTuc.NoiDung;
                    existingTinTuc.TacGia = tinTuc.TacGia;
                    existingTinTuc.TrangThai = tinTuc.TrangThai;

                    _context.TinTuc.Update(existingTinTuc);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật tin tức thành công!";
                    return RedirectToAction("News");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await TinTucExists(tinTuc.MaTinTuc))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi cập nhật: {ex.Message}");
                }
            }
            return View(tinTuc);
        }

        // POST: Xóa tin tức
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNews(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            try
            {
                var tinTuc = await _context.TinTuc.FindAsync(id);
                if (tinTuc == null)
                {
                    TempData["Error"] = "Không tìm thấy tin tức!";
                    return RedirectToAction("News");
                }

                // Xóa ảnh nếu có và không phải ảnh mặc định
                if (!string.IsNullOrEmpty(tinTuc.HinhAnh) && tinTuc.HinhAnh != "default-news.jpg")
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/tintuc", tinTuc.HinhAnh);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.TinTuc.Remove(tinTuc);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa tin tức thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi xóa tin tức: {ex.Message}";
            }

            return RedirectToAction("News");
        }

        // POST: Cập nhật trạng thái tin tức
        [HttpPost]
        public async Task<IActionResult> UpdateNewsStatus(int id, bool trangThai)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var tinTuc = await _context.TinTuc.FindAsync(id);
            if (tinTuc != null)
            {
                tinTuc.TrangThai = trangThai;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật trạng thái tin tức thành công!";
            }

            return RedirectToAction("News");
        }

        private async Task<bool> TinTucExists(int id)
        {
            return await _context.TinTuc.AnyAsync(e => e.MaTinTuc == id);
        }
    }
}