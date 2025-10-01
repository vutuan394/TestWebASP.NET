namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class Quyen
    {
        public int MaQuyen { get; set; }
        public int? MaMH { get; set; }
        public required string MaNhom { get; set; }

        // Navigation properties
        public required ManHinh ManHinh { get; set; }
        public required NhomNguoiDung NhomNguoiDung { get; set; }
    }
}