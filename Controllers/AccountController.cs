using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using HeThongVanBangSo.Models;
using System.Security.Claims;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Services;

namespace HeThongVanBangSo.Controllers
{
    public partial class AccountController : Controller
    {
        private readonly UserManager<NguoiDung> _userManager;
        private readonly SignInManager<NguoiDung> _signInManager;
        private readonly HeThongVanBangDbContext _db;
        private readonly StudentVerification _verification;
        private readonly IConfiguration _configuration;

        public AccountController(
            UserManager<NguoiDung> userManager,
            SignInManager<NguoiDung> signInManager,
            HeThongVanBangDbContext db, StudentVerification verification,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _db = db;
            _verification = verification;
            _configuration = configuration;
        }

        // ==================== LOGIN ====================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe = false, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập tên đăng nhập hoặc email và mật khẩu.";
                return View();
            }

            email = email.Trim();
            var user = await _userManager.FindByEmailAsync(email) ?? await _userManager.FindByNameAsync(email);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Tên đăng nhập, email hoặc mật khẩu không chính xác.";
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!, password, rememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                if (user.MaNguoiNhan == null && await _userManager.IsInRoleAsync(user, "ChuVanBang"))
                    return RedirectToAction(nameof(Register));
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                TempData["ErrorMessage"] = "Tài khoản đã bị khóa do đăng nhập sai quá nhiều lần. Vui lòng thử lại sau 5 phút.";
                return View();
            }

            TempData["ErrorMessage"] = "Tên đăng nhập, email hoặc mật khẩu không chính xác.";
            return View();
        }

        // ==================== GOOGLE EXTERNAL LOGIN ====================

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLogin(string provider = "Google", string? returnUrl = null)
        {
            var googleConfig = _configuration.GetSection("Authentication:Google");
            var clientId = googleConfig["ClientId"];
            var clientSecret = googleConfig["ClientSecret"];

            // Chỉ kích hoạt Google OAuth nếu cấu hình đầy đủ cả ClientId và ClientSecret hợp lệ
            if (!string.IsNullOrWhiteSpace(clientId) && !clientId.StartsWith("YOUR_") &&
                !string.IsNullOrWhiteSpace(clientSecret) && !clientSecret.StartsWith("YOUR_"))
            {
                var schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
                if (schemes.Any(s => s.Name.Equals(provider, StringComparison.OrdinalIgnoreCase)))
                {
                    var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
                    var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
                    return Challenge(properties, provider);
                }
            }

            TempData["ErrorMessage"] = "Đăng nhập Google chưa được cấu hình. Hãy dùng tên đăng nhập hoặc email.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
        {
            if (remoteError != null)
            {
                TempData["ErrorMessage"] = $"Lỗi từ dịch vụ Google: {remoteError}";
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                TempData["ErrorMessage"] = "Không thể lấy thông tin đăng nhập từ Google.";
                return RedirectToAction(nameof(Login));
            }

            // Đăng nhập nếu user đã liên kết
            var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (signInResult.Succeeded)
            {
                TempData["SuccessMessage"] = "Đăng nhập bằng tài khoản Google thành công!";
                return RedirectToLocal(returnUrl);
            }

            if (signInResult.IsLockedOut)
            {
                TempData["ErrorMessage"] = "Tài khoản Google này hiện đang bị tạm khóa.";
                return RedirectToAction(nameof(Login));
            }

            // Chỉ liên kết Google khi chủ tài khoản đã đăng nhập và chọn liên kết từ hồ sơ.
            TempData["ErrorMessage"] = "Google chưa được liên kết. Hãy đăng ký hoặc đăng nhập rồi chọn Liên kết Google trong tài khoản.";
            return RedirectToAction(nameof(Login));
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> LinkGoogle()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.MaNguoiNhan == null || !User.IsInRole("ChuVanBang")) return Forbid();
            if (!(await _signInManager.GetExternalAuthenticationSchemesAsync()).Any(x => x.Name == "Google"))
                return RedirectToAction(nameof(Profile));
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google",
                Url.Action(nameof(LinkGoogleCallback)), user.Id);
            return Challenge(properties, "Google");
        }

        [Authorize(Roles = "ChuVanBang"), HttpGet]
        public async Task<IActionResult> LinkGoogleCallback()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user?.MaNguoiNhan == null) return Forbid();
            var info = await _signInManager.GetExternalLoginInfoAsync(user.Id);
            if (info?.LoginProvider == "Google" && (await _userManager.AddLoginAsync(user, info)).Succeeded)
                TempData["TK_ThanhCong"] = "Đã liên kết Google.";
            else TempData["TK_Loi"] = "Không thể liên kết tài khoản Google này.";
            return RedirectToAction(nameof(Profile));
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        // ==================== LOGOUT ====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["SuccessMessage"] = "Bạn đã đăng xuất thành công.";
            return RedirectToAction("Index", "Home");
        }

        // ==================== THÔNG TIN TÀI KHOẢN (SỬA EMAIL) ====================

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            ViewBag.GoogleAvailable = (await _signInManager.GetExternalAuthenticationSchemesAsync()).Any(x => x.Name == "Google");
            ViewBag.GoogleLinked = (await _userManager.GetLoginsAsync(user)).Any(x => x.LoginProvider == "Google");
            ViewBag.VaiTro = await LayTenVaiTroAsync(user);
            return View(user);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(string email)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            if (User.IsInRole("ChuVanBang") || user.MaNguoiNhan.HasValue) return RedirectToAction(nameof(Profile));
            email = (email ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(email))
            {
                TempData["TK_Loi"] = "Vui lòng nhập email.";
            }
            else if (string.Equals(email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["TK_Loi"] = "Email mới trùng với email hiện tại.";
            }
            else
            {
                var emailCu = user.Email;
                var daXacNhanCu = user.EmailConfirmed;

                user.Email = email;
                user.EmailConfirmed = true; // hệ thống không có bước xác nhận email (giống Register)

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);
                    TempData["TK_ThanhCong"] = "Đã cập nhật email. Lần sau hãy đăng nhập bằng email mới.";
                    return RedirectToAction(nameof(Profile));
                }

                // Lỗi (trùng email, sai định dạng...): trả lại giá trị cũ để trang hiển thị đúng
                user.Email = emailCu;
                user.EmailConfirmed = daXacNhanCu;
                TempData["TK_Loi"] = GopLoiIdentity(result);
            }

            ViewBag.VaiTro = await LayTenVaiTroAsync(user);
            return View(user);
        }

        // ==================== ĐỔI MẬT KHẨU ====================

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ChangePassword()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            ViewBag.CoMatKhau = await _userManager.HasPasswordAsync(user);
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string? currentPassword, string newPassword, string confirmPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction(nameof(Login));

            // Tài khoản đăng ký bằng Google chưa có mật khẩu -> cho phép "đặt mật khẩu"
            bool coMatKhau = await _userManager.HasPasswordAsync(user);
            ViewBag.CoMatKhau = coMatKhau;

            if (string.IsNullOrWhiteSpace(newPassword) || (coMatKhau && string.IsNullOrWhiteSpace(currentPassword)))
            {
                TempData["TK_Loi"] = "Vui lòng điền đầy đủ thông tin.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                TempData["TK_Loi"] = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            if (coMatKhau && newPassword == currentPassword)
            {
                TempData["TK_Loi"] = "Mật khẩu mới phải khác mật khẩu hiện tại.";
                return View();
            }

            var result = coMatKhau
                ? await _userManager.ChangePasswordAsync(user, currentPassword!, newPassword)
                : await _userManager.AddPasswordAsync(user, newPassword);

            if (result.Succeeded)
            {
                // Đổi mật khẩu làm mới SecurityStamp -> phải đăng nhập lại cookie, nếu không sẽ bị văng ra
                await _signInManager.RefreshSignInAsync(user);
                TempData["TK_ThanhCong"] = coMatKhau ? "Đổi mật khẩu thành công." : "Đặt mật khẩu thành công.";
                return RedirectToAction(nameof(ChangePassword));
            }

            TempData["TK_Loi"] = GopLoiIdentity(result);
            return View();
        }

        // ---- hàm phụ (đặt cuối class AccountController, trước dấu } đóng class) ----

        private async Task<string> LayTenVaiTroAsync(NguoiDung user)
        {
            if (await _userManager.IsInRoleAsync(user, "Admin")) return "Quản trị viên";
            if (await _userManager.IsInRoleAsync(user, "NhanVien")) return "Nhân viên";
            return "Chủ văn bằng";
        }

        private static string GopLoiIdentity(IdentityResult result)
        {
            return string.Join(" ", result.Errors.Select(e => e.Code switch
            {
                "PasswordMismatch" => "Mật khẩu hiện tại không đúng.",
                "PasswordTooShort" => "Mật khẩu phải có ít nhất 6 ký tự.",
                "PasswordRequiresUpper" => "Mật khẩu phải chứa ít nhất 1 chữ in hoa.",
                "PasswordRequiresLower" => "Mật khẩu phải chứa ít nhất 1 chữ thường.",
                "PasswordRequiresDigit" => "Mật khẩu phải chứa ít nhất 1 chữ số.",
                "DuplicateEmail" => "Email này đã được tài khoản khác sử dụng.",
                "InvalidEmail" => "Email không hợp lệ.",
                _ => e.Description
            }));
        }

        // ==================== ACCESS DENIED ====================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
