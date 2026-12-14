using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongVanBangSo.Models
{
    [Table("ThongBao")]
    public class ThongBao
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaThongBao { get; set; }

        [Required(ErrorMessage = "Tiêu đề thông báo không được để trống")]
        [MaxLength(255)]
        public string TieuDe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tóm tắt không được để trống")]
        [MaxLength(500)]
        public string TomTat { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nội dung thông báo không được để trống")]
        public string NoiDung { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? TepDinhKem { get; set; }

        public DateTime NgayDang { get; set; } = DateTime.UtcNow;

        [MaxLength(100)]
        public string NguoiDang { get; set; } = "Ban Quản Trị";

        public bool HienThi { get; set; } = true;

        public int LuotXem { get; set; } = 0;
    }
}
