namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class NhomNguoiDung
    {
        public string MaNhom { get; set; } = string.Empty;
        public string? TenNhom { get; set; }

        // Navigation properties
        public ICollection<KhachHang>? KhachHangs { get; set; }
        public ICollection<NhanVien>? NhanViens { get; set; }
        public ICollection<Quyen>? Quyens { get; set; }
    }
}