# Rà soát chức năng hệ thống cấp phát văn bằng

Ngày kiểm tra 15/12/2026 · Múi giờ Việt Nam · ASP.NET Core 8 · SQL Server Express

**Cần xử lý việc ký lại văn bằng đã cấp, hiển thị kết quả ký từng hồ sơ và ngày cấp trước khi dùng cho hồ sơ thật.** Trạng thái yêu cầu và hiệu lực văn bằng cần quy tắc nhất quán khi thu hồi.

Các thử nghiệm ghi dữ liệu chạy trên bản sao ở cổng 5243 với cơ sở dữ liệu riêng, thư mục PDF riêng, tài khoản thử và hồ sơ giả lập. Kiểm tra bằng Chrome, Playwright, HTTP, truy vấn đối chiếu SQL và đọc nội dung PDF bằng iText. Dùng SDK 8.0.424 trong bản sao. Các số hiệu dưới đây là dữ liệu thử, không có trong sổ đang sử dụng.

## 1. Các vấn đề ưu tiên cao

### 1.1. Duyệt yêu cầu cho văn bằng đã cấp làm bản PDF ban đầu mất kết quả xác thực

1. Từ Sổ văn bằng, ký và ban hành cho một hồ sơ. Lưu PDF A và xác thực thành công.
2. Chủ văn bằng gửi yêu cầu cho cùng hồ sơ. Quản trị viên duyệt yêu cầu, sau đó tải PDF B.
3. Hai bản có cùng số hiệu `VB-UIT-2026-8612` nhưng nội dung tệp khác nhau. B hợp lệ. A vẫn có chữ ký nhưng hệ thống trả về “Không tìm thấy bản khớp”.

Luồng gửi yêu cầu kiểm tra yêu cầu trùng theo tài khoản và hồ sơ. Luồng duyệt tìm lại văn bằng theo người nhận, đơn vị và tên bằng rồi thay tệp cùng mã băm. Xem `Controllers/YeuCauCapPhatController.cs` dòng 246–250, 418, 434–443, 553–585 và 626–637.

Với bằng còn hiệu lực, trả đúng tệp đã ký hoặc báo đã cấp. Nếu phải cấp lại, dùng quy trình riêng có lịch sử phiên bản. Khi kiểm tra lại, PDF A phải giữ kết quả xác thực sau một yêu cầu tải bản sao.

### 1.2. Ký hàng loạt đánh dấu thành công cả hồ sơ lỗi

Tạo hai dự thảo và mô phỏng một tệp dự thảo bị thiếu trong môi trường thử. Chọn cả hai rồi ký. Máy chủ báo một thành công, một lỗi và trả `success = true`. Trình duyệt đánh dấu cả hai “Đã duyệt”, báo còn 0 hồ sơ. Tải lại trang còn 1 hồ sơ đang chờ. SQL xác nhận chỉ một bản đã được ban hành.

Trả kết quả theo từng mã văn bằng, chỉ cập nhật hàng thành công và giữ hàng lỗi kèm lý do để thử lại. Kiểm tra cả ba trường hợp thành công toàn bộ, một phần và thất bại toàn bộ. Xem `Controllers/VanBangChungChiController.cs` dòng 686–772 và `Views/VanBangChungChi/ApprovalList.cshtml` dòng 290–298.

### 1.3. Trạng thái sau thu hồi khác nhau giữa các màn hình

| Thao tác đã thử | Kết quả quan sát |
|---|---|
| Thu hồi tại Sổ văn bằng | Tra cứu PDF báo đã thu hồi. Lịch sử của chủ bằng vẫn hiện đã duyệt và nút tải. Tải lại trả HTTP 200, tệp giống hệt bản cũ. |
| Thu hồi duyệt tại Quản lý yêu cầu | Yêu cầu chuyển thành từ chối. PDF đã tải trước đó vẫn xác thực hợp lệ. |

Lý do thu hồi văn bằng chỉ xuất hiện trong thông báo tạm, không có trường lưu trong bảng văn bằng. Khác với lý do từ chối yêu cầu đã được lưu và hiển thị.

Phân biệt hủy phê duyệt yêu cầu với thu hồi hiệu lực văn bằng. Hiển thị hiệu lực thực tế ở lịch sử và trước khi tải. Nếu cho tải bản lưu, cần ghi rõ đã thu hồi. Nếu thu hồi duyệt chỉ tác động đến yêu cầu, cần cảnh báo rằng PDF vẫn còn hiệu lực. Lưu lý do, thời gian và người thao tác. Xem `Controllers/VanBangChungChiController.cs` dòng 795–811, `Controllers/YeuCauCapPhatController.cs` dòng 283–350 và 649–672, `Views/YeuCauCapPhat/Index.cshtml` dòng 82–87.

### 1.4. Ngày cấp trong sổ chậm một ngày so với PDF

Hai văn bằng thử số 103 và 107 được duyệt sau 00 giờ ngày 15/12/2026 tại Việt Nam. Cả hai PDF ghi ngày 15/12/2026, còn cột `NgayCap` trong SQL là 14/12/2026. Luồng sinh PDF lấy giờ máy chủ, luồng lưu sổ lấy ngày UTC.

Tính ngày cấp một lần theo múi giờ nghiệp vụ rồi dùng cùng một giá trị cho PDF và cơ sở dữ liệu. Kiểm tra lại hai phía mốc 00 giờ và 07 giờ Việt Nam. Xem `Controllers/YeuCauCapPhatController.cs` dòng 574 và 620.

### 1.5. Khởi tạo cơ sở dữ liệu trắng thất bại

Sau 8 migration, bước `20261004100000_AddHoSoTotNghiep` đọc các cột `XepLoai` và `NamTotNghiep` còn thiếu. SQL báo lỗi 207. Ứng dụng vẫn lắng nghe HTTP nhưng bảng tài khoản có 0 dòng. Để tiếp tục kiểm thử, chỉ trong bản sao đã thêm hai cột theo `Database/sql.sql` cho `NguoiNhan`, `VanBangChungChi` và `YeuCauCapPhats` rồi khởi động lại.

Bảo đảm các cột tồn tại trước bước chuyển dữ liệu, tương thích cơ sở dữ liệu đã nâng cấp thủ công. Báo lỗi khởi tạo rõ ràng. Kiểm tra cài mới và nâng cấp trên hai cơ sở dữ liệu thử độc lập. Xem `Migrations/20261004100000_AddHoSoTotNghiep.cs` và `Program.cs` dòng 115, 255–259.

Ngoài lỗi SQL, `global.json` yêu cầu SDK 8.0.428 trong khi máy có 8.0.424 và 10.0.401. Cần thống nhất phiên bản để `run.bat` chạy trực tiếp.

## 2. Các điểm cần chỉnh tiếp

| Hiện tượng | Bằng chứng và đề xuất |
|---|---|
| Dự thảo được báo đã cấp | Khi mới lưu dự thảo, trạng thái duyệt bằng 0 nhưng trạng thái văn bằng là `HOP_LE`. Tìm lại hồ sơ trả về số hiệu trong `daCapSoHieu`. Phân biệt “Đang có dự thảo” và “Đã ban hành”, dẫn đến bản nháp sẵn có. Xem `Controllers/VanBangChungChiController.cs` dòng 147, 335, 461 và `Views/VanBangChungChi/Create.cshtml` dòng 403–405. |
| Nhân viên thấy nút thu hồi dành cho quản trị viên | Đã mở chi tiết bằng của đúng đơn vị và gửi thao tác bằng vai trò nhân viên. Máy chủ chuyển đến trang từ chối quyền, đúng với phân quyền hiện tại. Ẩn nút theo vai trò ở `Views/VanBangChungChi/Details.cshtml` dòng 162, giữ kiểm tra ở controller dòng 794. |
| Thiếu đường dẫn từ menu | Nhân viên có thể xem danh sách hồ sơ tốt nghiệp và người nhận nhưng menu không có hai mục này. Trang quản lý khóa ký số và văn bản quy phạm mở được bằng tài khoản quản trị nhưng thiếu liên kết trực tiếp trên thanh điều hướng. Xem `Views/Shared/_Layout.cshtml`. |
| Lịch sử của chủ bằng phải cuộn ngang | Ở màn hình 390 px, bảng rộng 737 px trong vùng 366 px. Áp dụng cách trình bày thẻ của sổ văn bằng cho `Views/YeuCauCapPhat/Index.cshtml`, giữ trạng thái và nút tải trong vùng nhìn thấy. |

## 3. Các kiểm tra đã đạt trong phạm vi thử

- Đăng ký, đăng nhập, đổi mật khẩu, đăng xuất và đăng nhập lại bằng mật khẩu mới. Khách được chuyển đến đăng nhập. Chủ bằng bị từ chối khi mở sổ hoặc quản lý người dùng.
- Tạo tài khoản nhân viên, đơn vị, khóa ký, người nhận và hồ sơ tốt nghiệp. Danh sách văn bằng và yêu cầu của nhân viên thử được lọc theo đơn vị.
- Tìm hồ sơ không dấu, cấp phát trực tiếp, chặn cấp trực tiếp trùng, tạo dự thảo tự động và từ PDF tải lên. Ký từng bản và ký theo lô khi tệp đầy đủ.
- Gửi yêu cầu, chặn CCCD sai và yêu cầu lặp đang chờ. Từ chối có lý do, duyệt lại, tải PDF và kiểm tra chữ ký.
- Xác thực đúng tệp đã ký, từ chối tệp đã thay đổi và bản chưa ký. Lịch sử tra cứu ghi lại kết quả.
- Với 12 văn bằng, phân trang 10 và 2 dòng, đổi sang 25 dòng, lọc theo năm, trạng thái, tên không dấu và xóa bộ lọc đều cho kết quả đúng.
- Tải mẫu Word và PDF, tạo mẫu đính kèm cả hai tệp. Tạo và kiểm tra hiển thị mục giới thiệu, thông báo, video và văn bản quy phạm trên trang công khai của bản thử.

## 4. Giới hạn

Chưa kiểm thử OAuth Google thật, gửi email ra ngoài, phát video bên ngoài, tải đồng thời lớn, toàn bộ thao tác sửa/xóa hoặc mọi tổ hợp phân quyền. PDF thử được ký bằng khóa thử do ứng dụng tạo. Kết quả xác thực phản ánh bộ kiểm tra nội bộ. Không sửa mã nguồn nghiệp vụ trong đợt rà soát này.
