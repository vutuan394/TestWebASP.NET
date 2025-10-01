namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class HoaDon
    {
        public string MaHD { get; set; } = string.Empty;
        public DateTime? NgayLap { get; set; }
        public string? MaKH { get; set; }
        public string? MaNV { get; set; }
        public bool? TinhTrang { get; set; }
        public decimal? TongTien { get; set; }

        // Navigation properties
        public KhachHang? KhachHang { get; set; }
        public NhanVien? NhanVien { get; set; }
        public ICollection<CTHoaDon>? CTHoaDons { get; set; }
    }
}