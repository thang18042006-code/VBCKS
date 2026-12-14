using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;

namespace HeThongVanBangSo.Controllers
{
    [Authorize(Roles = "NhanVien,Admin")]
    public class HoSoTotNghiepController : Controller
    {
        private readonly HeThongVanBangDbContext _context;
        private readonly Microsoft.AspNetCore.Identity.UserManager<NguoiDung> _userManager;

        public HoSoTotNghiepController(HeThongVanBangDbContext context, Microsoft.AspNetCore.Identity.UserManager<NguoiDung> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /HoSoTotNghiep?maNguoiNhan=5&tuKhoa=...
        public async Task<IActionResult> Index(long? maNguoiNhan, string? tuKhoa, int? maDonVi,
            string? tinhThanh, string? loaiDonVi, int trang = 1)
        {
            IQueryable<HoSoTotNghiep> q = _context.HoSoTotNghieps.AsNoTracking()
                .Include(h => h.NguoiNhan).Include(h => h.DonViPhatHanh);

            if (!User.IsInRole("Admin"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user?.MaDonVi == null) return Forbid();
                q = q.Where(h => h.MaDonVi == user.MaDonVi.Value);
            }
            else
            {
                if (maDonVi.HasValue)
                    ViewBag.UnitName = await _context.DonViPhatHanhs.Where(d => d.MaDonVi == maDonVi)
                        .Select(d => d.TenDonVi).FirstOrDefaultAsync();
                ViewBag.MaDonVi = maDonVi;
            }
            if (maDonVi.HasValue)
                q = q.Where(h => h.MaDonVi == maDonVi.Value);
            if (maNguoiNhan.HasValue)
            {
                q = q.Where(h => h.MaNguoiNhan == maNguoiNhan.Value);
                ViewBag.NguoiNhan = User.IsInRole("Admin")
                    ? await _context.NguoiNhans.AsNoTracking().FirstOrDefaultAsync(n => n.MaNguoiNhan == maNguoiNhan.Value)
                    : await q.Select(x => x.NguoiNhan).FirstOrDefaultAsync();
            }
            if (!string.IsNullOrEmpty(tinhThanh) || !string.IsNullOrEmpty(loaiDonVi))
            {
                var units = DanhMucDonVi.Loc(_context.DonViPhatHanhs, tinhThanh, loaiDonVi).Select(d => d.MaDonVi);
                q = q.Where(h => units.Contains(h.MaDonVi));
            }
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                q = q.Where(h => EF.Functions.Collate(h.NguoiNhan!.HoTen, "Latin1_General_100_CI_AI").Contains(tuKhoa) ||
                    h.NguoiNhan.SoCCCD.Contains(tuKhoa) || EF.Functions.Collate(h.TenVanBang, "Latin1_General_100_CI_AI").Contains(tuKhoa) ||
                    h.DonViPhatHanh!.MaCode.Contains(tuKhoa) ||
                    (h.DonViPhatHanh.TinhThanh != null &&
                        EF.Functions.Collate(h.DonViPhatHanh.TinhThanh, "Latin1_General_100_CI_AI").Contains(tuKhoa)) ||
                    EF.Functions.Collate(h.DonViPhatHanh.TenDonVi, "Latin1_General_100_CI_AI").Contains(tuKhoa) ||
                    (h.MaSinhVien != null && h.MaSinhVien.Contains(tuKhoa)));
            }
            ViewBag.TuKhoa = tuKhoa;
            var list = await PagedList<HoSoTotNghiep>.LoadAsync(
                q.OrderBy(h => h.NguoiNhan!.HoTen).ThenBy(h => h.MaHoSo), trang);
            return View(list);
        }

        // GET: /HoSoTotNghiep/Create?maNguoiNhan=5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(long maNguoiNhan)
        {
            var nn = await _context.NguoiNhans.AsNoTracking().FirstOrDefaultAsync(n => n.MaNguoiNhan == maNguoiNhan);
            if (nn == null) return NotFound();
            var vm = new HoSoTotNghiepFormViewModel
            {
                MaNguoiNhan = nn.MaNguoiNhan, HoTenNguoiNhan = nn.HoTen, SoCCCD = nn.SoCCCD, NgaySinh = nn.NgaySinh
            };
            await NapDanhMuc(vm);
            return View(vm);
        }

        // POST: /HoSoTotNghiep/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(long maNguoiNhan, int maDonVi, string? tenVanBang, string? xepLoai, int? namTotNghiep, string? maSinhVien)
        {
            var nn = await _context.NguoiNhans.AsNoTracking().FirstOrDefaultAsync(n => n.MaNguoiNhan == maNguoiNhan);
            if (nn == null) return NotFound();

            var vm = new HoSoTotNghiepFormViewModel
            {
                MaNguoiNhan = nn.MaNguoiNhan, HoTenNguoiNhan = nn.HoTen, SoCCCD = nn.SoCCCD, NgaySinh = nn.NgaySinh,
                MaSinhVien = maSinhVien?.Trim().ToUpperInvariant(), MaDonVi = maDonVi, TenVanBang = tenVanBang?.Trim() ?? "", XepLoai = xepLoai, NamTotNghiep = namTotNghiep, TrangThai = true
            };

            await KiemTraHoSo(vm, null);
            if (!ModelState.IsValid) { await NapDanhMuc(vm); return View(vm); }

            _context.HoSoTotNghieps.Add(new HoSoTotNghiep
            {
                MaSinhVien = vm.MaSinhVien, MaNguoiNhan = nn.MaNguoiNhan, MaDonVi = vm.MaDonVi, TenVanBang = vm.TenVanBang,
                XepLoai = DuLieuHopLe.ChuanHoaXepLoai(vm.XepLoai), NamTotNghiep = vm.NamTotNghiep, TrangThai = true, NgayTao = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã thêm hồ sơ tốt nghiệp \"{vm.TenVanBang}\" cho {nn.HoTen}.";
            return RedirectToAction(nameof(Index), new { maNguoiNhan = nn.MaNguoiNhan });
        }

        // GET: /HoSoTotNghiep/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(long id)
        {
            var h = await _context.HoSoTotNghieps.AsNoTracking().Include(x => x.NguoiNhan).FirstOrDefaultAsync(x => x.MaHoSo == id);
            if (h?.NguoiNhan == null) return NotFound();
            var vm = new HoSoTotNghiepFormViewModel
            {
                MaHoSo = h.MaHoSo, MaNguoiNhan = h.MaNguoiNhan, HoTenNguoiNhan = h.NguoiNhan.HoTen, SoCCCD = h.NguoiNhan.SoCCCD,
                MaSinhVien = h.MaSinhVien, NgaySinh = h.NguoiNhan.NgaySinh, MaDonVi = h.MaDonVi, TenVanBang = h.TenVanBang, XepLoai = h.XepLoai,
                NamTotNghiep = h.NamTotNghiep, TrangThai = h.TrangThai, DaBanHanh = await DaCoVanBangBanHanh(h)
            };
            await NapDanhMuc(vm);
            return View(vm);
        }

        // POST: /HoSoTotNghiep/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(long id, int maDonVi, string? tenVanBang, string? xepLoai, int? namTotNghiep, bool trangThai, string? maSinhVien)
        {
            var h = await _context.HoSoTotNghieps.Include(x => x.NguoiNhan).FirstOrDefaultAsync(x => x.MaHoSo == id);
            if (h?.NguoiNhan == null) return NotFound();

            bool daBanHanh = await DaCoVanBangBanHanh(h);
            var vm = new HoSoTotNghiepFormViewModel
            {
                MaHoSo = h.MaHoSo, MaNguoiNhan = h.MaNguoiNhan, HoTenNguoiNhan = h.NguoiNhan.HoTen, SoCCCD = h.NguoiNhan.SoCCCD,
                NgaySinh = h.NguoiNhan.NgaySinh, TrangThai = trangThai, DaBanHanh = daBanHanh,
                // Đã ban hành văn bằng => bỏ qua mọi giá trị nghiệp vụ gửi lên, giữ nguyên dữ liệu gốc
                MaSinhVien = daBanHanh ? h.MaSinhVien : maSinhVien?.Trim().ToUpperInvariant(),
                MaDonVi = daBanHanh ? h.MaDonVi : maDonVi,
                TenVanBang = daBanHanh ? h.TenVanBang : (tenVanBang?.Trim() ?? ""),
                XepLoai = daBanHanh ? h.XepLoai : xepLoai,
                NamTotNghiep = daBanHanh ? h.NamTotNghiep : namTotNghiep
            };

            if (!daBanHanh) await KiemTraHoSo(vm, h);
            if (!ModelState.IsValid) { await NapDanhMuc(vm); return View(vm); }

            if (!daBanHanh)
            {
                h.MaSinhVien = vm.MaSinhVien;
                h.MaDonVi = vm.MaDonVi;
                h.TenVanBang = vm.TenVanBang;
                h.XepLoai = DuLieuHopLe.ChuanHoaXepLoai(vm.XepLoai);
                h.NamTotNghiep = vm.NamTotNghiep;

                // Đồng bộ các yêu cầu đang chờ duyệt (bản sao dữ liệu)
                var choDuyet = await _context.YeuCauCapPhats.Where(y => y.MaHoSo == h.MaHoSo && y.TrangThai == "CHO_DUYET").ToListAsync();
                foreach (var y in choDuyet)
                {
                    y.MaDonVi = h.MaDonVi; y.TenVanBang = h.TenVanBang; y.XepLoai = h.XepLoai; y.NamTotNghiep = h.NamTotNghiep;
                }
            }
            h.TrangThai = trangThai;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã cập nhật hồ sơ tốt nghiệp của {h.NguoiNhan.HoTen}.";
            return RedirectToAction(nameof(Index), new { maNguoiNhan = h.MaNguoiNhan });
        }

        // ---------- helpers ----------
        private Task<bool> DaCoVanBangBanHanh(HoSoTotNghiep h) =>
            _context.VanBangChungChis.AnyAsync(v => v.MaNguoiNhan == h.MaNguoiNhan && v.MaDonVi == h.MaDonVi &&
                v.TenVanBang == h.TenVanBang && v.TrangThaiDuyet == TrangThaiPhanLuong.DaBanHanh);

        private async Task KiemTraHoSo(HoSoTotNghiepFormViewModel vm, HoSoTotNghiep? hienTai)
        {
            if (string.IsNullOrWhiteSpace(vm.MaSinhVien) || vm.MaSinhVien.Length > 32)
                ModelState.AddModelError("MaSinhVien", "Nhập mã sinh viên của trường, tối đa 32 ký tự.");
            else if (await _context.HoSoTotNghieps.AnyAsync(h => h.MaHoSo != vm.MaHoSo &&
                h.MaDonVi == vm.MaDonVi && h.MaSinhVien != null &&
                ((h.MaNguoiNhan == vm.MaNguoiNhan && h.MaSinhVien != vm.MaSinhVien) ||
                 (h.MaNguoiNhan != vm.MaNguoiNhan && h.MaSinhVien == vm.MaSinhVien))))
                ModelState.AddModelError("MaSinhVien", "Mã sinh viên không khớp hồ sơ trong trường này.");
            var donVi = await _context.DonViPhatHanhs.AsNoTracking().FirstOrDefaultAsync(d => d.MaDonVi == vm.MaDonVi);
            if (donVi == null || !donVi.TrangThaiHoatDong)
                ModelState.AddModelError("MaDonVi", "Vui lòng chọn đơn vị phát hành đang hoạt động.");

            if (string.IsNullOrWhiteSpace(vm.TenVanBang))
                ModelState.AddModelError("TenVanBang", "Vui lòng chọn tên văn bằng.");
            else if (donVi != null)
            {
                bool giuNguyen = hienTai != null && hienTai.MaDonVi == vm.MaDonVi && hienTai.TenVanBang == vm.TenVanBang;
                bool trongMau = await _context.MauVanBangs.AnyAsync(m => m.MaDonVi == vm.MaDonVi && m.TrangThai && m.TenVanBang == vm.TenVanBang);
                if (!trongMau && !giuNguyen)
                    ModelState.AddModelError("TenVanBang", "Tên văn bằng phải chọn từ danh mục mẫu văn bằng của đơn vị.");

                bool trung = await _context.HoSoTotNghieps.AnyAsync(x => x.MaNguoiNhan == vm.MaNguoiNhan && x.MaDonVi == vm.MaDonVi
                    && x.TenVanBang == vm.TenVanBang && x.MaHoSo != vm.MaHoSo);
                if (trung) ModelState.AddModelError("TenVanBang", "Người nhận đã có hồ sơ cho văn bằng này tại đơn vị.");
            }

            if (!DuLieuHopLe.LaXepLoaiHopLe(vm.XepLoai))
                ModelState.AddModelError("XepLoai", "Vui lòng chọn xếp loại trong danh sách.");

            var err = DuLieuHopLe.KiemTraNamTotNghiep(vm.NgaySinh, vm.NamTotNghiep);
            if (err != null) ModelState.AddModelError("NamTotNghiep", err);
        }

        private async Task NapDanhMuc(HoSoTotNghiepFormViewModel vm)
        {
            ViewBag.DonVis = await _context.DonViPhatHanhs.AsNoTracking().Where(d => d.TrangThaiHoatDong).OrderBy(d => d.TenDonVi).ToListAsync();
            var raw = await _context.MauVanBangs.AsNoTracking().Where(m => m.TrangThai)
                .Select(m => new { m.MaDonVi, m.TenVanBang }).Distinct().ToListAsync();
            var maus = raw.Select(m => new MauOption(m.MaDonVi, m.TenVanBang)).OrderBy(m => m.TenVanBang).ToList();
            // Giữ lại giá trị hiện tại của hồ sơ cũ dù không còn trong danh mục mẫu
            if (!string.IsNullOrWhiteSpace(vm.TenVanBang) && !maus.Any(m => m.MaDonVi == vm.MaDonVi && m.TenVanBang == vm.TenVanBang))
                maus.Add(new MauOption(vm.MaDonVi, vm.TenVanBang));
            ViewBag.Maus = maus;
        }
    }
}
