namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class ManHinh
    {
        public int MaMH { get; set; }
        public string? TenMH { get; set; }

        // Navigation property
        public ICollection<Quyen>? Quyens { get; set; }
    }
}