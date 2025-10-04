namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class YeuThich
    {
        public int MaYeuThich { get; set; }
        public string? MaKH { get; set; }
        public string? MaSP { get; set; }
        public DateTime NgayThem { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual KhachHang? KhachHang { get; set; }
        public virtual SanPham? SanPham { get; set; }
    }
}