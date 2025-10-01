namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class CartItem
    {
        public required string MaSP { get; set; }
        public required string TenSP { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public required string HinhAnh { get; set; }
        public decimal ThanhTien => DonGia * SoLuong;
    }
}