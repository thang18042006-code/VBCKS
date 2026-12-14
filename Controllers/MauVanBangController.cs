using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;

namespace HeThongVanBangSo.Controllers
{
    [Authorize]
    public class MauVanBangController : Controller
    {
        private readonly HeThongVanBangDbContext _context;
        private readonly UserManager<NguoiDung> _userManager;
        private readonly IWebHostEnvironment _env;

        public MauVanBangController(
            HeThongVanBangDbContext context,
            UserManager<NguoiDung> userManager,
            IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /MauVanBang
        // ─────────────────────────────────────────────────────────────
        [Authorize(Roles = "Admin,NhanVien")]
        public async Task<IActionResult> Index(string? tuKhoa, int trang = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            IQueryable<MauVanBang> query = _context.MauVanBangs.Include(m => m.DonViPhatHanh);

            // Nhân viên chỉ xem mẫu của đơn vị mình
            if (await _userManager.IsInRoleAsync(user, "NhanVien"))
            {
                if (!user.MaDonVi.HasValue) return Forbid();
                query = query.Where(m => m.MaDonVi == user.MaDonVi.Value);
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                query = query.Where(m => m.DonViPhatHanh!.MaCode.Contains(tuKhoa) ||
                    EF.Functions.Collate(m.DonViPhatHanh.TenDonVi, "Latin1_General_100_CI_AI").Contains(tuKhoa) ||
                    EF.Functions.Collate(m.TenVanBang, "Latin1_General_100_CI_AI").Contains(tuKhoa) ||
                    EF.Functions.Collate(m.TenMau, "Latin1_General_100_CI_AI").Contains(tuKhoa));
            }
            ViewBag.TuKhoa = tuKhoa;
            var danhSach = await PagedList<MauVanBang>.LoadAsync(query.AsNoTracking()
                .OrderBy(m => m.MaDonVi).ThenBy(m => m.TenVanBang).ThenBy(m => m.MaMau), trang);
            return View(danhSach);
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /MauVanBang/Create
        // ─────────────────────────────────────────────────────────────
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.DonVis = await _context.DonViPhatHanhs
                .Where(d => d.TrangThaiHoatDong)
                .OrderBy(d => d.TenDonVi)
                .ToListAsync();
            return View();
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /MauVanBang/Create
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            MauVanBang model,
            IFormFile? fileWord,
            IFormFile? filePdf)
        {
            // Xóa lỗi validation của các navigation property
            ModelState.Remove("DonViPhatHanh");
            ModelState.Remove("DanhSachVanBang");

            if (!ModelState.IsValid)
            {
                ViewBag.DonVis = await _context.DonViPhatHanhs
                    .Where(d => d.TrangThaiHoatDong).OrderBy(d => d.TenDonVi).ToListAsync();
                return View(model);
            }

            // Lưu file Word
            if (fileWord != null && fileWord.Length > 0)
            {
                var resultWord = await LuuFile(fileWord, "mau-word", new[] { ".docx", ".doc" });
                if (resultWord.Error != null)
                {
                    ModelState.AddModelError("", resultWord.Error);
                    ViewBag.DonVis = await _context.DonViPhatHanhs
                        .Where(d => d.TrangThaiHoatDong).OrderBy(d => d.TenDonVi).ToListAsync();
                    return View(model);
                }
                model.DuongDanFileMauWord = resultWord.DuongDan!;
            }

            // Lưu file PDF
            if (filePdf != null && filePdf.Length > 0)
            {
                var resultPdf = await LuuFile(filePdf, "mau-pdf", new[] { ".pdf" });
                if (resultPdf.Error != null)
                {
                    ModelState.AddModelError("", resultPdf.Error);
                    ViewBag.DonVis = await _context.DonViPhatHanhs
                        .Where(d => d.TrangThaiHoatDong).OrderBy(d => d.TenDonVi).ToListAsync();
                    return View(model);
                }
                model.DuongDanFileMauPdf = resultPdf.DuongDan!;
            }

            model.NgayTao = DateTime.UtcNow;
            _context.MauVanBangs.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã thêm mẫu văn bằng '{model.TenMau}' thành công.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /MauVanBang/Edit/5
        // ─────────────────────────────────────────────────────────────
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var mau = await _context.MauVanBangs.FindAsync(id);
            if (mau == null) return NotFound();

            ViewBag.DonVis = await _context.DonViPhatHanhs
                .Where(d => d.TrangThaiHoatDong)
                .OrderBy(d => d.TenDonVi)
                .ToListAsync();
            return View(mau);
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /MauVanBang/Edit/5
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(
            int id,
            MauVanBang model,
            IFormFile? fileWord,
            IFormFile? filePdf)
        {
            if (id != model.MaMau) return NotFound();

            ModelState.Remove("DonViPhatHanh");
            ModelState.Remove("DanhSachVanBang");

            if (!ModelState.IsValid)
            {
                ViewBag.DonVis = await _context.DonViPhatHanhs
                    .Where(d => d.TrangThaiHoatDong).OrderBy(d => d.TenDonVi).ToListAsync();
                return View(model);
            }

            var entity = await _context.MauVanBangs.FindAsync(id);
            if (entity == null) return NotFound();

            // Cập nhật thông tin cơ bản
            entity.MaDonVi   = model.MaDonVi;
            entity.TenMau     = model.TenMau.Trim();
            entity.TenVanBang = model.TenVanBang.Trim();
            entity.MoTa       = model.MoTa?.Trim();
            entity.TrangThai  = model.TrangThai;

            // Thay file Word mới nếu có upload
            if (fileWord != null && fileWord.Length > 0)
            {
                var resultWord = await LuuFile(fileWord, "mau-word", new[] { ".docx", ".doc" });
                if (resultWord.Error != null)
                {
                    ModelState.AddModelError("", resultWord.Error);
                    ViewBag.DonVis = await _context.DonViPhatHanhs
                        .Where(d => d.TrangThaiHoatDong).OrderBy(d => d.TenDonVi).ToListAsync();
                    return View(model);
                }
                // Xóa file cũ nếu tồn tại
                XoaFileCu(entity.DuongDanFileMauWord);
                entity.DuongDanFileMauWord = resultWord.DuongDan!;
            }

            // Thay file PDF mới nếu có upload
            if (filePdf != null && filePdf.Length > 0)
            {
                var resultPdf = await LuuFile(filePdf, "mau-pdf", new[] { ".pdf" });
                if (resultPdf.Error != null)
                {
                    ModelState.AddModelError("", resultPdf.Error);
                    ViewBag.DonVis = await _context.DonViPhatHanhs
                        .Where(d => d.TrangThaiHoatDong).OrderBy(d => d.TenDonVi).ToListAsync();
                    return View(model);
                }
                XoaFileCu(entity.DuongDanFileMauPdf);
                entity.DuongDanFileMauPdf = resultPdf.DuongDan!;
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã cập nhật mẫu văn bằng '{entity.TenMau}' thành công.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.MauVanBangs.AnyAsync(m => m.MaMau == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /MauVanBang/ToggleStatus/5
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var mau = await _context.MauVanBangs.FindAsync(id);
            if (mau == null) return NotFound();

            mau.TrangThai = !mau.TrangThai;
            await _context.SaveChangesAsync();

            string trangThai = mau.TrangThai ? "kích hoạt" : "tạm dừng";
            TempData["SuccessMessage"] = $"Mẫu '{mau.TenMau}' đã được {trangThai}.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // POST: /MauVanBang/Delete/5
        // ─────────────────────────────────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var mau = await _context.MauVanBangs.FindAsync(id);
            if (mau == null) return NotFound();

            // Kiểm tra xem có văn bằng nào đang dùng mẫu này không
            bool dangDung = await _context.VanBangChungChis.AnyAsync(v => v.MaMau == id);
            if (dangDung)
            {
                TempData["ErrorMessage"] = $"Không thể xóa mẫu '{mau.TenMau}' vì đã có văn bằng sử dụng mẫu này. Hãy chuyển sang trạng thái Tạm dừng thay vì xóa.";
                return RedirectToAction(nameof(Index));
            }

            // Xóa file vật lý
            XoaFileCu(mau.DuongDanFileMauWord);
            XoaFileCu(mau.DuongDanFileMauPdf);

            _context.MauVanBangs.Remove(mau);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã xóa mẫu văn bằng '{mau.TenMau}'.";
            return RedirectToAction(nameof(Index));
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /MauVanBang/DownloadTemplate?id=1
        // ─────────────────────────────────────────────────────────────
        [AllowAnonymous]
        public async Task<IActionResult> DownloadTemplate(int? id)
        {
            var templateService = HttpContext.RequestServices.GetRequiredService<IVanBangTemplateService>();

            if (id.HasValue && id > 0)
            {
                var mau = await _context.MauVanBangs.FindAsync(id.Value);
                if (mau != null && !string.IsNullOrEmpty(mau.DuongDanFileMauWord))
                {
                    string specificPath = Path.Combine(_env.ContentRootPath, mau.DuongDanFileMauWord.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(specificPath))
                    {
                        byte[] specificBytes = await System.IO.File.ReadAllBytesAsync(specificPath);
                        return File(specificBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", Path.GetFileName(mau.DuongDanFileMauWord));
                    }
                }
            }

            // Mẫu chuẩn quốc gia
            byte[] fileBytes = templateService.GenerateDocxTemplateBytes();
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "Mau_Van_Bang_Chuan.docx");
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /MauVanBang/DownloadPdfTemplate?id=1
        // ─────────────────────────────────────────────────────────────
        [AllowAnonymous]
        public async Task<IActionResult> DownloadPdfTemplate(int? id)
        {
            var templateService = HttpContext.RequestServices.GetRequiredService<IVanBangTemplateService>();

            if (id.HasValue && id > 0)
            {
                var mau = await _context.MauVanBangs.FindAsync(id.Value);
                if (mau != null && !string.IsNullOrEmpty(mau.DuongDanFileMauPdf))
                {
                    string specificPath = Path.Combine(_env.ContentRootPath, mau.DuongDanFileMauPdf.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(specificPath))
                    {
                        byte[] specificBytes = await System.IO.File.ReadAllBytesAsync(specificPath);
                        return File(specificBytes, "application/pdf", Path.GetFileName(mau.DuongDanFileMauPdf));
                    }
                }
            }

            byte[] fileBytes = templateService.GeneratePdfTemplateBytes();
            return File(fileBytes, "application/pdf", "Mau_Van_Bang_Chuan.pdf");
        }

        // ─────────────────────────────────────────────────────────────
        // GET: /MauVanBang/GetByDonVi?maDonVi=101
        // ─────────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> GetByDonVi(int maDonVi)
        {
            var danhSach = await _context.MauVanBangs
                .Where(m => m.MaDonVi == maDonVi && m.TrangThai)
                .OrderBy(m => m.TenVanBang)
                .Select(m => new
                {
                    m.MaMau,
                    m.TenMau,
                    m.TenVanBang,
                    m.DuongDanFileMauWord,
                    m.DuongDanFileMauPdf
                })
                .ToListAsync();

            return Json(danhSach);
        }

        // ─────────────────────────────────────────────────────────────
        // Helpers
        // ─────────────────────────────────────────────────────────────
        private async Task<(string? DuongDan, string? Error)> LuuFile(IFormFile file, string subFolder, string[] allowedExts)
        {
            const long maxSize = 20 * 1024 * 1024; // 20 MB
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExts.Contains(ext))
                return (null, $"Chỉ chấp nhận file {string.Join(", ", allowedExts)}. File bạn chọn: '{ext}'.");

            if (file.Length > maxSize)
                return (null, $"File '{file.FileName}' vượt quá dung lượng tối đa 20 MB.");

            // Thư mục lưu: <ContentRoot>/uploads/<subFolder>/
            string uploadDir = Path.Combine(_env.ContentRootPath, "uploads", subFolder);
            Directory.CreateDirectory(uploadDir);

            string fileName = $"{Guid.NewGuid():N}{ext}";
            string fullPath = Path.Combine(uploadDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            // Trả về đường dẫn tương đối để lưu DB
            string relativePath = $"uploads/{subFolder}/{fileName}";
            return (relativePath, null);
        }

        private void XoaFileCu(string? duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan)) return;
            string fullPath = Path.Combine(_env.ContentRootPath, duongDan.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath))
            {
                try { System.IO.File.Delete(fullPath); } catch { /* bỏ qua nếu lỗi */ }
            }
        }
    }
}
