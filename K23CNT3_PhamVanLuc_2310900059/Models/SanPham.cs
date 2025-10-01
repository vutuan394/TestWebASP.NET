namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class SanPham
    {
        public string MaSP { get; set; } = string.Empty;
        public string? TenSP { get; set; }
        public bool? TinhTrang { get; set; }
        public int? MaNCC { get; set; }
        public string? MoTa { get; set; }
        public int? MaLoai { get; set; }
        public string? KichThuoc { get; set; }
        public string? MauSac { get; set; }
        public string? ChatLieu { get; set; }
        public string? XuatXu { get; set; }
        public string? DonVi { get; set; }
        public string? ChuongTrinhApDung { get; set; }
        public string? GhiChu { get; set; }
        public int? SoLuongTon { get; set; }
        public string? HinhAnh { get; set; }
        public decimal DonGia { get; set; }

        // Navigation properties
        public Loai? Loai { get; set; }
        public NhaCungCap? NhaCungCap { get; set; }

        public SanPham()
        {
            TinhTrang = true;
            SoLuongTon = 0;
        }
    }
}