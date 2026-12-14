using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;
using System.Text.Json.Nodes;

namespace HeThongVanBangSo.Controllers
{
    [Authorize(Roles = "Admin")]
    public class QuanLyHeThongController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly RegistrationPolicy _registration;

        public QuanLyHeThongController(IConfiguration configuration, IWebHostEnvironment env, RegistrationPolicy registration)
        {
            _registration = registration;
            _configuration = configuration;
            _env = env;
        }

        private bool SecureMailForm => Request.IsHttps ||
            (HttpContext.Connection.RemoteIpAddress is { } ip && System.Net.IPAddress.IsLoopback(ip));

        [HttpGet, ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult CauHinhEmail([FromServices] VerificationMail mail)
        {
            if (!_registration.EmailOtpEnabled) return NotFound();
            ViewBag.SecureMailForm = SecureMailForm;
            return View(mail.Status);
        }

        [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(8192)]
        public async Task<IActionResult> CauHinhEmail([FromServices] VerificationMail mail,
            [FromServices] StudentVerification verification, [FromForm] string? sender, [FromForm] string? appPassword)
        {
            if (!_registration.EmailOtpEnabled) return NotFound();
            if (!SecureMailForm) return Forbid();
            if (!verification.Allow("smtp-test:" + User.Identity?.Name, 5, TimeSpan.FromMinutes(5)))
            {
                TempData["MailError"] = "Đã thử 5 lần. Hãy đợi 5 phút trước khi thử lại.";
                return RedirectToAction(nameof(CauHinhEmail));
            }

            var error = await mail.EnableGmail(sender, appPassword, HttpContext.RequestAborted);
            if (error == null)
                TempData["MailSuccess"] = "Gmail đã nhận thư thử và hệ thống đã bật gửi OTP thật. Hãy kiểm tra hộp thư người gửi.";
            else
            {
                TempData["MailError"] = error;
                if (sender?.Length <= 254) TempData["MailSender"] = sender;
            }
            return RedirectToAction(nameof(CauHinhEmail));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult GoGmail([FromServices] VerificationMail mail)
        {
            if (!_registration.EmailOtpEnabled) return NotFound();
            if (!SecureMailForm) return Forbid();
            if (!mail.Disconnect()) TempData["MailError"] = "Không thể gỡ cấu hình Gmail trên máy chủ.";
            else TempData["MailSuccess"] = "Đã gỡ Gmail. Hãy thu hồi mật khẩu ứng dụng trong tài khoản Google nếu không dùng nữa.";
            return RedirectToAction(nameof(CauHinhEmail));
        }

        // GET: /QuanLyHeThong/CauHinhGoogle
        [HttpGet]
        public IActionResult CauHinhGoogle()
        {
            string appSettingsPath = Path.Combine(_env.ContentRootPath, "appsettings.Local.json");
            string clientId = string.Empty;
            string clientSecret = string.Empty;

            if (System.IO.File.Exists(appSettingsPath))
            {
                try
                {
                    var jsonString = System.IO.File.ReadAllText(appSettingsPath);
                    var jsonNode = JsonNode.Parse(jsonString);
                    var googleNode = jsonNode?["Authentication"]?["Google"];
                    clientId = googleNode?["ClientId"]?.ToString() ?? string.Empty;
                    clientSecret = googleNode?["ClientSecret"]?.ToString() ?? string.Empty;
                }
                catch { }
            }

            if (string.IsNullOrEmpty(clientId))
            {
                var googleConfig = _configuration.GetSection("Authentication:Google");
                clientId = googleConfig["ClientId"] ?? string.Empty;
                clientSecret = googleConfig["ClientSecret"] ?? string.Empty;
            }

            var origin = $"{Request.Scheme}://{Request.Host}";
            var redirectUri = $"{origin}/signin-google";

            bool daCauHinh = !string.IsNullOrWhiteSpace(clientId) &&
                             !clientId.StartsWith("YOUR_") &&
                             !clientId.StartsWith("not-configured") &&
                             !string.IsNullOrWhiteSpace(clientSecret) &&
                             !clientSecret.StartsWith("YOUR_");

            var model = new CauHinhGoogleViewModel
            {
                ClientId = clientId.StartsWith("YOUR_") ? string.Empty : clientId,
                ClientSecret = string.Empty,
                OriginUri = origin,
                RedirectUri = redirectUri,
                ConsoleUrl = "https://console.cloud.google.com/apis/credentials",
                DaCauHinh = daCauHinh
            };

            return View(model);
        }

        // POST: /QuanLyHeThong/CauHinhGoogle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CauHinhGoogle(CauHinhGoogleViewModel model)
        {
            try
            {
                string appSettingsPath = Path.Combine(_env.ContentRootPath, "appsettings.Local.json");
                var jsonString = System.IO.File.Exists(appSettingsPath) ? await System.IO.File.ReadAllTextAsync(appSettingsPath) : "{}";
                var jsonNode = JsonNode.Parse(jsonString);

                if (jsonNode != null)
                {
                    var authNode = jsonNode["Authentication"] ?? (jsonNode["Authentication"] = new JsonObject());
                    var googleNode = authNode["Google"] ?? (authNode["Google"] = new JsonObject());

                    googleNode["ClientId"] = model.ClientId?.Trim() ?? string.Empty;

                    // Nếu người dùng nhập secret mới -> lưu; nếu để trống và trước đó đã có thì giữ nguyên
                    if (!string.IsNullOrWhiteSpace(model.ClientSecret))
                    {
                        googleNode["ClientSecret"] = model.ClientSecret.Trim();
                    }
                    else if (googleNode["ClientSecret"] == null)
                    {
                        googleNode["ClientSecret"] = string.Empty;
                    }

                    googleNode["AuthorizedRedirectUri"] = $"{Request.Scheme}://{Request.Host}/signin-google";
                    googleNode["HuongDanLayMa"] = "https://console.cloud.google.com/apis/credentials";

                    var jsonOptions = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                    await System.IO.File.WriteAllTextAsync(appSettingsPath, jsonNode.ToJsonString(jsonOptions));

                    TempData["SuccessMessage"] = "Đã lưu cấu hình Google. Khởi động lại ứng dụng để áp dụng.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi cập nhật cấu hình: {ex.Message}";
            }

            return RedirectToAction(nameof(CauHinhGoogle));
        }

        // POST: /QuanLyHeThong/DatLaiGoogleDev
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLaiGoogleDev()
        {
            try
            {
                string appSettingsPath = Path.Combine(_env.ContentRootPath, "appsettings.Local.json");
                var jsonString = System.IO.File.Exists(appSettingsPath) ? await System.IO.File.ReadAllTextAsync(appSettingsPath) : "{}";
                var jsonNode = JsonNode.Parse(jsonString);

                if (jsonNode != null)
                {
                    var authNode = jsonNode["Authentication"] ?? (jsonNode["Authentication"] = new JsonObject());
                    var googleNode = authNode["Google"] ?? (authNode["Google"] = new JsonObject());

                    googleNode["ClientId"] = "YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com";
                    googleNode["ClientSecret"] = "YOUR_GOOGLE_CLIENT_SECRET";

                    var jsonOptions = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };
                    await System.IO.File.WriteAllTextAsync(appSettingsPath, jsonNode.ToJsonString(jsonOptions));

                    TempData["SuccessMessage"] = "Đã gỡ cấu hình Google. Khởi động lại ứng dụng để áp dụng.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi: {ex.Message}";
            }

            return RedirectToAction(nameof(CauHinhGoogle));
        }
    }
}
