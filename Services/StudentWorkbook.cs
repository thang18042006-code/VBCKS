using ClosedXML.Excel;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.IO.Compression;
using System.Net.Mail;

namespace HeThongVanBangSo.Services;

public class StudentWorkbook(HeThongVanBangDbContext db)
{
    private static readonly string[] Headers = ["Mã đơn vị", "Mã sinh viên", "Họ tên", "CCCD", "Ngày sinh",
        "Email", "Tên văn bằng", "Xếp loại", "Năm tốt nghiệp"];

    public async Task<byte[]> Template()
    {
        using var book = new XLWorkbook();
        var sheet = book.AddWorksheet("Sinh viên");
        for (var i = 0; i < Headers.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = Headers[i];
            sheet.Column(i + 1).Width = new[] { 16, 18, 28, 20, 18, 32, 48, 18, 20 }[i];
        }
        sheet.Column(2).Style.NumberFormat.Format = "@";
        sheet.Column(4).Style.NumberFormat.Format = "@";
        sheet.Column(5).Style.DateFormat.Format = "dd/MM/yyyy";
        var catalog = book.AddWorksheet("Danh mục");
        catalog.Cell(1,1).Value = "Mã đơn vị";
        catalog.Cell(1,2).Value = "Tên đơn vị";
        catalog.Cell(1,3).Value = "Tên văn bằng";
        catalog.Cell(1,4).Value = "Xếp loại cho phép";
        var rows = await db.MauVanBangs.AsNoTracking()
            .Where(m => m.TrangThai && m.DonViPhatHanh!.TrangThaiHoatDong)
            .Select(m => new { m.DonViPhatHanh!.MaCode, m.DonViPhatHanh.TenDonVi, m.TenVanBang })
            .Distinct().OrderBy(m => m.MaCode).ToListAsync();
        int row = 2;
        foreach (var item in rows)
        {
            catalog.Cell(row,1).Value = item.MaCode;
            catalog.Cell(row,2).Value = item.TenDonVi;
            catalog.Cell(row++,3).Value = item.TenVanBang;
        }
        for (var i = 0; i < DuLieuHopLe.XepLoai.Length; i++) catalog.Cell(i+2,4).Value = DuLieuHopLe.XepLoai[i];
        catalog.Columns(1,4).AdjustToContents();
        foreach (var ws in book.Worksheets)
        {
            var header = ws.RangeUsed()!.FirstRow().Style;
            header.Fill.BackgroundColor = XLColor.FromHtml("#15385F");
            header.Font.FontColor = XLColor.White;
            header.Font.Bold = true;
            ws.SheetView.FreezeRows(1);
        }
        using var output = new MemoryStream();
        book.SaveAs(output);
        return output.ToArray();
    }

    public async Task<(int Added, List<string> Errors)> Import(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen:true))
        {
            if (zip.Entries.Count > 500 || zip.Entries.Sum(x => x.Length) > 32 * 1024 * 1024)
                return (0, ["Tệp vượt giới hạn xử lý. Hãy chia nhỏ danh sách."]);
        }
        stream.Position = 0;
        using var book = new XLWorkbook(stream);
        if (!book.TryGetWorksheet("Sinh viên", out var sheet) ||
            Headers.Where((text, i) => sheet.Cell(1, i+1).GetString().Trim() != text).Any())
            return (0, ["Tiêu đề không đúng mẫu. Tải lại tệp mẫu và giữ tên trang Sinh viên."]);
        var last = sheet.LastRowUsed()?.RowNumber() ?? 0;
        if (last < 2 || last > 1001) return (0, ["Cần từ 1 đến 1.000 dòng dữ liệu."]);

        var units = await db.DonViPhatHanhs.AsNoTracking().Where(x => x.TrangThaiHoatDong)
            .ToDictionaryAsync(x => x.MaCode.ToUpperInvariant());
        var degrees = await db.MauVanBangs.AsNoTracking().Where(x => x.TrangThai)
            .Select(x => new { x.MaDonVi, x.TenVanBang }).ToListAsync();
        var errors = new List<string>();
        var students = new Dictionary<string,NguoiNhan>();
        var emails = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        var codes = new Dictionary<(int,string),string>();
        var profiles = new HashSet<(int,string,string)>();
        var studentCodes = new Dictionary<(int,string),string>();
        for (var row = 2; row <= last; row++)
        {
            var cells = Enumerable.Range(1, Headers.Length).Select(i => sheet.Cell(row,i)).ToArray();
            if (cells.All(c => c.IsEmpty())) continue;
            if (cells.Any(c => c.HasFormula)) { errors.Add($"Dòng {row} có công thức. Hãy dán giá trị."); continue; }
            string Read(int col) => cells[col-1].GetString().Trim();
            var code = Read(2).ToUpperInvariant();
            var name = Read(3);
            var cccd = Read(4);
            var email = Read(6);
            var degree = Read(7);
            var grade = DuLieuHopLe.ChuanHoaXepLoai(Read(8));
            var dob = cells[4].DataType == XLDataType.DateTime ? cells[4].GetDateTime().Date :
                DateTime.TryParseExact(Read(5), ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"],
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : default;
            int.TryParse(Read(9), out var year);
            void Error(string msg) => errors.Add($"Dòng {row} · {msg}");
            if (!units.TryGetValue(Read(1).ToUpperInvariant(), out var unit)) { Error("Mã đơn vị không hợp lệ."); continue; }
            int id = unit.MaDonVi;
            var invalid = DuLieuHopLe.KiemTraHoTen(name) ?? DuLieuHopLe.KiemTraNgaySinh(dob)
                ?? DuLieuHopLe.KiemTraCccd(cccd, dob) ?? DuLieuHopLe.KiemTraNamTotNghiep(dob, year);
            if (invalid != null) { Error(invalid); continue; }
            if (code.Length is 0 or > 32) { Error("Mã sinh viên cần từ 1 đến 32 ký tự."); continue; }
            if (!MailAddress.TryCreate(email, out var address) || address.Address != email || email.Length > 100)
            { Error("Email không hợp lệ."); continue; }
            if (grade == null || !degrees.Any(x => x.MaDonVi == id && x.TenVanBang == degree))
            { Error("Kiểm tra xếp loại và tên văn bằng trong Danh mục."); continue; }
            if (!students.TryGetValue(cccd, out var student))
            {
                student = await db.NguoiNhans.SingleOrDefaultAsync(n => n.SoCCCD == cccd)
                    ?? new NguoiNhan { HoTen = name, NgaySinh = dob, SoCCCD = cccd, Email = email };
                students[cccd] = student;
            }
            if (!name.Equals(student.HoTen, StringComparison.OrdinalIgnoreCase) || student.NgaySinh.Date != dob ||
                !email.Equals(student.Email, StringComparison.OrdinalIgnoreCase))
            { Error("Thông tin không khớp sinh viên đã có. Kiểm tra hồ sơ gốc."); continue; }
            if (emails.TryGetValue(email, out var owner) && owner != cccd ||
                await db.NguoiNhans.AnyAsync(n => n.Email == email && n.SoCCCD != cccd))
            { Error("Email thuộc sinh viên khác."); continue; }
            emails[email] = cccd;
            if (codes.TryGetValue((id,code), out var other) && other != cccd ||
                studentCodes.TryGetValue((id,cccd), out var prior) && prior != code ||
                await db.HoSoTotNghieps.AnyAsync(h => h.MaDonVi == id && h.MaSinhVien != null &&
                    ((h.MaSinhVien == code && h.MaNguoiNhan != student.MaNguoiNhan) ||
                    (h.MaNguoiNhan == student.MaNguoiNhan && h.MaSinhVien != code))))
            { Error("Mã sinh viên không khớp trong cùng đơn vị."); continue; }
            codes[(id,code)] = cccd;
            studentCodes[(id,cccd)] = code;
            if (!profiles.Add((id,cccd,degree.ToUpperInvariant())) ||
                await db.HoSoTotNghieps.AnyAsync(h => h.MaDonVi == id && h.MaNguoiNhan == student.MaNguoiNhan && h.TenVanBang == degree))
            { Error("Hồ sơ tốt nghiệp đã tồn tại."); continue; }
            db.HoSoTotNghieps.Add(new HoSoTotNghiep
            {
                NguoiNhan = student, MaDonVi = id, MaSinhVien = code, TenVanBang = degree,
                XepLoai = grade, NamTotNghiep = year, TrangThai = true
            });
        }
        if (errors.Count > 0) return (0, errors);
        if (profiles.Count == 0) return (0, ["Không có dòng dữ liệu."]);
        await db.SaveChangesAsync();
        return (profiles.Count, errors);
    }
}
