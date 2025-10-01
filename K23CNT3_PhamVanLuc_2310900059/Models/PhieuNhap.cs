namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class PhieuNhap
    {
        public string MaPN { get; set; } = string.Empty;
        public DateTime? NgayLap { get; set; }
        public string? MaNV { get; set; }
        public decimal? TongTien { get; set; }

        public NhanVien? NhanVien { get; set; }
        public ICollection<CTPhieuNhap>? CTPhieuNhaps { get; set; }
    }
}