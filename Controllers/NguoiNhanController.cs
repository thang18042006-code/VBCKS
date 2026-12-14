using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;

namespace HeThongVanBangSo.Controllers
{
    [Authorize(Roles = "NhanVien,Admin")]
    public class NguoiNhanController : Controller
    {
        private readonly HeThongVanBangDbContext _context;

        public NguoiNhanController(HeThongVanBangDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> MauExcel([FromServices] StudentWorkbook workbook) =>
            File(await workbook.Template(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SinhVien.xlsx");

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult NhapExcel() => View();

        [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> NhapExcel(IFormFile? file, [FromServices] StudentWorkbook workbook,
            [FromServices] ILogger<NguoiNhanController> logger)
        {
            if (file == null || file.Length is 0 or > 5242880 || !file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                return View(new List<string> { "Chọn tệp Excel .xlsx tối đa 5 MB." });
            try
            {
                var (added, errors) = await workbook.Import(file);
                if (errors.Count != 0) return View(errors);
                TempData["SuccessMessage"] = $"Đã nhập {added} hồ sơ tốt nghiệp.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning("Không thể nhập bảng sinh viên ({Type})", ex.GetType().Name);
                return View(new List<string> { "Không thể đọc hoặc lưu tệp. Kiểm tra định dạng và hồ sơ trùng." });
            }
        }

        public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
        {
            var profiles = _context.HoSoTotNghieps.AsQueryable();
            var students = _context.NguoiNhans.AsQueryable();
            if (!User.IsInRole("Admin"))
            {
                var user = await _context.Users.FindAsync(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
                if (user?.MaDonVi == null) return Forbid();
                profiles = profiles.Where(h => h.MaDonVi == user.MaDonVi);
                students = students.Where(n => profiles.Any(h => h.MaNguoiNhan == n.MaNguoiNhan));
            }
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                students = students.Where(n => EF.Functions.Collate(n.HoTen, "Latin1_General_100_CI_AI").Contains(tuKhoa) ||
                    n.SoCCCD.Contains(tuKhoa) || (n.Email != null && n.Email.Contains(tuKhoa)) ||
                    profiles.Any(h => h.MaNguoiNhan == n.MaNguoiNhan && (h.DonViPhatHanh!.MaCode == tuKhoa ||
                        (h.MaSinhVien != null && h.MaSinhVien.Contains(tuKhoa)))));
            }
            ViewBag.TuKhoa = tuKhoa;
            var nguoiNhans = await PagedList<NguoiNhan>.LoadAsync(students.AsNoTracking()
                .OrderBy(n => n.SoCCCD.StartsWith("000")).ThenByDescending(n => n.MaNguoiNhan), trang);
            var ids = nguoiNhans.Select(n => n.MaNguoiNhan).ToArray();
            ViewBag.SoHoSo = await profiles.Where(h => ids.Contains(h.MaNguoiNhan))
                .GroupBy(h => h.MaNguoiNhan)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            return View(nguoiNhans);
        }

        // GET: /NguoiNhan/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View(new NguoiNhan());

        // POST: /NguoiNhan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(NguoiNhan nguoiNhan)
        {
            // Xếp loại / năm TN thuộc Hồ sơ tốt nghiệp, không nhận từ form này
            nguoiNhan.XepLoai = null;
            nguoiNhan.NamTotNghiep = null;
            await KiemTraNguoiNhan(nguoiNhan, null);

            if (!ModelState.IsValid) return View(nguoiNhan);

            nguoiNhan.HoTen = nguoiNhan.HoTen.Trim();
            nguoiNhan.SoCCCD = nguoiNhan.SoCCCD.Trim();
            nguoiNhan.Email = string.IsNullOrWhiteSpace(nguoiNhan.Email) ? null : nguoiNhan.Email.Trim();
            nguoiNhan.NgaySinh = nguoiNhan.NgaySinh.Date;

            _context.NguoiNhans.Add(nguoiNhan);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã thêm người nhận '{nguoiNhan.HoTen}'. Hãy thêm hồ sơ tốt nghiệp cho người này.";
            return RedirectToAction("Create", "HoSoTotNghiep", new { maNguoiNhan = nguoiNhan.MaNguoiNhan });
        }

        // GET: /NguoiNhan/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();
            var nguoiNhan = await _context.NguoiNhans.FindAsync(id);
            if (nguoiNhan == null) return NotFound();
            return View(nguoiNhan);
        }

        // POST: /NguoiNhan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(long id, NguoiNhan nguoiNhan)
        {
            if (id != nguoiNhan.MaNguoiNhan) return NotFound();

            var entity = await _context.NguoiNhans.FindAsync(id);
            if (entity == null) return NotFound();

            await KiemTraNguoiNhan(nguoiNhan, id, entity);

            // Ngày sinh mới không được làm sai năm tốt nghiệp của các hồ sơ đã có
            if (ModelState.IsValid)
            {
                var namTN = await _context.HoSoTotNghieps.Where(h => h.MaNguoiNhan == id && h.NamTotNghiep != null)
                    .Select(h => h.NamTotNghiep!.Value).ToListAsync();
                var (min, _) = DuLieuHopLe.KhoangNamTotNghiep(nguoiNhan.NgaySinh);
                if (namTN.Any(n => n < min))
                    ModelState.AddModelError("NgaySinh", $"Ngày sinh này làm năm tốt nghiệp của hồ sơ hiện có ({namTN.Min()}) không hợp lệ. Hãy sửa hồ sơ tốt nghiệp trước.");
            }

            if (!ModelState.IsValid) return View(nguoiNhan);

            var linked = await _context.Users.SingleOrDefaultAsync(u => u.MaNguoiNhan == id);
            if (linked != null && (entity.SoCCCD != nguoiNhan.SoCCCD.Trim() ||
                !string.Equals(entity.Email, nguoiNhan.Email?.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError("", "Sinh viên đã liên kết tài khoản. Không thể đổi CCCD hoặc email tại đây.");
                return View(nguoiNhan);
            }
            if (linked != null) linked.HoTen = nguoiNhan.HoTen.Trim();
            string cccdCu = entity.SoCCCD;
            entity.HoTen = nguoiNhan.HoTen.Trim();
            entity.SoCCCD = nguoiNhan.SoCCCD.Trim();
            entity.Email = string.IsNullOrWhiteSpace(nguoiNhan.Email) ? null : nguoiNhan.Email.Trim();
            entity.NgaySinh = nguoiNhan.NgaySinh.Date;

            // Đồng bộ bản sao thông tin trên các yêu cầu đang chờ duyệt
            var choDuyet = await _context.YeuCauCapPhats
                .Where(y => y.TrangThai == "CHO_DUYET" && y.SoCCCD == cccdCu).ToListAsync();
            foreach (var y in choDuyet)
            {
                y.HoTen = entity.HoTen; y.SoCCCD = entity.SoCCCD; y.NgaySinh = entity.NgaySinh;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật thông tin '{entity.HoTen}' thành công.";
            return RedirectToAction(nameof(Index));
        }

        private async Task KiemTraNguoiNhan(NguoiNhan nn, long? loaiTruId, NguoiNhan? original = null)
        {
            // Bỏ lỗi mặc định của model để chỉ hiện thông báo tiếng Việt rõ ràng
            ModelState.Remove(nameof(NguoiNhan.XepLoai));
            ModelState.Remove(nameof(NguoiNhan.NamTotNghiep));

            var errHoTen = DuLieuHopLe.KiemTraHoTen(nn.HoTen);
            if (errHoTen != null) ModelState.AddModelError(nameof(NguoiNhan.HoTen), errHoTen);

            if (string.IsNullOrWhiteSpace(nn.Email) || nn.Email.Trim().Length > 100)
                ModelState.AddModelError("Email", "Nhập email liên hệ của sinh viên, tối đa 100 ký tự.");
            else if (await _context.NguoiNhans.AnyAsync(n => n.Email == nn.Email.Trim() && n.MaNguoiNhan != loaiTruId))
                ModelState.AddModelError("Email", "Email đã thuộc về sinh viên khác.");
            var errNs = DuLieuHopLe.KiemTraNgaySinh(nn.NgaySinh);
            if (errNs != null) ModelState.AddModelError(nameof(NguoiNhan.NgaySinh), errNs);

            // Mã giả lập được giữ nguyên khi sửa hồ sơ mẫu, không dùng khi thêm người thật.
            var keepDemoId = original != null && original.SoCCCD.StartsWith("000") &&
                original.SoCCCD == nn.SoCCCD && original.NgaySinh.Year == nn.NgaySinh.Year;
            var errCccd = keepDemoId ? null : DuLieuHopLe.KiemTraCccd(nn.SoCCCD, errNs == null ? nn.NgaySinh : default);
            if (errCccd != null) ModelState.AddModelError(nameof(NguoiNhan.SoCCCD), errCccd);
            else
            {
                string cccd = nn.SoCCCD.Trim();
                bool trung = await _context.NguoiNhans.AnyAsync(n => n.SoCCCD == cccd && (loaiTruId == null || n.MaNguoiNhan != loaiTruId));
                if (trung) ModelState.AddModelError(nameof(NguoiNhan.SoCCCD), $"Số CCCD '{cccd}' đã tồn tại trong hệ thống.");
            }
        }
    }
}
