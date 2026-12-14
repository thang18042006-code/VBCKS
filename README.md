# Hệ thống cấp phát và kiểm tra văn bằng số

Đồ án Phân tích thiết kế hệ thống. Ứng dụng ASP.NET Core MVC và Web API dùng .NET 8, Entity Framework Core, SQL Server, Identity, iText và ClosedXML.

## Báo cáo và hồ sơ mẫu

- [Tải báo cáo chính dạng Word .doc](https://github.com/thang18042006-code/VBCKS/raw/refs/heads/main/docs/Bao-cao-he-thong-van-bang-so.doc). Chương 4 trình bày 18 chức năng. Chương 6 có bảng tiến độ 5 tuần và 25 nhiệm vụ của 5 thành viên.
- [Tải bảng tra cứu Excel](https://github.com/thang18042006-code/VBCKS/raw/refs/heads/main/Database/TraCuuHoSoMau.xlsx). Mở bằng Excel hoặc WPS, lọc ở trang **Hồ sơ mẫu** và sao chép đủ 12 chữ số trong cột **Mã CCCD mẫu**.
- [Xem dữ liệu dạng CSV trên GitHub](Database/TraCuuHoSoMau.csv). Dữ liệu của 4.775 người học đều là giả lập. Khi nhập CSV vào bảng tính, chọn kiểu văn bản cho cột CCCD để giữ các số 0 ở đầu.

## Chạy thử trên Windows

1. Cài .NET SDK 8.0.424 hoặc bản vá tương thích và SQL Server Express. Dùng tài khoản Windows có quyền tạo cơ sở dữ liệu thử. Nếu máy đã có dữ liệu, hãy chọn tên cơ sở dữ liệu mới trước khi chạy.
2. Mở PowerShell tại thư mục chứa `HeThongVanBangSo.csproj`. Có thể thay chuỗi kết nối trong phiên PowerShell như dưới đây.

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=.\SQLEXPRESS;Database=VBCC_Demo;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true'
dotnet restore
dotnet build -c Release
dotnet run -c Release --no-build --launch-profile http
```

3. Mở [ứng dụng cục bộ](http://localhost:5242). Lần đầu ứng dụng chạy các migration và tạo mẫu mặc định. Có thể dùng `run.bat` với cấu hình mặc định trong `appsettings.json`. Không cần khôi phục bản sao lưu SQL.
4. Tên đăng nhập quản trị tạo lần đầu là `admin@hethong.vn`. Đặt biến môi trường `Bootstrap__AdminPassword` trước lần chạy đầu để tự chọn mật khẩu. Trong Development, nếu chưa đặt, chương trình tạo mật khẩu ngẫu nhiên và thông báo đường dẫn tệp trong thư mục cá nhân `%LOCALAPPDATA%\VBCC`. Đổi mật khẩu rồi xóa tệp này. Với cơ sở dữ liệu có sẵn, mật khẩu cũ được giữ nguyên.
5. Khi dùng tên cơ sở dữ liệu trong ví dụ trên, mở PowerShell thứ hai cùng thư mục để xem trước và nhập dữ liệu thử.

```powershell
.\Database\NhapMauToanQuoc.ps1 -Database VBCC_Demo
.\Database\NhapMauToanQuoc.ps1 -Database VBCC_Demo -Apply
```

Chọn đúng tên cơ sở dữ liệu và máy chủ trong cả hai bước. Xem [nguồn và giới hạn dữ liệu](Database/README_MauToanQuoc.md). Bảng tra cứu nằm trong [TraCuuHoSoMau.xlsx](Database/TraCuuHoSoMau.xlsx). Bộ dữ liệu gồm 4.775 hồ sơ mô phỏng. Chỉ dùng cho mục đích kiểm thử.

## Thử luồng nghiệp vụ

- Quản trị viên mở **Trường và trung tâm**, lọc đơn vị và mở danh sách hồ sơ. Tìm `MAU-UIT` để xem một người học mẫu.
- Trên trình duyệt riêng, mở **Đăng ký**, nhập tên tài khoản mới và CCCD mẫu `000302000002`. Kiểm tra tên Lý Thanh Quỳnh và đặt mật khẩu. Ở chế độ thử trên localhost, xác minh email mặc định tắt.
- Chủ văn bằng gửi yêu cầu cho hồ sơ đã liên kết. Nhân viên đúng đơn vị hoặc quản trị viên xem yêu cầu và duyệt hoặc từ chối kèm lý do.
- Có thể dùng một hồ sơ khác để lập dự thảo từ sổ văn bằng, ký đơn hoặc ký theo lô. Mỗi dòng trả kết quả riêng.
- Tải PDF đã ký rồi mở trang tra cứu để đối chiếu. Thử thu hồi trong sổ bằng tài khoản quản trị. Tệp đã thu hồi phải mất hiệu lực khi tra cứu lại.

## Cấu hình riêng và giới hạn

- Thông tin Google ở `appsettings.Local.json` trên máy chạy hoặc biến môi trường `Authentication__Google__ClientId` và `Authentication__Google__ClientSecret`. Khởi động lại sau khi chỉnh. Các tệp cấu hình cục bộ, bản sao SQL, PDF cá nhân và khóa riêng không thuộc mã nguồn bàn giao.
- Cơ sở dữ liệu mới tạo các cặp khóa riêng cho các đơn vị mẫu. Bản cài cũ cần kiểm tra và thay khóa mẫu từng được chia sẻ trước khi sử dụng tiếp. Giữ lại thông tin xác thực lịch sử của tệp đã cấp.
- Đây là bản thực hành. Khóa ký đang lưu trong SQL Server theo dạng PEM. Cần có cơ chế quản lý khóa, định danh mạnh hơn khi đăng ký, sao lưu tệp, giám sát và kiểm thử tải trước khi vận hành với hồ sơ thật. Luồng đăng ký không kiểm tra hộp thư khi OTP tắt.
- Hai dòng văn bằng khởi tạo từ dữ liệu cũ minh họa cấu trúc sổ. Bộ cài không có bản PDF gốc tương ứng. Hãy dùng hồ sơ có mã `MAU-` để tạo và kiểm tra tệp mới.
