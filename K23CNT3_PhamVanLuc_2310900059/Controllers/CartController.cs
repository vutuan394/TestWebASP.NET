using K23CNT3_PhamVanLuc_2310900059.Data;
using K23CNT3_PhamVanLuc_2310900059.Models;
using K23CNT3_PhamVanLuc_2310900059.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;    

namespace K23CNT3_PhamVanLuc_2310900059.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CartService _cartService;

        public CartController(ApplicationDbContext context, CartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        // GET: Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            return View(cart);
        }

        // POST: Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public async Task<IActionResult> AddToCart(string maSP, int quantity = 1)
        {
            var sanPham = await _context.SanPham
                .FirstOrDefaultAsync(sp => sp.MaSP == maSP && sp.TinhTrang == true);

            if (sanPham == null)
            {
                return Json(new { success = false, message = "Sản phẩm không tồn tại" });
            }

            if (sanPham.SoLuongTon < quantity)
            {
                return Json(new { success = false, message = "Số lượng trong kho không đủ" });
            }

            var cartItem = new CartItem
            {
                MaSP = sanPham.MaSP,
                TenSP = sanPham.TenSP ?? "",
                DonGia = sanPham.DonGia,
                SoLuong = quantity,
                HinhAnh = sanPham.HinhAnh ?? ""
            };

            _cartService.AddToCart(cartItem);

            return Json(new
            {
                success = true,
                message = "Đã thêm vào giỏ hàng",
                cartCount = _cartService.GetCartCount()
            });
        }

        // POST: Cập nhật số lượng
        [HttpPost]
        public IActionResult UpdateQuantity(string maSP, int quantity)
        {
            _cartService.UpdateQuantity(maSP, quantity);

            var cart = _cartService.GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            var cartTotal = _cartService.GetCartTotal();

            return Json(new
            {
                success = true,
                itemTotal = item?.ThanhTien ?? 0,
                cartTotal = cartTotal,
                cartCount = _cartService.GetCartCount()
            });
        }

        // POST: Xóa sản phẩm khỏi giỏ hàng
        [HttpPost]
        public IActionResult RemoveFromCart(string maSP)
        {
            _cartService.RemoveFromCart(maSP);

            return Json(new
            {
                success = true,
                cartTotal = _cartService.GetCartTotal(),
                cartCount = _cartService.GetCartCount()
            });
        }

        // GET: Thanh toán
        public IActionResult Checkout()
        {
            var cart = _cartService.GetCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // POST: Xử lý thanh toán
        [HttpPost]
        public async Task<IActionResult> Checkout(string hoTen, string diaChi, string dienThoai, string ghiChu)
        {
            var cart = _cartService.GetCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Tạo hóa đơn
                var hoaDon = new HoaDon
                {
                    MaHD = GenerateOrderCode(),
                    NgayLap = DateTime.Now,
                    MaKH = userId,
                    TinhTrang = true,
                    TongTien = _cartService.GetCartTotal()
                };

                // Tạo chi tiết hóa đơn - FIXED: Không set navigation properties
                var chiTietHoaDon = new List<CTHoaDon>();
                foreach (var item in cart)
                {
                    chiTietHoaDon.Add(new CTHoaDon
                    {
                        MaHD = hoaDon.MaHD,
                        MaSP = item.MaSP,
                        SoLuong = item.SoLuong
                        // KHÔNG set HoaDon và SanPham - để EF tự mapping
                    });
                }

                // Cập nhật số lượng tồn kho
                foreach (var item in cart)
                {
                    var sanPham = await _context.SanPham.FindAsync(item.MaSP);
                    if (sanPham != null)
                    {
                        sanPham.SoLuongTon = (sanPham.SoLuongTon ?? 0) - item.SoLuong;
                    }
                }

                await _context.HoaDon.AddAsync(hoaDon);
                await _context.CTHoaDon.AddRangeAsync(chiTietHoaDon);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Xóa giỏ hàng
                _cartService.ClearCart();

                TempData["OrderSuccess"] = $"Đặt hàng thành công! Mã đơn hàng: {hoaDon.MaHD}";
                return RedirectToAction("OrderSuccess", new { id = hoaDon.MaHD });
            }
            catch (Exception) // FIXED: Remove unused variable
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Có lỗi xảy ra khi đặt hàng. Vui lòng thử lại.";
                return RedirectToAction("Index");
            }
        }
        // Trang thành công
        public IActionResult OrderSuccess(string id)
        {
            ViewBag.OrderCode = id;
            return View();
        }

        private string GenerateOrderCode()
        {
            var date = DateTime.Now.ToString("ddMMyy");
            var lastOrder = _context.HoaDon
                .Where(hd => hd.MaHD != null && hd.MaHD.StartsWith(date))
                .OrderByDescending(hd => hd.MaHD)
                .FirstOrDefault();

            if (lastOrder == null)
            {
                return date + "01";
            }

            var lastNumber = int.Parse(lastOrder.MaHD.Substring(6));
            return date + (lastNumber + 1).ToString("D2");
        }
    }
}