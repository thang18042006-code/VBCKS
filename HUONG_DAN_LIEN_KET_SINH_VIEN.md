# Đăng ký và liên kết tài khoản sinh viên

## 1. Chuẩn bị hồ sơ

Quản trị viên vào [Quản lý sinh viên](http://localhost:5242/NguoiNhan) để thêm sinh viên, sau đó chọn **+ Hồ sơ TN**. Có thể nhập đồng thời cả sinh viên và hồ sơ bằng cách tải mẫu tại [Nhập Excel](http://localhost:5242/NguoiNhan/NhapExcel).

- Dùng một dòng cho mỗi văn bằng. Điền mã đơn vị, mã sinh viên, họ tên, CCCD, ngày sinh, email, tên văn bằng, xếp loại và năm tốt nghiệp.
- Tra mã đơn vị, tên bằng và xếp loại tại trang **Danh mục** trong tệp. Nhập CCCD ở dạng văn bản đủ 12 số, ngày sinh theo dạng `dd/MM/yyyy`. Dán giá trị thay cho công thức.
- Một CCCD dùng chung họ tên, ngày sinh và email liên hệ đã được nhà trường xác nhận. Mỗi sinh viên dùng một mã trong từng trường. Một người có thể có một mã ở Bách Khoa và một mã khác tại UIT.
- Mỗi tệp `.xlsx` tối đa 5 MB và 1.000 dòng. Nếu có dòng sai hoặc hồ sơ đã tồn tại, hệ thống báo lỗi và không nhập cả tệp. Để sửa hồ sơ đã có, mở [Hồ sơ tốt nghiệp](http://localhost:5242/HoSoTotNghiep).

## 2. Đăng ký hoặc liên kết tài khoản cũ

Mặc định hệ thống đã tạm tắt xác minh qua email. Không cần thiết lập Gmail hoặc tìm mã trong tệp thư.

1. Mở [Đăng ký](http://localhost:5242/Account/Register) để tạo tài khoản. Nếu đã có tài khoản chủ văn bằng, [đăng nhập](http://localhost:5242/Account/Login) để liên kết trên tài khoản đó.
2. Nhập tên đăng nhập và CCCD 12 chữ số rồi chọn **Tra cứu hồ sơ**. Tài khoản cũ giữ tên đăng nhập sẵn có. Hệ thống chỉ bỏ qua trường ngày sinh khi chạy trên localhost ở chế độ Development. Khi truy cập từ bên ngoài hoặc khi chạy Production, bạn cần nhập thêm ngày sinh đúng với hồ sơ trường.
3. Kiểm tra họ tên và trường. Nếu đúng, đặt mật khẩu và chọn **Tạo tài khoản**. Với tài khoản cũ, chọn **Xác nhận liên kết**. Dùng cùng trình duyệt và hoàn tất trong 5 phút.
4. Mở [Văn bằng của tôi](http://localhost:5242/YeuCauCapPhat) để xem hồ sơ, yêu cầu cấp phát, theo dõi kết quả và tải tệp PDF đã ký nếu có.

Nếu không tra được, quản trị viên kiểm tra CCCD, thông tin liên hệ, trạng thái hoạt động của trường và hồ sơ, cùng tình trạng liên kết tài khoản. Email trong hồ sơ mới dùng để liên hệ và đăng nhập, chưa được xác minh quyền sở hữu. Khi thông tin sai, dừng xác nhận và liên hệ trường.

**CCCD và ngày sinh không đủ để chứng minh người đăng ký là chủ văn bằng.** Chỉ dùng dữ liệu thử nghiệm, tránh công khai dịch vụ cho đến khi có biện pháp xác minh danh tính phù hợp.

## 3. Xử lý trường không khớp

Trường của chủ văn bằng được lấy từ hồ sơ tốt nghiệp của sinh viên. Trường trên tài khoản nhân viên dùng để giới hạn phạm vi xử lý. Những tài khoản cũ chưa xác minh được đánh dấu **Chưa liên kết hồ sơ** tại [Quản lý tài khoản](http://localhost:5242/QuanLyNguoiDung).

Sinh viên có thể tự tra cứu và liên kết tại trang đăng ký. Khi đã đối chiếu danh tính và email trùng khớp, quản trị viên có thể chọn đúng sinh viên và đánh dấu đã đối chiếu khi tạo hoặc sửa tài khoản. Mỗi sinh viên chỉ liên kết một tài khoản.

Tại [Quản lý yêu cầu](http://localhost:5242/YeuCauCapPhat/QuanLy), yêu cầu cũ chưa khớp sẽ bị chặn duyệt. Đối chiếu hồ sơ gốc trước khi xử lý. Nếu yêu cầu thuộc người khác, từ chối kèm lý do để đúng sinh viên gửi lại sau khi xác minh. Không đổi trường trên tài khoản để hợp thức hóa yêu cầu.

## 4. Tùy chọn xác minh qua email đang tắt

Mục này chỉ áp dụng nếu muốn bật lại. Đặt biến môi trường `Registration__EmailOtpEnabled=true` rồi khởi động lại ứng dụng để hiển thị bước xác minh và trang cấu hình gửi OTP. Khi tắt, hệ thống không gửi thư và không tạo tệp .eml mới.

**Địa chỉ nhận mã** nằm trong hồ sơ sinh viên, ở cột **Email liên hệ** tại [Quản lý sinh viên](http://localhost:5242/NguoiNhan). Hệ thống tra CCCD và chỉ gửi mã đến địa chỉ nhà trường đã lưu. Địa chỉ này có thể dùng Gmail hoặc dịch vụ thư khác. Tài khoản cũ có thể dùng email đăng nhập khác với email trong hồ sơ.

**Địa chỉ gửi mã** là hộp thư do nhà trường quản lý. Việc bật nút Đăng nhập Google không cấp quyền gửi thư.

### Bật gửi thật bằng Gmail

1. Đăng nhập Google bằng hộp thư muốn dùng để gửi. Bật [Xác minh 2 bước](https://myaccount.google.com/signinoptions/two-step-verification).
2. [Tạo mật khẩu ứng dụng](https://myaccount.google.com/apppasswords) với tên VBCC. Google cấp mã 16 ký tự. Nếu tài khoản không có mục này, xem [điều kiện của Google](https://support.google.com/accounts/answer/185833?hl=vi) hoặc liên hệ quản trị viên Google Workspace.
3. Đăng nhập quản trị viên VBCC. Tại [Quản trị → Gửi email OTP](http://localhost:5242/QuanLyHeThong/CauHinhEmail), nhập địa chỉ gửi và mật khẩu ứng dụng. Chỉ thao tác trên localhost hoặc HTTPS. Không gửi mật khẩu qua chat hoặc lưu trong mã nguồn.
4. Nhấn **Gửi thử và bật gửi thật**. Hệ thống dùng [SMTP của Google](https://support.google.com/mail/answer/7104828) qua `smtp.gmail.com`, cổng 587 với STARTTLS. Thư thử gửi tới chính địa chỉ gửi. Nếu máy chủ từ chối, cấu hình trước đó được giữ nguyên.
5. Kiểm tra hộp thư và mục thư rác. Khi giao diện báo **Đang gửi thật**, quay lại bước đầu của [Đăng ký](http://localhost:5242/Account/Register) để yêu cầu mã mới. Mã cũ trong thư mục thử nghiệm không tự gửi lại.

Cấu hình có hiệu lực ngay sau khi lưu. Ứng dụng dùng ASP.NET Core Data Protection để mã hóa thông tin trong `%LOCALAPPDATA%\VBCC\Settings` theo đường dẫn dự án, môi trường và tài khoản Windows chạy ứng dụng. Đổi máy hoặc mất khóa giải mã có thể cần cấu hình lại. Dùng **Gỡ cấu hình Gmail** để dừng gửi rồi thu hồi mật khẩu ứng dụng ở Google khi không dùng nữa.

### Thử nghiệm và máy chủ

- Khi chạy `Development` chưa cấu hình gửi thư, mở `%LOCALAPPDATA%\VBCC\Mail\Development` trên máy chạy ứng dụng, sắp xếp theo thời gian và mở tệp `.eml` mới nhất đúng người nhận. Chỉ chế độ thử trên localhost hiển thị gợi ý email đã che một phần. Thư không gửi ra ngoài. Không dùng chế độ này cho máy chủ công khai.
- Cấu hình từ `Smtp__Host` trên máy chủ được ưu tiên. Đặt `Smtp__Port` (mặc định 587 với STARTTLS), `Smtp__From`, `Smtp__User` và `Smtp__Password` theo nhà cung cấp rồi khởi động lại. Trang quản trị sẽ chỉ hiển thị trạng thái. Môi trường `Production` không tạo thư thử cục bộ.
- Mã và giới hạn số lần thử được lưu trong bộ nhớ một tiến trình. Khởi động lại sẽ làm mất phiên xác minh. Khi triển khai nhiều máy cần dùng kho lưu phiên dùng chung.
- Nếu đã cấu hình Google OAuth, chủ tài khoản đã xác minh có thể chọn **Liên kết Google** ở [Hồ sơ tài khoản](http://localhost:5242/Account/Profile). Hệ thống không ghép tài khoản chỉ theo địa chỉ Google.

## 5. Khi chuyển sang máy khác

Ứng dụng dùng .NET 8, SQL Server và áp dụng các migration EF Core khi khởi động. Sao lưu dữ liệu trước khi cập nhật một cơ sở dữ liệu khác. Hai migration bổ sung là `20261004090000_GraduationFields` và `20261214173212_StudentAccounts`. Tài khoản và hồ sơ cũ có thể để trống liên kết hoặc mã sinh viên cho đến khi đối chiếu. Giữ nguyên thư mục `Uploads` chứa tệp văn bằng khi chuyển máy.
