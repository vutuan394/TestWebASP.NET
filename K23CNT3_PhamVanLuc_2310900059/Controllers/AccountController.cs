using K23CNT3_PhamVanLuc_2310900059.Data;
using K23CNT3_PhamVanLuc_2310900059.Models;
using K23CNT3_PhamVanLuc_2310900059.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace K23CNT3_PhamVanLuc_2310900059.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly FavoriteService _favoriteService;

        // Cập nhật constructor
        public AccountController(ApplicationDbContext context, FavoriteService favoriteService)
        {
            _context = context;
            _favoriteService = favoriteService;
        }

        // GET: Đăng nhập
        public IActionResult Login()
        {
            return View();
        }

        // POST: Đăng nhập
        [HttpPost]
        public async Task<IActionResult> Login(string email, string matKhau)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập email và mật khẩu";
                return View();
            }

            // Kiểm tra khách hàng
            var khachHang = await _context.KhachHang
                .FirstOrDefaultAsync(kh => kh.Email == email && kh.MatKhau == matKhau && kh.TinhTrang == "Active");

            if (khachHang != null)
            {
                // Lưu thông tin đăng nhập vào session
                HttpContext.Session.SetString("UserId", khachHang.MaKH ?? "");
                HttpContext.Session.SetString("UserName", khachHang.HoTen ?? "");
                HttpContext.Session.SetString("UserRole", "Customer");

                // Đồng bộ yêu thích từ session vào database
                await _favoriteService.SyncFavorites(khachHang.MaKH);

                return RedirectToAction("Index", "Home");
            }

            // Kiểm tra nhân viên
            var nhanVien = await _context.NhanVien
                .FirstOrDefaultAsync(nv => nv.Email == email && nv.MatKhau == matKhau && nv.TinhTrang == "Active");

            if (nhanVien != null)
            {
                HttpContext.Session.SetString("UserId", nhanVien.MaNV ?? "");
                HttpContext.Session.SetString("UserName", nhanVien.TenNV ?? "");
                HttpContext.Session.SetString("UserRole", nhanVien.MaNhom ?? "");

                if (nhanVien.MaNhom == "Adm")
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Email hoặc mật khẩu không đúng";
            return View();
        }

        // GET: Đăng ký
        public IActionResult Register()
        {
            return View();
        }

        // POST: Đăng ký
        [HttpPost]
        public async Task<IActionResult> Register(KhachHang khachHang, string confirmPassword)
        {
            if (khachHang.MatKhau != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp";
                return View(khachHang);
            }

            // Kiểm tra email đã tồn tại
            var existingUser = await _context.KhachHang.FirstOrDefaultAsync(kh => kh.Email == khachHang.Email);
            if (existingUser != null)
            {
                ViewBag.Error = "Email đã được sử dụng";
                return View(khachHang);
            }

            // Tạo mã khách hàng mới
            khachHang.MaKH = GenerateCustomerCode();
            khachHang.MaNhom = "Gue";
            khachHang.TinhTrang = "Active";
            khachHang.NgaySinh = khachHang.NgaySinh ?? DateTime.Now.AddYears(-20);
            khachHang.HinhAnh = null;

            _context.KhachHang.Add(khachHang);
            await _context.SaveChangesAsync();

            ViewBag.Success = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // Đăng xuất
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        private string GenerateCustomerCode()
        {
            var date = DateTime.Now.ToString("ddMMyy");
            var lastCustomer = _context.KhachHang
                .Where(kh => kh.MaKH != null && kh.MaKH.StartsWith(date))
                .OrderByDescending(kh => kh.MaKH)
                .FirstOrDefault();

            if (lastCustomer == null)
            {
                return date + "0001";
            }

            var lastNumber = int.Parse(lastCustomer.MaKH.Substring(6));
            return date + (lastNumber + 1).ToString("D4");
        }

        // Thêm action này vào AccountController
        public async Task<IActionResult> ResetAdmin()
        {
            try
            {
                // Kiểm tra xem admin đã tồn tại chưa
                var existingAdmin = await _context.NhanVien.FindAsync("admin");

                if (existingAdmin == null)
                {
                    // Tạo admin mới
                    var admin = new NhanVien
                    {
                        MaNV = "admin",
                        TenNV = "Quản Trị Viên",
                        Email = "admin@gmail.com",
                        MatKhau = "123456",
                        DienThoai = "0123456789",
                        MaNhom = "Adm",
                        TinhTrang = "Active",
                        NgaySinh = new DateTime(1990, 1, 1)
                    };

                    _context.NhanVien.Add(admin);
                }
                else
                {
                    // Cập nhật admin hiện có
                    existingAdmin.TenNV = "Quản Trị Viên";
                    existingAdmin.Email = "admin@gmail.com";
                    existingAdmin.MatKhau = "123456";
                    existingAdmin.DienThoai = "0123456789";
                    existingAdmin.TinhTrang = "Active";
                }

                await _context.SaveChangesAsync();
                return Content("Đã cập nhật tài khoản admin thành công! Email: admin@gmail.com, Mật khẩu: 123456");
            }
            catch (Exception ex)
            {
                return Content($"Lỗi: {ex.Message}");
            }
        }

        // GET: Trang tài khoản cá nhân
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var khachHang = await _context.KhachHang.FindAsync(userId);
            if (khachHang == null)
            {
                return NotFound();
            }

            // Lấy danh sách avatar mẫu
            ViewBag.AvatarList = GetAvatarList();
            return View(khachHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(KhachHang khachHang, IFormFile customAvatar, string selectedAvatar)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId) || userId != khachHang.MaKH)
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingCustomer = await _context.KhachHang.FindAsync(userId);

                    // Xử lý avatar
                    if (!string.IsNullOrEmpty(selectedAvatar))
                    {
                        if (selectedAvatar == "none")
                        {
                            // Không sử dụng avatar
                            existingCustomer.HinhAnh = null;
                        }
                        else
                        {
                            // Chọn avatar từ thư viện có sẵn
                            existingCustomer.HinhAnh = $"samples/{selectedAvatar}";
                        }
                    }
                    else if (customAvatar != null && customAvatar.Length > 0)
                    {
                        // Upload avatar từ máy
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(customAvatar.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/avatars/custom", fileName);

                        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await customAvatar.CopyToAsync(stream);
                        }

                        // Xóa avatar cũ nếu có và là avatar custom - ĐÂY LÀ DÒNG 254 CẦN SỬA
                        if (!string.IsNullOrEmpty(existingCustomer.HinhAnh) &&
                            existingCustomer.HinhAnh.StartsWith("custom/"))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/avatars", existingCustomer.HinhAnh);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        existingCustomer.HinhAnh = $"custom/{fileName}";
                    }

                    // Cập nhật thông tin - PHẦN NÀY ĐÃ ĐÚNG
                    existingCustomer.HoTen = khachHang.HoTen;
                    existingCustomer.Email = khachHang.Email;
                    existingCustomer.NgaySinh = khachHang.NgaySinh;
                    existingCustomer.DienThoai = khachHang.DienThoai;
                    existingCustomer.DiaChi = khachHang.DiaChi;

                    _context.KhachHang.Update(existingCustomer);
                    await _context.SaveChangesAsync();

                    // Cập nhật session
                    HttpContext.Session.SetString("UserName", existingCustomer.HoTen ?? "");
                    TempData["Success"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction("Profile");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi cập nhật thông tin: " + ex.Message);
                }
            }

            // Lấy danh sách avatar mẫu
            ViewBag.AvatarList = GetAvatarList();
            return View(khachHang);
        }

        // Helper method để lấy danh sách avatar mẫu
        private List<string> GetAvatarList()
        {
            var avatars = new List<string>();
            for (int i = 1; i <= 16; i++)
            {
                avatars.Add($"avt{i}.png");
            }
            return avatars;
        }

        // Helper method để lấy đường dẫn avatar đầy đủ
        private string GetAvatarUrl(string hinhAnh)
        {
            if (string.IsNullOrEmpty(hinhAnh))
            {
                return "/images/avatars/default/default-avatar.jpg";
            }

            if (hinhAnh.StartsWith("samples/"))
            {
                return $"/images/avatars/{hinhAnh}";
            }
            else if (hinhAnh.StartsWith("custom/"))
            {
                return $"/images/avatars/{hinhAnh}";
            }

            // Fallback cho các avatar cũ
            return $"/images/avatars/{hinhAnh}";
        }

        // GET: Đổi mật khẩu
        public IActionResult ChangePassword()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        // POST: Đổi mật khẩu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Mật khẩu xác nhận không khớp");
                return View();
            }

            var khachHang = await _context.KhachHang.FindAsync(userId);
            if (khachHang == null)
            {
                return NotFound();
            }

            if (khachHang.MatKhau != currentPassword)
            {
                ModelState.AddModelError("", "Mật khẩu hiện tại không đúng");
                return View();
            }

            khachHang.MatKhau = newPassword;
            _context.KhachHang.Update(khachHang);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }

        // GET: Lịch sử đơn hàng
        public async Task<IActionResult> Orders()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var hoaDons = await _context.HoaDon
                .Where(hd => hd.MaKH == userId)
                .OrderByDescending(hd => hd.NgayLap)
                .ToListAsync();

            return View(hoaDons);
        }

        // GET: Chi tiết đơn hàng
        public async Task<IActionResult> OrderDetail(string id)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login");
            }

            var hoaDon = await _context.HoaDon
                .Include(hd => hd.CTHoaDons)
                    .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(hd => hd.MaHD == id && hd.MaKH == userId);

            if (hoaDon == null)
            {
                return NotFound();
            }

            return View(hoaDon);
        }

        // Trong AccountController.cs - cập nhật các method sau:

        // GET: Sản phẩm yêu thích
        public async Task<IActionResult> Favorites()
        {
            var userId = HttpContext.Session.GetString("UserId");

            List<SanPham> sanPhams;

            if (!string.IsNullOrEmpty(userId))
            {
                // Lấy từ database cho user đã đăng nhập
                var favoriteIds = await _favoriteService.GetFavoritesFromDatabase(userId);
                sanPhams = await _context.SanPham
                    .Where(sp => favoriteIds.Contains(sp.MaSP) && sp.TinhTrang == true)
                    .Include(sp => sp.Loai)
                    .Include(sp => sp.NhaCungCap)
                    .ToListAsync();
            }
            else
            {
                // Lấy từ session cho khách vãng lai
                var favoriteIds = _favoriteService.GetFavorites();
                sanPhams = await _context.SanPham
                    .Where(sp => favoriteIds.Contains(sp.MaSP) && sp.TinhTrang == true)
                    .Include(sp => sp.Loai)
                    .Include(sp => sp.NhaCungCap)
                    .ToListAsync();
            }

            return View(sanPhams);
        }

        // POST: Thêm/Xóa sản phẩm yêu thích
        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(string maSP)
        {
            var userId = HttpContext.Session.GetString("UserId");

            var isCurrentlyFavorite = await _favoriteService.IsFavorite(maSP, userId);

            if (isCurrentlyFavorite)
            {
                await _favoriteService.RemoveFromFavorites(maSP, userId);
                return Json(new
                {
                    success = true,
                    message = "Đã xóa khỏi yêu thích",
                    isFavorite = false,
                    favoriteCount = _favoriteService.GetFavoriteCount(userId) // Sử dụng synchronous method
                });
            }
            else
            {
                await _favoriteService.AddToFavorites(maSP, userId);
                return Json(new
                {
                    success = true,
                    message = "Đã thêm vào yêu thích",
                    isFavorite = true,
                    favoriteCount = _favoriteService.GetFavoriteCount(userId) // Sử dụng synchronous method
                });
            }
        }

        // GET: Kiểm tra trạng thái yêu thích của sản phẩm
        [HttpPost]
        public async Task<IActionResult> CheckFavoriteStatus(string maSP)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var isFavorite = await _favoriteService.IsFavorite(maSP, userId);
            return Json(new { success = true, isFavorite = isFavorite });
        }
    }
}