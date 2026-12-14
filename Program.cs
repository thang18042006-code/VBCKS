using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using HeThongVanBangSo.Data;
using HeThongVanBangSo.Models;
using HeThongVanBangSo.Services;
using System.Text.Json.Serialization;
using Microsoft.Extensions.FileProviders;
using System.IO;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables().AddCommandLine(args);
builder.Services.AddMemoryCache();
builder.Services.AddSingleton(new RegistrationPolicy(
    builder.Configuration.GetValue<bool>("Registration:EmailOtpEnabled"), builder.Environment.IsDevelopment()));
builder.Services.AddSingleton<VerificationMail>();
builder.Services.AddSingleton<StudentVerification>();
builder.Services.AddScoped<StudentWorkbook>();

// Giới hạn kích thước request body: 15 MB (bao gồm cả metadata của multipart form)
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 15 * 1024 * 1024;
});

// 1. Cấu hình DbContext kết nối SQL Server
builder.Services.AddDbContext<HeThongVanBangDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.CommandTimeout(120).EnableRetryOnFailure()
    )
);

// 2. Cấu hình ASP.NET Core Identity
builder.Services.AddIdentity<NguoiDung, IdentityRole>(options =>
{
    // Cấu hình Password (tùy chỉnh cho phù hợp môi trường dev)
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Cấu hình Lockout
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // Cấu hình User
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<HeThongVanBangDbContext>()
.AddDefaultTokenProviders();

// Cấu hình Cookie cho Login/AccessDenied
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.LogoutPath = "/Account/Logout";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Cấu hình External Authentication (Google OAuth 2.0)
var googleConfig = builder.Configuration.GetSection("Authentication:Google");
var googleClientId = googleConfig["ClientId"];
var googleClientSecret = googleConfig["ClientSecret"];

var authBuilder = builder.Services.AddAuthentication();
if (!string.IsNullOrWhiteSpace(googleClientId) && !googleClientId.StartsWith("YOUR_") &&
    !string.IsNullOrWhiteSpace(googleClientSecret) && !googleClientSecret.StartsWith("YOUR_"))
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId = googleClientId;
        options.ClientSecret = googleClientSecret;
        options.CallbackPath = "/signin-google";
    });
}

// 3. Đăng ký Dependency Injection cho Service Ký số & Băm SHA-256
builder.Services.AddSingleton<ISignatureService, SignatureService>();
builder.Services.AddSingleton<IVanBangTemplateService, VanBangTemplateService>();

// 4. Cấu hình Controllers (API & MVC) và xử lý JSON vòng lặp
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Cấu hình AntiForgery Token cho các request AJAX
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
});

// 5. Cấu hình CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ========== SEED DATA: Tạo Role và Admin mặc định ==========
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var templateService = services.GetRequiredService<IVanBangTemplateService>();
        templateService.EnsureTemplatesExist(app.Environment.ContentRootPath);

        var dbContext = services.GetRequiredService<HeThongVanBangDbContext>();
        dbContext.Database.Migrate();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<NguoiDung>>();

        // Tạo 3 Role
        string[] roleNames = { "Admin", "NhanVien", "ChuVanBang" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Tạo tài khoản Admin mặc định
        string adminEmail = "admin@hethong.vn";
        string? adminPassword = builder.Configuration["Bootstrap:AdminPassword"];
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                if (!app.Environment.IsDevelopment())
                    throw new InvalidOperationException("Cần cấu hình Bootstrap__AdminPassword cho lần khởi tạo.");
                var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VBCC");
                Directory.CreateDirectory(folder);
                var passwordFile = Path.Combine(folder, $"admin-{Guid.NewGuid():N}.txt");
                adminPassword = "Vb8!" + Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));
                await File.WriteAllTextAsync(passwordFile, adminPassword);
                app.Logger.LogWarning("Mật khẩu quản trị tạm thời được lưu tại {File}. Đổi mật khẩu và xóa tệp sau lần đăng nhập đầu.", passwordFile);
            }
            adminUser = new NguoiDung
            {
                UserName = "admin",
                Email = adminEmail,
                HoTen = "Quản trị viên",
                EmailConfirmed = true,
                NgayTao = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                result = await userManager.AddToRoleAsync(adminUser, "Admin");
            }
            if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        // Tài khoản sinh viên chỉ được tạo sau khi đối chiếu hồ sơ.
        // Bản cài mới lấy hồ sơ mẫu từ các văn bằng có sẵn để giữ đúng người và trường.
        if (!await dbContext.HoSoTotNghieps.AnyAsync())
        {
            var issued = await dbContext.VanBangChungChis.AsNoTracking()
                .Where(v => v.TrangThaiDuyet == TrangThaiPhanLuong.DaBanHanh && v.TrangThai == "HOP_LE")
                .OrderByDescending(v => v.NgayCap).ToListAsync();
            foreach (var v in issued.DistinctBy(v => (v.MaNguoiNhan, v.MaDonVi, v.TenVanBang)))
                dbContext.HoSoTotNghieps.Add(new HoSoTotNghiep
                {
                    MaNguoiNhan = v.MaNguoiNhan, MaDonVi = v.MaDonVi, TenVanBang = v.TenVanBang,
                    XepLoai = v.XepLoai, NamTotNghiep = v.NamTotNghiep, TrangThai = true
                });
            await dbContext.SaveChangesAsync();
        }

        // Đơn vị chưa cấp văn bằng sẽ tạo khóa ở lần cấp hoặc duyệt đầu tiên.
        var signatureService = services.GetRequiredService<ISignatureService>();
        // Mỗi bản cài mới có khóa riêng. Giữ nguyên các khóa đang dùng trên cơ sở dữ liệu cũ.
        var placeholders = await dbContext.KhoaKySos.Where(k => k.PrivateKeyMaHoa == "GENERATE_ON_FIRST_RUN").ToListAsync();
        foreach (var key in placeholders)
        {
            var pair = signatureService.GenerateRsaKeyPair(2048);
            key.PrivateKeyMaHoa = pair.PrivateKey;
            key.PublicKeyText = pair.PublicKey;
        }
        if (placeholders.Count > 0) await dbContext.SaveChangesAsync();
        var missingKeys = await dbContext.DonViPhatHanhs
            .Where(d => d.TrangThaiHoatDong && d.DanhSachVanBang.Any() &&
                !d.DanhSachKhoaKySo.Any(k => k.TrangThai && k.NgayHetHan > DateTime.UtcNow))
            .Select(d => d.MaDonVi).ToListAsync();
        foreach (var unit in missingKeys)
        {
            var keyPair = signatureService.GenerateRsaKeyPair(2048);
            dbContext.KhoaKySos.Add(new KhoaKySo
            {
                MaDonVi = unit,
                PublicKeyText = keyPair.PublicKey,
                PrivateKeyMaHoa = keyPair.PrivateKey,
                NgayHetHan = DateTime.UtcNow.AddYears(10),
                TrangThai = true
            });
        }
        await dbContext.SaveChangesAsync();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Không thể khởi tạo cơ sở dữ liệu và tài khoản quản trị.");
        throw;
    }
}

// 6. Cấu hình Middleware
app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseStaticFiles(); // Cho phép truy cập file tĩnh (wwwroot, css, js)

var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "Uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}
// PDF cá nhân được phục vụ qua action có kiểm tra quyền, tách khỏi các mẫu dùng chung.
foreach (var subfolder in new[] { "Templates", "mau-word", "mau-pdf" })
{
    var directory = Directory.CreateDirectory(Path.Combine(uploadsPath, subfolder));
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(directory.FullName),
        RequestPath = "/Uploads/" + subfolder
    });
}

app.UseRouting();

app.UseAuthentication(); // Phải đặt TRƯỚC UseAuthorization
app.UseAuthorization();

// Map API Controllers
app.MapControllers();

// Map MVC Default Route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
