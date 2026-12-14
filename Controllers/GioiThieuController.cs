using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;

namespace HeThongVanBangSo.Controllers
{
    public class GioiThieuController : Controller
    {
        private readonly HeThongVanBangDbContext _context;

        public GioiThieuController(HeThongVanBangDbContext context)
        {
            _context = context;
        }

        // GET: /GioiThieu
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.MucGioiThieus
                .Where(m => m.TrangThai)
                .OrderBy(m => m.ThuTu)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /GioiThieu/QuanLy
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> QuanLy()
        {
            var danhSach = await _context.MucGioiThieus
                .OrderBy(m => m.ThuTu)
                .ToListAsync();

            return View(danhSach);
        }

        // GET: /GioiThieu/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            var nextThuTu = _context.MucGioiThieus.Any() ? _context.MucGioiThieus.Max(m => m.ThuTu) + 1 : 1;
            var model = new MucGioiThieu
            {
                ThuTu = nextThuTu,
                TrangThai = true,
                IconClass = "bi-info-circle"
            };
            return View(model);
        }

        // POST: /GioiThieu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(MucGioiThieu model)
        {
            if (ModelState.IsValid)
            {
                model.NgayCapNhat = DateTime.UtcNow;
                _context.MucGioiThieus.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thêm mục giới thiệu thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: /GioiThieu/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.MucGioiThieus.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        // POST: /GioiThieu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, MucGioiThieu model)
        {
            if (id != model.MaMuc)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existing = await _context.MucGioiThieus.FindAsync(id);
                if (existing == null)
                {
                    return NotFound();
                }

                existing.TieuDe = model.TieuDe;
                existing.NoiDung = model.NoiDung;
                existing.IconClass = model.IconClass;
                existing.ThuTu = model.ThuTu;
                existing.TrangThai = model.TrangThai;
                existing.NgayCapNhat = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cập nhật mục giới thiệu thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // POST: /GioiThieu/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.MucGioiThieus.FindAsync(id);
            if (item != null)
            {
                _context.MucGioiThieus.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa mục giới thiệu thành công.";
            }
            return RedirectToAction(nameof(QuanLy));
        }
    }
}
