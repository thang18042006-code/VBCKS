using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Services;

namespace HeThongVanBangSo.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Route("api/signature")]
    public class ChuKySoController : ControllerBase
    {
        private readonly HeThongVanBangDbContext _context;
        private readonly ISignatureService _signatureService;

        public ChuKySoController(HeThongVanBangDbContext context, ISignatureService signatureService)
        {
            _context = context;
            _signatureService = signatureService;
        }

        /// <summary>
        /// </summary>
        [HttpGet("getkey")]
        public async Task<IActionResult> GetKey([FromQuery] int maDonVi)
        {
            if (maDonVi <= 0)
            {
                return BadRequest(new { success = false, message = "Vui lòng cung cấp maDonVi hợp lệ." });
            }

            var khoaKy = await _context.KhoaKySos
                .Include(k => k.DonViPhatHanh)
                .Where(k => k.MaDonVi == maDonVi && k.TrangThai && k.NgayHetHan > DateTime.UtcNow)
                .OrderByDescending(k => k.MaKhoa)
                .FirstOrDefaultAsync();

            if (khoaKy == null)
            {
                return NotFound(new { success = false, message = $"Không tìm thấy khóa ký số hợp lệ cho đơn vị {maDonVi}." });
            }

            return Ok(new
            {
                success = true,
                maDonVi = khoaKy.MaDonVi,
                tenDonVi = khoaKy.DonViPhatHanh?.TenDonVi,
                maKhoa = khoaKy.MaKhoa,
                publicKey = khoaKy.PublicKeyText,
                ngayHetHan = khoaKy.NgayHetHan
            });
        }

        [HttpGet("kiemtrakyso")]
        [HttpGet("kiem-tra-ky-so")]
        public async Task<IActionResult> KiemTraKySo(
            [FromQuery] string data, 
            [FromQuery] string signature, 
            [FromQuery] int? maDonVi, 
            [FromQuery] string? publicKey)
        {
            if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(signature))
            {
                return BadRequest(new { success = false, message = "Vui lòng cung cấp đầy đủ 'data' và 'signature'." });
            }

            string? keyToVerify = publicKey;

            if (string.IsNullOrEmpty(keyToVerify) && maDonVi.HasValue && maDonVi > 0)
            {
                var khoaKy = await _context.KhoaKySos
                    .Where(k => k.MaDonVi == maDonVi.Value)
                    .OrderByDescending(k => k.MaKhoa)
                    .FirstOrDefaultAsync();

                if (khoaKy != null)
                {
                    keyToVerify = khoaKy.PublicKeyText;
                }
            }

            if (string.IsNullOrEmpty(keyToVerify))
            {
                return BadRequest(new { success = false, message = "Cần cung cấp 'publicKey' hoặc 'maDonVi' hợp lệ để đối soát chữ ký." });
            }

            try
            {
                bool hopLe = _signatureService.VerifyTextSignature(data, signature, keyToVerify);

                return Ok(new
                {
                    success = true,
                    hopLe = hopLe,
                    thongBao = hopLe 
                        ? "Chữ ký số HỢP LỆ! Dữ liệu nguyên vẹn và xác thực thành công." 
                        : "CẢNH BÁO: Chữ ký số KHÔNG HỢP LỆ hoặc dữ liệu đã bị chỉnh sửa!",
                    data = data,
                    maDonVi = maDonVi
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "Lỗi khi kiểm tra chữ ký: " + ex.Message });
            }
        }
    }
}
