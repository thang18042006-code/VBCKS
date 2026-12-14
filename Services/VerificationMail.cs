using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace HeThongVanBangSo.Services;

// Chỉ thông tin trạng thái được đưa ra giao diện, không chuyển cấu hình SMTP vào View.
public sealed record VerificationMailStatus(bool Managed, bool Local, bool Broken, string? Sender)
{
    public bool Ready => !Broken && (Local || Sender != null);
}

public sealed class VerificationMail
{
    private sealed class Settings
    {
        public required string Host { get; init; }
        public required int Port { get; init; }
        public required string From { get; init; }
        public string? User { get; init; }
        public string? Password { get; init; }
    }

    private readonly IDataProtector _protector;
    private readonly ILogger<VerificationMail> _logger;
    private readonly string _settingsFile;
    private readonly string _pickup;
    private readonly bool _development;
    private readonly bool _managed;
    private readonly object _gate = new();
    private Settings? _settings;
    private bool _broken;

    public VerificationMail(IConfiguration config, IWebHostEnvironment env,
        IDataProtectionProvider provider, ILogger<VerificationMail> logger)
    {
        _logger = logger;
        _development = env.IsDevelopment();
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VBCC");
        var id = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(env.ContentRootPath + "|" + env.EnvironmentName)))[..20];
        _protector = provider.CreateProtector("VBCC.Gmail.v1", id);
        _settingsFile = Path.Combine(root, "Settings", $"gmail-{id}.dat");
        _pickup = Path.Combine(root, "Mail", config["Verification:Mailbox"] == "QA" ? "QA" : "Development");

        // Cấu hình SMTP do máy chủ cung cấp luôn được ưu tiên.
        _managed = !string.IsNullOrWhiteSpace(config["Smtp:Host"]);
        if (_managed)
        {
            if (!int.TryParse(config["Smtp:Port"] ?? "587", out var port) || port is < 1 or > 65535 ||
                !MailAddress.TryCreate(config["Smtp:From"], out var address))
            {
                _broken = true;
                return;
            }
            _settings = new Settings { Host = config["Smtp:Host"]!, Port = port, From = address.Address,
                User = config["Smtp:User"], Password = config["Smtp:Password"] };
            return;
        }

        try
        {
            var json = _protector.Unprotect(File.ReadAllText(_settingsFile));
            _settings = JsonSerializer.Deserialize<Settings>(json) ?? throw new JsonException();
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException or JsonException)
        {
            _broken = true;
            _logger.LogWarning("Không đọc được cấu hình Gmail đã mã hóa ({Type}).", ex.GetType().Name);
        }
    }

    public VerificationMailStatus Status
    {
        get
        {
            lock (_gate)
                return new(_managed, _development && _settings == null && !_broken, _broken, _settings?.From);
        }
    }

    public async Task<string?> EnableGmail(string? sender, string? password, CancellationToken cancellation)
    {
        if (_managed) return "Máy chủ đang quản lý cấu hình SMTP.";
        sender = sender?.Trim();
        if (!MailAddress.TryCreate(sender, out var address) || address.Address != sender ||
            !address.Host.Contains('.') || sender.Length > 254)
            return "Hãy nhập địa chỉ Gmail hoặc Google Workspace đầy đủ.";
        var secret = string.Concat((password ?? "").Where(c => !char.IsWhiteSpace(c)));
        if (secret.Length != 16 || !secret.All(char.IsAsciiLetterOrDigit))
            return "Nhập mật khẩu ứng dụng 16 ký tự được Google cấp. Không dùng mật khẩu đăng nhập Gmail.";

        var candidate = new Settings { Host = "smtp.gmail.com", Port = 587,
            From = sender, User = sender, Password = secret };
        try
        {
            await Deliver(candidate, sender, "VBCC | Kiểm tra gửi thư",
                "Đây là thư kiểm tra từ hệ thống văn bằng. Hãy kiểm tra trạng thái lưu cấu hình trên trang quản trị.", cancellation);
        }
        catch (Exception ex) when (IsMailFailure(ex))
        {
            _logger.LogWarning("Gửi thử Gmail thất bại ({Type}).", ex.GetType().Name);
            return "Gmail chưa nhận thư thử. Kiểm tra địa chỉ, mật khẩu ứng dụng, quyền gửi SMTP và kết nối cổng 587. Cấu hình cũ vẫn được giữ.";
        }

        try
        {
            var encrypted = _protector.Protect(JsonSerializer.Serialize(candidate));
            lock (_gate)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_settingsFile)!);
                var temp = _settingsFile + ".tmp";
                File.WriteAllText(temp, encrypted);
                File.Move(temp, _settingsFile, overwrite: true);
                _settings = candidate;
                _broken = false;
            }
            return null;
        }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning("Không lưu được cấu hình Gmail ({Type}).", ex.GetType().Name);
            return "Gmail đã nhận thư thử nhưng máy chủ chưa lưu được cấu hình. Kiểm tra quyền ghi thư mục VBCC.";
        }
    }

    public bool Disconnect()
    {
        if (_managed) return false;
        lock (_gate)
        {
            try
            {
                if (File.Exists(_settingsFile) || _settings != null || _broken) File.Delete(_settingsFile);
                _settings = null;
                _broken = false;
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning("Không gỡ được cấu hình Gmail ({Type}).", ex.GetType().Name);
                return false;
            }
        }
    }

    public async Task<bool> SendCode(string recipient, string code, CancellationToken cancellation)
    {
        Settings? settings;
        lock (_gate)
        {
            if (_broken || (_settings == null && !_development)) return false;
            settings = _settings;
        }
        try
        {
            await Deliver(settings, recipient, "VBCC | Mã xác minh sinh viên",
                $"Mã xác minh của bạn là {code}. Mã có hiệu lực 5 phút. Không chia sẻ mã với người khác.", cancellation);
            return true;
        }
        catch (Exception ex) when (IsMailFailure(ex))
        {
            _logger.LogWarning("Gửi mã xác minh thất bại ({Type}).", ex.GetType().Name);
            return false;
        }
    }

    private static bool IsMailFailure(Exception ex) => ex is SmtpException or FormatException or IOException
        or InvalidOperationException or UnauthorizedAccessException or OperationCanceledException or ArgumentException;

    private async Task Deliver(Settings? settings, string recipient, string subject, string body, CancellationToken cancellation)
    {
        using var client = new SmtpClient();
        if (settings == null)
        {
            Directory.CreateDirectory(_pickup);
            client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            client.PickupDirectoryLocation = _pickup;
        }
        else
        {
            client.Host = settings.Host;
            client.Port = settings.Port;
            client.EnableSsl = true;
            if (!string.IsNullOrWhiteSpace(settings.User))
                client.Credentials = new NetworkCredential(settings.User, settings.Password);
        }

        using var mail = new MailMessage
        {
            From = new MailAddress(settings?.From ?? "vbcc@localhost.local", "VBCC"),
            Subject = subject, Body = body, BodyEncoding = Encoding.UTF8,
            BodyTransferEncoding = System.Net.Mime.TransferEncoding.QuotedPrintable
        };
        mail.To.Add(new MailAddress(recipient));
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
        timeout.CancelAfter(TimeSpan.FromSeconds(20));
        await client.SendMailAsync(mail, timeout.Token);
    }
}
