using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;

namespace HeThongVanBangSo.Controllers
{
    [Authorize(Roles = "NhanVien,Admin,Approver")]
    public class VanBangChungChiController : Controller
    {
        private readonly HeThongVanBangDbContext _context;
        private readonly ISignatureService _signatureService;
        private readonly IVanBangTemplateService _templateService;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<NguoiDung> _userManager;

        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
        private static readonly string[] AllowedExtensions = { ".pdf" };

        public VanBangChungChiController(
            HeThongVanBangDbContext context,
            ISignatureService signatureService,
            IVanBangTemplateService templateService,
            IWebHostEnvironment env,
            UserManager<NguoiDung> userManager)
        {
            _context = context;
            _signatureService = signatureService;
            _templateService = templateService;
            _env = env;
            _userManager = userManager;
        }

        private async Task<IQueryable<VanBangChungChi>> VanBangTheoQuyenAsync()
        {
            var docs = _context.VanBangChungChis.AsQueryable();
            if (!User.IsInRole("NhanVien")) return docs;
            var unit = (await _userManager.GetUserAsync(User))?.MaDonVi;
            return docs.Where(v => unit != null && v.MaDonVi == unit);
        }

        public async Task<IActionResult> Index()
        {
            var query = (await VanBangTheoQuyenAsync())
                .Include(v => v.DonViPhatHanh)
                .Include(v => v.NguoiNhan);

            var vanBangs = await query.OrderByDescending(v => v.NgayTao).ToListAsync();
            return View(vanBangs);
        }

        // GET: /VanBangChungChi/Create
        public async Task<IActionResult> Create(long? maNguoiNhan, string? tenVanBang, int? maDonVi)
        {
            var user = await _userManager.GetUserAsync(User);
            bool isNhanVien = User.IsInRole("NhanVien");
            if (isNhanVien && user?.MaDonVi == null) return Forbid();

            // Nếu là nhân viên thì khóa cố định theo đơn vị của nhân viên
            if (isNhanVien && user?.MaDonVi.HasValue == true)
            {
                maDonVi = user.MaDonVi.Value;
            }

            // Danh sách đơn vị (nếu là nhân viên thì chỉ thấy đơn vị mình)
            var queryDonVi = _context.DonViPhatHanhs.Where(d => d.TrangThaiHoatDong);
            if (isNhanVien && user?.MaDonVi.HasValue == true)
            {
                queryDonVi = queryDonVi.Where(d => d.MaDonVi == user.MaDonVi.Value);
            }
            var danhSachDonVi = await queryDonVi.OrderBy(d => d.TenDonVi).ToListAsync();
            ViewBag.DanhSachDonVi = danhSachDonVi;

            // Lấy đơn vị hiệu lực
            int effectiveDonVi = maDonVi ?? danhSachDonVi.FirstOrDefault()?.MaDonVi ?? 0;

            // Danh sách mẫu văn bằng của đơn vị
            ViewBag.DanhSachMauVanBang = await _context.MauVanBangs
                .Where(m => (effectiveDonVi == 0 || m.MaDonVi == effectiveDonVi) && m.TrangThai)
                .OrderBy(m => m.TenVanBang)
                .ToListAsync();

            ViewBag.IsLockedDonVi = isNhanVien || (maDonVi.HasValue && maDonVi.Value > 0);
            ViewBag.SelectedMaDonVi = effectiveDonVi;
            ViewBag.SelectedMaNguoiNhan = maNguoiNhan;
            ViewBag.SelectedTenVanBang = tenVanBang ?? "";

            // Lấy MaCode đơn vị để client sinh số hiệu đúng định dạng
            var donViHienTai = danhSachDonVi.FirstOrDefault(d => d.MaDonVi == effectiveDonVi);
            ViewBag.MaCodeDonVi = donViHienTai?.MaCode ?? "";

            return View();
        }

        // GET: /VanBangChungChi/TimKiemHoSoAdmin?tuKhoa=...&maDonVi=...
        // API tìm hồ sơ tốt nghiệp: trả về (người nhận + hồ sơ) để trang Create dùng autocomplete
        [HttpGet]
        public async Task<IActionResult> TimKiemHoSoAdmin(string? tuKhoa, int? maDonVi)
        {
            var user = await _userManager.GetUserAsync(User);
            bool isNhanVien = User.IsInRole("NhanVien");
            if (isNhanVien && user?.MaDonVi == null) return Forbid();

            var query = _context.HoSoTotNghieps
                .AsNoTracking()
                .Include(h => h.NguoiNhan)
                .Include(h => h.DonViPhatHanh)
                .Where(h => h.TrangThai && h.DonViPhatHanh!.TrangThaiHoatDong);

            // Nhân viên chỉ thấy hồ sơ của đơn vị mình
            if (isNhanVien && user?.MaDonVi.HasValue == true)
                query = query.Where(h => h.MaDonVi == user.MaDonVi.Value);
            else if (maDonVi.HasValue && maDonVi.Value > 0)
                query = query.Where(h => h.MaDonVi == maDonVi.Value);

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                query = query.Where(h =>
                    EF.Functions.Collate(h.NguoiNhan!.HoTen, "Latin1_General_100_CI_AI").Contains(tuKhoa) ||
                    h.NguoiNhan!.SoCCCD.Contains(tuKhoa) ||
                    (h.MaSinhVien != null && h.MaSinhVien.Contains(tuKhoa)));
            }

            var rows = await query
                .OrderBy(h => h.NguoiNhan!.HoTen).ThenBy(h => h.TenVanBang)
                .Select(h => new
                {
                    h.MaHoSo,
                    h.MaSinhVien,
                    h.MaNguoiNhan,
                    HoTen = h.NguoiNhan!.HoTen,
                    SoCCCD = h.NguoiNhan.SoCCCD,
                    NgaySinh = h.NguoiNhan.NgaySinh,
                    Email = h.NguoiNhan.Email,
                    h.MaDonVi,
                    TenDonVi = h.DonViPhatHanh!.TenDonVi,
                    MaCodeDonVi = h.DonViPhatHanh.MaCode,
                    h.TenVanBang,
                    h.XepLoai,
                    h.NamTotNghiep
                })
                .Take(50)
                .ToListAsync();

            var nguoiNhanIds = rows.Select(r => r.MaNguoiNhan).Distinct().ToList();
            var daCapList = await _context.VanBangChungChis
                .AsNoTracking()
                .Where(v => nguoiNhanIds.Contains(v.MaNguoiNhan) && v.TrangThai == "HOP_LE")
                .Select(v => new { v.MaNguoiNhan, v.MaDonVi, v.TenVanBang, v.SoHieu, v.MaVanBang, v.TrangThaiDuyet })
                .ToListAsync();

            return Json(rows.Select(r =>
            {
                var daCap = daCapList.FirstOrDefault(v =>
                    v.MaNguoiNhan == r.MaNguoiNhan && v.MaDonVi == r.MaDonVi && v.TenVanBang == r.TenVanBang);
                return new
                {
                    maHoSo = r.MaHoSo,
                    maSinhVien = r.MaSinhVien,
                    maNguoiNhan = r.MaNguoiNhan,
                    hoTen = r.HoTen,
                    soCCCD = r.SoCCCD,
                    ngaySinh = r.NgaySinh.ToString("dd/MM/yyyy"),
                    email = r.Email ?? "",
                    maDonVi = r.MaDonVi,
                    tenDonVi = r.TenDonVi,
                    maCodeDonVi = r.MaCodeDonVi,
                    tenVanBang = r.TenVanBang,
                    xepLoai = r.XepLoai ?? "",
                    namTotNghiep = r.NamTotNghiep,
                    daCapSoHieu = daCap?.SoHieu ?? "",
                    daBanHanh = daCap?.TrangThaiDuyet == TrangThaiPhanLuong.DaBanHanh,
                    daCapMaVanBang = daCap?.MaVanBang
                };
            }));
        }

        // GET: /VanBangChungChi/GetMaCodeDonVi?maDonVi=...
        // Trả về MaCode đơn vị để client sinh số hiệu đúng
        [HttpGet]
        public async Task<IActionResult> GetMaCodeDonVi(int maDonVi)
        {
            var dv = await _context.DonViPhatHanhs
                .Where(d => d.MaDonVi == maDonVi && d.TrangThaiHoatDong)
                .Select(d => new { d.MaCode, d.TenDonVi })
                .FirstOrDefaultAsync();
            if (dv == null) return NotFound();
            return Json(new { maCode = dv.MaCode, tenDonVi = dv.TenDonVi });
        }


        // POST: /VanBangChungChi/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int maDonVi, 
            long maNguoiNhan, 
            string tenVanBang, 
            string? soHieu, 
            DateTime ngayCap, 
            string? xepLoai,
            int? namTotNghiep,
            string? noiSinh, 
            bool tuDongSinhPdf, 
            IFormFile? fileVanBang,
            string? actionType)
        {
            // Load lại danh sách cho dropdown khi cần trả về View
            async Task LoadViewBags()
            {
                var queryDonVi = _context.DonViPhatHanhs.Where(d => d.TrangThaiHoatDong);
                var user = await _userManager.GetUserAsync(User);
                bool isNhanVien = user != null && await _userManager.IsInRoleAsync(user, "NhanVien");
                if (isNhanVien && user?.MaDonVi.HasValue == true)
                {
                    queryDonVi = queryDonVi.Where(d => d.MaDonVi == user.MaDonVi.Value);
                }

                ViewBag.DanhSachDonVi = await queryDonVi.OrderBy(d => d.TenDonVi).ToListAsync();
                ViewBag.DanhSachMauVanBang = await _context.MauVanBangs
                    .Where(m => (maDonVi == 0 || m.MaDonVi == maDonVi) && m.TrangThai)
                    .OrderBy(m => m.TenVanBang)
                    .ToListAsync();
                ViewBag.SelectedMaDonVi = maDonVi;
                ViewBag.SelectedMaNguoiNhan = maNguoiNhan;
                ViewBag.SelectedTenVanBang = tenVanBang;
                ViewBag.IsLockedDonVi = isNhanVien || maDonVi > 0;
            }

            // Nhân viên chỉ được cấp cho đơn vị của mình
            var currentUser = await _userManager.GetUserAsync(User);
            if (User.IsInRole("NhanVien"))
            {
                if (currentUser?.MaDonVi == null) return Forbid();
                maDonVi = currentUser.MaDonVi.Value;
            }

            // 1. Kiểm tra đơn vị
            if (maDonVi <= 0)
            {
                var firstDonVi = await _context.DonViPhatHanhs.FirstOrDefaultAsync(d => d.TrangThaiHoatDong);
                if (firstDonVi != null) maDonVi = firstDonVi.MaDonVi;
            }

            var donVi = await _context.DonViPhatHanhs.FindAsync(maDonVi);
            if (donVi == null || !donVi.TrangThaiHoatDong)
            {
                TempData["ErrorMessage"] = "Đơn vị phát hành không tồn tại hoặc đã ngừng hoạt động.";
                await LoadViewBags();
                return View();
            }

            // Chỉ cấp từ hồ sơ đã được nhà trường lưu và đang có hiệu lực.
            var tenVanBangTrim = tenVanBang?.Trim() ?? "";
            var hoSoTN = await _context.HoSoTotNghieps.AsNoTracking()
                .Include(h => h.NguoiNhan)
                .FirstOrDefaultAsync(h => h.TrangThai && h.MaDonVi == maDonVi &&
                    h.MaNguoiNhan == maNguoiNhan && h.TenVanBang == tenVanBangTrim);
            if (hoSoTN?.NguoiNhan == null)
            {
                TempData["ErrorMessage"] = "Hãy chọn hồ sơ tốt nghiệp hợp lệ của trường đang cấp văn bằng.";
                await LoadViewBags();
                return View();
            }
            var nguoiNhan = hoSoTN.NguoiNhan;
            tenVanBangTrim = hoSoTN.TenVanBang;
            tenVanBang = tenVanBangTrim;
            xepLoai = hoSoTN.XepLoai;
            namTotNghiep = hoSoTN.NamTotNghiep;

            // Chặn cấp trùng văn bằng đang còn hiệu lực (HOP_LE) cho cùng người nhận + đơn vị + tên văn bằng
            var vanBangTonTai = await _context.VanBangChungChis
                .AsNoTracking()
                .FirstOrDefaultAsync(v =>
                    v.MaNguoiNhan == nguoiNhan.MaNguoiNhan &&
                    v.MaDonVi == maDonVi &&
                    v.TenVanBang == tenVanBangTrim &&
                    v.TrangThai == "HOP_LE");
            if (vanBangTonTai != null)
            {
                TempData["ErrorMessage"] = vanBangTonTai.TrangThaiDuyet != TrangThaiPhanLuong.DaBanHanh
                    ? $"Đã có dự thảo {vanBangTonTai.SoHieu}. Hãy mở danh sách chờ ký."
                    : $"Người nhận '{nguoiNhan.HoTen}' đã được cấp văn bằng '{tenVanBangTrim}' tại đơn vị này (Số hiệu: {vanBangTonTai.SoHieu}). Nếu cần cấp lại, vui lòng thu hồi văn bằng cũ trước.";
                await LoadViewBags();
                return View();
            }

            // Sinh số hiệu với MaCode đơn vị, đảm bảo không trùng
            if (string.IsNullOrWhiteSpace(soHieu))
            {
                do { soHieu = $"VB-{donVi.MaCode}-{DateTime.Now.Year}-{Random.Shared.Next(1000, 9999)}"; }
                while (await _context.VanBangChungChis.AnyAsync(v => v.SoHieu == soHieu));
            }
            soHieu = soHieu.Trim();

            if (soHieu.Length > 50 || ngayCap == default)
            {
                TempData["ErrorMessage"] = "Cần nhập ngày cấp và số hiệu tối đa 50 ký tự.";
                await LoadViewBags();
                return View();
            }
            // Kiểm tra trùng số hiệu (nếu người dùng tự nhập)
            if (await _context.VanBangChungChis.AnyAsync(v => v.SoHieu == soHieu))
            {
                TempData["ErrorMessage"] = "Số hiệu đã được sử dụng. Vui lòng nhập số khác.";
                await LoadViewBags();
                return View();
            }

            // 4. Validate file nếu tải thủ công
            if (!tuDongSinhPdf)
            {
                if (fileVanBang == null || fileVanBang.Length == 0)
                {
                    TempData["ErrorMessage"] = "Vui lòng đính kèm tệp tin văn bằng (PDF) hoặc tích chọn 'Tự động tạo file PDF Bản Trình Ký'.";
                    await LoadViewBags();
                    return View();
                }

                if (fileVanBang.Length > MaxFileSize)
                {
                    TempData["ErrorMessage"] = "Kích thước tệp tin vượt quá giới hạn 10 MB.";
                    await LoadViewBags();
                    return View();
                }

                string ext = Path.GetExtension(fileVanBang.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(ext))
                {
                    TempData["ErrorMessage"] = "Chỉ chấp nhận tệp tin định dạng PDF.";
                    await LoadViewBags();
                    return View();
                }
            }

            // 5. Lấy hoặc tự động tạo Khóa Ký Số RSA 2048-bit cho đơn vị (Không bao giờ báo lỗi thiếu khóa)
            var khoaKy = await _context.KhoaKySos
                .Where(k => k.MaDonVi == maDonVi && k.TrangThai && k.NgayHetHan > DateTime.UtcNow)
                .OrderByDescending(k => k.MaKhoa)
                .FirstOrDefaultAsync();

            if (khoaKy == null)
            {
                var keyPair = _signatureService.GenerateRsaKeyPair(2048);
                khoaKy = new KhoaKySo
                {
                    MaDonVi = maDonVi,
                    PublicKeyText = keyPair.PublicKey,
                    PrivateKeyMaHoa = keyPair.PrivateKey,
                    NgayHetHan = DateTime.UtcNow.AddYears(10),
                    TrangThai = true
                };
                _context.KhoaKySos.Add(khoaKy);
                await _context.SaveChangesAsync();
            }

            // 6. Lưu file vào Drafts
            string draftsFolder = Path.Combine(_env.ContentRootPath, "Uploads", "Drafts");
            if (!Directory.Exists(draftsFolder)) Directory.CreateDirectory(draftsFolder);

            string safeFileName;
            string draftFilePath;

            if (tuDongSinhPdf)
            {
                safeFileName = $"Draft_{Guid.NewGuid():N}.pdf";
                draftFilePath = Path.Combine(draftsFolder, safeFileName);

                byte[] pdfBytes = _templateService.GenerateVanBangDraftPdfBytes(
                    donVi.TenDonVi,
                    soHieu,
                    nguoiNhan.HoTen,
                    nguoiNhan.NgaySinh,
                    tenVanBang.Trim(),
                    xepLoai ?? "",
                    namTotNghiep ?? ngayCap.Year,
                    ngayCap
                );

                await System.IO.File.WriteAllBytesAsync(draftFilePath, pdfBytes);
            }
            else
            {
                safeFileName = $"Draft_{Guid.NewGuid():N}.pdf";
                draftFilePath = Path.Combine(draftsFolder, safeFileName);
                
                using (var stream = new FileStream(draftFilePath, FileMode.Create))
                {
                    await fileVanBang!.CopyToAsync(stream);
                }
            }

            string duongDanDraft = $"/Uploads/Drafts/{safeFileName}";

            // 7. Tạo đối tượng văn bằng
            var vanBang = new VanBangChungChi
            {
                MaDonVi = maDonVi,
                MaNguoiNhan = nguoiNhan.MaNguoiNhan,
                MaKhoa = khoaKy.MaKhoa,
                TenVanBang = tenVanBang.Trim(),
                SoHieu = soHieu,
                FilePath_Draft = duongDanDraft,
                TrangThaiDuyet = TrangThaiPhanLuong.DuThao,
                DuongDanFileDaKy = "",
                ChuKySo = "",
                MaBamSHA256 = "0000000000000000000000000000000000000000000000000000000000000000",
                NgayCap = ngayCap.Date,
                XepLoai = xepLoai,
                NamTotNghiep = namTotNghiep,
                TrangThai = "HOP_LE",
                NgayTao = DateTime.UtcNow
            };

            _context.VanBangChungChis.Add(vanBang);
            await _context.SaveChangesAsync();

            if (actionType == "sign")
                return await ApproveAndSign(vanBang.MaVanBang);
            TempData["SuccessMessage"] = $"Đã tạo dự thảo {vanBang.SoHieu}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveAndSign(long id)
        {
            var result = await SignOne(id);
            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        // GET: /VanBangChungChi/ApprovalList
        [Authorize(Roles = "Admin,Approver,NhanVien")]
        public async Task<IActionResult> ApprovalList()
        {
            var query = (await VanBangTheoQuyenAsync())
                .Include(v => v.DonViPhatHanh)
                .Include(v => v.NguoiNhan)
                .Where(v => v.TrangThai == "HOP_LE" && (v.TrangThaiDuyet == TrangThaiPhanLuong.DuThao || v.TrangThaiDuyet == TrangThaiPhanLuong.ChoKyChinhThuc));

            var vanBangs = await query.OrderByDescending(v => v.NgayTao).ToListAsync();
            return View(vanBangs);
        }

        private record SignResult(long Id, bool Success, string Message, string? SignedFilePath = null);

        private async Task<SignResult> SignOne(long id)
        {
            var docs = (await VanBangTheoQuyenAsync()).Where(v => v.MaVanBang == id && v.TrangThai == "HOP_LE" &&
                (v.TrangThaiDuyet == TrangThaiPhanLuong.DuThao || v.TrangThaiDuyet == TrangThaiPhanLuong.ChoKyChinhThuc));
            var draft = await docs.AsNoTracking().Include(v => v.KhoaKySo).Include(v => v.DonViPhatHanh).SingleOrDefaultAsync();
            if (draft == null) return new(id, false, "Hồ sơ không thuộc danh sách chờ ký của bạn.");
            var key = draft.KhoaKySo;
            if (draft.DonViPhatHanh?.TrangThaiHoatDong != true || key == null || key.MaDonVi != draft.MaDonVi ||
                !key.TrangThai || key.NgayHetHan <= DateTime.UtcNow)
                return new(id, false, "Đơn vị hoặc khóa ký không còn hiệu lực.");

            var input = Path.Combine(_env.ContentRootPath, "Uploads", "Drafts", Path.GetFileName(draft.FilePath_Draft));
            if (!System.IO.File.Exists(input)) return new(id, false, "Không tìm thấy tệp dự thảo.");
            var name = $"Signed_{Guid.NewGuid():N}.pdf";
            var output = Path.Combine(_env.ContentRootPath, "Uploads", "Certificates", name);
            var path = "/Uploads/Certificates/" + name;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(output)!);
                using var cert = _signatureService.CreateCertificateFromPrivateKey(key.PrivateKeyMaHoa, draft.DonViPhatHanh.TenDonVi);
                if (!_signatureService.SignPdfFile(input, output, cert, "Phê duyệt cấp phát văn bằng", "Việt Nam"))
                    return new(id, false, "Không thể nhúng chữ ký vào tệp PDF.");
                var bytes = await System.IO.File.ReadAllBytesAsync(output);
                var hash = _signatureService.ComputeSha256Hash(bytes);
                var signature = _signatureService.SignData(bytes, key.PrivateKeyMaHoa);
                // Kiểm tra lại trạng thái trong lệnh ghi để tránh ghi đè nếu hai người cùng duyệt.
                var written = await docs.Where(v => v.MaKhoa == draft.MaKhoa && v.FilePath_Draft == draft.FilePath_Draft)
                    .ExecuteUpdateAsync(u => u.SetProperty(v => v.FilePath_Signed, path)
                        .SetProperty(v => v.DuongDanFileDaKy, path)
                        .SetProperty(v => v.TrangThaiDuyet, TrangThaiPhanLuong.DaBanHanh)
                        .SetProperty(v => v.MaBamSHA256, hash)
                        .SetProperty(v => v.ChuKySo, signature));
                if (written == 1) return new(id, true, $"Đã ký và ban hành {draft.SoHieu}.", path);
                System.IO.File.Delete(output);
                return new(id, false, "Trạng thái hồ sơ đã thay đổi. Vui lòng tải lại.");
            }
            catch (Exception error)
            {
                HttpContext.RequestServices.GetRequiredService<ILogger<VanBangChungChiController>>()
                    .LogError(error, "Lỗi khi ký văn bằng {Id}", id);
                return new(id, false, "Ký không thành công. Vui lòng kiểm tra lại tệp và khóa ký.");
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveAndSignAjax(long id) => Json(await SignOne(id));

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> BatchApproveAndSign([FromBody] List<long>? selectedIds)
        {
            if (selectedIds == null || selectedIds.Count == 0)
                return Json(new { success = false, message = "Vui lòng chọn ít nhất một văn bằng." });

            var results = new List<SignResult>();
            foreach (var id in selectedIds.Distinct())
                results.Add(await SignOne(id));
            var count = results.Count(r => r.Success);
            return Json(new { success = count == results.Count, results,
                message = $"Ký thành công {count}/{results.Count} hồ sơ. Còn {results.Count - count} hồ sơ chưa ký." });
        }

        // GET: /VanBangChungChi/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var vanBang = await (await VanBangTheoQuyenAsync())
                .Include(v => v.DonViPhatHanh)
                .Include(v => v.NguoiNhan)
                .Include(v => v.KhoaKySo)
                .FirstOrDefaultAsync(v => v.MaVanBang == id);

            if (vanBang == null) return NotFound();

            return View(vanBang);
        }

        // POST: /VanBangChungChi/ThuHoi/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ThuHoi(long id, string? lyDo)
        {
            var vanBang = await _context.VanBangChungChis.FindAsync(id);
            if (vanBang == null) return NotFound();

            if (vanBang.TrangThai == "THU_HOI" || vanBang.TrangThaiDuyet != TrangThaiPhanLuong.DaBanHanh)
            {
                TempData["ErrorMessage"] = "Chỉ có thể thu hồi văn bằng đã ban hành và còn hiệu lực.";
                return RedirectToAction(nameof(Index));
            }

            vanBang.TrangThai = "THU_HOI";
            vanBang.TrangThaiDuyet = TrangThaiPhanLuong.ThuHoi;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Văn bằng số hiệu '{vanBang.SoHieu}' đã bị thu hồi. Lý do: {lyDo ?? "Không nêu rõ"}";
            return RedirectToAction(nameof(Index));
        }
    }
}
