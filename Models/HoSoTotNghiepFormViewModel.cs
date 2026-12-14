namespace HeThongVanBangSo.Models
{
    public record MauOption(int MaDonVi, string TenVanBang);

    public class HoSoTotNghiepFormViewModel
    {
        public long MaHoSo { get; set; }

        [System.ComponentModel.DataAnnotations.MaxLength(32)]
        public string? MaSinhVien { get; set; }
        public long MaNguoiNhan { get; set; }
        public string HoTenNguoiNhan { get; set; } = "";
        public string SoCCCD { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public int MaDonVi { get; set; }
        public string TenVanBang { get; set; } = "";
        public string? XepLoai { get; set; }
        public int? NamTotNghiep { get; set; }
        public bool TrangThai { get; set; } = true;
        /// <summary>Đã có văn bằng ban hành => khóa các trường nghiệp vụ, chỉ cho đổi trạng thái.</summary>
        public bool DaBanHanh { get; set; }
    }
}
