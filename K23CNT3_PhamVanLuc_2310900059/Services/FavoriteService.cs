using System.Text.Json;
using K23CNT3_PhamVanLuc_2310900059.Models;
using K23CNT3_PhamVanLuc_2310900059.Data;
using Microsoft.EntityFrameworkCore;

namespace K23CNT3_PhamVanLuc_2310900059.Services
{
    public class FavoriteService
    {
        private const string FavoriteSessionKey = "Favorites";
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context;

        public FavoriteService(IHttpContextAccessor httpContextAccessor, ApplicationDbContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        // Lấy danh sách yêu thích từ session (cho khách vãng lai)
        public List<string> GetFavorites()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return new List<string>();

            var favoritesJson = session.GetString(FavoriteSessionKey);
            return string.IsNullOrEmpty(favoritesJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(favoritesJson) ?? new List<string>();
        }

        // Lấy danh sách yêu thích từ database (cho user đã đăng nhập)
        public async Task<List<string>> GetFavoritesFromDatabase(string maKH)
        {
            if (string.IsNullOrEmpty(maKH))
                return new List<string>();

            return await _context.YeuThich
                .Where(yt => yt.MaKH == maKH)
                .Select(yt => yt.MaSP)
                .ToListAsync();
        }

        // Thêm vào yêu thích
        public async Task<bool> AddToFavorites(string maSP, string maKH = null)
        {
            // Nếu có user đăng nhập, lưu vào database
            if (!string.IsNullOrEmpty(maKH))
            {
                // Kiểm tra xem đã thích chưa
                var existing = await _context.YeuThich
                    .FirstOrDefaultAsync(yt => yt.MaKH == maKH && yt.MaSP == maSP);

                if (existing == null)
                {
                    var yeuThich = new YeuThich
                    {
                        MaKH = maKH,
                        MaSP = maSP,
                        NgayThem = DateTime.Now
                    };

                    _context.YeuThich.Add(yeuThich);
                    await _context.SaveChangesAsync();
                }
                return true;
            }
            else
            {
                // Lưu vào session cho khách vãng lai
                var favorites = GetFavorites();
                if (!favorites.Contains(maSP))
                {
                    favorites.Add(maSP);
                    SaveFavorites(favorites);
                }
                return true;
            }
        }

        // Xóa khỏi yêu thích
        public async Task<bool> RemoveFromFavorites(string maSP, string maKH = null)
        {
            // Nếu có user đăng nhập, xóa từ database
            if (!string.IsNullOrEmpty(maKH))
            {
                var yeuThich = await _context.YeuThich
                    .FirstOrDefaultAsync(yt => yt.MaKH == maKH && yt.MaSP == maSP);

                if (yeuThich != null)
                {
                    _context.YeuThich.Remove(yeuThich);
                    await _context.SaveChangesAsync();
                }
                return true;
            }
            else
            {
                // Xóa từ session cho khách vãng lai
                var favorites = GetFavorites();
                favorites.Remove(maSP);
                SaveFavorites(favorites);
                return true;
            }
        }

        // Kiểm tra xem có trong yêu thích không
        public async Task<bool> IsFavorite(string maSP, string maKH = null)
        {
            if (!string.IsNullOrEmpty(maKH))
            {
                return await _context.YeuThich
                    .AnyAsync(yt => yt.MaKH == maKH && yt.MaSP == maSP);
            }
            else
            {
                var favorites = GetFavorites();
                return favorites.Contains(maSP);
            }
        }

        // Đếm số lượng yêu thích - PHƯƠNG THỨC ĐƠN GIẢN KHÔNG DÙNG ASYNC
        public int GetFavoriteCount(string maKH = null)
        {
            if (!string.IsNullOrEmpty(maKH))
            {
                // Sử dụng synchronous method để tránh lỗi
                return _context.YeuThich.Count(yt => yt.MaKH == maKH);
            }
            else
            {
                return GetFavorites().Count;
            }
        }

        // Đồng bộ session favorites với database khi user đăng nhập
        public async Task SyncFavorites(string maKH)
        {
            var sessionFavorites = GetFavorites();
            if (sessionFavorites.Any())
            {
                foreach (var maSP in sessionFavorites)
                {
                    await AddToFavorites(maSP, maKH);
                }
                // Xóa session favorites sau khi đồng bộ
                SaveFavorites(new List<string>());
            }
        }

        private void SaveFavorites(List<string> favorites)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            var favoritesJson = JsonSerializer.Serialize(favorites);
            session.SetString(FavoriteSessionKey, favoritesJson);
        }
    }
}