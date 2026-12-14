using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace HeThongVanBangSo.Controllers
{
    [Authorize]
    public class YeuCauCapPhatController : Controller
    {
        private readonly HeThongVanBangDbContext _context;
        private readonly UserManager<NguoiDung> _userManager;
        private readonly ISignatureService _signatureService;
        private readonly IVanBangTemplateService _templateService;
        private readonly IWebHostEnvironment _env;

        public YeuCauCapPhatController(
            HeThongVanBangDbContext context, 
            UserManager<NguoiDung> userManager,
            ISignatureService signatureService,
            IVanBangTemplateService templateService,
            IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _signatureService = signatureService;
            _templateService = templateService;
            _env = env;
        }

        // ================= CHO SINH VIÊN / CHỦ VĂN BẰNG =================

        // GET: /YeuCauCapPhat
        [Authorize(Roles = "ChuVanBang")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.MaNguoiNhan == null) return RedirectToAction("Register", "Account");
            var student = await _context.NguoiNhans.AsNoTracking()
                .Include(n => n.DanhSachHoSo).ThenInclude(h => h.DonViPhatHanh)
                .Include(n => n.DanhSachVanBang).ThenInclude(v => v.DonViPhatHanh)
                .AsSplitQuery().SingleAsync(n => n.MaNguoiNhan == user.MaNguoiNhan);

            ViewBag.AvailablePdfs = student.DanhSachVanBang
                .Where(v => CertificateFile(v) != null).Select(v => v.MaVanBang).ToHashSet();
            ViewBag.Requests = await _context.YeuCauCapPhats.AsNoTracking()
                .Include(y => y.DonViPhatHanh)
                .Where(y => y.NguoiDungId == user.Id && y.HoSoTotNghiep!.MaNguoiNhan == student.MaNguoiNhan
                    && y.SoCCCD == student.SoCCCD)
                .OrderByDescending(y => y.NgayYeuCau).ToListAsync();
            Response.Headers.CacheControl = "no-store";
            return View(student);
        }

        private static string SanitizeFileNamePart(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "";
            string replaced = input.Replace('Đ', 'D').Replace('đ', 'd').Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder(replaced.Length);
            foreach (char c in replaced)
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            string ascii = sb.ToString().Normalize(System.Text.NormalizationForm.FormC);
            ascii = System.Text.RegularExpressions.Regex.Replace(ascii.Trim(), @"\s+", "_");
            ascii = System.Text.RegularExpressions.Regex.Replace(ascii, @"[^a-zA-Z0-9_\-]", "");
            return System.Text.RegularExpressions.Regex.Replace(ascii, @"_+", "_").Trim('_');
        }

        [HttpGet, Authorize(Roles = "ChuVanBang")]
        public IActionResult Create() => RedirectToAction(nameof(Index));

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "ChuVanBang")]
        public async Task<IActionResult> Create(long maHoSo)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.MaNguoiNhan == null) return RedirectToAction("Register", "Account");
            var userId = user.Id;
            var hoSo = await _context.HoSoTotNghieps
                .Include(h => h.NguoiNhan)
                .SingleOrDefaultAsync(h => h.MaHoSo == maHoSo && h.MaNguoiNhan == user.MaNguoiNhan &&
                    h.TrangThai && h.DonViPhatHanh!.TrangThaiHoatDong);
            if (hoSo?.NguoiNhan == null) return NotFound();
            var emailNhan = hoSo.NguoiNhan.Email ?? user.Email;
            if (string.IsNullOrWhiteSpace(emailNhan) || emailNhan.Length > 100)
            {
                TempData["ErrorMessage"] = "Hãy liên hệ nhà trường cập nhật email.";
                return RedirectToAction(nameof(Index));
            }
            if (await _context.YeuCauCapPhats.AnyAsync(y => y.NguoiDungId == userId &&
                    y.MaHoSo == maHoSo && y.TrangThai == "CHO_DUYET") ||
                await _context.VanBangChungChis.AnyAsync(v => v.MaNguoiNhan == hoSo.MaNguoiNhan &&
                    v.MaDonVi == hoSo.MaDonVi && v.TenVanBang == hoSo.TenVanBang &&
                    v.TrangThai != "THU_HOI" && v.TrangThaiDuyet != TrangThaiPhanLuong.ThuHoi))
            {
                TempData["ErrorMessage"] = "Hồ sơ đang được xử lý hoặc đã cấp văn bằng. Hãy kiểm tra lịch sử.";
                return RedirectToAction(nameof(Index));
            }

            var nguoiNhan = hoSo.NguoiNhan;
            var yeuCau = new YeuCauCapPhat
            {
                NguoiDungId = userId,
                MaHoSo = hoSo.MaHoSo,
                MaDonVi = hoSo.MaDonVi,                 // Từ hồ sơ
                TenVanBang = hoSo.TenVanBang,           // Từ hồ sơ
                HoTen = nguoiNhan.HoTen,                // Từ CSDL
                SoCCCD = nguoiNhan.SoCCCD,              // Từ CSDL
                NgaySinh = nguoiNhan.NgaySinh,          // Từ CSDL
                XepLoai = hoSo.XepLoai ?? nguoiNhan.XepLoai,
                NamTotNghiep = hoSo.NamTotNghiep ?? nguoiNhan.NamTotNghiep,
                Email = emailNhan,
                TrangThai = "CHO_DUYET",
                NgayYeuCau = DateTime.UtcNow
            };

            _context.YeuCauCapPhats.Add(yeuCau);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã gửi yêu cầu cấp phát \"{hoSo.TenVanBang}\" cho {nguoiNhan.HoTen}. Vui lòng chờ phản hồi.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /YeuCauCapPhat/DownloadVanBang/5
        [HttpGet]
        [Authorize(Roles = "ChuVanBang,NhanVien,Admin")]
        public async Task<IActionResult> DownloadVanBang(long id, bool inline = false)
        {
            var request = await _context.YeuCauCapPhats.AsNoTracking()
                .Include(y => y.HoSoTotNghiep)
                .SingleOrDefaultAsync(y => y.MaYeuCau == id && y.TrangThai == "DA_DUYET");
            if (request?.HoSoTotNghiep == null) return NotFound();
            if (User.IsInRole("ChuVanBang") && request.NguoiDungId != _userManager.GetUserId(User))
                return Forbid();
            var cert = await _context.VanBangChungChis
                .Where(v => v.MaNguoiNhan == request.HoSoTotNghiep.MaNguoiNhan &&
                    v.MaDonVi == request.MaDonVi && v.TenVanBang == request.TenVanBang &&
                    v.NguoiNhan!.SoCCCD == request.SoCCCD && v.TrangThaiDuyet == TrangThaiPhanLuong.DaBanHanh &&
                    v.TrangThai != "THU_HOI")
                .OrderByDescending(v => v.MaVanBang).FirstOrDefaultAsync();
            return cert == null ? NotFound() : await DownloadCertificate(cert.MaVanBang, inline);
        }

        private string? CertificateFile(VanBangChungChi cert)
        {
            var path = string.IsNullOrEmpty(cert.FilePath_Signed) ? cert.DuongDanFileDaKy : cert.FilePath_Signed;
            var file = Path.GetFileName(path);
            if (string.IsNullOrEmpty(file) || path != $"/Uploads/Certificates/{file}" ||
                !file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) return null;
            return System.IO.File.Exists(Path.Combine(_env.ContentRootPath, "Uploads", "Certificates", file)) ? file : null;
        }

        [HttpGet, Authorize(Roles = "ChuVanBang,NhanVien,Admin,Approver")]
        public async Task<IActionResult> DownloadCertificate(long id, bool inline = false)
        {
            var cert = await _context.VanBangChungChis.AsNoTracking()
                .SingleOrDefaultAsync(v => v.MaVanBang == id && v.TrangThaiDuyet == TrangThaiPhanLuong.DaBanHanh &&
                    v.TrangThai != "THU_HOI");
            var file = cert == null ? null : CertificateFile(cert);
            return file == null ? NotFound() : await Pdf("Certificates", file, inline);
        }

        [HttpGet("/Uploads/{folder}/{file}"), Authorize(Roles = "ChuVanBang,NhanVien,Admin,Approver")]
        public async Task<IActionResult> Pdf(string folder, string file, bool inline = true)
        {
            if ((folder != "Drafts" && folder != "Certificates") || file != Path.GetFileName(file) ||
                !file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) return NotFound();
            var relative = $"/Uploads/{folder}/{file}";
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            var docs = _context.VanBangChungChis.AsNoTracking();
            if (User.IsInRole("ChuVanBang"))
            {
                if (user.MaNguoiNhan == null || folder != "Certificates") return NotFound();
                docs = docs.Where(v => v.MaNguoiNhan == user.MaNguoiNhan &&
                    v.TrangThaiDuyet == TrangThaiPhanLuong.DaBanHanh && v.TrangThai != "THU_HOI");
            }
            else if (!User.IsInRole("Admin"))
            {
                if (user.MaDonVi == null) return Forbid();
                docs = docs.Where(v => v.MaDonVi == user.MaDonVi);
            }
            var doc = await docs.FirstOrDefaultAsync(v => folder == "Drafts" ? v.FilePath_Draft == relative :
                (v.FilePath_Signed == relative || v.DuongDanFileDaKy == relative));
            var physical = Path.Combine(_env.ContentRootPath, "Uploads", folder, file);
            if (doc == null || !System.IO.File.Exists(physical)) return NotFound();
            Response.Headers.CacheControl = "private, no-store";
            return PhysicalFile(physical, "application/pdf", inline ? null : SanitizeFileNamePart(doc.SoHieu) + ".pdf");
        }

        // ================= CHO NHÂN VIÊN / ADMIN =================

        // GET: /YeuCauCapPhat/QuanLy
        [Authorize(Roles = "NhanVien,Admin")]
        public async Task<IActionResult> QuanLy()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            IQueryable<YeuCauCapPhat> query = _context.YeuCauCapPhats.Include(y => y.DonViPhatHanh)
                .Include(y => y.NguoiDung).Include(y => y.HoSoTotNghiep);

            // Nếu là Nhân Viên, chỉ xem yêu cầu thuộc đơn vị của mình
            if (!User.IsInRole("Admin"))
            {
                if (user.MaDonVi == null) return Forbid();
                query = query.Where(y => y.MaDonVi == user.MaDonVi.Value);
            }

            var danhSachYeuCau = await query.OrderByDescending(y => y.NgayYeuCau).ToListAsync();
            return View(danhSachYeuCau);
        }

        // Nhân viên chỉ được thao tác trên yêu cầu thuộc đơn vị của mình (Admin: tất cả)
        private async Task<bool> CoQuyenTrenDonViAsync(int maDonVi)
        {
            if (User.IsInRole("Admin")) return true;
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return false;
            return user.MaDonVi == maDonVi;
        }

        // POST: /YeuCauCapPhat/Duyet/5
        // Nhân viên chỉ KIỂM TRA & DUYỆT: dữ liệu lấy từ CSDL, không cho sửa.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "NhanVien,Admin")]
        public async Task<IActionResult> Duyet(long id)
        {
            var yeuCau = await _context.YeuCauCapPhats.FindAsync(id);
            if (yeuCau == null) return NotFound();

            if (!await CoQuyenTrenDonViAsync(yeuCau.MaDonVi))
            {
                TempData["ErrorMessage"] = "Yêu cầu này không thuộc đơn vị của bạn.";
                return RedirectToAction(nameof(QuanLy));
            }

            var profile = await _context.HoSoTotNghieps.Include(h => h.NguoiNhan)
                .SingleOrDefaultAsync(h => h.MaHoSo == yeuCau.MaHoSo && h.TrangThai &&
                    h.DonViPhatHanh!.TrangThaiHoatDong && h.MaDonVi == yeuCau.MaDonVi &&
                    h.TenVanBang == yeuCau.TenVanBang && h.NguoiNhan!.SoCCCD == yeuCau.SoCCCD &&
                    _context.Users.Any(u => u.Id == yeuCau.NguoiDungId && u.MaNguoiNhan == h.MaNguoiNhan));
            if (profile?.NguoiNhan == null || yeuCau.TrangThai == "DA_DUYET")
            {
                TempData["ErrorMessage"] = "Chưa xác minh đúng sinh viên, hồ sơ ngừng hoạt động hoặc yêu cầu đã được duyệt.";
                return RedirectToAction(nameof(QuanLy));
            }
            if (await _context.VanBangChungChis.AnyAsync(v => v.MaNguoiNhan == profile.MaNguoiNhan &&
                v.MaDonVi == profile.MaDonVi && v.TenVanBang == profile.TenVanBang &&
                v.TrangThai != "THU_HOI" && v.TrangThaiDuyet != TrangThaiPhanLuong.ThuHoi))
            {
                TempData["ErrorMessage"] = "Đã có dự thảo hoặc văn bằng cho hồ sơ này. Kiểm tra Sổ văn bằng trước khi duyệt.";
                return RedirectToAction(nameof(QuanLy));
            }
            var filePath = await AutoGenerateAndSignVanBangAsync(yeuCau, profile);
            if (filePath == null)
            {
                if (TempData["ErrorMessage"] == null)
                    TempData["ErrorMessage"] = "Không thể ký số văn bằng. Yêu cầu vẫn ở trạng thái chờ duyệt.";
                return RedirectToAction(nameof(QuanLy));
            }

            TempData["SuccessMessage"] = $"Đã duyệt và ký số văn bằng cho {yeuCau.HoTen}. Chủ văn bằng có thể tải về ngay.";
            return RedirectToAction(nameof(QuanLy));
        }
        
        private async Task<string?> AutoGenerateAndSignVanBangAsync(YeuCauCapPhat yeuCau, HoSoTotNghiep hoSo)
        {
            try
            {
                var donVi = await _context.DonViPhatHanhs.FindAsync(hoSo.MaDonVi);
                if (donVi == null) return null;
                var nguoiNhan = hoSo.NguoiNhan!;
                var tenVanBang = hoSo.TenVanBang;
                var xepLoai = hoSo.XepLoai;
                var namTotNghiep = hoSo.NamTotNghiep;
                yeuCau.HoTen = nguoiNhan.HoTen;
                yeuCau.NgaySinh = nguoiNhan.NgaySinh;
                yeuCau.XepLoai = xepLoai;
                yeuCau.NamTotNghiep = namTotNghiep;

                // 2. Lấy hoặc sinh Khóa Ký Số RSA 2048 cho đơn vị
                var khoaKy = await _context.KhoaKySos
                    .Where(k => k.MaDonVi == yeuCau.MaDonVi && k.TrangThai && k.NgayHetHan > DateTime.UtcNow)
                    .OrderByDescending(k => k.MaKhoa)
                    .FirstOrDefaultAsync();

                if (khoaKy == null)
                {
                    var keyPair = _signatureService.GenerateRsaKeyPair(2048);
                    khoaKy = new KhoaKySo
                    {
                        MaDonVi = yeuCau.MaDonVi,
                        PublicKeyText = keyPair.PublicKey,
                        PrivateKeyMaHoa = keyPair.PrivateKey,
                        NgayHetHan = DateTime.UtcNow.AddYears(10),
                        TrangThai = true
                    };
                    _context.KhoaKySos.Add(khoaKy);
                    await _context.SaveChangesAsync();
                }

                // 3. Chuẩn bị thư mục và đường dẫn file
                string draftsFolder = Path.Combine(_env.ContentRootPath, "Uploads", "Drafts");
                string certsFolder = Path.Combine(_env.ContentRootPath, "Uploads", "Certificates");
                if (!Directory.Exists(draftsFolder)) Directory.CreateDirectory(draftsFolder);
                if (!Directory.Exists(certsFolder)) Directory.CreateDirectory(certsFolder);

                var issueDate = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow, "SE Asia Standard Time").Date;
                string soHieu;
                do { soHieu = $"VB-{donVi.MaCode}-{issueDate.Year}-{Random.Shared.Next(1000, 9999)}"; }
                while (await _context.VanBangChungChis.AnyAsync(v => v.SoHieu == soHieu));

                string safeDraftFileName = $"Draft_{Guid.NewGuid():N}.pdf";
                string draftFilePath = Path.Combine(draftsFolder, safeDraftFileName);

                // Tạo file PDF từ phôi văn bằng chuẩn (mẫu phôi chuẩn từ Word chuyển sang)
                byte[] draftPdfBytes = _templateService.GenerateVanBangDraftPdfBytes(
                    donVi.TenDonVi,
                    soHieu,
                    nguoiNhan.HoTen,
                    nguoiNhan.NgaySinh,
                    tenVanBang,
                    string.IsNullOrWhiteSpace(xepLoai) ? "Chưa có xếp loại" : xepLoai,
                    namTotNghiep ?? issueDate.Year,
                    issueDate
                );
                await System.IO.File.WriteAllBytesAsync(draftFilePath, draftPdfBytes);

                // Ký số nhúng chứng thư số vào PDF
                string outputSignedFileName = $"Signed_{safeDraftFileName}";
                string outputPdfPath = Path.Combine(certsFolder, outputSignedFileName);

                using var cert = _signatureService.CreateCertificateFromPrivateKey(khoaKy.PrivateKeyMaHoa, donVi.TenDonVi);
                bool isSuccess = _signatureService.SignPdfFile(
                    draftFilePath,
                    outputPdfPath,
                    cert,
                    "Phê duyệt cấp phát văn bằng chính thức",
                    "Việt Nam"
                );

                if (!isSuccess || !System.IO.File.Exists(outputPdfPath))
                {
                    return null;
                }

                byte[] signedBytes = await System.IO.File.ReadAllBytesAsync(outputPdfPath);
                string sha256 = _signatureService.ComputeSha256Hash(signedBytes);
                string chuKySo = _signatureService.SignData(signedBytes, khoaKy.PrivateKeyMaHoa);

                // Tìm xem đã có hồ sơ chưa, nếu chưa có thì thêm mới
                

                var vanBang = new VanBangChungChi
                    {
                        MaDonVi = yeuCau.MaDonVi,
                        MaNguoiNhan = nguoiNhan.MaNguoiNhan,
                        MaKhoa = khoaKy.MaKhoa,
                        TenVanBang = tenVanBang,
                        SoHieu = soHieu,
                        FilePath_Draft = $"/Uploads/Drafts/{safeDraftFileName}",
                        FilePath_Signed = $"/Uploads/Certificates/{outputSignedFileName}",
                        DuongDanFileDaKy = $"/Uploads/Certificates/{outputSignedFileName}",
                        TrangThaiDuyet = TrangThaiPhanLuong.DaBanHanh,
                        ChuKySo = chuKySo,
                        MaBamSHA256 = sha256,
                        XepLoai = xepLoai,
                        NamTotNghiep = namTotNghiep,
                        NgayCap = issueDate,
                        TrangThai = "HOP_LE",
                        NgayTao = DateTime.UtcNow
                    };
                _context.VanBangChungChis.Add(vanBang);
                yeuCau.TrangThai = "DA_DUYET";
                yeuCau.LyDoTuChoi = null;
                await _context.SaveChangesAsync();
                return outputPdfPath;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi ký số: " + (ex.InnerException?.Message ?? ex.Message);
                return null;
            }
        }

        // POST: /YeuCauCapPhat/TuChoi/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "NhanVien,Admin")]
        public async Task<IActionResult> TuChoi(long id, string lyDoTuChoi)
        {
            var yeuCau = await _context.YeuCauCapPhats.FindAsync(id);
            if (yeuCau == null) return NotFound();

            if (!await CoQuyenTrenDonViAsync(yeuCau.MaDonVi))
            {
                TempData["ErrorMessage"] = "Yêu cầu này không thuộc đơn vị của bạn.";
                return RedirectToAction(nameof(QuanLy));
            }

            if (string.IsNullOrWhiteSpace(lyDoTuChoi))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập lý do từ chối.";
                return RedirectToAction(nameof(QuanLy));
            }

            yeuCau.TrangThai = "TU_CHOI";
            yeuCau.LyDoTuChoi = lyDoTuChoi.Trim();
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật trạng thái Từ chối yêu cầu cấp phát.";
            return RedirectToAction(nameof(QuanLy));
        }
    }
}
