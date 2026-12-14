using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongVanBangSo.Models
{
    [Table("VideoHuongDan")]
    public class VideoHuongDan
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaVideo { get; set; }

        [Required(ErrorMessage = "Tiêu đề video không được để trống")]
        [MaxLength(255)]
        public string TieuDe { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? MoTa { get; set; }

        [Required(ErrorMessage = "Đường dẫn video / nhúng Youtube là bắt buộc")]
        [MaxLength(500)]
        public string UrlVideo { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? HinhDaiDien { get; set; }

        [MaxLength(20)]
        public string ThoiLuong { get; set; } = "03:30";

        public DateTime NgayDang { get; set; } = DateTime.UtcNow;

        public bool HienThi { get; set; } = true;

        public int LuotXem { get; set; } = 0;
    }
}
