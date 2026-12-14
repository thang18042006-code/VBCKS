using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace HeThongVanBangSo.Controllers;

public partial class AccountController
{
    private string? AccountId => _userManager.GetUserId(User);

    private IQueryable<NguoiNhan> EligibleStudents() => _db.NguoiNhans
        .Where(n => n.Email != null && n.Email != "" &&
            n.DanhSachHoSo.Any(h => h.TrangThai && h.DonViPhatHanh!.TrangThaiHoatDong) &&
            !_db.Users.Any(u => u.MaNguoiNhan == n.MaNguoiNhan));

    private IActionResult RegistrationPage(string? error = null, StudentVerification.Ticket? ticket = null, NguoiNhan? student = null)
    {
        Response.Headers.CacheControl = "no-store";
        ViewBag.Error = error;
        ViewBag.Ticket = ticket;
        ViewBag.EmailOtpEnabled = _verification.Policy.EmailOtpEnabled;
        ViewBag.NeedsBirthDate = _verification.Policy.NeedsBirthDate(HttpContext);
        ViewBag.LocalMail = _verification.Local;
        // Gợi ý địa chỉ chỉ ở chế độ lưu thư thử trên chính máy phát triển.
        if (_verification.Local && ticket is { StudentId: > 0 } &&
            HttpContext.Connection.RemoteIpAddress is { } ip && System.Net.IPAddress.IsLoopback(ip) &&
            Request.Host.Host is "localhost" or "127.0.0.1" or "[::1]")
        {
            var address = new MailAddress(ticket.Email);
            var user = address.User;
            ViewBag.LocalRecipient = (user.Length > 3 ? user[..2] + "***" + user[^1] : "***") + "@" + address.Host;
        }
        ViewBag.UserName = ticket?.Username ?? ViewBag.UserName ?? User.Identity?.Name;
        return View("Register", student);
    }

    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (!User.IsInRole("ChuVanBang")) return RedirectToAction(nameof(Profile));
            if ((await _userManager.GetUserAsync(User))?.MaNguoiNhan != null)
                return RedirectToAction("Index", "YeuCauCapPhat");
        }
        _verification.Clear(HttpContext);
        return RegistrationPage();
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string? username, string? soCCCD, DateTime? ngaySinh)
    {
        _verification.Clear(HttpContext);
        if (AccountId != null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !User.IsInRole("ChuVanBang") || user.MaNguoiNhan.HasValue) return Forbid();
            username = user.UserName;
        }
        else
        {
            username = username?.Trim();
            if (username == null || !Regex.IsMatch(username, @"\A[a-zA-Z0-9_.-]{3,64}\z"))
                return RegistrationPage("Tên đăng nhập gồm 3–64 ký tự, dùng chữ không dấu, số, dấu chấm, gạch ngang hoặc gạch dưới.");
            if (await _userManager.FindByNameAsync(username) != null)
                return RegistrationPage("Tên đăng nhập đã được dùng. Hãy chọn tên khác hoặc đăng nhập.");
        }
        ViewBag.UserName = username;
        var cccd = soCCCD?.Trim() ?? "";
        if (cccd.Length != 12 || !cccd.All(char.IsAsciiDigit)) return RegistrationPage("Nhập đủ 12 chữ số CCCD.");
        var emailOtp = _verification.Policy.EmailOtpEnabled;
        if (_verification.Policy.NeedsBirthDate(HttpContext) && !ngaySinh.HasValue)
            return RegistrationPage("Nhập ngày sinh đã đăng ký với trường.");
        if (!_verification.Configured) return RegistrationPage("Chưa cấu hình gửi thư. Vui lòng liên hệ nhà trường.");
        if (!_verification.Allow("ip:" + HttpContext.Connection.RemoteIpAddress, 15, TimeSpan.FromMinutes(10)) ||
            !_verification.Allow("student:" + cccd, emailOtp ? 1 : 5, TimeSpan.FromMinutes(emailOtp ? 1 : 10)))
            return RegistrationPage("Đã thử quá nhiều lần. Vui lòng đợi rồi thử lại.");

        var student = await EligibleStudents().SingleOrDefaultAsync(n => n.SoCCCD == cccd);
        if (student != null && (!MailAddress.TryCreate(student.Email, out var address) ||
            !address.Address.Equals(student.Email, StringComparison.OrdinalIgnoreCase) ||
            await _db.NguoiNhans.AnyAsync(n => n.Email == student.Email && n.MaNguoiNhan != student.MaNguoiNhan)))
            student = null;

        var ticket = await _verification.Begin(HttpContext, student, username!, AccountId, ngaySinh);
        if (ticket == null)
            return RegistrationPage(emailOtp ? "Không gửi được thư xác minh. Hãy liên hệ quản trị viên." :
                "Thông tin không khớp hồ sơ đang hoạt động hoặc hồ sơ đã có tài khoản. Hãy kiểm tra lại hoặc đăng nhập.");
        if (emailOtp) return RegistrationPage(ticket: ticket);
        return await ShowStudent(ticket);
    }

    private async Task<NguoiNhan?> VerifiedStudent(StudentVerification.Ticket ticket) =>
        await EligibleStudents().AsNoTracking()
            .Include(n => n.DanhSachHoSo.Where(h => h.TrangThai && h.DonViPhatHanh!.TrangThaiHoatDong))
            .ThenInclude(h => h.DonViPhatHanh)
            .SingleOrDefaultAsync(n => n.MaNguoiNhan == ticket.StudentId &&
                n.Email == ticket.Email && n.SoCCCD == ticket.Cccd && n.NgaySinh == ticket.BirthDate);

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyStudent(string? otp)
    {
        if (!_verification.Policy.EmailOtpEnabled) return NotFound();
        var ticket = _verification.Read(HttpContext, AccountId);
        if (ticket == null) return RegistrationPage("Phiên đã hết hạn. Hãy yêu cầu mã mới.");
        if (!ticket.Verified && !_verification.Verify(ticket, otp))
            return ticket.Attempts >= 5 ? RegistrationPage("Đã thử 5 lần. Hãy yêu cầu mã mới.") :
                RegistrationPage("Mã không đúng hoặc hồ sơ không đủ điều kiện.", ticket);

        return await ShowStudent(ticket);
    }

    private async Task<IActionResult> ShowStudent(StudentVerification.Ticket ticket)
    {
        var student = await VerifiedStudent(ticket);
        if (student == null) return RegistrationPage("Hồ sơ đã thay đổi hoặc đã được liên kết. Hãy liên hệ nhà trường.");
        return RegistrationPage(null, ticket, student);
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(string? confirmationId, string? password, string? confirmPassword)
    {
        var ticket = _verification.Read(HttpContext, AccountId);
        if (ticket == null || ticket.ConfirmationId != confirmationId ||
            _verification.Policy.EmailOtpEnabled && !ticket.Verified)
            return RegistrationPage("Phiên đã hết hạn hoặc đã thay đổi. Hãy tra cứu lại hồ sơ.");
        var student = await VerifiedStudent(ticket);
        if (student == null) return RegistrationPage("Không thể liên kết hồ sơ này. Hãy liên hệ nhà trường.");
        var existing = AccountId != null;
        var user = existing ? await _userManager.GetUserAsync(User) : new NguoiDung
        {
            UserName = ticket.Username, Email = student.Email, EmailConfirmed = ticket.Verified
        };
        if (user == null || existing && (!User.IsInRole("ChuVanBang") || user.MaNguoiNhan.HasValue)) return Forbid();
        if (!existing)
        {
            if (await _userManager.FindByEmailAsync(student.Email!) != null)
                return RegistrationPage("Email này đã có tài khoản. Đăng nhập tài khoản cũ để liên kết hồ sơ.");
            if (string.IsNullOrEmpty(password) || password != confirmPassword)
                return RegistrationPage("Hãy nhập mật khẩu và xác nhận trùng nhau.", ticket, student);
            foreach (var check in _userManager.PasswordValidators)
                if (!(await check.ValidateAsync(_userManager, user, password)).Succeeded)
                    return RegistrationPage("Mật khẩu cần ít nhất 6 ký tự, có chữ hoa, chữ thường và số.", ticket, student);
        }
        if (!_verification.Consume(ticket)) return RegistrationPage("Phiên đã được sử dụng hoặc hết hạn.");
        _verification.Clear(HttpContext);
        user.MaNguoiNhan = student.MaNguoiNhan;
        user.HoTen = student.HoTen;
        user.MaDonVi = null;
        try
        {
            var result = await _db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
            {
                await using var transaction = await _db.Database.BeginTransactionAsync();
                var saved = existing ? await _userManager.UpdateAsync(user) : await _userManager.CreateAsync(user, password!);
                if (saved.Succeeded && !existing) saved = await _userManager.AddToRoleAsync(user, "ChuVanBang");
                if (saved.Succeeded) await transaction.CommitAsync();
                return saved;
            });
            if (!result.Succeeded) return RegistrationPage("Không thể lưu tài khoản. Hãy kiểm tra tên đăng nhập và email.");
        }
        catch (DbUpdateException)
        {
            return RegistrationPage("Hồ sơ hoặc tài khoản đã được sử dụng. Hãy kiểm tra lại.");
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        TempData["SuccessMessage"] = existing ? "Đã liên kết hồ sơ sinh viên." : "Đã tạo tài khoản và liên kết hồ sơ.";
        return RedirectToAction("Index", "YeuCauCapPhat");
    }
}
