using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongVanBangSo.Models
{
    [Table("MucGioiThieu")]
    public class MucGioiThieu
    {
        [Key]
        public int MaMuc { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề mục giới thiệu")]
        [StringLength(250)]
        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Biểu tượng (Icon Bootstrap)")]
        public string IconClass { get; set; } = "bi-info-circle";

        [Display(Name = "Thứ tự hiển thị")]
        public int ThuTu { get; set; } = 1;

        [Display(Name = "Hiển thị công khai")]
        public bool TrangThai { get; set; } = true;

        [Display(Name = "Ngày cập nhật")]
        public DateTime NgayCapNhat { get; set; } = DateTime.UtcNow;
    }
}
