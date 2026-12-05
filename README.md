# MINISUPERMARKET - HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI

## 1. GIỚI THIỆU ĐỀ TÀI

MiniSupermarket là ứng dụng quản lý siêu thị mini được xây dựng bằng ngôn ngữ C# trên nền tảng .NET.

Hệ thống được thiết kế theo mô hình Client - Server, bao gồm Backend Web API và ứng dụng Windows Forms Client. Hai project giao tiếp với nhau thông qua HttpClient để trao đổi dữ liệu JSON.

Trong phiên bản Buổi 2, hệ thống được bổ sung cơ chế xác thực và phân quyền người dùng bằng JSON Web Token (JWT), giúp bảo vệ các API và kiểm soát quyền truy cập theo vai trò.

## 2. CÔNG NGHỆ SỬ DỤNG

- Ngôn ngữ lập trình: C#
- Framework: .NET
- Backend: ASP.NET Core Web API
- Frontend: Windows Forms
- Giao tiếp API: HttpClient
- Xử lý dữ liệu JSON: System.Net.Http.Json
- Bảo mật: JWT Bearer Authentication
- Phân quyền: Role-based Authorization
- Kiểm thử API: Swagger UI
- IDE: Microsoft Visual Studio

## 3. CẤU TRÚC SOLUTION

Solution gồm 2 project chính:

### 3.1. MiniSupermarket.API

Đây là project Backend, chịu trách nhiệm xử lý nghiệp vụ, xác thực người dùng và cung cấp các API cho ứng dụng WinForms.

Các thành phần chính:

- Controllers:
  - AuthController.cs: Xử lý đăng nhập và cấp JWT Token.
  - CategoriesController.cs: Quản lý danh mục nhóm hàng.
  - CustomersController.cs: Quản lý khách hàng.
  - WeatherForecastController.cs: Controller mẫu.
- Models:
  - Category.cs: Mô hình dữ liệu danh mục.
  - Customer.cs: Mô hình dữ liệu khách hàng.
- Program.cs: Cấu hình và khởi chạy Web API, JWT Authentication và Authorization.
- Properties: Chứa cấu hình khởi chạy ứng dụng.

### 3.2. MiniSupermarket.WinForms

Đây là project Frontend, cung cấp giao diện để người dùng thực hiện các thao tác quản lý.

Các thành phần chính:

- FormLogin.cs: Giao diện đăng nhập và xác thực người dùng.
- FormCategoryManagement.cs: Giao diện quản lý danh mục.
- FormCustomerManagement.cs: Giao diện quản lý khách hàng.
- SessionManager.cs: Quản lý thông tin phiên đăng nhập và JWT Token.
- Form1.cs: Form giao diện chính (nếu được sử dụng).

## 4. CÁC CHỨC NĂNG CHÍNH

### 4.1. Quản lý danh mục (Category Management)

- Hiển thị danh sách danh mục.
- Thêm mới danh mục.
- Cập nhật thông tin danh mục.
- Xóa danh mục.
- Tìm kiếm danh mục theo từ khóa.

### 4.2. Quản lý khách hàng (Customer Management)

- Hiển thị danh sách khách hàng.
- Thêm mới khách hàng.
- Cập nhật thông tin khách hàng.
- Xóa khách hàng.
- Tìm kiếm theo tên hoặc số điện thoại.
- Quản lý điểm tích lũy.
- Quản lý hạng thành viên: Chuẩn, Bạc, Vàng, Bạch Kim.
- Kiểm tra số điện thoại trùng lặp khi thêm khách hàng.
- Kiểm tra dữ liệu đầu vào và xử lý lỗi từ API.

## 5. CÁC API ĐƯỢC XÂY DỰNG

### 5.1. Authentication API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| POST | /api/Auth/login | Đăng nhập và nhận JWT Token |

### 5.2. Category API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | /api/categories | Lấy danh sách danh mục |
| GET | /api/categories/{id} | Lấy danh mục theo ID |
| GET | /api/categories/search?keyword=... | Tìm kiếm danh mục |
| POST | /api/categories | Thêm danh mục |
| PUT | /api/categories/{id} | Cập nhật danh mục |
| DELETE | /api/categories/{id} | Xóa danh mục |

### 5.3. Customer API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | /api/customers | Lấy danh sách khách hàng |
| GET | /api/customers/{id} | Lấy khách hàng theo ID |
| GET | /api/customers/search?keyword=... | Tìm kiếm khách hàng |
| POST | /api/customers | Thêm khách hàng |
| PUT | /api/customers/{id} | Cập nhật khách hàng |
| DELETE | /api/customers/{id} | Xóa khách hàng |

## 6. BẢO MẬT VÀ PHÂN QUYỀN JWT

### 6.1. Tổng quan cơ chế JWT

Hệ thống sử dụng JSON Web Token (JWT) để xác thực người dùng khi truy cập các API được bảo vệ.

Sau khi đăng nhập thành công, Backend kiểm tra thông tin tài khoản và cấp JWT Token cho Client.

WinForms lưu Token trong phiên làm việc và gửi Token kèm theo các yêu cầu HTTP đến Backend thông qua HTTP Authorization Header với kiểu Bearer.

Backend kiểm tra tính hợp lệ của Token trước khi cho phép truy cập API.

### 6.2. Quy trình đăng nhập

1. Người dùng mở ứng dụng WinForms.
2. Hệ thống hiển thị FormLogin.
3. Người dùng nhập username và password.
4. FormLogin gửi thông tin đăng nhập đến POST /api/Auth/login.
5. AuthController kiểm tra thông tin tài khoản.
6. Nếu thông tin hợp lệ, API trả về JWT Token và thông tin vai trò.
7. WinForms lưu Token và thông tin phiên đăng nhập trong SessionManager.
8. Người dùng được chuyển đến giao diện quản lý tương ứng.

Nếu thông tin đăng nhập không hợp lệ, hệ thống thông báo lỗi và yêu cầu người dùng kiểm tra lại.

### 6.3. Các thành phần bảo mật

**AuthController**

- Tiếp nhận yêu cầu đăng nhập.
- Kiểm tra username và password.
- Tạo JWT Token khi đăng nhập thành công.
- Trả về Token cùng thông tin người dùng và vai trò.

**FormLogin**

- Cung cấp giao diện đăng nhập cho người dùng.
- Gửi thông tin đăng nhập đến Backend API.
- Nhận kết quả xác thực và JWT Token.
- Chuyển người dùng đến giao diện quản lý sau khi đăng nhập thành công.

**SessionManager**

- Lưu JWT Token trong phiên làm việc hiện tại.
- Lưu username và vai trò người dùng.
- Kiểm tra trạng thái đăng nhập thông qua Token.
- Cung cấp thông tin phiên đăng nhập cho các Form khác.
- Xóa thông tin phiên khi đăng xuất.

**JWT Authentication và Authorization**

- Cấu hình xác thực JWT Bearer trong Backend.
- Kiểm tra Token khi nhận yêu cầu truy cập API được bảo vệ.
- Phân quyền truy cập dựa trên vai trò người dùng.
- Từ chối các yêu cầu không đủ quyền truy cập.

### 6.4. Phân quyền người dùng

Hệ thống hiện sử dụng hai vai trò chính:

| Vai trò | Quyền hạn |
|---|---|
| Admin | Truy cập các chức năng quản trị được cấp quyền, bao gồm thêm, sửa, xóa và xem dữ liệu theo chính sách API. |
| Cashier | Truy cập các chức năng nghiệp vụ dành cho nhân viên thu ngân; không được thực hiện các thao tác chỉ dành cho Admin. |

Đối với chức năng quản lý khách hàng:

- Admin có quyền xem, thêm, cập nhật, tìm kiếm và xóa khách hàng.
- Cashier có quyền xem, thêm, cập nhật và tìm kiếm khách hàng.
- Cashier không được phép xóa khách hàng.

### 6.5. Mã trạng thái HTTP trong kiểm thử bảo mật

| HTTP Status | Ý nghĩa |
|---|---|
| 200 OK | Yêu cầu được xử lý thành công. |
| 201 Created | Tạo dữ liệu thành công. |
| 204 No Content | Cập nhật hoặc xóa thành công, không có nội dung trả về. |
| 400 Bad Request | Dữ liệu gửi lên không hợp lệ. |
| 401 Unauthorized | Chưa xác thực hoặc JWT Token không hợp lệ. |
| 403 Forbidden | Đã xác thực nhưng không đủ quyền truy cập. |
| 409 Conflict | Dữ liệu bị trùng lặp hoặc xung đột. |

## 7. CƠ CHẾ HOẠT ĐỘNG

Hệ thống sử dụng mô hình Client - Server:

1. Người dùng đăng nhập trên giao diện Windows Forms.
2. WinForms gửi thông tin đăng nhập đến Backend API.
3. Backend xác thực thông tin và trả về JWT Token nếu đăng nhập thành công.
4. SessionManager lưu thông tin phiên đăng nhập.
5. WinForms sử dụng HttpClient gửi yêu cầu HTTP kèm JWT Bearer Token.
6. Backend kiểm tra Token và quyền truy cập.
7. Controller tiếp nhận và xử lý nghiệp vụ.
8. Dữ liệu được trả về dưới định dạng JSON.
9. WinForms nhận dữ liệu và hiển thị lên DataGridView.

## 8. HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH

### 8.1. Yêu cầu môi trường

- Windows.
- Microsoft Visual Studio hỗ trợ phiên bản .NET được cấu hình trong Solution.
- .NET SDK tương ứng với TargetFramework của các project.

### 8.2. Các bước thực hiện

1. Clone repository từ GitHub về máy tính.
2. Mở file Mini-SuperMarket-lethanhdinh.sln bằng Visual Studio.
3. Restore NuGet Packages.
4. Build Solution để kiểm tra lỗi.
5. Cấu hình MiniSupermarket.API và MiniSupermarket.WinForms chạy đồng thời.
6. Nhấn F5 để khởi chạy chương trình.
7. Đăng nhập bằng tài khoản kiểm thử.
8. Truy cập Swagger UI để kiểm tra các API.

### 8.3. Địa chỉ API phát triển

- HTTPS: https://localhost:7256
- HTTP: http://localhost:5082
- Swagger UI: https://localhost:7256/swagger/index.html

Lưu ý: Cổng chạy thực tế phụ thuộc vào cấu hình trong Properties/launchSettings.json.

## 9. TÀI KHOẢN KIỂM THỬ

| Username | Password | Role |
|---|---|---|
| admin | 123456 | Admin |
| cashier | 123456 | Cashier |

Lưu ý: Đây là tài khoản mẫu phục vụ kiểm thử trong môi trường học tập, không sử dụng cho môi trường thực tế.

## 10. LƯU Ý VỀ DỮ LIỆU

Trong phiên bản thực hành hiện tại, dữ liệu được lưu tạm bằng In-Memory List ở phía Backend.

Do đó:

- Không yêu cầu cài đặt cơ sở dữ liệu để chạy phiên bản hiện tại.
- Dữ liệu được sử dụng phục vụ thực hành các thao tác CRUD và tìm kiếm.
- Dữ liệu có thể trở về trạng thái mẫu ban đầu khi khởi động lại API.
- JWT Token được sử dụng để xác thực và phân quyền, không phải là nơi lưu trữ dữ liệu nghiệp vụ.

## 11. KẾT LUẬN

Dự án MiniSupermarket giúp vận dụng kiến thức lập trình C#, xây dựng ASP.NET Core Web API, thiết kế giao diện Windows Forms và kết nối Client - Server thông qua HttpClient.

Thông qua đề tài, sinh viên thực hành được các thao tác CRUD, tìm kiếm dữ liệu, kiểm thử API bằng Swagger UI, trao đổi dữ liệu JSON giữa Backend và Frontend, đồng thời tìm hiểu và triển khai cơ chế xác thực JWT và phân quyền người dùng theo vai trò.

## 12. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Thanh Dinh
- MSSV: 2124110222
- Đề tài: Hệ thống quản lý siêu thị mini (MiniSupermarket)
- Công nghệ: ASP.NET Core Web API và Windows Forms
