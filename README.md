# THIẾT KẾ VÀ THI CÔNG PHẦN MỀM QUẢN LÝ CỬA HÀNG TIỆN LỢI THÔNG MINH – TẠP HÓA PHỐ THỊ

## 1. GIỚI THIỆU ĐỀ TÀI
**Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh – Tạp hóa Phố Thị** (`MiniSupermarket`) là ứng dụng quản lý siêu thị mini được xây dựng bằng ngôn ngữ C# trên nền tảng .NET.

Hệ thống được thiết kế theo mô hình **Client - Server**, bao gồm Backend Web API và ứng dụng Windows Forms Client. Hai project giao tiếp với nhau thông qua `HttpClient` để trao đổi dữ liệu JSON:
- **Phiên bản Buổi 1:** Xây dựng các API CRUD cơ bản cho danh mục hàng hóa và kết nối giao diện WinForms.
- **Phiên bản Buổi 2:** Bổ sung cơ chế xác thực và phân quyền người dùng bằng **JSON Web Token (JWT)**, giúp bảo vệ các API và kiểm soát quyền truy cập theo vai trò.
- **Phiên bản Buổi 3:** Thay thế hoàn toàn cơ chế lưu tạm trên RAM (In-Memory) bằng cơ sở dữ liệu quan hệ **Microsoft SQL Server** thông qua **Entity Framework Core (Code-First)** và **Migrations** với đầy đủ 6 bảng nghiệp vụ, xử lý bất đồng bộ (`async/await`), nạp sẵn dữ liệu mẫu (Data Seeding) và chuẩn hóa địa chỉ khách hàng theo phường mới nhất của TP.HCM.
- **Phiên bản Buổi 4 (Hiện tại):** Thiết kế kiến trúc giao diện đơn khung hiện đại **WinForms Single-Form Shell (`FormMainShell`)** gồm thanh điều hướng bên trái (`panelSidebar`), thanh tiêu đề trên (`panelTopHeader`) và vùng hiển thị trung tâm (`panelMainContent`), thực hiện nhúng động 6 Form con nghiệp vụ (`TopLevel = false`, `Dock = Fill`), áp dụng **phân quyền 3 vai trò (`Admin`, `Cashier`, `Warehouse`)** và cơ chế **bảo vệ phân quyền hai lớp (Defense-in-Depth)** cho màn hình báo cáo doanh thu nhanh (`FormQuickReport`).

## 2. CÔNG NGHỆ SỬ DỤNG
- **Ngôn ngữ lập trình:** C#
- **Framework:** .NET 9
- **Backend:** ASP.NET Core Web API
- **Frontend:** Windows Forms (Single-Form Shell Architecture)
- **ORM & Cơ sở dữ liệu:** Entity Framework Core (Code-First, Migrations), Microsoft SQL Server
- **Giao tiếp API:** `HttpClient`
- **Xử lý dữ liệu JSON:** `System.Net.Http.Json`, `System.Text.Json`
- **Bảo mật:** JWT Bearer Authentication
- **Phân quyền:** Role-Based Access Control (RBAC 3 vai trò: `Admin`, `Cashier`, `Warehouse`) & Defense-in-Depth
- **Kiểm thử API:** Swagger UI
- **IDE & Công cụ:** Microsoft Visual Studio 2022, Package Manager Console, SQL Server Object Explorer / SSMS

## 3. CẤU TRÚC SOLUTION
Solution `Mini-SuperMarket-lethanhdinh.sln` gồm 2 project chính:

### 3.1. MiniSupermarket.API
Đây là project Backend, chịu trách nhiệm xử lý nghiệp vụ, xác thực người dùng từ SQL Server, kiểm soát phân quyền JWT và cung cấp các RESTful API cho ứng dụng WinForms.

Các thành phần chính:
- **Controllers:**
  - `AuthController.cs`: Xác thực đăng nhập trực tiếp từ bảng `dbo.Users`, kiểm tra trạng thái khóa tài khoản (`IsActive`) và cấp JWT Token.
  - `CategoriesController.cs`: Quản lý danh mục nhóm hàng trên SQL Server (`Admin`, `Warehouse`).
  - `ProductsController.cs`: Quản lý sản phẩm, lọc theo danh mục/từ khóa và tra cứu theo mã vạch cho quầy POS (`GET /api/products/barcode/{barcode}`).
  - `CustomersController.cs`: Quản lý khách hàng thân thiết, tích điểm và hạng thành viên (`Admin`, `Cashier`; chỉ `Admin` được xóa).
  - `OrdersController.cs`: Xử lý thanh toán giỏ hàng POS (trừ tồn kho, tạo hóa đơn, cộng điểm hội viên trong giao dịch) và API báo cáo doanh thu nhanh (`GET /api/orders/quick-report` – chỉ `Admin`).
  - `UsersController.cs`: Quản trị tài khoản nhân viên, đặt lại mật khẩu và khóa/mở khóa tài khoản (chỉ `Admin`).
- **Data:**
  - `SupermarketDbContext.cs`: Lớp ngữ cảnh EF Core ánh xạ đủ 6 thực thể sang SQL Server và cấu hình dữ liệu mồi (Data Seeding).
- **Models:**
  - `User.cs`: Mô hình tài khoản nhân viên & vai trò (`[Table("Users")]`).
  - `Category.cs`: Mô hình danh mục nhóm hàng (`[Table("Categories")]`, quan hệ 1 - Nhiều với `Product`).
  - `Product.cs`: Mô hình sản phẩm (`[Table("Products")]`, khóa ngoại `CategoryId`).
  - `Customer.cs`: Mô hình khách hàng thân thiết (`[Table("Customers")]`).
  - `Order.cs`: Mô hình hóa đơn bán hàng (`[Table("Orders")]`, hỗ trợ cả khách thành viên và khách vãng lai).
  - `OrderDetail.cs`: Mô hình chi tiết hóa đơn (`[Table("OrderDetails")]`, khóa ngoại `OrderId`, `ProductId`).
- **Migrations:** Chứa lịch sử phiên bản cơ sở dữ liệu EF Core Code-First (`InitialCreateDatabase`, `AddCustomerTable`, `SeedFullSixTables`, `UpdateCustomerAddressesToLatestWards`, `Buoi4RoleUsersAndWalkInOrders`).
- **appsettings.json:** Khai báo chuỗi kết nối SQL Server (`DefaultConnection`) và cấu hình `JwtSettings`.
- **Program.cs:** Cấu hình Dependency Injection cho `SupermarketDbContext`, JWT Bearer Authentication, Role-based Authorization và Swagger UI.
- **Properties:** Chứa cấu hình khởi chạy (`launchSettings.json`, mặc định `https://localhost:7256`).

### 3.2. MiniSupermarket.WinForms
Đây là project Frontend, xây dựng theo **kiến trúc đơn khung Single-Form Shell (`FormMainShell`)**, nhúng động các Form con nghiệp vụ vào vùng trung tâm mà không mở nhiều cửa sổ rời rạc:

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│                                FormMainShell                                │
├──────────────────────┬──────────────────────────────────────────────────────┤
│ panelSidebar (250px) │ panelTopHeader (lblTitle & lblUserInfo)              │
│ - Logo Tạp hóa PhốThị├──────────────────────────────────────────────────────┤
│ - btnPOS             │                                                      │
│ - btnCategory        │ panelMainContent (Dock = Fill)                       │
│ - btnProduct         │                                                      │
│ - btnCustomer        │ [Vùng nhúng động các Form con nghiệp vụ]             │
│ - btnReports         │  • FormPOS                                           │
│ - btnUserManage      │  • FormCategoryManagement                            │
│ ──────────────────── │  • FormProductManagement                             │
│ panelUserFooter      │  • FormCustomerManagement                            │
│ - btnLogout          │  • FormQuickReport                                   │
│                      │  • FormUserManagement                                │
└──────────────────────┴──────────────────────────────────────────────────────┘
```

Các thành phần chính:
- `FormLogin.cs`: Giao diện đăng nhập hiện đại 2 cột đồng bộ nhận diện *Tạp hóa Phố Thị*, xác thực JWT và điều hướng vào `FormMainShell`.
- `FormMainShell.cs`: Khung điều khiển trung tâm quản lý Sidebar, Header, nhúng động Form con (`OpenChildForm`), làm nổi bật nút đang chọn (`HighlightActiveButton`), phân quyền 3 vai trò (`ApplyRolePermissions`, `OpenDefaultScreenByRole`), bảo vệ cấp Action và đăng xuất.
- `FormPOS.cs`: Form con bán hàng quầy POS (quét mã vạch, giỏ hàng, tra cứu hội viên, tính tiền thừa, thanh toán phím tắt **F9**).
- `FormCategoryManagement.cs`: Form con quản lý danh mục nhóm hàng.
- `FormProductManagement.cs`: Form con quản lý sản phẩm, tìm kiếm theo mã vạch và lọc theo nhóm hàng.
- `FormCustomerManagement.cs`: Form con quản lý khách hàng thân thiết và điểm tích lũy.
- `FormQuickReport.cs`: Form con báo cáo doanh thu nhanh với 3 thẻ KPI và bảng chi tiết hóa đơn (bài tập mở rộng, chỉ `Admin`).
- `FormUserManagement.cs`: Form con quản trị tài khoản nhân viên, đặt lại mật khẩu và khóa/mở khóa tài khoản (chỉ `Admin`).
- `SessionManager.cs`: Quản lý thông tin phiên đăng nhập (`JwtToken`, `CurrentUsername`, `CurrentFullName`, `CurrentRole`) và `ApiClientService` dùng chung gắn sẵn Bearer Token.

## 4. CƠ SỞ DỮ LIỆU SQL SERVER & EF CORE CODE-FIRST
- **Tên cơ sở dữ liệu:** `LeThanhDinh_TapHoaPhoThiDb`
- **Kỹ thuật triển khai:** Entity Framework Core Code-First kết hợp Migrations (`Add-Migration`, `Update-Database`).
- **Cấu trúc các bảng đã khởi tạo trong SQL Server:**
  1. `dbo.Users`: Lưu trữ tài khoản nhân viên (`UserId`, `Username`, `PasswordHash`, `FullName`, `Role`, `IsActive`). Nạp sẵn **15 tài khoản kiểm thử phân quyền** cho 3 vai trò `Admin`, `Cashier`, `Warehouse`.
  2. `dbo.Categories`: Lưu trữ danh mục nhóm hàng (`CategoryId`, `CategoryName`, `Description`). Nạp sẵn **15 nhóm hàng mẫu** của *Tạp hóa Phố Thị*.
  3. `dbo.Products`: Lưu trữ thông tin sản phẩm (`ProductId`, `Barcode`, `ProductName`, `CostPrice`, `SellingPrice`, `StockQuantity`, `Unit`, khóa ngoại `CategoryId`). Nạp sẵn **15 sản phẩm mẫu**.
  4. `dbo.Customers`: Lưu trữ thông tin khách hàng thành viên (`CustomerId`, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`). Nạp sẵn **15 khách hàng mẫu** với địa chỉ cập nhật theo phường mới nhất của TP.HCM (Nghị quyết 1685/NQ-UBTVQH15).
  5. `dbo.Orders`: Lưu trữ hóa đơn bán hàng (`OrderId`, `OrderCode`, `CreatedDate`, `CashierUsername`, `CustomerId`, `TotalItems`, `FinalAmount`, `RewardPoints`). Nạp sẵn **15 hóa đơn mẫu**.
  6. `dbo.OrderDetails`: Lưu trữ chi tiết từng dòng hàng trong hóa đơn (`OrderDetailId`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`). Nạp sẵn **15 dòng chi tiết mẫu**.
  7. `dbo.__EFMigrationsHistory`: Bảng hệ thống do EF Core quản lý lịch sử các bản Migration.

## 5. CÁC CHỨC NĂNG CHÍNH
### 5.1. Khung điều khiển trung tâm & Nhúng Form động (`FormMainShell`)
- Hiển thị thông tin nhân viên và vai trò đang đăng nhập trên thanh Header (`lblUserInfo`).
- Nhúng động các Form con vào `panelMainContent` (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`) và tự động giải phóng Form cũ trước khi mở Form mới.
- Làm nổi bật nút menu đang chọn (`HighlightActiveButton`) và đồng bộ tiêu đề màn hình trên `lblTitle`.
- Tự động ẩn/hiện các nút Sidebar và mở màn hình mặc định đúng chuyên môn theo từng vai trò.
- Đăng xuất xóa sạch phiên `SessionManager` và quay về `FormLogin`.

### 5.2. Quầy bán hàng POS (`FormPOS` – `Admin`, `Cashier`)
- Quét/nhập mã vạch và nhấn **Enter** để gọi API `GET /api/products/barcode/{barcode}` tự động thêm sản phẩm vào giỏ.
- Tự động cộng dồn số lượng, kiểm tra tồn kho và tính tổng tiền hóa đơn.
- Tra cứu khách hàng thành viên theo SĐT để hiển thị hạng thẻ và tự động tích điểm khi thanh toán.
- Nhập tiền khách đưa, tự động tính tiền thừa trả khách (cảnh báo đỏ nếu chưa đủ tiền).
- Hỗ trợ thanh toán nhanh bằng nút **THANH TOÁN (F9)** và **HỦY GIỎ HÀNG**.

### 5.3. Quản lý danh mục (`FormCategoryManagement` – `Admin`, `Warehouse`)
- Hiển thị, thêm mới, cập nhật, xóa và tìm kiếm danh mục nhóm hàng trên SQL Server.
- Kiểm tra ràng buộc khóa ngoại trước khi xóa danh mục đang chứa sản phẩm (`409 Conflict`).

### 5.4. Quản lý sản phẩm & tồn kho (`FormProductManagement` – `Admin`, `Warehouse`)
- Hiển thị danh sách sản phẩm kèm đơn giá, tồn kho, đơn vị tính và tên nhóm hàng.
- Tìm kiếm theo mã vạch/tên sản phẩm và lọc trực tiếp theo danh mục nhóm hàng.
- Thêm mới, cập nhật, xóa sản phẩm (kiểm tra trùng mã vạch và ràng buộc hóa đơn `409 Conflict`).

### 5.5. Quản lý khách hàng thân thiết (`FormCustomerManagement` – `Admin`, `Cashier`)
- Hiển thị, thêm mới, cập nhật, tìm kiếm khách hàng theo tên hoặc SĐT, quản lý điểm tích lũy và hạng thẻ (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`).
- Kiểm tra trùng SĐT (`409 Conflict`) và giới hạn quyền xóa chỉ dành cho `Admin`.

### 5.6. Báo cáo doanh thu nhanh (`FormQuickReport` – Chỉ `Admin`)
- Cho phép chọn ngày xem báo cáo (`dtpReportDate`) hoặc xem tổng hợp toàn bộ thời gian (`chkAllTime`).
- Hiển thị **3 thẻ KPI nổi bật**: **Tổng số hóa đơn** (`lblTotalOrders`), **Tổng doanh thu** (`lblTotalRevenue`) và **Mặt hàng bán chạy nhất** (`lblBestSeller`), kèm bảng chi tiết hóa đơn.
- Áp dụng **bảo vệ phân quyền hai lớp** (ẩn nút ở Sidebar + chặn logic ngay trong `btnReports_Click` và `FormQuickReport_Load`).

### 5.7. Quản trị tài khoản & phân quyền (`FormUserManagement` – Chỉ `Admin`)
- Hiển thị danh sách tài khoản nhân viên (`Username`, `Họ tên`, `Vai trò`, `Trạng thái hoạt động`).
- Tạo tài khoản mới theo vai trò (`Admin`, `Cashier`, `Warehouse`), kiểm tra trùng tên đăng nhập.
- Đặt lại mật khẩu về mặc định (`123456`) và Khóa / Mở khóa tài khoản (`IsActive`).

## 6. CÁC API ĐƯỢC XÂY DỰNG
### 6.1. Authentication API
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Public | Xác thực từ `dbo.Users`, kiểm tra khóa tài khoản và cấp JWT Token |

### 6.2. Category API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Đã đăng nhập | Lấy danh sách danh mục từ SQL Server |
| `GET` | `/api/categories/{id}` | Đã đăng nhập | Lấy danh mục theo ID |
| `GET` | `/api/categories/search?keyword=...` | Đã đăng nhập | Tìm kiếm danh mục theo từ khóa |
| `POST` | `/api/categories` | `Admin`, `Warehouse` | Thêm mới danh mục vào CSDL |
| `PUT` | `/api/categories/{id}` | `Admin`, `Warehouse` | Cập nhật danh mục |
| `DELETE` | `/api/categories/{id}` | `Admin`, `Warehouse` | Xóa danh mục khỏi CSDL |

### 6.3. Product API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/products?keyword=...&categoryId=...` | `Admin`, `Warehouse`, `Cashier` | Lấy danh sách và lọc sản phẩm |
| `GET` | `/api/products/{id}` | `Admin`, `Warehouse`, `Cashier` | Lấy chi tiết sản phẩm theo ID |
| `GET` | `/api/products/barcode/{barcode}` | `Admin`, `Warehouse`, `Cashier` | Tra cứu sản phẩm theo mã vạch cho quầy POS |
| `POST` | `/api/products` | `Admin`, `Warehouse` | Thêm mới sản phẩm vào CSDL |
| `PUT` | `/api/products/{id}` | `Admin`, `Warehouse` | Cập nhật thông tin & tồn kho sản phẩm |
| `DELETE` | `/api/products/{id}` | `Admin`, `Warehouse` | Xóa sản phẩm khỏi CSDL |

### 6.4. Customer API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/customers` | `Admin`, `Cashier` | Lấy danh sách khách hàng từ SQL Server |
| `GET` | `/api/customers/{id}` | `Admin`, `Cashier` | Lấy khách hàng theo ID |
| `GET` | `/api/customers/search?keyword=...` | `Admin`, `Cashier` | Tìm kiếm khách hàng theo tên hoặc SĐT |
| `POST` | `/api/customers` | `Admin`, `Cashier` | Thêm mới khách hàng vào CSDL |
| `PUT` | `/api/customers/{id}` | `Admin`, `Cashier` | Cập nhật thông tin & hạng thẻ khách hàng |
| `DELETE` | `/api/customers/{id}` | Chỉ `Admin` | Xóa khách hàng khỏi CSDL |

### 6.5. Order & Quick Report API
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/orders/checkout` | `Admin`, `Cashier` | Thanh toán POS (giao dịch tạo hóa đơn, trừ tồn kho, tích điểm) |
| `GET` | `/api/orders/quick-report?date=...&allTime=...` | Chỉ `Admin` | Báo cáo nhanh tổng số hóa đơn, doanh thu và mặt hàng bán chạy nhất |

### 6.6. User Management API
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/users` | Chỉ `Admin` | Lấy danh sách tài khoản nhân viên |
| `POST` | `/api/users` | Chỉ `Admin` | Tạo mới tài khoản nhân viên theo vai trò |
| `PUT` | `/api/users/{id}/reset-password` | Chỉ `Admin` | Đặt lại mật khẩu về mặc định (`123456`) |
| `PUT` | `/api/users/{id}/toggle-active` | Chỉ `Admin` | Khóa hoặc mở khóa tài khoản nhân viên |

## 7. BẢO MẬT VÀ PHÂN QUYỀN JWT (RBAC 3 VAI TRÒ)
### 7.1. Tổng quan cơ chế JWT & Bảo vệ hai lớp
Hệ thống sử dụng **JSON Web Token (JWT)** kết hợp **phân quyền đa tầng (Defense-in-Depth)**:
- **Tầng 1 (Giao diện Sidebar):** `FormMainShell.ApplyRolePermissions` tự động ẩn các nút ngoài phạm vi vai trò.
- **Tầng 2 (Logic cấp Action):** Các sự kiện bấm nút trong `FormMainShell` (như `btnReports_Click`, `btnUserManage_Click`) và sự kiện `Load` của Form con kiểm tra lại `SessionManager.CurrentRole`.
- **Tầng 3 (Backend API):** Mọi Controller đều gắn `[Authorize(Roles = "...")]` kiểm tra chữ ký JWT và vai trò từ Server.

### 7.2. Quy trình đăng nhập
1. Người dùng mở ứng dụng WinForms và nhập tài khoản trên `FormLogin`.
2. `FormLogin` gửi thông tin đăng nhập đến `POST /api/auth/login`.
3. `AuthController` đối chiếu tài khoản trong bảng `dbo.Users` trên SQL Server; nếu hợp lệ và `IsActive = true`, API cấp JWT Token kèm `username`, `fullName` và `role`.
4. WinForms lưu phiên vào `SessionManager`, gắn Bearer Token vào `ApiClientService.Client`.
5. Hệ thống mở `FormMainShell`, tự động cấu hình Sidebar và nạp màn hình mặc định theo vai trò.

### 7.3. Bảng tổng kết phân quyền 3 vai trò (RBAC)
| Vai trò (Role) | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn tuyệt đối |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền hệ thống) |
| **Cashier** | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý danh mục, Quản lý sản phẩm/kho, Xem báo cáo doanh thu, Quản trị tài khoản, Xóa khách hàng (`403 Forbidden`) |
| **Warehouse** | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Quản lý khách hàng, Xem báo cáo doanh thu, Quản trị tài khoản (`403 Forbidden`) |

### 7.4. Mã trạng thái HTTP trong kiểm thử bảo mật & dữ liệu
| HTTP Status | Ý nghĩa |
| :--- | :--- |
| `200 OK` | Yêu cầu được xử lý thành công. |
| `201 Created` | Tạo dữ liệu mới vào SQL Server thành công. |
| `204 No Content` | Cập nhật hoặc xóa thành công, không có nội dung trả về. |
| `400 Bad Request` | Dữ liệu gửi lên không hợp lệ hoặc tồn kho không đủ. |
| `401 Unauthorized` | Chưa xác thực, sai tài khoản/mật khẩu hoặc JWT Token không hợp lệ. |
| `403 Forbidden` | Đã xác thực nhưng không đủ quyền truy cập vai trò hoặc tài khoản đã bị khóa. |
| `404 Not Found` | Không tìm thấy bản ghi hoặc mã vạch sản phẩm. |
| `409 Conflict` | Dữ liệu bị trùng lặp hoặc vướng ràng buộc khóa ngoại (trùng SĐT, trùng mã vạch, trùng username, xóa dữ liệu đã phát sinh hóa đơn). |

## 8. CƠ CHẾ HOẠT ĐỘNG
Hệ thống hoạt động theo kiến trúc 3 tầng **WinForms Single-Form Shell ↔ ASP.NET Core Web API (EF Core) ↔ SQL Server**:
1. Người dùng đăng nhập trên `FormLogin` và nhận JWT Token từ `AuthController`.
2. `FormMainShell` đọc `SessionManager.CurrentRole` để ẩn/hiện các nút Sidebar và nhúng động Form con phù hợp vào `panelMainContent`.
3. Các Form con sử dụng `ApiClientService.Client` đính kèm `Bearer Token` gửi yêu cầu HTTP đến Backend API.
4. Controller xác thực vai trò, gọi `SupermarketDbContext` thực thi truy vấn bất đồng bộ (`async/await` + LINQ) hoặc giao dịch thanh toán.
5. EF Core thực thi T-SQL trực tiếp trên cơ sở dữ liệu `LeThanhDinh_TapHoaPhoThiDb` và trả JSON về hiển thị trên giao diện WinForms.

## 9. HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH
### 9.1. Yêu cầu môi trường
- Hệ điều hành Windows.
- Microsoft Visual Studio 2022 hỗ trợ `.NET 9`.
- Microsoft SQL Server (SQL Server Express / Developer hoặc LocalDB).

### 9.2. Các bước thực hiện
1. Clone repository từ GitHub về máy tính và mở tệp `Mini-SuperMarket-lethanhdinh.sln` bằng Visual Studio.
2. Restore NuGet Packages (đảm bảo đã có đủ `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design`).
3. Kiểm tra chuỗi kết nối `DefaultConnection` trong tệp `MiniSupermarket.API/appsettings.json` cho phù hợp với máy chủ SQL Server cục bộ:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=LeThanhDinh_TapHoaPhoThiDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
4. Mở **Package Manager Console** (chọn Default project là `MiniSupermarket.API`) và chạy lệnh `Update-Database` để khởi tạo đủ 6 bảng và dữ liệu mẫu.
5. Cấu hình **Multiple Startup Projects** để khởi chạy đồng thời `MiniSupermarket.API` (`https://localhost:7256`) và `MiniSupermarket.WinForms`, sau đó nhấn **Start (F5)**.

## 10. TÀI KHOẢN KIỂM THỬ (15 TÀI KHOẢN PHÂN QUYỀN)
Mật khẩu ban đầu của tất cả 15 tài khoản kiểm thử là **`123456`**:

| STT | Username | Mật khẩu | Họ và tên nhân viên | Vai trò (Role) | Phạm vi chức năng cho phép |
| :-: | :--- | :---: | :--- | :--- | :--- |
| 1 | `admin01` | `123456` | Lê Thanh Dinh | `Admin` | Toàn quyền toàn bộ hệ thống (6 nút Sidebar) |
| 2 | `admin02` | `123456` | Trần Giám Đốc | `Admin` | Toàn quyền toàn bộ hệ thống (6 nút Sidebar) |
| 3 | `cashier01` | `123456` | Lê Thu Ngân | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 4 | `cashier02` | `123456` | Phạm Bán Hàng | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 5 | `cashier03` | `123456` | Hoàng Thu Ngân | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 6 | `cashier04` | `123456` | Vũ Thị Quầy | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 7 | `cashier05` | `123456` | Đỗ Bán Lẻ | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 8 | `ware01` | `123456` | Ngô Quản Kho | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 9 | `ware02` | `123456` | Bùi Kiểm Kê | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 10 | `ware03` | `123456` | Dương Thủ Kho | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 11 | `ware04` | `123456` | Lý Nhập Hàng | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 12 | `admin_backup` | `123456` | Đặng Hỗ Trợ | `Admin` | Toàn quyền toàn bộ hệ thống (6 nút Sidebar) |
| 13 | `cashier06` | `123456` | Hồ Ca Chiều | `Cashier` | Màn hình POS, Khách hàng thành viên |
| 14 | `ware05` | `123456` | Trương Vận Chuyển | `Warehouse` | Sản phẩm, Nhóm hàng, Tồn kho |
| 15 | `supervisor` | `123456` | Mai Giám Sát | `Admin` | Toàn quyền toàn bộ hệ thống (6 nút Sidebar) |

Lưu ý: Đây là bộ tài khoản mẫu phục vụ kiểm thử phân quyền trong môi trường học tập, không sử dụng cho môi trường thực tế.

## 11. LƯU Ý VỀ DỮ LIỆU
Trong phiên bản Buổi 4 hiện tại, toàn bộ dữ liệu nghiệp vụ và tài khoản được lưu trữ trực tiếp trên cơ sở dữ liệu **SQL Server (`LeThanhDinh_TapHoaPhoThiDb`)** thông qua **Entity Framework Core**:
- Khi chạy lệnh `Update-Database`, hệ thống tự động tạo đầy đủ 6 bảng (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`) và nạp sẵn mỗi bảng 15 dòng dữ liệu mẫu.
- Tài khoản bị khóa (`IsActive = false`) trên `FormUserManagement` sẽ bị chặn đăng nhập ngay lập tức ở Backend (`403 Forbidden`).
- Nút **Đăng xuất** trên `FormMainShell` xóa sạch `SessionManager` và `Bearer Token` trước khi quay về `FormLogin`, đảm bảo chuyển đổi an toàn giữa 3 vai trò.

## 12. KẾT LUẬN
Dự án **Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh – Tạp hóa Phố Thị** đã hoàn thiện bước chuyển đổi từ các màn hình đơn lẻ sang **kiến trúc ứng dụng Desktop doanh nghiệp Single-Form Shell (`FormMainShell`)** kết hợp **nhúng Form con động** và **phân quyền 3 vai trò (`Admin`, `Cashier`, `Warehouse`)**.

Thông qua Buổi 4, sinh viên làm chủ kỹ thuật bố cục Sidebar + Header + Main Workspace, quản lý vòng đời Form con, xây dựng hoàn chỉnh các phân hệ POS, Sản phẩm, Danh mục, Khách hàng, Quản trị Tài khoản và Báo cáo Doanh thu nhanh có bảo vệ phân quyền hai lớp, sẵn sàng nền tảng cho Buổi 5 (ADO.NET nâng cao, Stored Procedure & SqlTransaction chuẩn ACID).

## 13. THÔNG TIN SINH VIÊN
- **Họ và tên:** Lê Thanh Dinh
- **MSSV:** 2124110222
- **Đề tài:** Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh – Tạp hóa Phố Thị
- **Công nghệ:** ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT và Windows Forms (.NET 9)
