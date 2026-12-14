using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;
using HeThongVanBangSo.Models;

namespace HeThongVanBangSo.Services;

public sealed record RegistrationPolicy(bool EmailOtpEnabled, bool Development)
{
    public bool NeedsBirthDate(HttpContext context) => !EmailOtpEnabled &&
        !(Development && context.Connection.RemoteIpAddress is { } ip && System.Net.IPAddress.IsLoopback(ip)
            && context.Request.Host.Host is "localhost" or "127.0.0.1" or "[::1]");
}

// Phiên đăng ký chỉ dùng một lần, gắn với trình duyệt và tài khoản đăng nhập.
public sealed class StudentVerification(IMemoryCache cache, VerificationMail mail, RegistrationPolicy policy)
{
    public sealed record Ticket(long StudentId, string Email, string Cccd, string Username, string? UserId,
        DateTime BirthDate, bool CheckedBirthDate, DateTimeOffset Expires, string? Code)
    {
        public string ConfirmationId { get; } = Guid.NewGuid().ToString("N");
        public int Attempts { get; set; }
        public bool Verified { get; set; }
        public bool Consumed { get; set; }
    }

    private readonly object gate = new();
    private const string Cookie = "vbcc.registration";
    public RegistrationPolicy Policy => policy;
    public bool Local => policy.EmailOtpEnabled && mail.Status.Local;
    public bool Configured => !policy.EmailOtpEnabled || mail.Status.Ready;

    public bool Allow(string key, int limit, TimeSpan interval)
    {
        lock (gate)
        {
            var counter = cache.GetOrCreate("limit:" + key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = interval;
                return new int[1];
            })!;
            return ++counter[0] <= limit;
        }
    }

    public void Clear(HttpContext http)
    {
        if (http.Request.Cookies[Cookie] is not string key) return;
        cache.Remove("registration:" + key);
        http.Response.Cookies.Delete(Cookie, new CookieOptions { Path = "/Account" });
    }

    public async Task<Ticket?> Begin(HttpContext http, NguoiNhan? student, string username, string? userId, DateTime? birthDate)
    {
        var needsDate = policy.NeedsBirthDate(http);
        if (!policy.EmailOtpEnabled && (student == null || needsDate && student.NgaySinh.Date != birthDate?.Date))
            return null;
        var key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var lifetime = TimeSpan.FromMinutes(5);
        var code = policy.EmailOtpEnabled ? RandomNumberGenerator.GetInt32(100000, 1000000).ToString() : null;
        var ticket = new Ticket(student?.MaNguoiNhan ?? 0, student?.Email ?? "", student?.SoCCCD ?? "",
            username, userId, student?.NgaySinh.Date ?? default, needsDate, DateTimeOffset.UtcNow.Add(lifetime), code);
        if (code != null && student != null && !await mail.SendCode(ticket.Email, code, http.RequestAborted))
            return null;
        cache.Set("registration:" + key, ticket, ticket.Expires);
        http.Response.Cookies.Append(Cookie, key, new CookieOptions
        {
            HttpOnly = true, SameSite = SameSiteMode.Lax, Secure = http.Request.IsHttps,
            MaxAge = lifetime, Path = "/Account"
        });
        return ticket;
    }

    public Ticket? Read(HttpContext http, string? userId)
    {
        var ticket = cache.Get<Ticket>("registration:" + http.Request.Cookies[Cookie]);
        return ticket is { Consumed: false } && ticket.UserId == userId && ticket.Expires > DateTimeOffset.UtcNow &&
            ticket.CheckedBirthDate == policy.NeedsBirthDate(http) && policy.EmailOtpEnabled == (ticket.Code != null)
            ? ticket : null;
    }

    public bool Verify(Ticket ticket, string? code)
    {
        lock (gate)
        {
            if (!policy.EmailOtpEnabled || ticket.Code == null || ticket.Consumed || ticket.Verified || ticket.Attempts >= 5) return false;
            ticket.Attempts++;
            ticket.Verified = ticket.StudentId > 0 && ticket.Code == code?.Trim();
            return ticket.Verified;
        }
    }

    public bool Consume(Ticket ticket)
    {
        lock (gate)
        {
            if (ticket.StudentId <= 0 || policy.EmailOtpEnabled && !ticket.Verified ||
                ticket.Consumed || ticket.Expires <= DateTimeOffset.UtcNow) return false;
            ticket.Consumed = true;
            return true;
        }
    }
}
