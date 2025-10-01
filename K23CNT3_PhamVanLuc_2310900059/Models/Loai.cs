namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class Loai
    {
        public int MaLoai { get; set; }
        public string? TenLoai { get; set; }

        // Navigation property
        public ICollection<SanPham>? SanPhams { get; set; }
    }
}