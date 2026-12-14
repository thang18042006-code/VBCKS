-- Chạy bằng NhapMauToanQuoc.ps1. Không nhập người dùng, yêu cầu, khóa ký hoặc văn bằng đã cấp.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

CREATE TABLE #Catalog (
    Code nvarchar(50) COLLATE DATABASE_DEFAULT PRIMARY KEY,
    Name nvarchar(255) COLLATE DATABASE_DEFAULT NOT NULL,
    Kind varchar(2) NOT NULL,
    Province nvarchar(90) COLLATE DATABASE_DEFAULT NOT NULL,
    FullName nvarchar(150) COLLATE DATABASE_DEFAULT NOT NULL,
    CCCD nvarchar(20) COLLATE DATABASE_DEFAULT NOT NULL UNIQUE,
    BirthDate date NOT NULL,
    Email nvarchar(100) COLLATE DATABASE_DEFAULT NOT NULL UNIQUE,
    MSSV nvarchar(32) COLLATE DATABASE_DEFAULT NOT NULL UNIQUE,
    Diploma nvarchar(255) COLLATE DATABASE_DEFAULT NOT NULL
);
INSERT #Catalog
SELECT code, name, kind, province, hoTen, cccd, ngaySinh,
       CONCAT('mau.', LOWER(code), '@example.invalid'), CONCAT('MAU-',code),
       CASE kind
           WHEN 'DH' THEN N'Văn bằng đại học (mẫu)'
           WHEN 'CD' THEN N'Bằng tốt nghiệp cao đẳng (mẫu)'
           WHEN 'TC' THEN N'Bằng tốt nghiệp trung cấp (mẫu)'
           WHEN 'PT' THEN N'Bằng tốt nghiệp THPT (mẫu)'
           WHEN 'TT' THEN N'Chứng nhận hoàn thành chương trình (mẫu)'
       END
FROM OPENJSON(@catalog) WITH (
    code nvarchar(50), name nvarchar(255), kind varchar(2), province nvarchar(90),
    hoTen nvarchar(150), cccd nvarchar(20), ngaySinh date
);

CREATE INDEX IX_Catalog_Name ON #Catalog(Name);

IF (SELECT COUNT(DISTINCT NULLIF(Province, '')) FROM #Catalog) <> 34
   OR EXISTS (SELECT 1 FROM #Catalog WHERE CCCD NOT LIKE '000%' OR LEN(CCCD) <> 12 OR CCCD LIKE '%[^0-9]%')
   OR EXISTS (SELECT FullName FROM #Catalog GROUP BY FullName HAVING COUNT(*) > 1)
    THROW 51001, N'Danh mục không đủ địa phương hoặc có định danh mẫu không hợp lệ.', 1;

DECLARE @units int, @locations int, @templates int, @people int, @profiles int;
BEGIN TRY
    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM #Catalog c JOIN DonViPhatHanh d ON c.Code=d.MaCode
               WHERE c.Name<>d.TenDonVi OR d.TrangThaiHoatDong=0)
        THROW 51002, N'Mã đơn vị trùng đơn vị khác hoặc đang bị khóa.',1;
    IF EXISTS (SELECT 1 FROM #Catalog c JOIN DonViPhatHanh d ON c.Name=d.TenDonVi WHERE c.Code<>d.MaCode)
        THROW 51003, N'Tên đơn vị đã có mã khác. Hãy đối chiếu danh mục.',1;
    IF EXISTS (SELECT 1 FROM #Catalog c JOIN NguoiNhan n ON n.SoCCCD=c.CCCD
               WHERE ISNULL(n.Email,'')<>c.Email OR n.HoTen<>c.FullName OR n.NgaySinh<>c.BirthDate)
       OR EXISTS (SELECT 1 FROM #Catalog c JOIN NguoiNhan n ON n.Email=c.Email WHERE n.SoCCCD<>c.CCCD)
        THROW 51004, N'Xung đột định danh mẫu với người đã có.',1;
    IF EXISTS (SELECT 1 FROM #Catalog c JOIN DonViPhatHanh d ON c.Code=d.MaCode
        JOIN HoSoTotNghiep h ON h.MaDonVi=d.MaDonVi AND h.MaSinhVien=c.MSSV
        JOIN NguoiNhan n ON n.MaNguoiNhan=h.MaNguoiNhan
        WHERE n.SoCCCD<>c.CCCD OR h.TenVanBang<>c.Diploma)
        THROW 51005, N'Mã sinh viên mẫu đã được sử dụng.',1;

    SELECT @units=COUNT(*) FROM #Catalog c LEFT JOIN DonViPhatHanh d ON d.MaCode=c.Code WHERE d.MaDonVi IS NULL;
    SELECT @locations=COUNT(*) FROM #Catalog c JOIN DonViPhatHanh d ON d.MaCode=c.Code
        WHERE d.LoaiDonVi IS NULL OR (d.TinhThanh IS NULL AND c.Province<>'');
    SELECT @templates=COUNT(*) FROM #Catalog c LEFT JOIN DonViPhatHanh d ON d.MaCode=c.Code
        WHERE NOT EXISTS (SELECT 1 FROM MauVanBang m WHERE m.MaDonVi=d.MaDonVi AND m.TenVanBang=c.Diploma);
    SELECT @people=COUNT(*) FROM #Catalog c LEFT JOIN NguoiNhan n ON n.SoCCCD=c.CCCD WHERE n.MaNguoiNhan IS NULL;
    SELECT @profiles=COUNT(*) FROM #Catalog c LEFT JOIN DonViPhatHanh d ON d.MaCode=c.Code
        LEFT JOIN NguoiNhan n ON n.SoCCCD=c.CCCD
        WHERE NOT EXISTS (SELECT 1 FROM HoSoTotNghiep h WHERE h.MaDonVi=d.MaDonVi
            AND h.MaNguoiNhan=n.MaNguoiNhan AND h.TenVanBang=c.Diploma);

    IF @apply=1
    BEGIN
        INSERT DonViPhatHanh(TenDonVi,MaCode,TrangThaiHoatDong,LoaiDonVi,TinhThanh)
        SELECT c.Name,c.Code,1,c.Kind,NULLIF(c.Province,'') FROM #Catalog c
        WHERE NOT EXISTS (SELECT 1 FROM DonViPhatHanh d WHERE d.MaCode=c.Code)
        ORDER BY c.Code;

        UPDATE d SET LoaiDonVi=COALESCE(d.LoaiDonVi,c.Kind), TinhThanh=COALESCE(d.TinhThanh,NULLIF(c.Province,''))
        FROM DonViPhatHanh d JOIN #Catalog c ON d.MaCode=c.Code
        WHERE d.LoaiDonVi IS NULL OR (d.TinhThanh IS NULL AND c.Province<>'');

        INSERT MauVanBang(MaDonVi,TenMau,TenVanBang,DuongDanFileMauWord,DuongDanFileMauPdf,MoTa,TrangThai,NgayTao)
        SELECT d.MaDonVi,c.Diploma,c.Diploma,N'/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx','',
            N'Dữ liệu mô phỏng để thử liên kết hồ sơ. Không dùng cấp văn bằng thật.',1,SYSUTCDATETIME()
        FROM #Catalog c JOIN DonViPhatHanh d ON d.MaCode=c.Code
        WHERE NOT EXISTS (SELECT 1 FROM MauVanBang m WHERE m.MaDonVi=d.MaDonVi AND m.TenVanBang=c.Diploma);

        INSERT NguoiNhan(HoTen,SoCCCD,NgaySinh,Email)
        SELECT FullName,CCCD,BirthDate,Email FROM #Catalog c
        WHERE NOT EXISTS (SELECT 1 FROM NguoiNhan n WHERE n.SoCCCD=c.CCCD)
        ORDER BY c.Code;

        INSERT HoSoTotNghiep(MaNguoiNhan,MaDonVi,TenVanBang,XepLoai,NamTotNghiep,TrangThai,NgayTao,MaSinhVien)
        SELECT n.MaNguoiNhan,d.MaDonVi,c.Diploma,CASE WHEN c.Kind='TT' THEN N'Đạt' ELSE N'Khá' END,
               2025,1,SYSUTCDATETIME(),c.MSSV
        FROM #Catalog c JOIN DonViPhatHanh d ON d.MaCode=c.Code JOIN NguoiNhan n ON n.SoCCCD=c.CCCD
        WHERE NOT EXISTS (SELECT 1 FROM HoSoTotNghiep h WHERE h.MaNguoiNhan=n.MaNguoiNhan
            AND h.MaDonVi=d.MaDonVi AND h.TenVanBang=c.Diploma);

        IF (SELECT COUNT(*) FROM #Catalog c JOIN DonViPhatHanh d ON d.MaCode=c.Code
            JOIN NguoiNhan n ON n.SoCCCD=c.CCCD JOIN HoSoTotNghiep h ON h.MaNguoiNhan=n.MaNguoiNhan
            AND h.MaDonVi=d.MaDonVi AND h.MaSinhVien=c.MSSV AND h.TenVanBang=c.Diploma AND h.TrangThai=1
            WHERE EXISTS (SELECT 1 FROM MauVanBang m WHERE m.MaDonVi=d.MaDonVi AND m.TenVanBang=c.Diploma AND m.TrangThai=1))
            <> (SELECT COUNT(*) FROM #Catalog)
            THROW 51006, N'Không khớp hồ sơ, đơn vị và mẫu. Đã hủy toàn bộ lần nhập.',1;
    END;
    COMMIT;
    SELECT DB_NAME() AS DbName, @apply AS Applied, COUNT(*) AS Total, @units AS AddedUnits, @locations AS Classified,
           @templates AS AddedTemplates, @people AS AddedStudents, @profiles AS AddedProfiles
    FROM #Catalog;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK;
    THROW;
END CATCH;
