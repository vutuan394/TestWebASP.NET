namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class KhachHang
    {
        public string MaKH { get; set; } = string.Empty;
        public string? HoTen { get; set; }
        public string? Email { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? DienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? MatKhau { get; set; }
        public string? MaNhom { get; set; }
        public string? TinhTrang { get; set; }
        public string? HinhAnh { get; set; }

        // Navigation properties
        public NhomNguoiDung? NhomNguoiDung { get; set; }
        public ICollection<HoaDon>? HoaDons { get; set; }
    }
}