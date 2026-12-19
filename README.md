# THIẾT KẾ VÀ THI CÔNG PHẦN MỀM QUẢN LÝ CỬA HÀNG TIỆN LỢI THÔNG MINH – TẠP HÓA PHỐ THỊ

## 1. GIỚI THIỆU ĐỀ TÀI
**Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh – Tạp hóa Phố Thị** là giải pháp phần mềm quản lý bán lẻ và vận hành toàn diện dành cho mô hình **cửa hàng tiện lợi đô thị hiện đại** (chuyên cung cấp thức ăn nhanh, đồ uống mang đi, combo bữa sáng Phố Thị và nhu yếu phẩm thiết yếu hằng ngày), được xây dựng bằng ngôn ngữ C# trên nền tảng .NET 9.

Phần mềm giải quyết bài toán thực tế tại **Tạp hóa Phố Thị**: tăng tốc độ thanh toán giờ cao điểm bằng quét mã vạch POS, kiểm soát chính xác tồn kho theo thời gian thực, tự động tích điểm – nâng hạng khách hàng thân thiết tại TP.HCM và phân tách chặt chẽ quyền vận hành theo từng vị trí nhân sự.

Hệ thống được thiết kế theo mô hình **Client - Server** gồm Backend Web API (`MiniSupermarket.API`) và ứng dụng Desktop Windows Forms (`MiniSupermarket.WinForms`) trao đổi JSON qua `HttpClient`, phát triển qua các giai đoạn:
- **Phiên bản Buổi 1:** Xây dựng các API CRUD cơ bản cho nhóm hàng *Tạp hóa Phố Thị* và kết nối giao diện WinForms.
- **Phiên bản Buổi 2:** Bổ sung xác thực và phân quyền bằng **JSON Web Token (JWT)** để bảo vệ API vận hành cửa hàng.
- **Phiên bản Buổi 3:** Tích hợp **Microsoft SQL Server** (`LeThanhDinh_TapHoaPhoThiDb`) bằng **Entity Framework Core (Code-First & Migrations)** với đủ 6 bảng nghiệp vụ, nạp sẵn 15 dòng dữ liệu mẫu đặc thù *Tạp hóa Phố Thị* trên mỗi bảng (như *Cơm nắm cá hồi Teriyaki Phố Thị*, *Combo Bữa Sáng Phố Thị*) và chuẩn hóa địa chỉ khách hàng theo đơn vị hành chính phường mới nhất của TP.HCM.
- **Phiên bản Buổi 4 (Hiện tại):** Xây dựng **kiến trúc giao diện đơn khung thông minh (Single-Form Shell – `FormMainShell`)** gồm Left Sidebar, Top Header và vùng làm việc trung tâm (`panelMainContent`), nhúng động 6 màn hình nghiệp vụ cửa hàng tiện lợi (`TopLevel = false`, `Dock = Fill`), tự động thích ứng không gian làm việc theo **3 vai trò (`Admin`, `Cashier`, `Warehouse`)** và bổ sung màn hình **Báo cáo Doanh thu nhanh (`FormQuickReport`)** với cơ chế **bảo vệ phân quyền hai lớp (Defense-in-Depth)**.

## 2. CÔNG NGHỆ SỬ DỤNG
- **Ngôn ngữ lập trình:** C#
- **Framework:** .NET 9
- **Backend:** ASP.NET Core Web API
- **Frontend:** Windows Forms (Kiến trúc Single-Form Shell hiện đại)
- **ORM & Cơ sở dữ liệu:** Entity Framework Core (Code-First, Migrations), Microsoft SQL Server
- **Giao tiếp API:** `HttpClient`
- **Xử lý dữ liệu JSON:** `System.Net.Http.Json`, `System.Text.Json`
- **Bảo mật:** JWT Bearer Authentication
- **Phân quyền thông minh:** Role-Based Access Control (3 vai trò: `Admin` – Quản lý cửa hàng, `Cashier` – Thu ngân quầy tiện lợi, `Warehouse` – Nhân viên kho) & Defense-in-Depth
- **Kiểm thử API:** Swagger UI
- **IDE & Công cụ:** Microsoft Visual Studio 2022, Package Manager Console, SQL Server Object Explorer / SSMS

## 3. CẤU TRÚC SOLUTION
Solution `Mini-SuperMarket-lethanhdinh.sln` gồm 2 project chính:

### 3.1. MiniSupermarket.API (Backend Dịch vụ Cửa hàng Tiện lợi)
Chịu trách nhiệm xử lý nghiệp vụ bán hàng, kiểm soát tồn kho, xác thực nhân sự từ SQL Server, bảo mật JWT và cung cấp RESTful API cho ứng dụng tại quầy của *Tạp hóa Phố Thị*.

Các thành phần chính:
- **Controllers:**
  - `AuthController.cs`: Xác thực tài khoản nhân viên từ `dbo.Users`, kiểm tra trạng thái hoạt động (`IsActive`) và cấp JWT Token kèm vai trò.
  - `CategoriesController.cs`: Quản lý 15 nhóm hàng tiện lợi đô thị (`Admin`, `Warehouse`).
  - `ProductsController.cs`: Quản lý danh mục hàng hóa, giá bán, tồn kho, lọc theo nhóm hàng và tra cứu mã vạch tức thời cho quầy POS (`GET /api/products/barcode/{barcode}`).
  - `CustomersController.cs`: Quản lý khách hàng thành viên *Tạp hóa Phố Thị*, điểm thưởng và hạng thẻ (`Admin`, `Cashier`; chỉ `Admin` được xóa).
  - `OrdersController.cs`: Xử lý giao dịch thanh toán POS (lập hóa đơn, tự động trừ tồn kho, tích điểm và nâng hạng hội viên) và API thống kê doanh thu nhanh (`GET /api/orders/quick-report` – chỉ `Admin`).
  - `UsersController.cs`: Quản trị tài khoản nhân sự cửa hàng, cấp tài khoản theo vai trò, đặt lại mật khẩu và khóa/mở khóa tài khoản (chỉ `Admin`).
- **Data:**
  - `SupermarketDbContext.cs`: Lớp ngữ cảnh EF Core ánh xạ đủ 6 bảng vào SQL Server và nạp sẵn bộ dữ liệu mẫu *Tạp hóa Phố Thị*.
- **Models:**
  - `User.cs`: Nhân sự và phân quyền cửa hàng (`[Table("Users")]`).
  - `Category.cs`: Nhóm hàng tiện lợi (`[Table("Categories")]`, quan hệ 1 - Nhiều với `Product`).
  - `Product.cs`: Sản phẩm bán lẻ có mã vạch, giá vốn, giá bán, tồn kho, đơn vị tính (`[Table("Products")]`).
  - `Customer.cs`: Khách hàng thành viên *Tạp hóa Phố Thị* (`[Table("Customers")]`).
  - `Order.cs`: Hóa đơn bán lẻ tại quầy (`[Table("Orders")]`, hỗ trợ cả hội viên và khách vãng lai).
  - `OrderDetail.cs`: Chi tiết từng sản phẩm trên hóa đơn (`[Table("OrderDetails")]`).
- **Migrations:** Lịch sử thay đổi CSDL EF Core Code-First (`InitialCreateDatabase`, `AddCustomerTable`, `SeedFullSixTables`, `UpdateCustomerAddressesToLatestWards`, `Buoi4RoleUsersAndWalkInOrders`).
- **appsettings.json:** Cấu hình chuỗi kết nối SQL Server `LeThanhDinh_TapHoaPhoThiDb` và khóa bí mật `JwtSettings`.
- **Program.cs:** Đăng ký `SupermarketDbContext`, cấu hình JWT Authentication, Authorization và Swagger UI.

### 3.2. MiniSupermarket.WinForms (Ứng dụng Quầy & Quản lý Tạp hóa Phố Thị)
Xây dựng theo mô hình **Single-Form Shell (`FormMainShell`)** đồng bộ nhận diện thương hiệu *Tạp hóa Phố Thị* (xanh navy `#181E30` kết hợp xanh dương `#2563EB`), nhúng động 6 màn hình nghiệp vụ ngay trong vùng trung tâm:

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│        TẠP HÓA PHỐ THỊ – PHẦN MỀM QUẢN LÝ CỬA HÀNG TIỆN LỢI THÔNG MINH       │
├──────────────────────┬──────────────────────────────────────────────────────┤
│ panelSidebar (250px) │ panelTopHeader (lblTitle & lblUserInfo)              │
│ 🛒 TẠP HÓA PHỐ THỊ   ├──────────────────────────────────────────────────────┤
│ - btnPOS             │                                                      │
│ - btnCategory        │ panelMainContent (Dock = Fill)                       │
│ - btnProduct         │                                                      │
│ - btnCustomer        │ [Vùng nhúng động 6 Form con nghiệp vụ cửa hàng]      │
│ - btnReports         │  • FormPOS (Quầy bán hàng thông minh)                │
│ - btnUserManage      │  • FormCategoryManagement (Nhóm hàng tiện lợi)       │
│ ──────────────────── │  • FormProductManagement (Sản phẩm & Tồn kho)        │
│ panelUserFooter      │  • FormCustomerManagement (Hội viên & Tích điểm)     │
│ 🚪 Đăng xuất         │  • FormQuickReport (Báo cáo doanh thu & KPI)         │
│                      │  • FormUserManagement (Nhân sự & Phân quyền)         │
└──────────────────────┴──────────────────────────────────────────────────────┘
```

Các thành phần chính:
- `FormLogin.cs`: Màn hình đăng nhập 2 cột nhận diện *Tạp hóa Phố Thị* (4 thẻ giới thiệu tính năng thông minh, hỗ trợ ẩn/hiện mật khẩu, xác thực JWT và mở `FormMainShell`).
- `FormMainShell.cs`: Khung điều khiển trung tâm quản lý Sidebar, Header, nhúng động Form con (`OpenChildForm`), làm nổi bật mục đang chọn (`HighlightActiveButton`), phân quyền 3 vai trò (`ApplyRolePermissions`, `OpenDefaultScreenByRole`), bảo vệ hai lớp cấp Action và đăng xuất sạch phiên.
- `FormPOS.cs`: Màn hình bán hàng thông minh tại quầy thu ngân (quét mã vạch, cảnh báo hết hàng, tra cứu hội viên, tính tiền thừa tự động, thanh toán nhanh **F9**).
- `FormCategoryManagement.cs`: Màn hình quản lý nhóm hàng tiện lợi.
- `FormProductManagement.cs`: Màn hình quản lý hàng hóa & tồn kho, tìm kiếm mã vạch và lọc theo nhóm hàng.
- `FormCustomerManagement.cs`: Màn hình quản lý khách hàng thành viên, địa chỉ phường mới TP.HCM, điểm tích lũy và hạng thẻ.
- `FormQuickReport.cs`: Màn hình báo cáo doanh thu & sản phẩm bán chạy nhanh của *Tạp hóa Phố Thị* (chỉ `Admin`).
- `FormUserManagement.cs`: Màn hình quản trị tài khoản nhân sự cửa hàng (chỉ `Admin`).
- `SessionManager.cs`: Quản lý phiên làm việc (`JwtToken`, `CurrentUsername`, `CurrentFullName`, `CurrentRole`) và `ApiClientService` dùng chung.

## 4. CƠ SỞ DỮ LIỆU SQL SERVER & EF CORE CODE-FIRST
- **Tên cơ sở dữ liệu:** `LeThanhDinh_TapHoaPhoThiDb`
- **Kỹ thuật triển khai:** Entity Framework Core Code-First kết hợp Migrations (`Add-Migration`, `Update-Database`).
- **Cấu trúc 6 bảng nghiệp vụ của Tạp hóa Phố Thị (mỗi bảng nạp sẵn 15 dòng dữ liệu thực tế):**
  1. `dbo.Users`: Quản lý nhân sự cửa hàng (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`) — nạp sẵn 15 tài khoản kiểm thử 3 vai trò.
  2. `dbo.Categories`: Danh mục 15 nhóm hàng đặc trưng cửa hàng tiện lợi (*Thức ăn nhanh & Đồ ăn tiện lợi*, *Đồ uống & Cà phê mang đi*, *Hàng khuyến mãi & Combo Phố Thị*,...).
  3. `dbo.Products`: 15 mặt hàng bán chạy (*Cơm nắm cá hồi Teriyaki Phố Thị*, *Cà phê sữa đá lon Highlands*, *Combo Bữa Sáng Phố Thị*,...) kèm mã vạch EAN-13, giá vốn, giá bán, tồn kho và đơn vị tính.
  4. `dbo.Customers`: 15 khách hàng thành viên khu vực TP.HCM với địa chỉ chuẩn hóa theo **phường mới nhất sau sáp nhập 01/07/2025 (Nghị quyết 1685/NQ-UBTVQH15)** như *Phường Sài Gòn*, *Phường Xuân Hòa*, *Phường Gia Định*, *Phường Thủ Đức*, *Phường Tây Thạnh*...
  5. `dbo.Orders`: 15 hóa đơn bán hàng mẫu tại quầy (mã `HD-yyyyMMdd-xxx`), hỗ trợ cả khách thành viên và khách vãng lai (`CustomerId` nullable).
  6. `dbo.OrderDetails`: 15 chi tiết hóa đơn liên kết sản phẩm và số lượng bán.
  7. `dbo.__EFMigrationsHistory`: Bảng hệ thống lưu lịch sử phiên bản Migration của EF Core.

## 5. CÁC CHỨC NĂNG CHÍNH CỦA PHẦN MỀM TẠP HÓA PHỐ THỊ
### 5.1. Không gian làm việc thông minh tự thích ứng (`FormMainShell`)
- Tự động nhận diện vai trò nhân sự ngay sau khi đăng nhập để ẩn/hiện đúng các chức năng được phép và mở thẳng màn hình đúng chuyên môn (Quản lý → Danh mục, Thu ngân → Quầy POS, Thủ kho → Sản phẩm & Kho).
- Nhúng động các Form con vào `panelMainContent`, tự động giải phóng Form cũ, đồng bộ tiêu đề Header và tô sáng nút menu đang thao tác.

### 5.2. Quầy bán hàng thông minh POS (`FormPOS` – `Admin`, `Cashier`)
- Quét/nhập mã vạch và nhấn **Enter** để tra cứu sản phẩm tức thời qua `GET /api/products/barcode/{barcode}`, tự động cộng dồn số lượng và kiểm tra giới hạn tồn kho.
- Tra cứu nhanh SĐT khách hàng thân thiết để hiển thị hạng thẻ hiện tại; khi thanh toán thành công, hệ thống tự động trừ tồn kho, cộng điểm tích lũy (`10.000đ = 1 điểm`) và tự nâng hạng thẻ (`Chuẩn → Bạc → Vàng → Bạch Kim`).
- Tính tiền thừa tự động theo thời gian thực (hỗ trợ cả nhập số có dấu phẩy/chấm), cảnh báo khi tiền khách đưa chưa đủ, hỗ trợ phím tắt **F9** thanh toán nhanh.

### 5.3. Quản lý nhóm hàng tiện lợi (`FormCategoryManagement` – `Admin`, `Warehouse`)
- Xem, thêm mới, cập nhật, xóa và tìm kiếm các nhóm hàng tiện lợi; chặn xóa an toàn (`409 Conflict`) nếu nhóm hàng vẫn còn sản phẩm.

### 5.4. Quản lý sản phẩm & kiểm soát tồn kho (`FormProductManagement` – `Admin`, `Warehouse`)
- Quản lý đầy đủ thông tin mặt hàng, mã vạch, đơn giá, tồn kho, đơn vị tính và nhóm hàng.
- Tìm kiếm nhanh theo mã vạch hoặc tên sản phẩm, kết hợp lọc theo danh mục; chặn trùng mã vạch và chặn xóa sản phẩm đã phát sinh hóa đơn (`409 Conflict`).

### 5.5. Quản lý khách hàng thành viên (`FormCustomerManagement` – `Admin`, `Cashier`)
- Lưu trữ thông tin hội viên *Tạp hóa Phố Thị* kèm địa chỉ phường mới TP.HCM, điểm thưởng và hạng thẻ.
- Kiểm tra trùng số điện thoại (`409 Conflict`), chặn xóa khách hàng đã có lịch sử giao dịch và giới hạn nút xóa chỉ dành cho `Admin`.

### 5.6. Báo cáo doanh thu & hiệu suất nhanh (`FormQuickReport` – Chỉ `Admin`)
- Cho phép chủ cửa hàng chọn ngày cụ thể (`dtpReportDate`) hoặc xem tổng hợp toàn bộ thời gian.
- Hiển thị trực quan **3 thẻ KPI**: **Tổng số hóa đơn** (`lblTotalOrders`), **Tổng doanh thu** (`lblTotalRevenue`) và **Mặt hàng bán chạy nhất** (`lblBestSeller`), kèm danh sách chi tiết hóa đơn.
- Được bảo vệ bằng **phân quyền hai lớp** (ẩn nút ở Sidebar + kiểm tra `SessionManager.CurrentRole` ở sự kiện `btnReports_Click` và `FormQuickReport_Load`).

### 5.7. Quản trị nhân sự & tài khoản (`FormUserManagement` – Chỉ `Admin`)
- Theo dõi danh sách toàn bộ tài khoản nhân viên cửa hàng và trạng thái hoạt động.
- Tạo tài khoản mới theo vai trò (`Admin`, `Cashier`, `Warehouse`), đặt lại mật khẩu (`123456`) và Khóa / Mở khóa tài khoản ngay lập tức.

## 6. CÁC API ĐƯỢC XÂY DỰNG
### 6.1. Authentication API
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Public | Xác thực nhân viên từ `dbo.Users`, kiểm tra khóa tài khoản và cấp JWT Token |

### 6.2. Category API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Đã đăng nhập | Lấy danh sách nhóm hàng *Tạp hóa Phố Thị* |
| `GET` | `/api/categories/{id}` | Đã đăng nhập | Lấy chi tiết nhóm hàng theo ID |
| `GET` | `/api/categories/search?keyword=...` | Đã đăng nhập | Tìm kiếm nhóm hàng theo từ khóa |
| `POST` | `/api/categories` | `Admin`, `Warehouse` | Thêm mới nhóm hàng vào CSDL |
| `PUT` | `/api/categories/{id}` | `Admin`, `Warehouse` | Cập nhật thông tin nhóm hàng |
| `DELETE` | `/api/categories/{id}` | `Admin`, `Warehouse` | Xóa nhóm hàng (kiểm tra ràng buộc sản phẩm) |

### 6.3. Product API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/products?keyword=...&categoryId=...` | `Admin`, `Warehouse`, `Cashier` | Lấy danh sách, tìm kiếm và lọc sản phẩm |
| `GET` | `/api/products/{id}` | `Admin`, `Warehouse`, `Cashier` | Lấy chi tiết sản phẩm theo ID |
| `GET` | `/api/products/barcode/{barcode}` | `Admin`, `Warehouse`, `Cashier` | Quét mã vạch lấy thông tin hàng hóa tại quầy POS |
| `POST` | `/api/products` | `Admin`, `Warehouse` | Thêm mới sản phẩm vào kho |
| `PUT` | `/api/products/{id}` | `Admin`, `Warehouse` | Cập nhật giá bán, tồn kho và thông tin sản phẩm |
| `DELETE` | `/api/products/{id}` | `Admin`, `Warehouse` | Xóa sản phẩm (kiểm tra ràng buộc hóa đơn) |

### 6.4. Customer API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/customers` | `Admin`, `Cashier` | Lấy danh sách khách hàng thành viên |
| `GET` | `/api/customers/{id}` | `Admin`, `Cashier` | Lấy thông tin khách hàng theo ID |
| `GET` | `/api/customers/search?keyword=...` | `Admin`, `Cashier` | Tìm kiếm khách hàng theo tên hoặc SĐT |
| `POST` | `/api/customers` | `Admin`, `Cashier` | Đăng ký khách hàng thành viên mới |
| `PUT` | `/api/customers/{id}` | `Admin`, `Cashier` | Cập nhật thông tin & hạng thẻ khách hàng |
| `DELETE` | `/api/customers/{id}` | Chỉ `Admin` | Xóa khách hàng thành viên |

### 6.5. Order & Quick Report API
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/orders/checkout` | `Admin`, `Cashier` | Thanh toán POS: lập hóa đơn, trừ tồn kho, cộng điểm & nâng hạng thẻ trong giao dịch |
| `GET` | `/api/orders/quick-report?date=...&allTime=...` | Chỉ `Admin` | Thống kê nhanh tổng hóa đơn, tổng doanh thu và mặt hàng bán chạy nhất |

### 6.6. User Management API
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/users` | Chỉ `Admin` | Lấy danh sách tài khoản nhân sự cửa hàng |
| `POST` | `/api/users` | Chỉ `Admin` | Tạo mới tài khoản theo vai trò (`Admin`, `Cashier`, `Warehouse`) |
| `PUT` | `/api/users/{id}/reset-password` | Chỉ `Admin` | Đặt lại mật khẩu về mặc định (`123456`) |
| `PUT` | `/api/users/{id}/toggle-active` | Chỉ `Admin` | Khóa hoặc mở khóa tài khoản nhân viên |

## 7. BẢO MẬT VÀ PHÂN QUYỀN JWT (RBAC 3 VAI TRÒ)
### 7.1. Tổng quan cơ chế bảo vệ đa tầng (Defense-in-Depth)
Để đảm bảo an toàn vận hành cho cửa hàng tiện lợi *Tạp hóa Phố Thị*, hệ thống kiểm soát quyền truy cập ở **3 lớp liên hoàn**:
- **Lớp 1 – Giao diện Sidebar (`ApplyRolePermissions`):** Tự động ẩn toàn bộ nút chức năng ngoài phạm vi vai trò.
- **Lớp 2 – Logic cấp Action trên Client:** Kiểm tra trực tiếp `SessionManager.CurrentRole` ngay trong sự kiện bấm nút (`btnReports_Click`, `btnUserManage_Click`,...) và trong `Load` của Form con.
- **Lớp 3 – Xác thực JWT trên Backend API:** Mọi Controller đều gắn `[Authorize(Roles = "...")]`, chặn tuyệt đối các yêu cầu vượt quyền từ cấp máy chủ (`403 Forbidden`).

### 7.2. Quy trình đăng nhập & điều hướng theo vai trò
1. Nhân viên cửa hàng nhập tài khoản trên `FormLogin` (*Tạp hóa Phố Thị*).
2. `FormLogin` gửi thông tin đến `POST /api/auth/login`.
3. `AuthController` xác thực từ `dbo.Users` trên SQL Server, kiểm tra `IsActive` và trả về JWT Token + `role` + `fullName`.
4. WinForms lưu phiên vào `SessionManager`, gắn Bearer Token vào `ApiClientService.Client`.
5. `FormMainShell` khởi chạy, tự thích ứng thanh menu Sidebar và mở ngay màn hình đúng nghiệp vụ của nhân viên đó.

### 7.3. Bảng tổng kết phân quyền 3 vai trò tại Tạp hóa Phố Thị
| Vai trò (Role) | Vị trí thực tế | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn tuyệt đối |
| :--- | :--- | :--- | :--- | :--- |
| **Admin** | Chủ cửa hàng / Quản lý | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền vận hành cửa hàng) |
| **Cashier** | Nhân viên Thu ngân | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý danh mục, Sửa giá/tồn kho sản phẩm, Xem báo cáo doanh thu, Quản trị tài khoản, Xóa khách hàng (`403 Forbidden`) |
| **Warehouse** | Nhân viên Thủ kho | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Quản lý khách hàng, Xem báo cáo doanh thu, Quản trị tài khoản (`403 Forbidden`) |

### 7.4. Mã trạng thái HTTP trong kiểm thử bảo mật & dữ liệu
| HTTP Status | Ý nghĩa |
| :--- | :--- |
| `200 OK` | Yêu cầu được xử lý thành công. |
| `201 Created` | Tạo mới bản ghi vào SQL Server thành công. |
| `204 No Content` | Cập nhật hoặc xóa thành công, không có nội dung trả về. |
| `400 Bad Request` | Dữ liệu không hợp lệ hoặc sản phẩm không đủ tồn kho. |
| `401 Unauthorized` | Chưa xác thực, sai tài khoản/mật khẩu hoặc JWT Token không hợp lệ. |
| `403 Forbidden` | Đã đăng nhập nhưng không đủ quyền vai trò hoặc tài khoản đang bị khóa. |
| `404 Not Found` | Không tìm thấy bản ghi hoặc không tìm thấy mã vạch hàng hóa. |
| `409 Conflict` | Dữ liệu trùng lặp (SĐT, mã vạch, username) hoặc đang có liên kết khóa ngoại. |

## 8. CƠ CHẾ HOẠT ĐỘNG
Hệ thống vận hành theo kiến trúc 3 tầng **WinForms Single-Form Shell ↔ ASP.NET Core Web API (EF Core) ↔ SQL Server**:
1. Nhân sự đăng nhập trên `FormLogin` và nhận JWT Token từ `AuthController`.
2. `FormMainShell` tự động cấu hình menu Sidebar theo `SessionManager.CurrentRole` và nhúng động Form con vào `panelMainContent`.
3. Các Form con gửi yêu cầu HTTP kèm `Bearer Token` qua `ApiClientService.Client` tới Backend API.
4. Controller kiểm tra phân quyền `[Authorize]`, gọi `SupermarketDbContext` thực thi truy vấn bất đồng bộ (`async/await` + LINQ) hoặc giao dịch thanh toán POS.
5. EF Core thực thi T-SQL trực tiếp trên cơ sở dữ liệu `LeThanhDinh_TapHoaPhoThiDb` và trả JSON về hiển thị tức thời trên giao diện cửa hàng.

## 9. HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH
### 9.1. Yêu cầu môi trường
- Hệ điều hành Windows.
- Microsoft Visual Studio 2022 hỗ trợ `.NET 9`.
- Microsoft SQL Server (SQL Server Developer / Express hoặc LocalDB).

### 9.2. Các bước thực hiện
1. Clone repository từ GitHub về máy tính và mở tệp `Mini-SuperMarket-lethanhdinh.sln` bằng Visual Studio.
2. Restore NuGet Packages (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design`).
3. Kiểm tra chuỗi kết nối `DefaultConnection` trong tệp `MiniSupermarket.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=LeThanhDinh_TapHoaPhoThiDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
4. Mở **Package Manager Console** (Default project: `MiniSupermarket.API`) và chạy lệnh `Update-Database` để khởi tạo đầy đủ 6 bảng và dữ liệu mẫu của *Tạp hóa Phố Thị*.
5. Thiết lập **Multiple Startup Projects** để chạy song song `MiniSupermarket.API` (`https://localhost:7256`) và `MiniSupermarket.WinForms`, sau đó nhấn **Start (F5)**.

## 10. TÀI KHOẢN KIỂM THỬ (15 NHÂN SỰ PHÂN QUYỀN)
Mật khẩu mặc định của toàn bộ 15 tài khoản kiểm thử là **`123456`**:

| STT | Username | Mật khẩu | Họ và tên nhân viên | Vai trò (Role) | Phạm vi chức năng tại Tạp hóa Phố Thị |
| :-: | :--- | :---: | :--- | :--- | :--- |
| 1 | `admin01` | `123456` | Lê Thanh Dinh | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |
| 2 | `admin02` | `123456` | Trần Giám Đốc | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |
| 3 | `cashier01` | `123456` | Lê Thu Ngân | `Cashier` | Quầy bán hàng POS, Khách hàng thành viên |
| 4 | `cashier02` | `123456` | Phạm Bán Hàng | `Cashier` | Quầy bán hàng POS, Khách hàng thành viên |
| 5 | `cashier03` | `123456` | Hoàng Thu Ngân | `Cashier` | Quầy bán hàng POS, Khách hàng thành viên |
| 6 | `cashier04` | `123456` | Vũ Thị Quầy | `Cashier` | Quầy bán hàng POS, Khách hàng thành viên |
| 7 | `cashier05` | `123456` | Đỗ Bán Lẻ | `Cashier` | Quầy bán hàng POS, Khách hàng thành viên |
| 8 | `ware01` | `123456` | Ngô Quản Kho | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 9 | `ware02` | `123456` | Bùi Kiểm Kê | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 10 | `ware03` | `123456` | Dương Thủ Kho | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 11 | `ware04` | `123456` | Lý Nhập Hàng | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 12 | `admin_backup` | `123456` | Đặng Hỗ Trợ | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |
| 13 | `cashier06` | `123456` | Hồ Ca Chiều | `Cashier` | Quầy bán hàng POS, Khách hàng thành viên |
| 14 | `ware05` | `123456` | Trương Vận Chuyển | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 15 | `supervisor` | `123456` | Mai Giám Sát | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |

Lưu ý: Đây là bộ tài khoản mẫu phục vụ kiểm thử đồ án trong môi trường học tập, không sử dụng cho môi trường thực tế.

## 11. LƯU Ý VỀ DỮ LIỆU
Trong phiên bản Buổi 4 hiện tại, toàn bộ dữ liệu vận hành của *Tạp hóa Phố Thị* được lưu trữ bền vững trong **SQL Server (`LeThanhDinh_TapHoaPhoThiDb`)** thông qua **Entity Framework Core**:
- Khi chạy `Update-Database`, hệ thống tự tạo đủ 6 bảng (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`) kèm dữ liệu mẫu đặc thù cửa hàng tiện lợi và địa chỉ khách hàng chuẩn phường mới TP.HCM.
- Mọi giao dịch thanh toán tại `FormPOS` đều thực hiện trừ tồn kho và cộng điểm thành viên trong cùng một giao dịch CSDL.
- Tài khoản bị khóa (`IsActive = false`) sẽ lập tức bị từ chối đăng nhập (`403 Forbidden`); thao tác **Đăng xuất** xóa sạch `SessionManager` và `Bearer Token` trước khi trở lại `FormLogin`.

## 12. KẾT LUẬN
Đề tài **Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh – Tạp hóa Phố Thị** đã hoàn thành bước nâng cấp trọng tâm của Buổi 4: chuyển đổi toàn bộ ứng dụng sang **kiến trúc đơn khung Single-Form Shell (`FormMainShell`)** hiện đại, nhúng động 6 màn hình nghiệp vụ bán lẻ và áp dụng chặt chẽ cơ chế **phân quyền 3 vai trò (`Admin`, `Cashier`, `Warehouse`)** kết hợp bảo vệ đa tầng.

Sản phẩm đáp ứng sát thực tế vận hành của một cửa hàng tiện lợi thông minh tại đô thị — từ bán hàng quét mã vạch tốc độ cao, kiểm soát tồn kho, chăm sóc khách hàng tích điểm đến theo dõi KPI doanh thu tức thời — tạo nền tảng vững chắc cho Buổi 5 (ADO.NET nâng cao, Stored Procedure và SqlTransaction chuẩn ACID).

## 13. THÔNG TIN SINH VIÊN
- **Họ và tên:** Lê Thanh Dinh
- **MSSV:** 2124110222
- **Đề tài:** Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh – Tạp hóa Phố Thị
- **Công nghệ:** ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT và Windows Forms (.NET 9)
