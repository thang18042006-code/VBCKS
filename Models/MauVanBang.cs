using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HeThongVanBangSo.Models
{
    [Table("MauVanBang")]
    public class MauVanBang
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaMau { get; set; }

        [Required]
        public int MaDonVi { get; set; }

        [Required(ErrorMessage = "Tên mẫu văn bằng không được để trống")]
        [MaxLength(255)]
        public string TenMau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên văn bằng không được để trống")]
        [MaxLength(255)]
        public string TenVanBang { get; set; } = string.Empty;

        [MaxLength(500)]
        public string DuongDanFileMauWord { get; set; } = string.Empty;

        [MaxLength(500)]
        public string DuongDanFileMauPdf { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? MoTa { get; set; }

        public bool TrangThai { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        [ForeignKey("MaDonVi")]
        public virtual DonViPhatHanh? DonViPhatHanh { get; set; }

        [JsonIgnore]
        public virtual ICollection<VanBangChungChi> DanhSachVanBang { get; set; } = new List<VanBangChungChi>();
    }
}
