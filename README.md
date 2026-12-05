# MINISUPERMARKET - HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI

## 1. GIỚI THIỆU ĐỀ TÀI

MiniSupermarket là ứng dụng quản lý siêu thị mini được xây dựng bằng ngôn ngữ C# trên nền tảng .NET.

Hệ thống được thiết kế theo mô hình Client - Server, bao gồm Backend Web API và ứng dụng Windows Forms Client. Hai project giao tiếp với nhau thông qua HttpClient để trao đổi dữ liệu JSON.

## 2. CÔNG NGHỆ SỬ DỤNG

- Ngôn ngữ lập trình: C#
- Framework: .NET 9
- Backend: ASP.NET Core Web API
- Frontend: Windows Forms
- Giao tiếp API: HttpClient
- Xử lý dữ liệu JSON: System.Net.Http.Json
- Kiểm thử API: Swagger UI
- IDE: Microsoft Visual Studio

## 3. CẤU TRÚC SOLUTION

Solution gồm 2 project chính:

### 3.1. MiniSupermarket.API

Đây là project Backend, chịu trách nhiệm xử lý nghiệp vụ và cung cấp các API cho ứng dụng WinForms.

Các thành phần chính:

- Controllers:
  - CategoriesController.cs: Quản lý danh mục nhóm hàng.
  - CustomersController.cs: Quản lý khách hàng.
  - WeatherForecastController.cs: Controller mẫu.
- Models:
  - Category.cs: Mô hình dữ liệu danh mục.
  - Customer.cs: Mô hình dữ liệu khách hàng.
- Program.cs: Cấu hình và khởi chạy Web API.
- Properties: Chứa cấu hình khởi chạy ứng dụng.

### 3.2. MiniSupermarket.WinForms

Đây là project Frontend, cung cấp giao diện để người dùng thực hiện các thao tác quản lý.

Các thành phần chính:

- FormCategoryManagement.cs: Giao diện quản lý danh mục.
- FormCustomerManagement.cs: Giao diện quản lý khách hàng.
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

## 5. CÁC API ĐƯỢC XÂY DỰNG

### 5.1. Category API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | /api/categories | Lấy danh sách danh mục |
| GET | /api/categories/{id} | Lấy danh mục theo ID |
| GET | /api/categories/search?keyword=... | Tìm kiếm danh mục |
| POST | /api/categories | Thêm danh mục |
| PUT | /api/categories/{id} | Cập nhật danh mục |
| DELETE | /api/categories/{id} | Xóa danh mục |

### 5.2. Customer API

| Phương thức | Endpoint | Chức năng |
|---|---|---|
| GET | /api/customers | Lấy danh sách khách hàng |
| GET | /api/customers/{id} | Lấy khách hàng theo ID |
| GET | /api/customers/search?keyword=... | Tìm kiếm khách hàng |
| POST | /api/customers | Thêm khách hàng |
| PUT | /api/customers/{id} | Cập nhật khách hàng |
| DELETE | /api/customers/{id} | Xóa khách hàng |

## 6. CƠ CHẾ HOẠT ĐỘNG

Hệ thống sử dụng mô hình Client - Server:

1. Người dùng thao tác trên giao diện Windows Forms.
2. WinForms sử dụng HttpClient gửi yêu cầu HTTP đến Backend API.
3. Backend tiếp nhận và xử lý yêu cầu thông qua các Controller.
4. Dữ liệu được trả về dưới định dạng JSON.
5. WinForms nhận dữ liệu và hiển thị lên DataGridView.

## 7. HƯỚNG DẪN CÀI ĐẶT VÀ CHẠY CHƯƠNG TRÌNH

### Yêu cầu môi trường

- Windows.
- Visual Studio hỗ trợ .NET 9.
- .NET 9 SDK.

### Các bước thực hiện

1. Clone repository từ GitHub về máy tính.
2. Mở file Mini-SuperMarket-lethanhdinh.sln bằng Visual Studio.
3. Restore NuGet Packages.
4. Build Solution để kiểm tra lỗi.
5. Cấu hình MiniSupermarket.API và MiniSupermarket.WinForms chạy đồng thời.
6. Nhấn F5 để khởi chạy chương trình.
7. Truy cập Swagger UI để kiểm tra các API.

### Địa chỉ API phát triển

- HTTPS: https://localhost:7256
- HTTP: http://localhost:5082
- Swagger UI: https://localhost:7256/swagger/index.html

Lưu ý: Cổng chạy thực tế phụ thuộc vào cấu hình trong Properties/launchSettings.json.

## 8. LƯU Ý VỀ DỮ LIỆU

Trong phiên bản thực hành hiện tại, dữ liệu được lưu tạm bằng In-Memory List ở phía Backend.

Do đó:
- Không yêu cầu cài đặt cơ sở dữ liệu để chạy phiên bản hiện tại.
- Dữ liệu được sử dụng phục vụ thực hành các thao tác CRUD và tìm kiếm.
- Dữ liệu có thể trở về trạng thái mẫu ban đầu khi khởi động lại API.

## 9. KẾT LUẬN

Dự án MiniSupermarket giúp vận dụng kiến thức lập trình C#, xây dựng ASP.NET Core Web API, thiết kế giao diện Windows Forms và kết nối Client - Server thông qua HttpClient.

Thông qua đề tài, sinh viên thực hành được các thao tác CRUD, tìm kiếm dữ liệu, kiểm thử API bằng Swagger UI và trao đổi dữ liệu JSON giữa Backend và Frontend.

## 10. THÔNG TIN SINH VIÊN

- Họ và tên: Lê Thanh Dinh
- MSSV:2124110222
- Đề tài: Hệ thống quản lý siêu thị mini (MiniSupermarket)
- Công nghệ: ASP.NET Core Web API và Windows Forms bổ sung file reame.md
