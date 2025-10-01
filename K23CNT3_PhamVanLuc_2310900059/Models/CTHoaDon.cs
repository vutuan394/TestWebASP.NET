namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class CTHoaDon
    {
        public int MaCT { get; set; }
        public string? MaHD { get; set; }
        public string? MaSP { get; set; }
        public int? SoLuong { get; set; }

        // Navigation properties
        public HoaDon? HoaDon { get; set; }
        public SanPham? SanPham { get; set; }
    }
}