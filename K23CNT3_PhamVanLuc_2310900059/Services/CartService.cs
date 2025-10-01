using K23CNT3_PhamVanLuc_2310900059.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace K23CNT3_PhamVanLuc_2310900059.Services
{
    public class CartService
    {
        private const string CartSessionKey = "Cart";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public List<CartItem> GetCart()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return new List<CartItem>();

            var cartJson = session.GetString(CartSessionKey);
            return string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        public void SaveCart(List<CartItem> cart)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            var cartJson = JsonSerializer.Serialize(cart);
            session.SetString(CartSessionKey, cartJson);
        }

        public void AddToCart(CartItem item)
        {
            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(x => x.MaSP == item.MaSP);

            if (existingItem != null)
            {
                existingItem.SoLuong += item.SoLuong;
            }
            else
            {
                cart.Add(item);
            }

            SaveCart(cart);
        }

        public void UpdateQuantity(string maSP, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.SoLuong = quantity;
                }
                SaveCart(cart);
            }
        }

        public void RemoveFromCart(string maSP)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.MaSP == maSP);

            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
        }

        public void ClearCart()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            session?.Remove(CartSessionKey);
        }

        public int GetCartCount()
        {
            return GetCart().Sum(x => x.SoLuong);
        }

        public decimal GetCartTotal()
        {
            return GetCart().Sum(x => x.ThanhTien);
        }
    }
}