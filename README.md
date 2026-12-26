# THIẾT KẾ VÀ THI CÔNG PHẦN MỀM QUẢN LÝ CỬA HÀNG TIỆN LỢI THÔNG MINH -- TẠP HÓA PHỐ THỊ

## 1. GIỚI THIỆU ĐỀ TÀI

**Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị** là giải pháp phần mềm quản lý bán lẻ và vận hành toàn diện dành cho mô hình cửa hàng tiện lợi đô thị hiện đại (chuyên cung cấp thức ăn nhanh, đồ uống mang đi, combo bữa sáng Phố Thị và nhu yếu phẩm thiết yếu hằng ngày), được xây dựng bằng ngôn ngữ **C#** trên nền tảng **.NET 9**.

Phần mềm giải quyết bài toán thực tế tại **Tạp hóa Phố Thị**: tăng tốc độ thanh toán giờ cao điểm bằng quét mã vạch POS siêu tốc, hỗ trợ bảng tra cứu mã vạch trực quan ngay trên quầy thu ngân, kiểm soát tồn kho chính xác theo thời gian thực, tối ưu báo cáo doanh thu bằng Stored Procedure trên SQL Server, tự động tích điểm – nâng hạng khách hàng thân thiết tại TP.HCM và bảo vệ toàn vẹn dữ liệu giao dịch theo chuẩn **ACID**.

Hệ thống được thiết kế theo mô hình **Client - Server** kết hợp **Entity Framework Core** và **ADO.NET thuần (`Microsoft.Data.SqlClient`)**, phát triển qua các giai đoạn:

- **Phiên bản Buổi 1:** Xây dựng các API CRUD cơ bản cho nhóm hàng Tạp hóa Phố Thị và kết nối giao diện WinForms.
- **Phiên bản Buổi 2:** Bổ sung xác thực và phân quyền bằng JSON Web Token (JWT) để bảo vệ API vận hành cửa hàng.
- **Phiên bản Buổi 3:** Tích hợp Microsoft SQL Server (`LeThanhDinh_TapHoaPhoThiDb`) bằng Entity Framework Core (Code-First & Migrations) với đủ 6 bảng nghiệp vụ, nạp sẵn 15 dòng dữ liệu mẫu đặc thù Tạp hóa Phố Thị trên mỗi bảng (như *Cơm nắm cá hồi Teriyaki Phố Thị*, *Combo Bữa Sáng Phố Thị*) và chuẩn hóa địa chỉ khách hàng theo đơn vị hành chính phường mới nhất của TP.HCM.
- **Phiên bản Buổi 4:** Xây dựng kiến trúc giao diện đơn khung thông minh (**Single-Form Shell – `FormMainShell`**) gồm Left Sidebar, Top Header và vùng làm việc trung tâm (`panelMainContent`), nhúng động 6 màn hình nghiệp vụ (`TopLevel = false`, `Dock = Fill`), phân quyền 3 vai trò (`Admin`, `Cashier`, `Warehouse`) kết hợp bảo vệ đa tầng, bổ sung `FormQuickReport` và **bảng mã vạch sản phẩm quét nhanh ngay trên `FormPOS` cho vai trò Cashier**.
- **Phiên bản Buổi 5 (Hiện tại – Hoàn thành Tiết 1 → Tiết 4):** Nâng cấp tầng truy xuất dữ liệu hiệu năng cao với **ADO.NET thuần (`Microsoft.Data.SqlClient`)**:
  - **Tiết 1 (`Lab05_Tiet1_AdoNet`):** Làm chủ kiến trúc ADO.NET căn bản với `SqlConnection`, `SqlCommand`, `SqlParameter` (chống SQL Injection), `ExecuteScalar()`, `ExecuteNonQuery()`, `ExecuteReader()` (`SqlDataReader`).
  - **Tiết 2 (`AdoProductController`):** Xây dựng API tra cứu mã vạch siêu tốc cho quầy POS (< 100ms, Connected Mode – `SqlDataReader`), mô hình lưu đệm ngoại tuyến (Disconnected Mode – `SqlDataAdapter.Fill()` & `DataTable`), lọc cảnh báo tồn kho thấp và đếm sản phẩm theo danh mục.
  - **Tiết 3 (`ReportsController` & Stored Procedures):** Tạo 3 Stored Procedure trực tiếp trên SQL Server (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`) và gọi thực thi bằng `CommandType.StoredProcedure` kết hợp `SqlDataReader`.
  - **Tiết 4 (`ThucHanhTransaction_Tiet4`):** Kiểm chứng trực quan chuẩn **ACID** và cơ chế `SqlTransaction` (`BeginTransaction()`, `Commit()`, `Rollback()`) đảm bảo tồn kho không bị trừ oan khi phát sinh lỗi giữa chừng.

---

## 2. CÔNG NGHỆ SỬ DỤNG

- **Ngôn ngữ lập trình:** C#
- **Framework:** .NET 9
- **Backend:** ASP.NET Core Web API
- **Frontend:** Windows Forms (Kiến trúc Single-Form Shell hiện đại)
- **Truy xuất dữ liệu & CSDL:**
  - **Entity Framework Core** (Code-First, Migrations)
  - **ADO.NET thuần** (`Microsoft.Data.SqlClient`: `SqlConnection`, `SqlCommand`, `SqlParameter`, `SqlDataReader`, `SqlDataAdapter`, `DataTable`, `SqlTransaction`)
  - **Microsoft SQL Server** & **T-SQL Stored Procedures**
- **Giao tiếp API:** `HttpClient`
- **Xử lý dữ liệu JSON:** `System.Net.Http.Json`, `System.Text.Json`
- **Bảo mật & Phân quyền:** JWT Bearer Authentication, Role-Based Access Control (3 vai trò: `Admin`, `Cashier`, `Warehouse`) & Defense-in-Depth
- **Kiểm thử API:** Swagger UI
- **IDE & Công cụ:** Microsoft Visual Studio 2022, Package Manager Console, SQL Server Object Explorer / `sqlcmd`

---

## 3. CẤU TRÚC SOLUTION

Solution `Mini-SuperMarket-lethanhdinh.sln` gồm **4 project**:

### 3.1. `MiniSupermarket.API` (Backend Dịch vụ Cửa hàng Tiện lợi – EF Core & ADO.NET)

Chịu trách nhiệm xử lý nghiệp vụ bán hàng, kiểm soát tồn kho, xác thực nhân sự từ SQL Server, bảo mật JWT, cung cấp RESTful API (EF Core) và các API hiệu năng cao bằng **ADO.NET thuần & Stored Procedure**.

Các thành phần chính:

- **Controllers:**
  - `AuthController.cs`: Xác thực tài khoản nhân viên từ `dbo.Users`, kiểm tra trạng thái hoạt động (`IsActive`) và cấp JWT Token kèm vai trò.
  - `CategoriesController.cs`: Quản lý 15 nhóm hàng tiện lợi đô thị (`Admin`, `Warehouse`).
  - `ProductsController.cs`: Quản lý danh mục hàng hóa, giá bán, tồn kho, lọc theo nhóm hàng và tra cứu mã vạch cho quầy POS.
  - `CustomersController.cs`: Quản lý khách hàng thành viên Tạp hóa Phố Thị, điểm thưởng và hạng thẻ (`Admin`, `Cashier`; chỉ `Admin` được xóa).
  - `OrdersController.cs`: Xử lý giao dịch thanh toán POS (lập hóa đơn, trừ tồn kho, tích điểm, nâng hạng hội viên) và API thống kê doanh thu nhanh (`GET /api/orders/quick-report` – chỉ `Admin`).
  - `UsersController.cs`: Quản trị tài khoản nhân sự cửa hàng, cấp tài khoản theo vai trò, đặt lại mật khẩu và khóa/mở khóa tài khoản (chỉ `Admin`).
  - `AdoProductController.cs` *(Buổi 5 – Tiết 2)*: Controller ADO.NET thuần (`api/ado-products`) gồm tra cứu mã vạch siêu tốc bằng `SqlDataReader`, tải danh sách lưu đệm ngoại tuyến bằng `DataTable` & `SqlDataAdapter`, lọc cảnh báo tồn kho thấp (`filter-stock`) và đếm sản phẩm theo danh mục (`count-by-category`).
  - `ReportsController.cs` *(Buổi 5 – Tiết 3)*: Controller ADO.NET gọi Stored Procedure (`CommandType.StoredProcedure` + `SqlDataReader`) xuất báo cáo doanh thu theo thu ngân, doanh thu theo khoảng ngày và Top 5 sản phẩm bán chạy nhất.
- **SqlScripts:**
  - `Buoi5_Tiet3_StoredProcedures.sql`: Script T-SQL tạo 3 Stored Procedure (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`) trên CSDL `LeThanhDinh_TapHoaPhoThiDb`.
- **Data:**
  - `SupermarketDbContext.cs`: Lớp ngữ cảnh EF Core ánh xạ đủ 6 bảng vào SQL Server và nạp sẵn bộ dữ liệu mẫu Tạp hóa Phố Thị.
- **Models:**
  - `User.cs`, `Category.cs`, `Product.cs`, `Customer.cs`, `Order.cs`, `OrderDetail.cs`: 6 thực thể ánh xạ bảng SQL Server.
  - `CashierRevenueDto.cs` *(Buổi 5 – Tiết 3)*: Chứa `CashierRevenueDto` và `TopSellingProductDto` hứng kết quả từ Stored Procedure.
- **Migrations:** Lịch sử thay đổi CSDL EF Core Code-First (`InitialCreateDatabase`, `AddCustomerTable`, `SeedFullSixTables`, `UpdateCustomerAddressesToLatestWards`, `Buoi4RoleUsersAndWalkInOrders`).
- `appsettings.json`: Cấu hình chuỗi kết nối SQL Server `LeThanhDinh_TapHoaPhoThiDb` và khóa bí mật `JwtSettings`.
- `Program.cs`: Đăng ký `SupermarketDbContext`, cấu hình JWT Authentication, Authorization và Swagger UI.

### 3.2. `MiniSupermarket.WinForms` (Ứng dụng Quầy & Quản lý Tạp hóa Phố Thị)

Xây dựng theo mô hình **Single-Form Shell (`FormMainShell`)** đồng bộ nhận diện thương hiệu **Tạp hóa Phố Thị** (xanh navy `#181E30` kết hợp xanh dương `#2563EB`), nhúng động 6 màn hình nghiệp vụ ngay trong vùng trung tâm:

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
│ - btnReports         │  • FormPOS (Giỏ hàng + Bảng mã vạch quét nhanh)      │
│ - btnUserManage      │  • FormCategoryManagement (Nhóm hàng tiện lợi)       │
│ ──────────────────── │  • FormProductManagement (Sản phẩm & Tồn kho)        │
│ panelUserFooter      │  • FormCustomerManagement (Hội viên & Tích điểm)     │
│ 🚪 Đăng xuất         │  • FormQuickReport (Báo cáo doanh thu & KPI)         │
│                      │  • FormUserManagement (Nhân sự & Phân quyền)         │
└──────────────────────┴──────────────────────────────────────────────────────┘
```

Các thành phần chính:

- `FormLogin.cs`: Màn hình đăng nhập 2 cột nhận diện Tạp hóa Phố Thị (4 thẻ tính năng thông minh, ẩn/hiện mật khẩu, xác thực JWT và mở `FormMainShell`).
- `FormMainShell.cs`: Khung điều khiển trung tâm quản lý Sidebar, Header, nhúng động Form con (`OpenChildForm`), làm nổi bật nút đang chọn (`HighlightActiveButton`), phân quyền 3 vai trò (`ApplyRolePermissions`, `OpenDefaultScreenByRole`), bảo vệ hai lớp cấp Action và đăng xuất sạch phiên.
- `FormPOS.cs`: Màn hình bán hàng thông minh tại quầy thu ngân — gồm **ô quét mã vạch & giỏ hàng thanh toán** ở nửa trên và **Bảng Mã Vạch Sản Phẩm (`dgvProductBarcodes`)** ở nửa dưới giúp Cashier tra cứu, lọc nhanh theo mã/tên, click điền mã hoặc nhấn đúp / bấm `Quét mã chọn` để thêm ngay vào giỏ hàng, tự cập nhật tồn kho sau khi thanh toán, tra cứu hội viên, tính tiền thừa và hỗ trợ phím tắt `F9`.
- `FormCategoryManagement.cs`, `FormProductManagement.cs`, `FormCustomerManagement.cs`, `FormQuickReport.cs`, `FormUserManagement.cs`: Các màn hình nghiệp vụ nhúng động theo vai trò.
- `SessionManager.cs`: Quản lý phiên làm việc (`JwtToken`, `CurrentUsername`, `CurrentFullName`, `CurrentRole`) và `ApiClientService` dùng chung.

### 3.3. `Lab05_Tiet1_AdoNet` (Console App – Buổi 5, Tiết 1: Nền tảng ADO.NET)

Project thực hành độc lập kết nối trực tiếp tới SQL Server `LeThanhDinh_TapHoaPhoThiDb` bằng `Microsoft.Data.SqlClient`:

- `Program.cs`: Menu tương tác chọn Bài 1 / Bài 2 / Bài 3 / Thoát (hỗ trợ UTF-8 tiếng Việt).
- `Exercises/Bai1_DemSanPham_Scalar.cs`: Đếm tổng số mặt hàng bằng `ExecuteScalar()`.
- `Exercises/Bai2_CapNhatTonKho_NonQuery.cs`: Cập nhật tồn kho an toàn bằng `ExecuteNonQuery()` & `SqlParameter` (`SqlDbType.Int`) chống SQL Injection.
- `Exercises/Bai3_DocDanhSach_DataReader.cs`: Duyệt và in bảng danh sách 15 sản phẩm Tạp hóa Phố Thị bằng `ExecuteReader()` (`SqlDataReader` Forward-Only, xử lý `DBNull.Value`).

### 3.4. `ThucHanhTransaction_Tiet4` (Console App – Buổi 5, Tiết 4: Chuẩn ACID & `SqlTransaction`)

Project kiểm chứng trực quan cơ chế `Rollback()` của `SqlTransaction`:

- `Program.cs`: Đọc tồn kho ban đầu của sản phẩm `ID = 1` (*Cơm nắm cá hồi Teriyaki Phố Thị*), mở `BeginTransaction()`, trừ tạm 5 đơn vị tồn kho ở Bước 1, giả lập hết kho ở Bước 2 để ném ngoại lệ và kích hoạt `transaction.Rollback()`, sau đó truy vấn lại SQL Server xác nhận tồn kho giữ nguyên 100% và không treo khóa bảng (`DBCC OPENTRAN`).

---

## 4. CƠ SỞ DỮ LIỆU SQL SERVER, EF CORE CODE-FIRST & STORED PROCEDURES

- **Tên cơ sở dữ liệu:** `LeThanhDinh_TapHoaPhoThiDb`
- **Kỹ thuật triển khai:** Entity Framework Core Code-First (Migrations) kết hợp T-SQL Stored Procedures cho tầng báo cáo ADO.NET.
- **Cấu trúc 6 bảng nghiệp vụ của Tạp hóa Phố Thị (mỗi bảng nạp sẵn 15 dòng dữ liệu thực tế):**
  - `dbo.Users`: 15 tài khoản nhân sự 3 vai trò (`Admin`, `Cashier`, `Warehouse`).
  - `dbo.Categories`: 15 nhóm hàng tiện lợi đô thị (*Thức ăn nhanh & Đồ ăn tiện lợi*, *Đồ uống & Cà phê mang đi*, *Hàng khuyến mãi & Combo Phố Thị*,...).
  - `dbo.Products`: 15 mặt hàng bán chạy (*Cơm nắm cá hồi Teriyaki Phố Thị*, *Cà phê sữa đá lon Highlands*, *Combo Bữa Sáng Phố Thị*,...) kèm mã vạch EAN-13 (`8936011110011`,...), `CostPrice`, `SellingPrice`, `StockQuantity`, `Unit`.
  - `dbo.Customers`: 15 khách hàng thành viên khu vực TP.HCM với địa chỉ chuẩn hóa theo phường mới nhất sau sáp nhập 01/07/2025 (Nghị quyết 1685/NQ-UBTVQH15) như *Phường Sài Gòn*, *Phường Xuân Hòa*, *Phường Gia Định*, *Phường Thủ Đức*, *Phường Tây Thạnh*...
  - `dbo.Orders`: 15 hóa đơn bán hàng mẫu (`HD-yyyyMMdd-xxx`), hỗ trợ cả hội viên và khách vãng lai (`CustomerId` nullable).
  - `dbo.OrderDetails`: 15 chi tiết hóa đơn liên kết sản phẩm, đơn giá và thành tiền.
  - `dbo.__EFMigrationsHistory`: Lịch sử các phiên bản Migration của EF Core.
- **3 Stored Procedures đã triển khai trong `LeThanhDinh_TapHoaPhoThiDb` (Buổi 5 – Tiết 3):**
  - `dbo.sp_GetRevenueByCashier`: Thống kê số hóa đơn, tổng doanh thu và tổng điểm thưởng gom nhóm theo từng nhân viên thu ngân (`ORDER BY TotalRevenue DESC`).
  - `dbo.sp_GetRevenueByDateRange`: Thống kê doanh thu theo thu ngân trong khoảng ngày `@FromDate` → `@ToDate`.
  - `dbo.sp_GetTop5SellingProducts`: Kết hợp `OrderDetails` và `Products` để xuất Top 5 sản phẩm bán chạy nhất theo số lượng bán và doanh thu.

---

## 5. CÁC CHỨC NĂNG CHÍNH CỦA PHẦN MỀM TẠP HÓA PHỐ THỊ

### 5.1. Không gian làm việc thông minh tự thích ứng (`FormMainShell`)
- Tự động nhận diện vai trò nhân sự sau đăng nhập để ẩn/hiện đúng các nút menu và mở thẳng màn hình đúng chuyên môn (`Admin` → Danh mục, `Cashier` → Quầy POS, `Warehouse` → Sản phẩm & Kho).
- Nhúng động các Form con vào `panelMainContent`, giải phóng Form cũ, đồng bộ tiêu đề Header và tô sáng mục đang thao tác.

### 5.2. Quầy bán hàng thông minh POS kèm Bảng mã vạch (`FormPOS` – Admin, Cashier)
- Quét/nhập mã vạch và nhấn `Enter` để tra cứu tức thời qua `GET /api/products/barcode/{barcode}`, tự động cộng dồn số lượng và kiểm tra giới hạn tồn kho.
- **Bảng Mã Vạch Sản Phẩm (`dgvProductBarcodes`)** tích hợp ngay bên dưới giỏ hàng cho Cashier: lọc nhanh theo mã vạch hoặc tên sản phẩm, click để điền mã, nhấn đúp hoặc bấm `Quét mã chọn` để thêm thẳng vào giỏ hàng, tự làm mới tồn kho ngay sau khi thanh toán thành công.
- Tra cứu SĐT khách hàng thân thiết, tự động trừ tồn kho, cộng điểm (10.000đ = 1 điểm), nâng hạng thẻ (`Chuẩn` → `Bạc` → `Vàng` → `Bạch Kim`), tính tiền thừa tự động và hỗ trợ phím tắt `F9`.

### 5.3. Quản lý danh mục, sản phẩm, khách hàng, tài khoản & báo cáo nhanh (Buổi 4)
- `FormCategoryManagement` & `FormProductManagement` (`Admin`, `Warehouse`): CRUD đầy đủ, tìm kiếm/lọc nhanh, chặn trùng mã vạch và chặn xóa an toàn khi có ràng buộc khóa ngoại (`409 Conflict`).
- `FormCustomerManagement` (`Admin`, `Cashier`): Quản lý hội viên TP.HCM, điểm thưởng, hạng thẻ; chỉ `Admin` được xóa.
- `FormQuickReport` & `FormUserManagement` (Chỉ `Admin`): Theo dõi 3 thẻ KPI doanh thu nhanh, tạo tài khoản nhân sự, đặt lại mật khẩu (`123456`) và khóa/mở khóa tài khoản; bảo vệ phân quyền hai lớp.

### 5.4. Truy xuất dữ liệu hiệu năng cao với ADO.NET, Stored Procedure & `SqlTransaction` (Buổi 5)
- **Thực hành ADO.NET căn bản (`Lab05_Tiet1_AdoNet`):** Đếm tổng sản phẩm (`ExecuteScalar`), cập nhật tồn kho tham số hóa chống SQL Injection (`ExecuteNonQuery`), đọc toàn bộ danh sách sản phẩm theo luồng một chiều tiết kiệm RAM (`SqlDataReader`).
- **API quét mã vạch siêu tốc & lưu đệm ngoại tuyến (`AdoProductController`):** Phản hồi tra cứu mã vạch chỉ ~5–15ms (< 100ms) bằng `SqlDataReader`; nạp bảng đệm ngoại tuyến trên RAM bằng `SqlDataAdapter.Fill(DataTable)` tự động đóng kết nối; lọc sản phẩm sắp hết hàng và thống kê số lượng theo danh mục.
- **API Báo cáo tối ưu bằng Stored Procedure (`ReportsController`):** Thực thi trực tiếp các thủ tục biên dịch sẵn trên SQL Server bằng `CommandType.StoredProcedure` và `SqlDataReader`, xử lý an toàn `DBNull.Value`.
- **Kiểm chứng chuẩn ACID (`ThucHanhTransaction_Tiet4`):** Mô phỏng tình huống lỗi khi trừ kho nhiều sản phẩm liên tiếp và xác nhận `transaction.Rollback()` hoàn tác 100% thay đổi mà không khóa chết tài nguyên.

---

## 6. CÁC API ĐƯỢC XÂY DỰNG

### 6.1. Authentication API
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Public | Xác thực nhân viên từ `dbo.Users`, kiểm tra khóa tài khoản và cấp JWT Token |

### 6.2. Category API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/categories` | Đã đăng nhập | Lấy danh sách nhóm hàng Tạp hóa Phố Thị |
| `GET` | `/api/categories/{id}` | Đã đăng nhập | Lấy chi tiết nhóm hàng theo ID |
| `GET` | `/api/categories/search?keyword=...` | Đã đăng nhập | Tìm kiếm nhóm hàng theo từ khóa |
| `POST` | `/api/categories` | `Admin`, `Warehouse` | Thêm mới nhóm hàng vào CSDL |
| `PUT` | `/api/categories/{id}` | `Admin`, `Warehouse` | Cập nhật thông tin nhóm hàng |
| `DELETE` | `/api/categories/{id}` | `Admin`, `Warehouse` | Xóa nhóm hàng (kiểm tra ràng buộc sản phẩm) |

### 6.3. Product API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/products?keyword=...&categoryId=...` | `Admin`, `Warehouse`, `Cashier` | Lấy danh sách, tìm kiếm, lọc sản phẩm & nạp bảng mã vạch POS |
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

### 6.5. Order & Quick Report API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/orders/checkout` | `Admin`, `Cashier` | Thanh toán POS: lập hóa đơn, trừ tồn kho, cộng điểm & nâng hạng thẻ |
| `GET` | `/api/orders/quick-report?date=...&allTime=...` | Chỉ `Admin` | Thống kê nhanh tổng hóa đơn, tổng doanh thu và mặt hàng bán chạy nhất |

### 6.6. User Management API (EF Core + SQL Server)
| Phương thức | Endpoint | Phân quyền | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/users` | Chỉ `Admin` | Lấy danh sách tài khoản nhân sự cửa hàng |
| `POST` | `/api/users` | Chỉ `Admin` | Tạo mới tài khoản theo vai trò (`Admin`, `Cashier`, `Warehouse`) |
| `PUT` | `/api/users/{id}/reset-password` | Chỉ `Admin` | Đặt lại mật khẩu về mặc định (`123456`) |
| `PUT` | `/api/users/{id}/toggle-active` | Chỉ `Admin` | Khóa hoặc mở khóa tài khoản nhân viên |

### 6.7. ADO.NET Product API *(Buổi 5 – Tiết 2)*
| Phương thức | Endpoint | Mô hình ADO.NET | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/ado-products/barcode/{barcode}` | Connected (`SqlDataReader`) | Tra cứu mã vạch siêu tốc (< 100ms) có tham số hóa `@Barcode` chống SQL Injection |
| `GET` | `/api/ado-products/disconnected-cache` | Disconnected (`SqlDataAdapter` + `DataTable`) | Nạp danh sách sản phẩm lưu đệm trên RAM và tự đóng kết nối ngay |
| `GET` | `/api/ado-products/filter-stock?minStock=50` | Connected (`SqlDataReader`) | Lọc cảnh báo các sản phẩm có tồn kho `<= @MinStock` (Bài tập 2.1) |
| `GET` | `/api/ado-products/count-by-category` | Disconnected (`SqlDataAdapter` + `DataTable`) | Đếm số lượng sản phẩm theo từng danh mục (`GROUP BY CategoryId`, Bài tập 2.2) |

### 6.8. Reports API – Stored Procedures *(Buổi 5 – Tiết 3)*
| Phương thức | Endpoint | Stored Procedure SQL Server | Chức năng |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/Reports/revenue-by-cashier` | `sp_GetRevenueByCashier` | Báo cáo tổng hóa đơn, doanh thu và điểm thưởng theo từng thu ngân |
| `GET` | `/api/Reports/revenue-by-date-range?fromDate=...&toDate=...` | `sp_GetRevenueByDateRange` | Báo cáo doanh thu theo khoảng ngày có 2 tham số `@FromDate`, `@ToDate` (Bài tập 3.1) |
| `GET` | `/api/Reports/top5-selling-products` | `sp_GetTop5SellingProducts` | Thống kê Top 5 sản phẩm bán chạy nhất tại Tạp hóa Phố Thị (Bài tập 3.2) |

---

## 7. BẢO MẬT VÀ PHÂN QUYỀN JWT (RBAC 3 VAI TRÒ)

### 7.1. Tổng quan cơ chế bảo vệ đa tầng (Defense-in-Depth)
- **Lớp 1 – Giao diện Sidebar (`ApplyRolePermissions`):** Tự động ẩn toàn bộ nút chức năng ngoài phạm vi vai trò.
- **Lớp 2 – Logic cấp Action trên Client:** Kiểm tra trực tiếp `SessionManager.CurrentRole` ngay trong sự kiện bấm nút (`btnReports_Click`, `btnUserManage_Click`,...) và trong `Load` của Form con.
- **Lớp 3 – Xác thực JWT trên Backend API:** Gắn `[Authorize(Roles = "...")]` chặn tuyệt đối các yêu cầu vượt quyền từ máy chủ (`403 Forbidden`).
- **Lớp 4 – Chống SQL Injection ở tầng ADO.NET:** Mọi truy vấn thuần trong `Lab05_Tiet1_AdoNet`, `AdoProductController`, `ReportsController` và `ThucHanhTransaction_Tiet4` đều tham số hóa qua `SqlParameter` (`@Barcode`, `@MinStock`, `@Stock`, `@Id`, `@FromDate`, `@ToDate`).

### 7.2. Quy trình đăng nhập & điều hướng theo vai trò
1. Nhân viên cửa hàng nhập tài khoản trên `FormLogin` (Tạp hóa Phố Thị).
2. `FormLogin` gửi thông tin đến `POST /api/auth/login`.
3. `AuthController` xác thực từ `dbo.Users` trên SQL Server, kiểm tra `IsActive` và trả về JWT Token + `role` + `fullName`.
4. WinForms lưu phiên vào `SessionManager`, gắn Bearer Token vào `ApiClientService.Client`.
5. `FormMainShell` khởi chạy, tự thích ứng Sidebar và mở ngay màn hình đúng nghiệp vụ.

### 7.3. Bảng tổng kết phân quyền 3 vai trò tại Tạp hóa Phố Thị
| Vai trò (`Role`) | Vị trí thực tế | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn tuyệt đối |
| :--- | :--- | :--- | :--- | :--- |
| **Admin** | Chủ cửa hàng / Quản lý | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền vận hành cửa hàng) |
| **Cashier** | Nhân viên Thu ngân | `FormPOS` | `FormPOS` (kèm bảng mã vạch quét nhanh), `FormCustomerManagement` | Quản lý danh mục, Sửa giá/tồn kho sản phẩm, Xem báo cáo doanh thu, Quản trị tài khoản, Xóa khách hàng (`403 Forbidden`) |
| **Warehouse** | Nhân viên Thủ kho | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Quản lý khách hàng, Xem báo cáo doanh thu, Quản trị tài khoản (`403 Forbidden`) |

### 7.4. Mã trạng thái HTTP trong kiểm thử bảo mật & dữ liệu
| HTTP Status | Ý nghĩa |
| :--- | :--- |
| `200 OK` | Yêu cầu được xử lý thành công. |
| `201 Created` | Tạo mới bản ghi vào SQL Server thành công. |
| `204 No Content` | Cập nhật hoặc xóa thành công, không có nội dung trả về. |
| `400 Bad Request` | Dữ liệu đầu vào không hợp lệ (`minStock < 0`, `fromDate > toDate`, không đủ tồn kho). |
| `401 Unauthorized` | Chưa xác thực, sai tài khoản/mật khẩu hoặc JWT Token không hợp lệ. |
| `403 Forbidden` | Đã đăng nhập nhưng không đủ quyền vai trò hoặc tài khoản đang bị khóa. |
| `404 Not Found` | Không tìm thấy bản ghi hoặc không tìm thấy mã vạch hàng hóa. |
| `409 Conflict` | Dữ liệu trùng lặp (SĐT, mã vạch, username) hoặc đang có liên kết khóa ngoại. |
| `500 Internal Server Error` | Lỗi kết nối SQL Server hoặc thiếu Stored Procedure trên CSDL. |

---

## 8. CƠ CHẾ HOẠT ĐỘNG

Hệ thống vận hành theo kiến trúc 3 tầng kết hợp **EF Core** và **ADO.NET thuần**:

1. **Luồng WinForms + EF Core (Nghiệp vụ quản lý hàng ngày):** Nhân sự đăng nhập trên `FormLogin` → `FormMainShell` cấu hình menu theo vai trò → các Form con gửi HTTP kèm Bearer Token → Controller kiểm tra `[Authorize]` và gọi `SupermarketDbContext` thao tác bất đồng bộ trên `LeThanhDinh_TapHoaPhoThiDb`.
2. **Luồng ADO.NET Connected Mode (`SqlDataReader`):** Dùng cho quét mã vạch siêu tốc (`/api/ado-products/barcode/{barcode}`), lọc cảnh báo tồn kho và gọi Stored Procedure báo cáo (`/api/Reports/*`) — đọc tiến từng dòng, tiết kiệm RAM tối đa và tự đóng kết nối bằng khối `using`.
3. **Luồng ADO.NET Disconnected Mode (`SqlDataAdapter` + `DataTable`):** Phương thức `adapter.Fill(dataTable)` tự mở kết nối, nạp dữ liệu vào `DataTable` trên RAM rồi đóng kết nối ngay để xử lý ngoại tuyến.
4. **Luồng Giao dịch ACID (`SqlTransaction`):** Mọi câu lệnh tham gia giao dịch đều gắn `transaction` (`new SqlCommand(sql, connection, transaction)`), chỉ gọi `Commit()` khi toàn bộ các bước thành công và lập tức `Rollback()` trong khối `catch` khi có ngoại lệ.

---

## 9. HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH

### 9.1. Yêu cầu môi trường
- Hệ điều hành Windows.
- Microsoft Visual Studio 2022 hỗ trợ **.NET 9**.
- Microsoft SQL Server (SQL Server Developer / Express hoặc LocalDB).

### 9.2. Các bước thực hiện
1. Clone repository từ GitHub về máy tính và mở tệp `Mini-SuperMarket-lethanhdinh.sln` bằng Visual Studio 2022.
2. Restore NuGet Packages (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.Data.SqlClient`).
3. Kiểm tra chuỗi kết nối `DefaultConnection` trong tệp `MiniSupermarket.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=LeThanhDinh_TapHoaPhoThiDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
4. Mở **Package Manager Console** (Default project: `MiniSupermarket.API`) và chạy lệnh `Update-Database` để khởi tạo đầy đủ 6 bảng và dữ liệu mẫu của Tạp hóa Phố Thị.
5. **Tạo 3 Stored Procedure của Buổi 5 – Tiết 3:** Chạy tệp `MiniSupermarket.API/SqlScripts/Buoi5_Tiet3_StoredProcedures.sql` trên SQL Server (`LeThanhDinh_TapHoaPhoThiDb`) qua SQL Server Object Explorer / SSMS hoặc lệnh:
   ```powershell
   sqlcmd -S localhost -E -C -f 65001 -i "MiniSupermarket.API\SqlScripts\Buoi5_Tiet3_StoredProcedures.sql"
   ```
6. **Chạy Web API & WinForms (Buổi 4 + Buổi 5 Tiết 2, 3):** Thiết lập **Multiple Startup Projects** chạy song song `MiniSupermarket.API` (`https://localhost:7256/swagger`) và `MiniSupermarket.WinForms`, nhấn **Start (`F5`)**.
7. **Chạy các Console App thực hành Buổi 5:**
   - **Tiết 1:** Chuột phải `Lab05_Tiet1_AdoNet` → **Set as Startup Project** → `Ctrl + F5` (hoặc `dotnet run --project Lab05_Tiet1_AdoNet`).
   - **Tiết 4:** Chuột phải `ThucHanhTransaction_Tiet4` → **Set as Startup Project** → `Ctrl + F5` (hoặc `dotnet run --project ThucHanhTransaction_Tiet4`).

---

## 10. TÀI KHOẢN KIỂM THỬ (15 NHÂN SỰ PHÂN QUYỀN)

Mật khẩu mặc định của toàn bộ 15 tài khoản kiểm thử là **`123456`**:

| STT | Username | Mật khẩu | Họ và tên nhân viên | Vai trò (Role) | Phạm vi chức năng tại Tạp hóa Phố Thị |
| :-: | :--- | :---: | :--- | :---: | :--- |
| 1 | `admin01` | `123456` | Lê Thanh Dinh | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |
| 2 | `admin02` | `123456` | Trần Giám Đốc | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |
| 3 | `cashier01` | `123456` | Lê Thu Ngân | `Cashier` | Quầy bán hàng POS (kèm bảng mã vạch), Khách hàng thành viên |
| 4 | `cashier02` | `123456` | Phạm Bán Hàng | `Cashier` | Quầy bán hàng POS (kèm bảng mã vạch), Khách hàng thành viên |
| 5 | `cashier03` | `123456` | Hoàng Thu Ngân | `Cashier` | Quầy bán hàng POS (kèm bảng mã vạch), Khách hàng thành viên |
| 6 | `cashier04` | `123456` | Vũ Thị Quầy | `Cashier` | Quầy bán hàng POS (kèm bảng mã vạch), Khách hàng thành viên |
| 7 | `cashier05` | `123456` | Đỗ Bán Lẻ | `Cashier` | Quầy bán hàng POS (kèm bảng mã vạch), Khách hàng thành viên |
| 8 | `ware01` | `123456` | Ngô Quản Kho | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 9 | `ware02` | `123456` | Bùi Kiểm Kê | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 10 | `ware03` | `123456` | Dương Thủ Kho | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 11 | `ware04` | `123456` | Lý Nhập Hàng | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 12 | `admin_backup` | `123456` | Đặng Hỗ Trợ | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |
| 13 | `cashier06` | `123456` | Hồ Ca Chiều | `Cashier` | Quầy bán hàng POS (kèm bảng mã vạch), Khách hàng thành viên |
| 14 | `ware05` | `123456` | Trương Vận Chuyển | `Warehouse` | Quản lý sản phẩm, nhóm hàng, tồn kho |
| 15 | `supervisor` | `123456` | Mai Giám Sát | `Admin` | Toàn quyền quản lý cửa hàng (6 nút Sidebar) |

> *Lưu ý: Đây là bộ tài khoản mẫu phục vụ kiểm thử đồ án trong môi trường học tập, không sử dụng cho môi trường thực tế.*

---

## 11. LƯU Ý VỀ DỮ LIỆU

Toàn bộ dữ liệu vận hành của **Tạp hóa Phố Thị** được lưu trữ bền vững trong SQL Server (`LeThanhDinh_TapHoaPhoThiDb`):

- Khi chạy `Update-Database`, hệ thống tự tạo đủ 6 bảng (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`) kèm dữ liệu mẫu đặc thù cửa hàng tiện lợi và địa chỉ khách hàng chuẩn phường mới TP.HCM.
- Cột giá bán thực tế trong bảng `dbo.Products` là **`SellingPrice`** (các truy vấn ADO.NET sử dụng `SellingPrice AS Price` để đồng bộ dữ liệu JSON trả về cho quầy POS và Swagger).
- Mã vạch mẫu thực tế để kiểm thử trên Swagger (`AdoProductController`) và WinForms (`FormPOS`) là bộ 15 mã vạch của Tạp hóa Phố Thị (ví dụ: `8936011110011` – *Cơm nắm cá hồi Teriyaki Phố Thị*, `8934588012112` – *Cà phê sữa đá lon Highlands 235ml*, `8936011119999` – *Combo Bữa Sáng Phố Thị*).
- Tài khoản bị khóa (`IsActive = false`) sẽ lập tức bị từ chối đăng nhập (`403 Forbidden`); thao tác Đăng xuất xóa sạch `SessionManager` và Bearer Token trước khi trở lại `FormLogin`.

---

## 12. KẾT LUẬN

Đề tài **Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị** đã hoàn thiện toàn bộ kiến trúc **Single-Form Shell + Phân quyền 3 vai trò + Bảng mã vạch quầy POS** của Buổi 4 và các chuyên đề **ADO.NET nâng cao, Stored Procedure & Kiểm chứng `SqlTransaction` chuẩn ACID (Buổi 5 – Tiết 1 đến Tiết 4)**.

Sự kết hợp giữa **Entity Framework Core** (cho các thao tác quản trị CRUD) và **ADO.NET thuần + Stored Procedure + `SqlTransaction`** (cho quét mã vạch tốc độ cao dưới 100ms, báo cáo doanh thu tối ưu và đảm bảo toàn vẹn tồn kho) tạo nền tảng sẵn sàng cho bước cuối cùng (**Buổi 5 – Tiết 5**: API `CheckoutController` thanh toán POS đa bảng bọc kín trong `SqlTransaction`).

---

## 13. THÔNG TIN SINH VIÊN

- **Họ và tên:** Lê Thanh Dinh
- **MSSV:** 2124110222
- **Đề tài:** Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị
- **Công nghệ:** ASP.NET Core Web API, Entity Framework Core, ADO.NET (`Microsoft.Data.SqlClient`), SQL Server (Stored Procedures & `SqlTransaction`), JWT và Windows Forms (.NET 9)
