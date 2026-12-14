using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;

namespace HeThongVanBangSo.Controllers
{
    public class VanBanQPPLController : Controller
    {
        private readonly HeThongVanBangDbContext _context;

        public VanBanQPPLController(HeThongVanBangDbContext context)
        {
            _context = context;
        }

        // GET: /VanBanQPPL (Công khai)
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.VanBanQPPLs
                .Where(v => v.HienThi)
                .OrderByDescending(v => v.NgayBanHanh)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /VanBanQPPL/QuanLy (Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuanLy()
        {
            var danhSach = await _context.VanBanQPPLs
                .OrderByDescending(v => v.NgayBanHanh)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /VanBanQPPL/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /VanBanQPPL/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(VanBanQPPL model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.NgayTao = DateTime.UtcNow;
            _context.VanBanQPPLs.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã thêm văn bản quy phạm pháp luật thành công!";
            return RedirectToAction(nameof(QuanLy));
        }

        // GET: /VanBanQPPL/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.VanBanQPPLs.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /VanBanQPPL/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, VanBanQPPL model)
        {
            if (id != model.MaVanBan) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var existing = await _context.VanBanQPPLs.FindAsync(id);
            if (existing == null) return NotFound();

            existing.SoHieu = model.SoHieu;
            existing.TenVanBan = model.TenVanBan;
            existing.CoQuanBanHanh = model.CoQuanBanHanh;
            existing.LoaiVanBan = model.LoaiVanBan;
            existing.NgayBanHanh = model.NgayBanHanh;
            existing.NgayHieuLuc = model.NgayHieuLuc;
            existing.TrichYeu = model.TrichYeu;
            existing.HienThi = model.HienThi;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật văn bản QPPL thành công!";
            return RedirectToAction(nameof(QuanLy));
        }

        // POST: /VanBanQPPL/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.VanBanQPPLs.FindAsync(id);
            if (item != null)
            {
                _context.VanBanQPPLs.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa văn bản QPPL thành công.";
            }

            return RedirectToAction(nameof(QuanLy));
        }
    }
}
