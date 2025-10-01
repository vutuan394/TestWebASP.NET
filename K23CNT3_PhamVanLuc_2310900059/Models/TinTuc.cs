using System.ComponentModel.DataAnnotations;

namespace K23CNT3_PhamVanLuc_2310900059.Models
{
    public class TinTuc
    {
        public int MaTinTuc { get; set; }

        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(255, ErrorMessage = "Tiêu đề không được vượt quá 255 ký tự")]
        public string TieuDe { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Tóm tắt không được vượt quá 500 ký tự")]
        public string TomTat { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nội dung không được để trống")]
        public string NoiDung { get; set; } = string.Empty;

        public string HinhAnh { get; set; } = "default-news.jpg";

        public DateTime NgayDang { get; set; } = DateTime.Now;

        [StringLength(100, ErrorMessage = "Tác giả không được vượt quá 100 ký tự")]
        public string TacGia { get; set; } = "Administrator";

        public int LuotXem { get; set; } = 0;

        public bool TrangThai { get; set; } = true;
    }
}