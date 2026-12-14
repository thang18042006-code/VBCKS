# Hồ sơ tốt nghiệp mẫu

Bộ dữ liệu ngày 15/12/2026 có 4.775 đơn vị thuộc 34 tỉnh, thành. Mỗi đơn vị có một người học giả lập, một hồ sơ tốt nghiệp năm 2025 và một mẫu văn bằng hoặc chứng nhận để thử quy trình. Họ tên, ngày sinh, xếp loại, CCCD và email của người học đều được tạo cho mục đích kiểm thử.

| Nhóm | Số đơn vị |
| --- | ---: |
| Đại học, học viện, viện và các đơn vị đào tạo | 386 |
| Cao đẳng | 403 |
| Trung cấp | 211 |
| Phổ thông, chủ yếu THPT | 3.083 |
| Trung tâm, chủ yếu GDTX và GDNN–GDTX | 692 |

## Tra cứu và dùng thử

- [Tải TraCuuHoSoMau.xlsx](https://github.com/thang18042006-code/VBCKS/raw/refs/heads/main/Database/TraCuuHoSoMau.xlsx) và lọc trang **Hồ sơ mẫu** theo địa phương, trường hoặc mã học viên. Cột F lưu số CCCD dưới dạng văn bản, đủ 12 chữ số.
- [Đọc bảng CSV](TraCuuHoSoMau.csv) khi cần xem dữ liệu mà không có Excel. Tệp dùng UTF-8. Khi nhập vào phần mềm bảng tính, chọn kiểu văn bản cho cột CCCD để giữ các số 0 đầu.
- Trong ứng dụng, mở **Hồ sơ tốt nghiệp**, gõ `MAU-` để xem các hồ sơ mẫu. Có thể tìm theo tên không dấu, mã trường hoặc số CCCD.
- Tại trang đăng ký trên localhost, nhập tên tài khoản chưa sử dụng và CCCD mẫu. Ví dụ `000202000001` là Cao Nhật Thắng ở Bách Khoa TP.HCM. Mỗi người chỉ liên kết được với một tài khoản.
- Các địa chỉ email kết thúc bằng `@example.invalid` không nhận thư. Bộ dữ liệu dành cho môi trường thử nghiệm cục bộ. Không dùng các hồ sơ này để cấp văn bằng thật.

## Nhập vào cơ sở dữ liệu thử nghiệm khác

Chạy ứng dụng một lần để cập nhật cơ sở dữ liệu qua migration `SchoolDirectory`. Trong Windows PowerShell tại thư mục gốc dự án, thay tên cơ sở dữ liệu cho phù hợp và chạy lần lượt lệnh xem trước và lệnh ghi dữ liệu.

```powershell
.\Database\NhapMauToanQuoc.ps1 -Database HeThongVanBangSo2
.\Database\NhapMauToanQuoc.ps1 -Database HeThongVanBangSo2 -Apply
```

Mặc định kết nối `.\SQLEXPRESS` bằng tài khoản Windows hiện tại. Có thể truyền `-Server` nếu dùng máy chủ khác. Lệnh đọc `DanhMucToanQuoc.json` và `NhapMauToanQuoc.sql`, không đọc Excel. Cột `Classified` đếm các đơn vị đã có được bổ sung thông tin phân loại hoặc tỉnh, thành còn thiếu. Khi dữ liệu giữ nguyên, chạy lại không thêm hồ sơ trùng. Lệnh dừng khi phát hiện xung đột mã, tên, định danh hoặc hồ sơ. Lần nhập không tạo tài khoản, khóa ký, yêu cầu cấp phát hay văn bằng đã ban hành.

## Nguồn và giới hạn

- `TS` dùng [Cổng thông tin tuyển sinh Bộ GD&ĐT](https://tuyensinh.moet.gov.vn/ts/). Hệ thống giữ mã nội bộ `HCMUT` và `UIT` của hai trường đã có. Mã tham chiếu tuyển sinh lần lượt là `QSB` và `QSC`.
- `PT` dùng [danh sách mã trường THPT công bố tháng 5/2026](https://tuyensinh.tdmu.edu.vn/News/Detail/6339) và [tệp danh sách chi tiết](https://mtud.edu.vn/wp-content/uploads/2026/05/Danh-sach-truong-THPT-9.5.2026-Bo-sung-them-ma-xa.pdf).
- `CD`, `TC` và `HM` dùng các danh bạ [cao đẳng](https://caodang.com.vn/danh-ba-truong), [trung cấp](https://trungcap.com.vn/danh-ba-truong) và [mã trường Học Mãi](https://huongnghiep.hocmai.vn/ma-truong).

Đã loại các dòng dự phòng, mã lịch sử nhận diện được và gộp các mục trùng theo mã hoặc tên và địa điểm. Một số phân hiệu, cơ sở và viện có mã riêng được giữ riêng. Mã nội bộ có thể khác mã tuyển sinh. Có 109 đơn vị chưa có thông tin tỉnh, thành riêng trong dữ liệu đối chiếu. Chọn **Chưa có tỉnh, thành** để rà soát.

Danh mục tập trung vào các cơ sở có mã trong nguồn tuyển sinh và giáo dục nghề nghiệp. Danh sách có thể thiếu trường tiểu học, THCS, trung tâm tư nhân, cơ sở mới thành lập hoặc đổi tên. Cần đối chiếu lại trước khi sử dụng làm danh mục chính thức.
