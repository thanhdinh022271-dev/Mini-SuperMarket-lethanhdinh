# MINISUPERMARKET - HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (TẠP HÓA PHỐ THỊ)

## 1. GIỚI THIỆU ĐỀ TÀI
**MiniSupermarket (Tạp hóa Phố Thị)** là ứng dụng quản lý siêu thị mini được xây dựng bằng ngôn ngữ C# trên nền tảng .NET.

Hệ thống được thiết kế theo mô hình **Client - Server**, bao gồm Backend Web API và ứng dụng Windows Forms Client. Hai project giao tiếp với nhau thông qua `HttpClient` để trao đổi dữ liệu JSON:
- **Phiên bản Buổi 1:** Xây dựng các API CRUD cơ bản cho danh mục hàng hóa và kết nối giao diện WinForms.
- **Phiên bản Buổi 2:** Bổ sung cơ chế xác thực và phân quyền người dùng bằng **JSON Web Token (JWT)**, giúp bảo vệ các API và kiểm soát quyền truy cập theo vai trò (`Admin`, `Cashier`).
- **Phiên bản Buổi 3 (Hiện tại):** Thay thế hoàn toàn cơ chế lưu tạm trên RAM (In-Memory) bằng cơ sở dữ liệu quan hệ **Microsoft SQL Server** thông qua **Entity Framework Core (Code-First)** và **Migrations**, đảm bảo dữ liệu được lưu trữ vĩnh viễn, xử lý bất đồng bộ (`async/await`) và nạp sẵn dữ liệu mẫu (Data Seeding).

## 2. CÔNG NGHỆ SỬ DỤNG
- **Ngôn ngữ lập trình:** C#
- **Framework:** .NET
- **Backend:** ASP.NET Core Web API
- **Frontend:** Windows Forms
- **ORM & Cơ sở dữ liệu:** Entity Framework Core (Code-First), Microsoft SQL Server
- **Giao tiếp API:** `HttpClient`
- **Xử lý dữ liệu JSON:** `System.Net.Http.Json`
- **Bảo mật:** JWT Bearer Authentication
- **Phân quyền:** Role-based Authorization
- **Kiểm thử API:** Swagger UI
- **IDE & Công cụ:** Microsoft Visual Studio, Package Manager Console, SQL Server Object Explorer / SSMS

## 3. CẤU TRÚC SOLUTION
Solution `Mini-SuperMarket-lethanhdinh.sln` gồm 2 project chính:

### 3.1. MiniSupermarket.API
Đây là project Backend, chịu trách nhiệm xử lý nghiệp vụ, xác thực người dùng, giao tiếp với cơ sở dữ liệu SQL Server thông qua EF Core và cung cấp các API cho ứng dụng WinForms.

Các thành phần chính:
- **Controllers:**
  - `AuthController.cs`: Xử lý đăng nhập và cấp JWT Token.
  - `CategoriesController.cs`: Quản lý danh mục nhóm hàng trên SQL Server sử dụng EF Core (`async/await` và LINQ).
  - `CustomersController.cs`: Quản lý khách hàng thân thiết trên SQL Server sử dụng EF Core (`async/await` và LINQ).
- **Data:**
  - `SupermarketDbContext.cs`: Lớp ngữ cảnh EF Core ánh xạ các thực thể sang bảng SQL Server và cấu hình dữ liệu mồi (Data Seeding).
- **Models:**
  - `Category.cs`: Mô hình dữ liệu danh mục (`[Table("Categories")]`, quan hệ 1 - Nhiều với `Product`).
  - `Product.cs`: Mô hình dữ liệu sản phẩm (`[Table("Products")]`, khóa ngoại `CategoryId`).
  - `Customer.cs`: Mô hình dữ liệu khách hàng thân thiết (`[Table("Customers")]`).
- **Migrations:** Chứa các tệp lịch sử phiên bản thay đổi cấu trúc cơ sở dữ liệu được sinh tự động bởi EF Core Code-First (`InitialCreateDatabase`, `AddCustomerTable`,...).
- **appsettings.json:** Khai báo chuỗi kết nối SQL Server (`DefaultConnection`) và cấu hình `JwtSettings`.
- **Program.cs:** Cấu hình và khởi chạy Web API, đăng ký `SupermarketDbContext` với SQL Server qua Dependency Injection (DI), cấu hình JWT Authentication và Authorization.
- **Properties:** Chứa cấu hình khởi chạy ứng dụng (`launchSettings.json`).

### 3.2. MiniSupermarket.WinForms
Đây là project Frontend, cung cấp giao diện để người dùng thực hiện các thao tác quản lý và đồng bộ dữ liệu trực tiếp với SQL Server thông qua Backend API.

Các thành phần chính:
- `FormLogin.cs`: Giao diện đăng nhập và xác thực người dùng.
- `FormCategoryManagement.cs`: Giao diện quản lý danh mục nhóm hàng.
- `FormCustomerManagement.cs`: Giao diện quản lý khách hàng thân thiết.
- `SessionManager.cs`: Quản lý thông tin phiên đăng nhập, vai trò và JWT Token.

## 4. CƠ SỞ DỮ LIỆU SQL SERVER & EF CORE CODE-FIRST
- **Tên cơ sở dữ liệu:** `LeThanhDinh_TapHoaPhoThiDb`
- **Kỹ thuật triển khai:** Entity Framework Core Code-First kết hợp Migrations (`Add-Migration`, `Update-Database`).
- **Cấu trúc các bảng đã khởi tạo trong SQL Server:**
  1. `dbo.Categories`: Lưu trữ danh mục nhóm hàng (`CategoryId` tự tăng Identity, `CategoryName`, `Description`). Nạp sẵn **5 nhóm hàng mẫu** của *Tạp hóa Phố Thị*.
  2. `dbo.Products`: Lưu trữ thông tin sản phẩm (`ProductId`, `Barcode`, `ProductName`, `Price`, `StockQuantity`, khóa ngoại `CategoryId`). Nạp sẵn **5 sản phẩm mẫu**.
  3. `dbo.Customers`: Lưu trữ thông tin khách hàng thành viên (`CustomerId` tự tăng Identity, `CustomerName`, `PhoneNumber`, `Address`, `RewardPoints`, `MembershipRank`). Nạp sẵn **3 khách hàng mẫu** (`Nguyễn Văn A`, `Trần Thị B`, `Lê Văn C`).
  4. `dbo.__EFMigrationsHistory`: Bảng hệ thống do EF Core tự tạo để quản lý lịch sử các bản cập nhật Migration.

## 5. CÁC CHỨC NĂNG CHÍNH
### 5.1. Quản lý danh mục (Category Management)
- Hiển thị danh sách danh mục từ SQL Server (`AsNoTracking().ToListAsync()`).
- Thêm mới danh mục vào SQL Server (`SaveChangesAsync()`).
- Cập nhật thông tin danh mục.
- Xóa danh mục khỏi cơ sở dữ liệu.
- Tìm kiếm danh mục theo từ khóa (LINQ `Contains` dịch sang SQL `LIKE`).

### 5.2. Quản lý khách hàng thân thiết (Customer Management)
- Hiển thị danh sách khách hàng từ SQL Server.
- Thêm mới khách hàng thành viên vào CSDL.
- Cập nhật thông tin khách hàng.
- Xóa khách hàng (phân quyền chỉ `Admin`).
- Tìm kiếm khách hàng theo tên hoặc số điện thoại.
- Quản lý điểm tích lũy (`RewardPoints`).
- Quản lý hạng thành viên: `Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`.
- Kiểm tra số điện thoại trùng lặp trong SQL Server (`AnyAsync` $\rightarrow$ trả về `409 Conflict`).
- Kiểm tra dữ liệu đầu vào (`DataAnnotations`) và xử lý lỗi từ API.

## 6. CÁC API ĐƯỢC XÂY DỰNG
### 6.1. Authentication API
| Phương thức | Endpoint | Chức năng |
| :--- | :--- | :--- |
| `POST` | `/api/Auth/login` | Đăng nhập và nhận JWT Token |

### 6.2. Category API (EF Core + SQL Server)
| Phương thức | Endpoint | Chức năng |
| :--- | :--- | :--- |
| `GET` | `/api/categories` | Lấy danh sách danh mục từ SQL Server |
| `GET` | `/api/categories/{id}` | Lấy danh mục theo ID |
| `GET` | `/api/categories/search?keyword=...` | Tìm kiếm danh mục theo từ khóa |
| `POST` | `/api/categories` | Thêm mới danh mục vào CSDL |
| `PUT` | `/api/categories/{id}` | Cập nhật danh mục |
| `DELETE` | `/api/categories/{id}` | Xóa danh mục khỏi CSDL |

### 6.3. Customer API (EF Core + SQL Server)
| Phương thức | Endpoint | Chức năng |
| :--- | :--- | :--- |
| `GET` | `/api/customers` | Lấy danh sách khách hàng từ SQL Server |
| `GET` | `/api/customers/{id}` | Lấy khách hàng theo ID |
| `GET` | `/api/customers/search?keyword=...` | Tìm kiếm khách hàng theo tên hoặc số điện thoại |
| `POST` | `/api/customers` | Thêm mới khách hàng vào CSDL |
| `PUT` | `/api/customers/{id}` | Cập nhật thông tin & hạng thẻ khách hàng |
| `DELETE` | `/api/customers/{id}` | Xóa khách hàng khỏi CSDL |

## 7. BẢO MẬT VÀ PHÂN QUYỀN JWT
### 7.1. Tổng quan cơ chế JWT
Hệ thống sử dụng JSON Web Token (JWT) để xác thực người dùng khi truy cập các API được bảo vệ. Sau khi đăng nhập thành công, Backend kiểm tra thông tin tài khoản và cấp JWT Token cho Client. WinForms lưu Token trong `SessionManager` và gửi Token kèm theo các yêu cầu HTTP đến Backend thông qua HTTP Authorization Header với kiểu `Bearer`.

### 7.2. Quy trình đăng nhập
1. Người dùng mở ứng dụng WinForms và nhập tài khoản trên `FormLogin`.
2. `FormLogin` gửi thông tin đăng nhập đến `POST /api/Auth/login`.
3. `AuthController` kiểm tra thông tin tài khoản; nếu hợp lệ, API trả về JWT Token và vai trò (`Role`).
4. WinForms lưu Token và thông tin phiên đăng nhập vào `SessionManager`.
5. Người dùng được chuyển đến giao diện quản lý tương ứng.

### 7.3. Phân quyền người dùng
| Vai trò | Quyền hạn |
| :--- | :--- |
| **Admin** | Toàn quyền xem, thêm, cập nhật, tìm kiếm và xóa dữ liệu trên tất cả các phân hệ. |
| **Cashier** | Được phép xem, thêm, cập nhật và tìm kiếm khách hàng/danh mục; **không được phép xóa khách hàng** (`403 Forbidden`). |

### 7.4. Mã trạng thái HTTP trong kiểm thử bảo mật & dữ liệu
| HTTP Status | Ý nghĩa |
| :--- | :--- |
| `200 OK` | Yêu cầu được xử lý thành công. |
| `201 Created` | Tạo dữ liệu mới vào SQL Server thành công. |
| `204 No Content` | Cập nhật hoặc xóa thành công, không có nội dung trả về. |
| `400 Bad Request` | Dữ liệu gửi lên không hợp lệ. |
| `401 Unauthorized` | Chưa xác thực hoặc JWT Token không hợp lệ. |
| `403 Forbidden` | Đã xác thực nhưng không đủ quyền truy cập. |
| `409 Conflict` | Dữ liệu bị trùng lặp hoặc xung đột (ví dụ: trùng số điện thoại). |

## 8. CƠ CHẾ HOẠT ĐỘNG
Hệ thống hoạt động theo kiến trúc 3 tầng **WinForms Client $\leftrightarrow$ ASP.NET Core Web API (EF Core) $\leftrightarrow$ SQL Server**:
1. Người dùng đăng nhập trên giao diện Windows Forms và nhận JWT Token từ `AuthController`.
2. WinForms sử dụng `HttpClient` đính kèm `Bearer Token` gửi yêu cầu HTTP đến Backend API.
3. Controller tiếp nhận yêu cầu, kiểm tra quyền hạn và gọi `SupermarketDbContext` thực thi truy vấn bất đồng bộ (`async/await` + LINQ).
4. EF Core biên dịch truy vấn LINQ thành câu lệnh T-SQL thực thi trực tiếp trên cơ sở dữ liệu `LeThanhDinh_TapHoaPhoThiDb` của SQL Server.
5. Kết quả được trả về dưới định dạng JSON và hiển thị lên `DataGridView` của WinForms.

## 9. HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH
### 9.1. Yêu cầu môi trường
- Hệ điều hành Windows.
- Microsoft Visual Studio hỗ trợ phiên bản .NET được cấu hình trong Solution.
- Microsoft SQL Server (LocalDB, SQL Server Express hoặc SQL Server Developer).

### 9.2. Các bước thực hiện
1. Clone repository từ GitHub về máy tính và mở tệp `Mini-SuperMarket-lethanhdinh.sln` bằng Visual Studio.
2. Restore NuGet Packages (đảm bảo đã có đủ `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design`).
3. Kiểm tra chuỗi kết nối `DefaultConnection` trong tệp `MiniSupermarket.API/appsettings.json` cho phù hợp với máy chủ SQL Server cục bộ:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=LeThanhDinh_TapHoaPhoThiDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ## 10. TÀI KHOẢN KIỂM THỬ
| Username | Password | Role |
| :--- | :--- | :--- |
| `admin` | `123456` | `Admin` |
| `cashier` | `123456` | `Cashier` |

Lưu ý: Đây là tài khoản mẫu phục vụ kiểm thử trong môi trường học tập, không sử dụng cho môi trường thực tế.

## 11. LƯU Ý VỀ DỮ LIỆU
Trong phiên bản Buổi 3 hiện tại, hệ thống đã chuyển từ lưu tạm bằng In-Memory List sang lưu trữ trực tiếp trên cơ sở dữ liệu **SQL Server (`LeThanhDinh_TapHoaPhoThiDb`)** thông qua **Entity Framework Core**:
- Dữ liệu danh mục và khách hàng được lưu trữ lâu dài trong SQL Server, không bị mất khi tắt hoặc khởi động lại Backend API.
- Khi chạy lệnh `Update-Database`, hệ thống tự động tạo các bảng cần thiết và nạp sẵn dữ liệu mẫu ban đầu (Data Seeding).
- JWT Token chỉ dùng để xác thực và phân quyền người dùng, không phải là nơi lưu trữ dữ liệu nghiệp vụ.

## 12. KẾT LUẬN
Dự án MiniSupermarket giúp vận dụng kiến thức lập trình C#, xây dựng ASP.NET Core Web API, thiết kế giao diện Windows Forms và kết nối Client - Server thông qua `HttpClient`.

Thông qua đề tài, sinh viên thực hành được các thao tác CRUD, tìm kiếm dữ liệu, kiểm thử API bằng Swagger UI, trao đổi dữ liệu JSON giữa Backend và Frontend, triển khai cơ chế xác thực JWT và phân quyền theo vai trò, đồng thời tích hợp cơ sở dữ liệu SQL Server với Entity Framework Core Code-First.

## 13. THÔNG TIN SINH VIÊN
- Họ và tên: Lê Thanh Dinh
- MSSV: 2124110222
- Đề tài: Hệ thống quản lý siêu thị mini (MiniSupermarket)
- Công nghệ: ASP.NET Core Web API, Entity Framework Core, SQL Server và Windows Forms