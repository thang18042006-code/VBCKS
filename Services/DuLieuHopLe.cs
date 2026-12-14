using System.Text.RegularExpressions;

namespace HeThongVanBangSo.Services
{
    /// <summary>Quy tắc kiểm tra dữ liệu dùng chung cho Người nhận / Hồ sơ tốt nghiệp.</summary>
    public static class DuLieuHopLe
    {
        public static readonly string[] XepLoai =
            { "Xuất sắc", "Giỏi", "Khá", "Trung bình", "Đạt" };

        public const int TuoiToiThieu = 15;
        public const int TuoiToiDa = 100;
        public const int TuoiTotNghiepToiThieu = 17;
        public const int NamTotNghiepToiThieu = 1950;

        // 63 mã tỉnh/thành trên CCCD (3 chữ số đầu)
        private static readonly HashSet<string> MaTinh = new()
        {
            "001","002","004","006","008","010","011","012","014","015","017","019","020","022","024","025","026","027",
            "030","031","033","034","035","036","037","038","040","042","044","045","046","048","049","051","052","054",
            "056","058","060","062","064","066","067","068","070","072","074","075","077","079","080","082","083","084",
            "086","087","089","091","092","093","094","095","096"
        };

        private static readonly Regex HoTenRegex = new(@"^[\p{L}][\p{L}\s.'\-]*$", RegexOptions.Compiled);

        public static bool LaXepLoaiHopLe(string? s) => !string.IsNullOrWhiteSpace(s) && XepLoai.Contains(s.Trim(), StringComparer.OrdinalIgnoreCase);

        public static string? ChuanHoaXepLoai(string? s) => XepLoai.FirstOrDefault(x => string.Equals(x, s?.Trim(), StringComparison.OrdinalIgnoreCase));

        public static string? KiemTraHoTen(string? hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "Họ tên không được để trống.";
            hoTen = hoTen.Trim();
            if (hoTen.Length < 2 || hoTen.Length > 150) return "Họ tên phải từ 2 đến 150 ký tự.";
            if (!HoTenRegex.IsMatch(hoTen)) return "Họ tên chỉ được chứa chữ cái và khoảng trắng.";
            return null;
        }

        public static string? KiemTraNgaySinh(DateTime ngaySinh)
        {
            var today = DateTime.Today;
            if (ngaySinh == default) return "Vui lòng chọn ngày sinh.";
            if (ngaySinh.Date > today) return "Ngày sinh không được ở tương lai.";
            int tuoi = today.Year - ngaySinh.Year;
            if (ngaySinh.Date > today.AddYears(-tuoi)) tuoi--;
            if (tuoi < TuoiToiThieu) return $"Người nhận phải từ {TuoiToiThieu} tuổi trở lên.";
            if (tuoi > TuoiToiDa) return $"Ngày sinh không hợp lý (quá {TuoiToiDa} tuổi).";
            return null;
        }

        /// <summary>CCCD 12 số: 3 số mã tỉnh + 1 số giới tính/thế kỷ + 2 số cuối năm sinh + 6 số ngẫu nhiên.</summary>
        public static string? KiemTraCccd(string? cccd, DateTime ngaySinh)
        {
            if (string.IsNullOrWhiteSpace(cccd)) return "Số CCCD là bắt buộc.";
            cccd = cccd.Trim();
            if (cccd.Length != 12 || !cccd.All(char.IsAsciiDigit)) return "Số CCCD phải gồm đúng 12 chữ số.";
            if (!MaTinh.Contains(cccd[..3])) return $"Mã tỉnh/thành '{cccd[..3]}' (3 số đầu) không hợp lệ.";

            int the = cccd[3] - '0';
            int namSinhTuCccd = (19 + the / 2) * 100 + int.Parse(cccd.Substring(4, 2));
            if (ngaySinh != default && namSinhTuCccd != ngaySinh.Year)
                return $"CCCD cho biết sinh năm {namSinhTuCccd}, không khớp ngày sinh đã chọn (năm {ngaySinh.Year}).";
            return null;
        }

        public static (int Min, int Max) KhoangNamTotNghiep(DateTime ngaySinh)
            => (Math.Max(NamTotNghiepToiThieu, ngaySinh.Year + TuoiTotNghiepToiThieu), DateTime.Today.Year);

        public static string? KiemTraNamTotNghiep(DateTime ngaySinh, int? nam)
        {
            if (nam == null) return "Vui lòng chọn năm tốt nghiệp.";
            var (min, max) = KhoangNamTotNghiep(ngaySinh);
            if (nam < min || nam > max) return $"Năm tốt nghiệp phải từ {min} đến {max} (theo ngày sinh của người nhận).";
            return null;
        }
    }
}
