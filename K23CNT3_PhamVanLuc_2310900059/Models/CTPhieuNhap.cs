namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class CTPhieuNhap
    {
        public required string MaCT { get; set; }
        public required string MaPN { get; set; }
        public required string MaSP { get; set; }
        public int? SoLuong { get; set; }

        // Navigation properties
        public required PhieuNhap PhieuNhap { get; set; }
        public required SanPham SanPham { get; set; }
    }
}