namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class YeuThich
    {
        public int MaYeuThich { get; set; }
        public string? MaKH { get; set; }
        public string? MaSP { get; set; }
        public DateTime NgayThem { get; set; }

        // Navigation properties
        public KhachHang? KhachHang { get; set; }
        public SanPham? SanPham { get; set; }
    }
}