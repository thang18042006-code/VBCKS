using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongVanBangSo.Models
{
    [Table("VanBanQPPL")]
    public class VanBanQPPL
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaVanBan { get; set; }

        [Required(ErrorMessage = "Số hiệu văn bản không được để trống")]
        [MaxLength(100)]
        public string SoHieu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên văn bản không được để trống")]
        [MaxLength(500)]
        public string TenVanBan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cơ quan ban hành là bắt buộc")]
        [MaxLength(255)]
        public string CoQuanBanHanh { get; set; } = "Bộ Giáo dục và Đào tạo";

        [MaxLength(100)]
        public string LoaiVanBan { get; set; } = "Thông tư";

        [Required]
        [Column(TypeName = "date")]
        public DateTime NgayBanHanh { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "date")]
        public DateTime? NgayHieuLuc { get; set; }

        [MaxLength(1000)]
        public string TrichYeu { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? DuongDanFilePdf { get; set; }

        public bool HienThi { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;
    }
}
