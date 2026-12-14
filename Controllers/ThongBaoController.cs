using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;

namespace HeThongVanBangSo.Controllers
{
    public class ThongBaoController : Controller
    {
        private readonly HeThongVanBangDbContext _context;

        public ThongBaoController(HeThongVanBangDbContext context)
        {
            _context = context;
        }

        // GET: /ThongBao (Công khai cho mọi người)
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.ThongBaos
                .Where(t => t.HienThi)
                .OrderByDescending(t => t.NgayDang)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /ThongBao/ChiTiet/1 (Chi tiết thông báo)
        [AllowAnonymous]
        public async Task<IActionResult> ChiTiet(int id)
        {
            var item = await _context.ThongBaos.FindAsync(id);
            if (item == null || !item.HienThi) return NotFound();

            item.LuotXem++;
            await _context.SaveChangesAsync();

            return View(item);
        }

        // GET: /ThongBao/QuanLy (Dành cho Admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuanLy()
        {
            var danhSach = await _context.ThongBaos
                .OrderByDescending(t => t.NgayDang)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /ThongBao/Create (Form thêm thông báo)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /ThongBao/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ThongBao model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.NgayDang = DateTime.UtcNow;
            _context.ThongBaos.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã đăng thông báo mới thành công!";
            return RedirectToAction(nameof(QuanLy));
        }

        // GET: /ThongBao/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.ThongBaos.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /ThongBao/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, ThongBao model)
        {
            if (id != model.MaThongBao) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var existing = await _context.ThongBaos.FindAsync(id);
            if (existing == null) return NotFound();

            existing.TieuDe = model.TieuDe;
            existing.TomTat = model.TomTat;
            existing.NoiDung = model.NoiDung;
            existing.HienThi = model.HienThi;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Cập nhật thông báo thành công!";
            return RedirectToAction(nameof(QuanLy));
        }

        // POST: /ThongBao/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ThongBaos.FindAsync(id);
            if (item != null)
            {
                _context.ThongBaos.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa thông báo thành công.";
            }

            return RedirectToAction(nameof(QuanLy));
        }
    }
}
