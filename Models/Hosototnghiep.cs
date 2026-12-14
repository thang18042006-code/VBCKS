using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HeThongVanBangSo.Models
{
    /// <summary>
    /// Hồ sơ tốt nghiệp: người nhận đã tốt nghiệp văn bằng / chứng chỉ nào, tại đơn vị phát hành nào.
    /// Một người nhận có thể có nhiều hồ sơ (cử nhân, thạc sĩ, chứng chỉ...).
    /// </summary>
    [Table("HoSoTotNghiep")]
    public class HoSoTotNghiep
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long MaHoSo { get; set; }

        [System.ComponentModel.DataAnnotations.MaxLength(32)]
        public string? MaSinhVien { get; set; }

        [Required]
        public long MaNguoiNhan { get; set; }

        [Required]
        public int MaDonVi { get; set; }

        [Required(ErrorMessage = "Tên văn bằng không được để trống")]
        [MaxLength(255)]
        public string TenVanBang { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? XepLoai { get; set; }

        public int? NamTotNghiep { get; set; }

        /// <summary>true = hồ sơ còn hiệu lực, được phép xin cấp phát</summary>
        public bool TrangThai { get; set; } = true;

        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        [ForeignKey("MaNguoiNhan")]
        [JsonIgnore]
        public virtual NguoiNhan? NguoiNhan { get; set; }

        [ForeignKey("MaDonVi")]
        [JsonIgnore]
        public virtual DonViPhatHanh? DonViPhatHanh { get; set; }
    }
}
