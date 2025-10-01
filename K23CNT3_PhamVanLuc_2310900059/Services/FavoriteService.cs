using System.Text.Json;
using K23CNT3_PhamVanLuc_2310900059.Models;

namespace K23CNT3_PhamVanLuc_2310900059.Services
{
    public class FavoriteService
    {
        private const string FavoriteSessionKey = "Favorites";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FavoriteService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public List<string> GetFavorites()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return new List<string>();

            var favoritesJson = session.GetString(FavoriteSessionKey);
            return string.IsNullOrEmpty(favoritesJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(favoritesJson) ?? new List<string>();
        }

        public void SaveFavorites(List<string> favorites)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session == null) return;

            var favoritesJson = JsonSerializer.Serialize(favorites);
            session.SetString(FavoriteSessionKey, favoritesJson);
        }

        public void AddToFavorites(string maSP)
        {
            var favorites = GetFavorites();
            if (!favorites.Contains(maSP))
            {
                favorites.Add(maSP);
                SaveFavorites(favorites);
            }
        }

        public void RemoveFromFavorites(string maSP)
        {
            var favorites = GetFavorites();
            favorites.Remove(maSP);
            SaveFavorites(favorites);
        }

        public bool IsFavorite(string maSP)
        {
            var favorites = GetFavorites();
            return favorites.Contains(maSP);
        }

        public int GetFavoriteCount()
        {
            return GetFavorites().Count;
        }
    }
}