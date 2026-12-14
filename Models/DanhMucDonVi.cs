namespace HeThongVanBangSo.Models;

public static class DanhMucDonVi
{
    public static readonly IReadOnlyDictionary<string, string> Loai = new Dictionary<string, string>
    {
        ["DH"] = "Đại học, học viện và đơn vị đào tạo",
        ["CD"] = "Cao đẳng",
        ["TC"] = "Trung cấp",
        ["PT"] = "Phổ thông",
        ["TT"] = "Trung tâm"
    };

    public static IQueryable<DonViPhatHanh> Loc(IQueryable<DonViPhatHanh> query, string? tinhThanh, string? loaiDonVi)
    {
        if (tinhThanh == "chua-ro") query = query.Where(d => d.TinhThanh == null);
        else if (!string.IsNullOrEmpty(tinhThanh)) query = query.Where(d => d.TinhThanh == tinhThanh);
        if (!string.IsNullOrEmpty(loaiDonVi)) query = query.Where(d => d.LoaiDonVi == loaiDonVi);
        return query;
    }

    public static readonly string[] TinhThanh =
    [
        "An Giang", "Bắc Ninh", "Cà Mau", "Cao Bằng", "Cần Thơ", "Đà Nẵng",
        "Đắk Lắk", "Điện Biên", "Đồng Nai", "Đồng Tháp", "Gia Lai", "Hà Nội",
        "Hà Tĩnh", "Hải Phòng", "Huế", "Hưng Yên", "Khánh Hòa", "Lai Châu",
        "Lạng Sơn", "Lào Cai", "Lâm Đồng", "Nghệ An", "Ninh Bình", "Phú Thọ",
        "Quảng Ngãi", "Quảng Ninh", "Quảng Trị", "Sơn La", "Tây Ninh", "Thái Nguyên",
        "Thanh Hóa", "TP. Hồ Chí Minh", "Tuyên Quang", "Vĩnh Long"
    ];
}
