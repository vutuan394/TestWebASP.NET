namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class NhaCungCap
    {
        public int MaNCC { get; set; }
        public string? TenNCC { get; set; }

        // Navigation property
        public ICollection<SanPham>? SanPhams { get; set; }
    }
}