# KẾ HOẠCH NÂNG CẤP VÀ HOÀN THIỆN HỆ THỐNG CẤP PHÁT VĂN BẰNG SỐ
> **Dự án**: Hệ Thống Quản Lý & Cấp Phát Văn Bằng Số Có Ký Số Điện Tử (ASP.NET Core 10 / EF Core / SQL Server)  
> **Người thực hiện**: Antigravity Developer  
> **Dựa trên yêu cầu**: Đồ án Thầy Án & Yêu cầu chuẩn hóa nghiệp vụ cấp phát văn bằng theo từng đơn vị  

---

## MỤC LỤC
1. [TỔNG QUAN VÀ MỤC TIÊU NÂNG CẤP](#1-tổng-quan-và-mục-tiêu-nâng-cấp)
2. [BẢNG SO SÁNH HIỆN TRẠNG (AS-IS) VÀ MỤC TIÊU ĐỔI MỚI (TO-BE)](#2-bảng-so-sánh-hiện-trạng-as-is-và-mục-tiêu-đổi-mới-to-be)
3. [CHI TIẾT 6 TRỤ CỘT YÊU CẦU CẦN ĐẠT ĐƯỢC](#3-chi-tiết-6-trụ-cột-yêu-cầu-cần-đạt-được)
   - 3.1. Quản lý văn bằng và mẫu văn bằng theo từng đơn vị (Multi-tenancy)
   - 3.2. Cấp phát văn bằng: Tên văn bằng chỉ chọn theo đơn vị, bỏ nhập họ tên thủ công
   - 3.3. Quy trình chuyển duyệt: Thông tin đồng bộ đầy đủ, nhân viên chỉ việc kiểm tra & xác nhận
   - 3.4. Hệ thống Mẫu văn bằng sẵn có & File Word (.docx) mẫu tải về ký số
   - 3.5. Bộ 4 Route API Ký số theo Thầy Án (Toàn bộ gọi qua HTTP GET)
   - 3.6. Cơ chế phân quyền và bảo mật dữ liệu theo đơn vị
4. [DANH SÁCH CHI TIẾT CÁC TỆP TIN CẦN SỬA, TẠO MỚI VÀ BỔ SUNG](#4-danh-sách-chi-tiết-các-tệp-tin-cần-sửa-tạo-mới-và-bổ-sung)
5. [THIẾT KẾ CHI TIẾT BỘ 4 API HTTP GET (THEO THẦY ÁN)](#5-thiết-kế-chi-tiết-bộ-4-api-http-get-theo-thầy-án)
6. [LỘ TRÌNH VÀ TIẾN TRÌNH TRIỂN KHAI RÕ RÀNG (PROGRESS ROADMAP)](#6-lộ-trình-và-tiến-trình-triển-khai-rõ-ràng-progress-roadmap)
7. [CÁC TÍNH NĂNG NÂNG CẤP MỞ RỘNG (ENHANCEMENTS)](#7-các-tính-năng-nâng-cấp-mở-rộng-enhancements)

---

## 1. TỔNG QUAN VÀ MỤC TIÊU NÂNG CẤP

Hệ thống hiện tại đã xây dựng được khung cơ bản cho việc: Tạo yêu cầu cấp phát, Phân luồng dự thảo, Ký số PDF bằng iText7 và Xác thực mã băm SHA-256. Tuy nhiên, qua quá trình chạy thử nghiệm và theo các yêu cầu thực tế từ Giảng viên (Thầy Án), hệ thống cần được **tái cấu trúc và chuẩn hóa nghiệp vụ** để giải quyết các hạn chế:
1. **Dữ liệu phân mảnh**: Chưa cô lập dữ liệu theo từng đơn vị trường/viện; Nhân viên có thể thấy hoặc chọn đơn vị khác.
2. **Sai sót khi nhập liệu**: Tên văn bằng và Họ tên còn cho phép gõ tự do hoặc chưa ràng buộc chặt chẽ với danh mục và hồ sơ người nhận.
3. **Quy trình duyệt rườm rà**: Khi chuyển tiếp duyệt còn phải chọn lại thông tin thay vì hiển thị trực quan thông tin đã có để kiểm tra 1-click xác nhận.
4. **Thiếu file Word mẫu**: Chưa có cơ chế tải về tệp tin Word (`.docx`) mẫu theo mẫu của từng đơn vị để phục vụ chỉnh sửa và ký số.
5. **API ký số chưa theo chuẩn thực hành**: Cần cung cấp đầy đủ 4 endpoint API thực hiện toàn bộ qua phương thức `HTTP GET` phục vụ bài giảng và tích hợp thử nghiệm của Thầy Án (`getkey`, `privatekey`, `chukyso`, `kiemtrakyso`).

---

## 2. BẢNG SO SÁNH HIỆN TRẠNG (AS-IS) VÀ MỤC TIÊU ĐỔI MỚI (TO-BE)

| Hạng mục | Hiện trạng (AS-IS) | Sau nâng cấp (TO-BE) |
| :--- | :--- | :--- |
| **Quản lý theo đơn vị** | Nhân viên và Admin dùng chung form; Nhân viên có thể thấy đơn vị khác trong dropdown. | **Phân quyền tuyệt đối theo Đơn vị**: Mỗi đơn vị tự quản lý văn bằng, khóa ký số và mẫu của đơn vị mình. Nhân viên đơn vị nào chỉ thấy dữ liệu đơn vị đó. |
| **Tên văn bằng khi cấp** | Lọc theo yêu cầu cấp phát hoặc nhập tự do. | **Chỉ được chọn từ danh mục mẫu của đơn vị**: Không cho nhập tay. Mỗi đơn vị có danh sách văn bằng/chứng chỉ riêng biệt. |
| **Họ tên & Người nhận** | Một số chỗ còn cho nhập tay hoặc chọn chưa tự động khóa/hiển thị chi tiết. | **Bỏ nhập tay họ tên**: Chọn người nhận từ danh bạ/CCCD, hệ thống tự động đổ Họ tên, Ngày sinh, CCCD dưới dạng **Readonly/Disabled** để chống sai lệch. |
| **Luồng Duyệt văn bằng** | Chuyển từ Yêu cầu cấp phát sang tạo mới vẫn còn form chọn lại đơn vị. | **Đồng bộ 100%**: Duyệt chuyển sang có sẵn đầy đủ thông tin (Đơn vị, Người nhận, Tên bằng). Nhân viên chỉ kiểm tra và bấm **Xác nhận duyệt**. |
| **Mẫu văn bằng** | Chỉ hỗ trợ tải file PDF tùy ý từ máy tính lên. | **Mẫu có sẵn trên hệ thống**: Có bảng lưu trữ mẫu theo từng đơn vị. Có nút **Tải file Word mẫu (.docx)** về máy để chỉnh sửa và ký số. |
| **API Ký số (Thầy Án)** | Các API rải rác, dùng `POST`, bảo mật giấu Private Key, chưa có route chuyên biệt theo bài giảng. | **Hệ thống 4 Route HTTP GET**: `getkey`, `privatekey`, `chukyso`, `kiemtrakyso` được chuẩn hóa, gọi nhanh bằng trình duyệt hoặc `curl`/Postman. |

---

## 3. CHI TIẾT 6 TRỤ CỘT YÊU CẦU CẦN ĐẠT ĐƯỢC

### 3.1. Quản lý văn bằng và mẫu văn bằng theo từng đơn vị (Multi-tenancy)
- Mỗi đơn vị phát hành (`DonViPhatHanh`) là một không gian dữ liệu độc lập:
  - Tài khoản người dùng có quyền `NhanVien` sẽ được gán cứng với một `MaDonVi`.
  - Mọi thao tác truy vấn (Query) từ Controller (Danh sách văn bằng, Danh sách yêu cầu, Mẫu văn bằng, Khóa ký) đều tự động lọc điều kiện `WHERE MaDonVi = @CurrentMaDonVi`.
  - Admin tổng mới có quyền chuyển đổi xem toàn bộ các đơn vị.

### 3.2. Cấp phát văn bằng: Tên văn bằng chỉ chọn theo đơn vị, bỏ nhập họ tên thủ công
- **Tên văn bằng**:
  - Tuyệt đối **không cho phép gõ tay** tự do vào `input text`.
  - Chuyển thành thẻ `<select>` (Dropdown): Danh sách các giá trị option được truy xuất từ bảng Mẫu văn bằng / Danh mục văn bằng thuộc đúng đơn vị phát hành hiện tại.
- **Bỏ nhập họ tên**:
  - Không cho phép người cấp phát nhập tên tùy tiện vào ô text.
  - Người cấp chỉ cần chọn Mã/Số CCCD của người nhận từ danh sách sẵn có (`NguoiNhan`).
  - Sau khi chọn: Javascript/AJAX tự động fill Họ tên, Ngày sinh, Số CCCD vào các thẻ hiển thị có thuộc tính `readonly` hoặc `disabled`.
  - Nếu đi từ luồng "Yêu cầu cấp phát đã duyệt": Toàn bộ thông tin Họ tên, CCCD, Ngày sinh, Tên văn bằng được điền sẵn 100%, khóa không cho chỉnh sửa.

### 3.3. Quy trình chuyển duyệt: Thông tin đồng bộ đầy đủ, nhân viên chỉ việc kiểm tra & xác nhận
- Tại màn hình **Quản lý yêu cầu cấp phát**:
  - Khi Nhân viên bấm nút `[Duyệt yêu cầu]`, hệ thống tự động khởi tạo hồ sơ văn bằng đầy đủ thông tin đã xác thực.
  - Hệ thống tự động chuyển tiếp sang màn hình xem trước / xác nhận văn bằng.
  - Tại giao diện này, **không yêu cầu chọn lại đơn vị phát hành hay nhập lại thông tin sinh viên**.
  - Nhân viên chỉ cần:
    1. Kiểm tra lại thông tin hiển thị (Họ tên, CCCD, Tên văn bằng, Đơn vị).
    2. Xem trước tệp tin dự thảo văn bằng.
    3. Bấm 1 nút duy nhất: **`[Xác Nhận & Ký Số Ban Hành]`** (hoặc `[Từ Chối]`).

### 3.4. Hệ thống Mẫu văn bằng sẵn có & File Word (.docx) mẫu tải về ký số
- **Cơ sở dữ liệu Mẫu văn bằng**:
  - Xây dựng bảng `MauVanBang`: lưu trữ tên mẫu, mã đơn vị, tệp tin Word mẫu đính kèm (`/Uploads/Templates/Word/...`), tệp tin PDF khung mẫu (`/Uploads/Templates/Pdf/...`).
  - Mỗi đơn vị phát hành có các mẫu riêng (Ví dụ: Đại học Bách Khoa có mẫu "Bằng Kỹ sư Cơ khí", "Bằng Cử nhân CNTT"; Đại học Kinh tế có mẫu "Bằng Cử nhân Tài chính").
- **Tính năng Tải file Word mẫu (.docx)**:
  - Bổ sung nút **`[Tải file Word mẫu để ký số]`** trên giao diện Cấp phát văn bằng.
  - Người dùng bấm vào nút này sẽ tải về file `.docx` mẫu chuẩn của đơn vị có chứa sẵn các khung thông tin (hoặc đã được tự động điền sẵn các trường Họ tên, Số hiệu, Ngày cấp dạng placeholder `{{HoTen}}`, `{{SoCCCD}}`, `{{TenVanBang}}`).
  - Sau khi tải về, người dùng có thể chỉnh sửa/ký số bằng chứng thư số rồi xuất PDF nộp lên hệ thống.

### 3.5. Bộ 4 Route API Ký số theo Thầy Án (Toàn bộ gọi qua HTTP GET)
Theo yêu cầu bài thực hành của Thầy Án, cần bổ sung Controller API chuyên biệt phục vụ việc test ký số trực tiếp qua phương thức `HTTP GET`:
1. **Route lấy Public Key**: `GET /api/signature/getkey?maDonVi={maDonVi}`
   - Trả về: Chuỗi Public Key định dạng PEM hoặc Modulus/Exponent.
2. **Route lấy Private Key**: `GET /api/signature/privatekey?maDonVi={maDonVi}`
   - Trả về: Chuỗi Private Key định dạng PEM của đơn vị (dành riêng cho mục đích thực hành/thử nghiệm theo bài của Thầy Án).
3. **Route Ký số**: `GET /api/signature/chukyso?data={duLieuCanKy}&maDonVi={maDonVi}`
   - Thuật toán: Dùng Private Key của đơn vị ký số bằng thuật toán RSA SHA-256 lên chuỗi dữ liệu `data`.
   - Trả về: Chuỗi chữ ký số định dạng Base64.
4. **Route Kiểm tra chữ ký số**: `GET /api/signature/kiemtrakyso?data={duLieu}&signature={chuKyBase64}&maDonVi={maDonVi}`
   - Thuật toán: Dùng Public Key của đơn vị để xác thực `signature` trên dữ liệu `data`.
   - Trả về: `true` (Hợp lệ) hoặc `false` (Không hợp lệ).

---

## 4. DANH SÁCH CHI TIẾT CÁC TỆP TIN CẦN SỬA, TẠO MỚI VÀ BỔ SUNG

```
c:\Capphatvanbang\
│
├── Models/
│   ├── [NEW] MauVanBang.cs                          <-- Bảng lưu trữ mẫu văn bằng theo từng đơn vị
│   ├── [MODIFY] VanBangChungChi.cs                  <-- Thêm khóa ngoại MaMau, liên kết mẫu văn bằng
│   └── [MODIFY] DonViPhatHanh.cs                    <-- Bổ sung quan hệ với DanhSachMauVanBang
│
├── Data/
│   ├── [MODIFY] HeThongVanBangDbContext.cs          <-- Đăng ký DbSet<MauVanBang>, Cấu hình quan hệ & Seed data
│   └── Migrations/                                 <-- Tạo migration EF Core mới
│
├── Controllers/
│   ├── [NEW] MauVanBangController.cs                <-- Quản lý mẫu văn bằng theo đơn vị, Tải file Word mẫu
│   ├── [MODIFY] VanBangChungChiController.cs        <-- Lọc đơn vị tự động, chỉ chọn tên văn bằng, khóa họ tên
│   └── [MODIFY] YeuCauCapPhatController.cs          <-- Duyệt chuyển sang có sẵn đầy đủ thông tin, không chọn lại đơn vị
│
├── Controllers/Api/
│   └── [NEW] ChuKySoThauAnApiController.cs         <-- Cài đặt 4 route HTTP GET: getkey, privatekey, chukyso, kiemtrakyso
│
├── Services/
│   ├── [MODIFY] ISignatureService.cs                <-- Bổ sung hàm ký/xác thực chuỗi ký tự theo yêu cầu API
│   └── [MODIFY] SignatureService.cs                 <-- Hiện thực hàm ký chuỗi UTF8 qua RSA SHA256
│
├── Views/
│   ├── VanBangChungChi/
│   │   ├── [MODIFY] Create.cshtml                   <-- Dropdown Tên VB theo đơn vị, Bỏ gõ họ tên (chỉ chọn & readonly), Nút tải file Word mẫu
│   │   └── [MODIFY] ApprovalList.cshtml             <-- Tinh gọn giao diện duyệt: Chỉ kiểm tra & Xác nhận 1-click
│   ├── YeuCauCapPhat/
│   │   └── [MODIFY] QuanLy.cshtml                   <-- Cập nhật luồng duyệt đồng bộ trực tiếp
│   └── [NEW] MauVanBang/
│       ├── Index.cshtml                             <-- Danh sách mẫu văn bằng của đơn vị
│       └── Create.cshtml                            <-- Thêm mới mẫu và đính kèm file Word/PDF mẫu
│
└── Uploads/
    └── Templates/
        ├── Word/                                    <-- Chứa file mẫu .docx chuẩn
        │   └── Mau_Van_Bang_Chuan.docx
        └── Pdf/                                     <-- Chứa file mẫu .pdf chuẩn
```

---

## 5. THIẾT KẾ CHI TIẾT BỘ 4 API HTTP GET (THEO THẦY ÁN)

Tất cả các route này được cấu hình trong `ChuKySoApiController.cs` (hoặc `Api/SignatureController.cs`) và cho phép gọi trực tiếp qua URL trình duyệt hoặc lệnh `GET`.

### 5.1. Route `getkey` - Lấy Khóa Công Khai (Public Key)
- **URL**: `GET /api/signature/getkey?maDonVi={maDonVi}`
- **Tham số (Query string)**:
  - `maDonVi` (int): Mã định danh của đơn vị phát hành văn bằng.
- **Xử lý**: Tìm khóa ký số còn hiệu lực của đơn vị, lấy trường `PublicKeyText`.
- **Phản hồi mẫu**:
```json
{
  "success": true,
  "maDonVi": 101,
  "tenDonVi": "Đại học Công nghệ thông tin",
  "publicKey": "-----BEGIN PUBLIC KEY-----\nMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8A...\n-----END PUBLIC KEY-----"
}
```

### 5.2. Route `privatekey` - Lấy Khóa Bí Mật (Private Key)
- **URL**: `GET /api/signature/privatekey?maDonVi={maDonVi}`
- **Tham số (Query string)**:
  - `maDonVi` (int): Mã định danh của đơn vị.
- **Xử lý**: Tìm khóa ký số của đơn vị, lấy `PrivateKeyMaHoa` phục vụ mục đích thực hành ký số của đề bài Thầy Án.
- **Phản hồi mẫu**:
```json
{
  "success": true,
  "maDonVi": 101,
  "privateKey": "-----BEGIN PRIVATE KEY-----\nMIIEvgIBADANBgkqhkiG9w0BAQEFAASC...\n-----END PRIVATE KEY-----"
}
```

### 5.3. Route `chukyso` - Thực Hiện Ký Số Lên Dữ Liệu
- **URL**: `GET /api/signature/chukyso?data={duLieuCanKy}&maDonVi={maDonVi}`
- **Tham số (Query string)**:
  - `data` (string): Chuỗi dữ liệu cần ký (hoặc chuỗi băm của tệp tin / thông tin văn bằng).
  - `maDonVi` (int): Đơn vị thực hiện ký.
- **Xử lý**:
  1. Lấy Private Key của `maDonVi`.
  2. Băm `data` theo thuật toán SHA-256.
  3. Ký số bằng RSA (`RSASignaturePadding.Pkcs1`).
  4. Mã hóa chữ ký kết quả thành chuỗi Base64.
- **Phản hồi mẫu**:
```json
{
  "success": true,
  "data": "VĂN BẰNG CỬ NHÂN - NGUYỄN VĂN A - 2026",
  "maDonVi": 101,
  "chuKySo": "pL84kQZ7G3h2...w== (chuỗi Base64 344 ký tự)"
}
```

### 5.4. Route `kiemtrakyso` - Xác Thực Chữ Ký Số
- **URL**: `GET /api/signature/kiemtrakyso?data={duLieu}&signature={chuKyBase64}&maDonVi={maDonVi}`
- **Tham số (Query string)**:
  - `data` (string): Chuỗi dữ liệu gốc ban đầu.
  - `signature` (string): Chuỗi chữ ký số Base64 cần đối soát.
  - `maDonVi` (int, tùy chọn nếu truyền trực tiếp `publicKey`): Mã đơn vị để lấy Public Key tương ứng.
- **Xử lý**:
  1. Lấy Public Key của đơn vị.
  2. Giải mã Base64 `signature`.
  3. Dùng RSA xác thực tính toàn vẹn của `data` với chữ ký.
- **Phản hồi mẫu**:
```json
{
  "success": true,
  "hopLe": true,
  "thongBao": "Chữ ký số hợp lệ và toàn vẹn dữ liệu!"
}
```

---

## 6. LỘ TRÌNH VÀ TIẾN TRÌNH TRIỂN KHAI RÕ RÀNG (PROGRESS ROADMAP)

Để đảm bảo công việc được thực hiện chuẩn xác, hệ thống được chia làm **6 Giai đoạn (Phases)** với các tiêu chí nghiệm thu rõ ràng:

```mermaid
graph TD
    A[Giai đoạn 1: Database & Entity Model] --> B[Giai đoạn 2: Bộ 4 API HTTP GET Thầy Án]
    B --> C[Giai đoạn 3: Module Mẫu văn bằng & File Word .docx]
    C --> D[Giai đoạn 4: Chuẩn hóa Form Cấp phát Văn bằng]
    D --> E[Giai đoạn 5: Chuẩn hóa Quy trình Duyệt & Phân quyền Đơn vị]
    E --> F[Giai đoạn 6: Kiểm thử E2E & Hoàn thiện]
```

### Giai đoạn 1: Cập nhật Cơ sở dữ liệu & Entity Models
- [ ] **1.1**: Tạo Model `Models/MauVanBang.cs` (Mã mẫu, Tên mẫu, Mã đơn vị, Đường dẫn file Word mẫu, Đường dẫn file PDF mẫu, Ghi chú, Trạng thái).
- [ ] **1.2**: Sửa Model `Models/VanBangChungChi.cs`: Bổ sung thuộc tính `MaMau` (khóa ngoại liên kết `MauVanBang`).
- [ ] **1.3**: Cập nhật `HeThongVanBangDbContext.cs`: Đăng ký `DbSet<MauVanBang>` và cấu hình Foreign Key với `DonViPhatHanh`.
- [ ] **1.4**: Tạo và chạy Migration EF Core cập nhật Database: `AddMauVanBangTable`.

### Giai đoạn 2: Cài đặt Bộ 4 API HTTP GET Ký số (Theo Thầy Án)
- [ ] **2.1**: Cập nhật `ISignatureService` và `SignatureService`: Bổ sung các hàm ký chuỗi (`SignString`) và kiểm tra chuỗi (`VerifyStringSignature`).
- [ ] **2.2**: Xây dựng Controller `Controllers/Api/ChuKySoApiController.cs` (hoặc `SignatureApiController.cs`).
- [ ] **2.3**: Hiện thực 4 action với attribute `[HttpGet]`:
  - `[HttpGet("getkey")]`
  - `[HttpGet("privatekey")]`
  - `[HttpGet("chukyso")]`
  - `[HttpGet("kiemtrakyso")]`
- [ ] **2.4**: Kiểm thử trực tiếp 4 route trên trình duyệt và bằng PowerShell script.

### Giai đoạn 3: Xây dựng Module Mẫu văn bằng & Quản lý File Word (.docx)
- [ ] **3.1**: Tạo thư mục máy chủ: `Uploads/Templates/Word/` và `Uploads/Templates/Pdf/`.
- [ ] **3.2**: Soạn thảo 1 file mẫu Word chuẩn `Mau_Van_Bang_Chuan.docx` (đặt trong thư mục `Uploads/Templates/Word/`) có sẵn bố cục trang trọng, quốc hiệu, tiêu đề, và các thẻ giữ chỗ `{HoTen}`, `{SoCCCD}`, `{TenVanBang}`, `{SoHieu}`, `{NgayCap}`.
- [ ] **3.3**: Viết Controller `MauVanBangController.cs` với chức năng:
  - Xem danh sách mẫu theo đơn vị.
  - Action `DownloadTemplate(int id)`: Cho phép tải file Word mẫu về máy tính.
- [ ] **3.4**: Thêm Seed Data cho bảng `MauVanBang` gắn liền với các đơn vị đã có (UIT, Bách Khoa).

### Giai đoạn 4: Chuẩn hóa Màn hình Cấp phát Văn bằng
- [ ] **4.1**: Sửa `VanBangChungChiController.cs` -> Action `Create`:
  - Lấy `MaDonVi` trực tiếp từ thông tin của tài khoản Nhân viên đang đăng nhập.
  - Truy vấn danh sách mẫu văn bằng tương ứng với `MaDonVi` này để gửi ra ViewBag.
- [ ] **4.2**: Sửa View `Views/VanBangChungChi/Create.cshtml`:
  - **Đơn vị phát hành**: Đặt cố định hiển thị tên đơn vị của nhân viên (khóa không cho chọn đơn vị khác).
  - **Tên văn bằng**: Chuyển thành `<select>` dropdown chỉ cho chọn danh mục mẫu thuộc đơn vị, loại bỏ input text tự do.
  - **Người nhận & Họ tên**: Bỏ ô nhập họ tên thủ công. Khi chọn Người nhận từ dropdown, JS tự động hiển thị Họ tên, CCCD, Ngày sinh dưới dạng `readonly`.
  - **Nút tải Word**: Thêm nút `[Tải file Word mẫu để chỉnh sửa & ký số]`. Khi người dùng chọn mẫu nào, bấm nút sẽ tải đúng file Word mẫu của mẫu đó.

### Giai đoạn 5: Chuẩn hóa Quy trình Duyệt & Phân quyền theo Đơn vị
- [ ] **5.1**: Sửa `YeuCauCapPhatController.cs` -> Action `Duyet`:
  - Khi duyệt yêu cầu cấp phát, tự động tạo bản ghi dự thảo hoặc truyền trực tiếp các trường sang trang cấp phát.
  - Khóa chặt trường Đơn vị, Họ tên, Tên văn bằng (không cho chọn lại đơn vị phát hành).
- [ ] **5.2**: Tối ưu màn hình Duyệt văn bằng (`ApprovalList.cshtml` hoặc màn hình duyệt chi tiết):
  - Hiển thị đầy đủ thẻ tóm tắt thông tin: Đơn vị phát hành, Tên văn bằng, Người nhận, Ngày cấp, File dự thảo.
  - Nhân viên chỉ cần đối soát mắt và bấm nút duy nhất: **`[Xác Nhận Phê Duyệt & Ký Số]`**.
- [ ] **5.3**: Phân quyền Multi-tenancy: Bổ sung bộ lọc `MaDonVi` vào tất cả các truy vấn xem danh sách để đảm bảo nhân viên trường nào chỉ nhìn thấy dữ liệu của trường đó.

### Giai đoạn 6: Kiểm thử Toàn diện (End-to-End) & Nghiệm thu
- [ ] **6.1**: Test luồng Đơn vị A: Đăng nhập tài khoản Nhân viên Đơn vị A -> Cấp văn bằng -> Kiểm tra Dropdown Tên văn bằng (chỉ hiện bằng của Đơn vị A) -> Chọn Người nhận (tự điền họ tên, CCCD) -> Tải file Word mẫu -> Ký phát hành.
- [ ] **6.2**: Test luồng duyệt: Sinh viên gửi yêu cầu -> Nhân viên duyệt -> Màn hình xác nhận có sẵn mọi thông tin, bấm xác nhận là hoàn tất.
- [ ] **6.3**: Test 4 API `GET` của Thầy Án bằng lệnh curl/PowerShell:
  - `curl http://localhost:5000/api/signature/getkey?maDonVi=101`
  - `curl http://localhost:5000/api/signature/privatekey?maDonVi=101`
  - `curl http://localhost:5000/api/signature/chukyso?data=test&maDonVi=101`
  - `curl http://localhost:5000/api/signature/kiemtrakyso?...`
- [ ] **6.4**: Kiểm tra tính độc lập dữ liệu giữa các đơn vị (Nhân viên Đơn vị B không thể xem hoặc duyệt văn bằng của Đơn vị A).

---

## 7. CÁC TÍNH NĂNG NÂNG CẤP MỞ RỘNG (ENHANCEMENTS)

Nếu có thêm thời gian hoàn thiện đồ án đạt điểm tối đa, hệ thống có thể nâng cấp thêm các tính năng sau:
1. **Tự động điền dữ liệu vào file Word & Xuất PDF tự động**:
   - Sử dụng thư viện `DocumentFormat.OpenXml` để hệ thống tự động thay thế `{HoTen}`, `{SoCCCD}`, `{NgayCap}` vào file Word mẫu, sau đó chuyển đổi sang PDF để nhân viên ký luôn mà không cần tải về sửa thủ công.
2. **Tích hợp mã QR Tra cứu động trên văn bằng**:
   - Tự động sinh mã QR chứa đường dẫn tra cứu nhanh (ví dụ: `https://ten-mien/Home/TraCuu?soHieu=UIT-2026-001`) và chèn vào góc dưới của tệp tin văn bằng.
3. **Quản trị Khóa Ký số an toàn (Key Management)**:
   - Hỗ trợ cơ chế sinh cặp khóa RSA 4096-bit hoặc sử dụng USB Token / Chứng thư số chuyên dùng của ban giám hiệu nhà trường.
4. **Nhật ký kiểm toán (Audit Trail)**:
   - Ghi lại lịch sử chi tiết: Ai là người lập dự thảo, ai là người bấm duyệt, thời điểm ký số và địa chỉ IP thao tác.

---
*Tài liệu này được biên soạn để phục vụ việc triển khai code tuần tự, rõ ràng và có thể kiểm tra nghiệm thu từng bước theo đúng yêu cầu đề tài.*
