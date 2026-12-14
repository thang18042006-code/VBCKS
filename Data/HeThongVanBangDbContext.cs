using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using HeThongVanBangSo.Models;

namespace HeThongVanBangSo.Data
{
    public class HeThongVanBangDbContext : IdentityDbContext<NguoiDung>
    {
        public HeThongVanBangDbContext(DbContextOptions<HeThongVanBangDbContext> options)
            : base(options)
        {
        }

        public DbSet<DonViPhatHanh> DonViPhatHanhs { get; set; } = null!;
        public DbSet<NguoiNhan> NguoiNhans { get; set; } = null!;
        public DbSet<HoSoTotNghiep> HoSoTotNghieps { get; set; } = null!;
        public DbSet<KhoaKySo> KhoaKySos { get; set; } = null!;
        public DbSet<VanBangChungChi> VanBangChungChis { get; set; } = null!;
        public DbSet<LichSuKiemTra> LichSuKiemTras { get; set; } = null!;
        public DbSet<NguoiDung> NguoiDungs { get; set; } = null!;
        public DbSet<YeuCauCapPhat> YeuCauCapPhats { get; set; } = null!;
        public DbSet<MauVanBang> MauVanBangs { get; set; } = null!;
        public DbSet<ThongBao> ThongBaos { get; set; } = null!;
        public DbSet<VanBanQPPL> VanBanQPPLs { get; set; } = null!;
        public DbSet<VideoHuongDan> VideoHuongDans { get; set; } = null!;
        public DbSet<MucGioiThieu> MucGioiThieus { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình bảng NguoiDung (Identity)
            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.HasIndex(n => n.MaNguoiNhan).IsUnique().HasFilter("[MaNguoiNhan] IS NOT NULL");
                entity.HasOne(n => n.SinhVien).WithOne().HasForeignKey<NguoiDung>(n => n.MaNguoiNhan)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(n => n.DonViPhatHanh)
                      .WithMany()
                      .HasForeignKey(n => n.MaDonVi)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // 1. Cấu hình bảng DonViPhatHanh
            modelBuilder.Entity<DonViPhatHanh>(entity =>
            {
                entity.HasIndex(e => e.MaCode).IsUnique();
            });

            // Cấu hình bảng MauVanBang
            modelBuilder.Entity<MauVanBang>(entity =>
            {
                entity.HasOne(m => m.DonViPhatHanh)
                      .WithMany(d => d.DanhSachMauVanBang)
                      .HasForeignKey(m => m.MaDonVi)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // 2. Cấu hình bảng NguoiNhan
            modelBuilder.Entity<NguoiNhan>(entity =>
            {
                entity.HasIndex(e => e.SoCCCD).IsUnique();
            });

            // 2b. Cấu hình bảng HoSoTotNghiep (người nhận tốt nghiệp văn bằng nào, tại đơn vị nào)
            modelBuilder.Entity<HoSoTotNghiep>(entity =>
            {
                entity.HasIndex(e => new { e.MaNguoiNhan, e.MaDonVi, e.TenVanBang })
                      .IsUnique()
                      .HasDatabaseName("UX_HoSoTotNghiep_NguoiNhan_DonVi_VanBang");
                entity.HasIndex(e => e.MaDonVi).HasDatabaseName("IX_HoSoTotNghiep_MaDonVi");

                entity.HasOne(h => h.NguoiNhan)
                      .WithMany(n => n.DanhSachHoSo)
                      .HasForeignKey(h => h.MaNguoiNhan)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.DonViPhatHanh)
                      .WithMany()
                      .HasForeignKey(h => h.MaDonVi)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Yêu cầu cấp phát gắn với hồ sơ tốt nghiệp
            modelBuilder.Entity<YeuCauCapPhat>(entity =>
            {
                entity.HasOne(y => y.HoSoTotNghiep)
                      .WithMany()
                      .HasForeignKey(y => y.MaHoSo)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // 3. Cấu hình bảng KhoaKySo
            modelBuilder.Entity<KhoaKySo>(entity =>
            {
                entity.HasOne(k => k.DonViPhatHanh)
                      .WithMany(d => d.DanhSachKhoaKySo)
                      .HasForeignKey(k => k.MaDonVi)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // 4. Cấu hình bảng VanBangChungChi
            modelBuilder.Entity<VanBangChungChi>(entity =>
            {
                entity.HasIndex(e => e.SoHieu).IsUnique();
                entity.HasIndex(e => e.MaBamSHA256).HasDatabaseName("IDX_VanBang_MaBam");

                entity.HasOne(v => v.DonViPhatHanh)
                      .WithMany(d => d.DanhSachVanBang)
                      .HasForeignKey(v => v.MaDonVi)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.NguoiNhan)
                      .WithMany(n => n.DanhSachVanBang)
                      .HasForeignKey(v => v.MaNguoiNhan)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.KhoaKySo)
                      .WithMany(k => k.DanhSachVanBang)
                      .HasForeignKey(v => v.MaKhoa)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.MauVanBang)
                      .WithMany(m => m.DanhSachVanBang)
                      .HasForeignKey(v => v.MaMau)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // 5. Cấu hình bảng LichSuKiemTra
            modelBuilder.Entity<LichSuKiemTra>(entity =>
            {
                entity.HasIndex(e => e.MaBamFileTaiLen);
            });

            // 6. Seed Data (Dữ liệu mẫu)
            modelBuilder.Entity<DonViPhatHanh>().HasData(
                new DonViPhatHanh { MaDonVi = 101, TenDonVi = "Đại học Công nghệ thông tin", MaCode = "UIT", Email = "info@uit.edu.vn", TrangThaiHoatDong = true },
                new DonViPhatHanh { MaDonVi = 102, TenDonVi = "Đại học Bách Khoa", MaCode = "HCMUT", Email = "info@hcmut.edu.vn", TrangThaiHoatDong = true }
            );

            modelBuilder.Entity<MauVanBang>().HasData(
                new MauVanBang { MaMau = 1, MaDonVi = 101, TenMau = "Mẫu Bằng Cử nhân CNTT", TenVanBang = "Bằng Cử nhân Công nghệ thông tin", DuongDanFileMauWord = "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", TrangThai = true, NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new MauVanBang { MaMau = 2, MaDonVi = 101, TenMau = "Mẫu Bằng Kỹ thuật phần mềm", TenVanBang = "Bằng Cử nhân Kỹ thuật phần mềm", DuongDanFileMauWord = "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", TrangThai = true, NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new MauVanBang { MaMau = 3, MaDonVi = 102, TenMau = "Mẫu Bằng Kỹ sư Cơ khí", TenVanBang = "Bằng Kỹ sư Cơ khí", DuongDanFileMauWord = "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", TrangThai = true, NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new MauVanBang { MaMau = 4, MaDonVi = 102, TenMau = "Mẫu Bằng Kỹ sư Điện tử", TenVanBang = "Bằng Kỹ sư Điện tử - Viễn thông", DuongDanFileMauWord = "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", TrangThai = true, NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );

            modelBuilder.Entity<NguoiNhan>().HasData(
                new NguoiNhan { MaNguoiNhan = 101, HoTen = "Nguyễn Văn A", SoCCCD = "079099001234", Email = "nguyenvana@gmail.com", NgaySinh = new DateTime(1999, 1, 15) },
                new NguoiNhan { MaNguoiNhan = 102, HoTen = "Trần Thị B", SoCCCD = "079200005678", Email = "tranthib@gmail.com", NgaySinh = new DateTime(2000, 5, 20) }
            );

            string samplePublicKey = @"GENERATE_ON_FIRST_RUN";

            string samplePrivateKey = @"GENERATE_ON_FIRST_RUN";

            modelBuilder.Entity<KhoaKySo>().HasData(
                new KhoaKySo { MaKhoa = 101, MaDonVi = 101, PublicKeyText = samplePublicKey, PrivateKeyMaHoa = samplePrivateKey, NgayHetHan = new DateTime(2030, 1, 1), TrangThai = true },
                new KhoaKySo { MaKhoa = 102, MaDonVi = 102, PublicKeyText = samplePublicKey, PrivateKeyMaHoa = samplePrivateKey, NgayHetHan = new DateTime(2030, 1, 1), TrangThai = true }
            );

            modelBuilder.Entity<VanBangChungChi>().HasData(
                new VanBangChungChi { MaVanBang = 101, MaDonVi = 101, MaNguoiNhan = 101, MaKhoa = 101, TenVanBang = "Bằng Cử nhân CNTT", SoHieu = "CNTT-001", DuongDanFileDaKy = "/files/bang-1.pdf", ChuKySo = "signature-1", MaBamSHA256 = "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855", NgayCap = new DateTime(2023, 7, 15), TrangThai = "HOP_LE", TrangThaiDuyet = TrangThaiPhanLuong.DaBanHanh, NgayTao = new DateTime(2023, 7, 10) },
                new VanBangChungChi { MaVanBang = 102, MaDonVi = 102, MaNguoiNhan = 102, MaKhoa = 102, TenVanBang = "Bằng Kỹ sư Cơ khí", SoHieu = "CK-002", DuongDanFileDaKy = "/files/bang-2.pdf", ChuKySo = "signature-2", MaBamSHA256 = "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855", NgayCap = new DateTime(2023, 8, 20), TrangThai = "HOP_LE", TrangThaiDuyet = TrangThaiPhanLuong.DaBanHanh, NgayTao = new DateTime(2023, 8, 15) }
            );

            // Seed Data Thông Báo
            modelBuilder.Entity<ThongBao>().HasData(
                new ThongBao
                {
                    MaThongBao = 1,
                    TieuDe = "Triển khai liên thông cơ sở dữ liệu văn bằng chứng chỉ toàn quốc",
                    TomTat = "Bộ Giáo dục và Đào tạo chính thức kích hoạt hệ thống đồng bộ văn bằng điện tử.",
                    NoiDung = "Thực hiện Quyết định chuyển đổi số quốc gia, hệ thống VBCC cho phép liên thông và xác thực dữ liệu văn bằng số giữa các cơ sở giáo dục đại học và các cơ quan, đơn vị trên phạm vi toàn quốc...",
                    NgayDang = new DateTime(2026, 1, 10),
                    NguoiDang = "Ban Quản Trị Hệ Thống",
                    HienThi = true,
                    LuotXem = 1250
                },
                new ThongBao
                {
                    MaThongBao = 2,
                    TieuDe = "Hướng dẫn chuẩn hóa quy trình cấp phát văn bằng và tích hợp chữ ký số RSA",
                    TomTat = "Các trường và viện nghiên cứu thành viên tiến hành cập nhật cặp khóa RSA và mẫu văn bằng chuẩn.",
                    NoiDung = "Nhằm đảm bảo an toàn thông tin và chống làm giả văn bằng, các đơn vị phát hành văn bằng chứng chỉ cần tạo và đăng ký cặp khóa ký số điện tử RSA 2048-bit trên hệ thống quản lý...",
                    NgayDang = new DateTime(2026, 2, 15),
                    NguoiDang = "Cục Công Nghệ Thông Tin",
                    HienThi = true,
                    LuotXem = 890
                }
            );

            // Seed Data Văn Bản QPPL
            modelBuilder.Entity<VanBanQPPL>().HasData(
                new VanBanQPPL
                {
                    MaVanBan = 1,
                    SoHieu = "21/2019/TT-BGDĐT",
                    TenVanBan = "Ban hành Quy chế quản lý bằng tốt nghiệp trung học cơ sở, bằng tốt nghiệp trung học phổ thông, bằng tốt nghiệp trung cấp sư phạm, bằng tốt nghiệp cao đẳng sư phạm, văn bằng giáo dục đại học và chứng chỉ của hệ thống giáo dục quốc dân",
                    CoQuanBanHanh = "Bộ Giáo dục và Đào tạo",
                    LoaiVanBan = "Thông tư",
                    NgayBanHanh = new DateTime(2019, 11, 29),
                    NgayHieuLuc = new DateTime(2020, 1, 15),
                    TrichYeu = "Quy định chi tiết về việc cấp phát, quản lý, chỉnh sửa, thu hồi và hủy bỏ văn bằng chứng chỉ...",
                    HienThi = true,
                    NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new VanBanQPPL
                {
                    MaVanBan = 2,
                    SoHieu = "130/2018/NĐ-CP",
                    TenVanBan = "Quy định chi tiết thi hành Luật Giao dịch điện tử về chữ ký số và dịch vụ chứng thực chữ ký số",
                    CoQuanBanHanh = "Chính phủ",
                    LoaiVanBan = "Nghị định",
                    NgayBanHanh = new DateTime(2018, 9, 27),
                    NgayHieuLuc = new DateTime(2018, 11, 15),
                    TrichYeu = "Quy định nguyên tắc sử dụng chữ ký số và giá trị pháp lý của chữ ký số điện tử trong các văn bản giao dịch hành chính...",
                    HienThi = true,
                    NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            // Seed Data Video Hướng Dẫn
            modelBuilder.Entity<VideoHuongDan>().HasData(
                new VideoHuongDan
                {
                    MaVideo = 1,
                    TieuDe = "Hướng dẫn tra cứu và đối soát mã băm SHA-256 trên cổng VBCC",
                    MoTa = "Video clip hướng dẫn người dân, doanh nghiệp tra cứu tính hợp lệ của văn bằng chứng chỉ thông qua tệp tin hoặc mã băm SHA-256.",
                    UrlVideo = "https://www.youtube.com/embed/dQw4w9WgXcQ",
                    ThoiLuong = "04:15",
                    NgayDang = new DateTime(2026, 1, 20),
                    HienThi = true,
                    LuotXem = 3400
                },
                new VideoHuongDan
                {
                    MaVideo = 2,
                    TieuDe = "Quy trình lập hồ sơ, phê duyệt và ký số văn bằng điện tử",
                    MoTa = "Hướng dẫn chi tiết dành cho cán bộ phụ trách đào tạo tại các trường đại học thực hiện ký số và phát hành văn bằng.",
                    UrlVideo = "https://www.youtube.com/embed/dQw4w9WgXcQ",
                    ThoiLuong = "06:45",
                    NgayDang = new DateTime(2026, 2, 5),
                    HienThi = true,
                    LuotXem = 2150
                }
            );

            // Seed Data Mục Giới Thiệu
            modelBuilder.Entity<MucGioiThieu>().HasData(
                new MucGioiThieu
                {
                    MaMuc = 1,
                    TieuDe = "1. Mục Đích Và Sứ Mệnh",
                    NoiDung = "Hệ thống Quản lý Văn bằng Chứng chỉ (VBCC) được xây dựng nhằm thiết lập một cơ sở dữ liệu tập trung, chính thống và minh bạch, giúp kết nối toàn diện giữa Bộ Giáo dục & Đào tạo, các cơ sở giáo dục đại học, trường cao đẳng, sinh viên và các nhà tuyển dụng trên toàn quốc.\n\nHệ thống giải quyết triệt để tình trạng văn bằng giả, sai lệch thông tin và rút ngắn thời gian xác minh hồ sơ từ nhiều tuần xuống chỉ còn vài giây thông qua mã băm toàn vẹn SHA-256 và chữ ký số điện tử RSA 2048-bit.",
                    IconClass = "bi-info-circle",
                    ThuTu = 1,
                    TrangThai = true,
                    NgayCapNhat = new DateTime(2026, 1, 1)
                },
                new MucGioiThieu
                {
                    MaMuc = 2,
                    TieuDe = "2. Nền Tảng Công Nghệ & An Toàn Dữ Liệu",
                    NoiDung = "• Chữ ký số RSA tiêu chuẩn quốc tế: Mỗi đơn vị phát hành văn bằng sở hữu một cặp khóa mật mã điện tử độc lập. Văn bằng được ký số trực tiếp vào cấu trúc tệp tin PDF bằng iText7 và Bouncy Castle.\n• Mã băm SHA-256 (Secure Hash Algorithm): Mỗi tệp tin văn bằng ban hành được sinh mã băm 64 ký tự duy nhất. Mọi sự thay đổi dù chỉ 1 pixel hoặc 1 ký tự sẽ làm sai lệch mã băm và bị phát hiện tức thì.\n• Quản lý phân quyền theo Đơn vị (Multi-tenancy): Các cơ sở đào tạo tự chủ quản lý danh mục văn bằng, mẫu văn bằng chuẩn và duyệt cấp phát trong phạm vi đơn vị của mình.",
                    IconClass = "bi-shield-lock",
                    ThuTu = 2,
                    TrangThai = true,
                    NgayCapNhat = new DateTime(2026, 1, 1)
                },
                new MucGioiThieu
                {
                    MaMuc = 3,
                    TieuDe = "3. Căn Cứ Pháp Lý",
                    NoiDung = "• Luật Giao dịch điện tử số 51/2005/QH11 và Luật sửa đổi số 20/2023/QH15.\n• Nghị định số 130/2018/NĐ-CP của Chính phủ quy định chi tiết thi hành Luật Giao dịch điện tử về chữ ký số.\n• Thông tư số 21/2019/TT-BGDĐT của Bộ trưởng Bộ Giáo dục và Đào tạo ban hành Quy chế quản lý văn bằng, chứng chỉ.",
                    IconClass = "bi-file-earmark-check",
                    ThuTu = 3,
                    TrangThai = true,
                    NgayCapNhat = new DateTime(2026, 1, 1)
                }
            );
        }
    }
}
