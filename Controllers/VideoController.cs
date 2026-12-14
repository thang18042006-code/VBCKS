using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;

namespace HeThongVanBangSo.Controllers
{
    public class VideoController : Controller
    {
        private readonly HeThongVanBangDbContext _context;

        public VideoController(HeThongVanBangDbContext context)
        {
            _context = context;
        }

        // GET: /Video (Công khai)
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.VideoHuongDans
                .Where(v => v.HienThi)
                .OrderByDescending(v => v.NgayDang)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /Video/QuanLy (Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuanLy()
        {
            var danhSach = await _context.VideoHuongDans
                .OrderByDescending(v => v.NgayDang)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /Video/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Video/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(VideoHuongDan model)
        {
            model.UrlVideo = NormalizeVideoUrl(model.UrlVideo);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.NgayDang = DateTime.UtcNow;
            _context.VideoHuongDans.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã thêm video hướng dẫn mới thành công!";
            return RedirectToAction(nameof(QuanLy));
        }

        // GET: /Video/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.VideoHuongDans.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /Video/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, VideoHuongDan model)
        {
            if (id != model.MaVideo) return NotFound();

            model.UrlVideo = NormalizeVideoUrl(model.UrlVideo);

            if (!ModelState.IsValid) return View(model);

            var existing = await _context.VideoHuongDans.FindAsync(id);
            if (existing == null) return NotFound();

            existing.TieuDe = model.TieuDe;
            existing.MoTa = model.MoTa;
            existing.UrlVideo = model.UrlVideo;
            existing.ThoiLuong = model.ThoiLuong;
            existing.HienThi = model.HienThi;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật video thành công!";
            return RedirectToAction(nameof(QuanLy));
        }

        /// <summary>
        /// Chuẩn hóa mọi định dạng đường dẫn video (thẻ iframe, watch, youtu.be, shorts, v.v.) thành URL nhúng chuẩn
        /// </summary>
        private static string NormalizeVideoUrl(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var raw = input.Trim();

            // 1. Nếu dán cả thẻ HTML <iframe>...</iframe>: trích xuất src
            var iframeMatch = System.Text.RegularExpressions.Regex.Match(raw, @"src=[""']([^""']+)[""']", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (iframeMatch.Success)
            {
                raw = iframeMatch.Groups[1].Value.Trim();
            }

            // 2. Nếu là link YouTube thông thường, link chia sẻ hoặc shorts
            var youtubeMatch = System.Text.RegularExpressions.Regex.Match(raw, @"(?:youtube\.com\/(?:watch\?v=|shorts\/|embed\/)|youtu\.be\/)([a-zA-Z0-9_-]{6,})", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (youtubeMatch.Success)
            {
                var videoId = youtubeMatch.Groups[1].Value;
                return $"https://www.youtube.com/embed/{videoId}";
            }

            return raw;
        }

        // POST: /Video/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.VideoHuongDans.FindAsync(id);
            if (item != null)
            {
                _context.VideoHuongDans.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa video thành công.";
            }

            return RedirectToAction(nameof(QuanLy));
        }
    }
}
