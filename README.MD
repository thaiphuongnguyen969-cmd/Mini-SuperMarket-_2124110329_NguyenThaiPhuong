# Hệ thống quản lý siêu thị mini

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Nội dung:** Buổi 1 - RESTful CRUD; Buổi 2 - JWT Authentication, phân quyền và validation

## Kiến trúc

Solution gồm hai project .NET 8:

- **MiniSupermarket.API:** ASP.NET Core Web API với dữ liệu mẫu In-Memory, CRUD nhóm hàng/khách hàng, xác thực JWT và phân quyền theo role.
- **MiniSupermarket.WinForms:** Windows Forms client gọi API bằng `HttpClient`; đăng nhập, lưu token phiên làm việc và gửi Bearer token cho các request nghiệp vụ.

## Chức năng Buổi 2

- `AuthController` cung cấp `POST /api/auth/login` và JWT có claim tên, role, thời hạn 2 giờ.
- Demo credentials: `admin / 123456` (Admin) và `cashier / 123456` (Cashier). Đây là tài khoản minh họa cho bài thực hành, không dùng trong môi trường thực tế.
- `CategoriesController` yêu cầu đăng nhập; `GET /api/categories/admin-dashboard` chỉ dành cho Admin; `GET /api/categories/staff-pos` dành cho Admin và Cashier; xóa nhóm hàng chỉ dành cho Admin.
- `CustomersController` cho phép Admin/Cashier xem, tìm kiếm, thêm và sửa khách hàng; chỉ Admin được xóa.
- `Customer` áp dụng Data Annotations cho tên, số điện thoại, địa chỉ và điểm tích lũy. Với `[ApiController]`, dữ liệu không hợp lệ trả về `400 Bad Request`.
- Swagger có nút **Authorize** để dán token. Không có token trả `401`; token hợp lệ nhưng thiếu quyền trả `403`.
- WinForms khởi động bằng `FormLogin`, sau đăng nhập hiển thị menu nhóm hàng/khách hàng. Cashier không thể xóa khách hàng trên giao diện; API vẫn kiểm tra quyền độc lập.

## Thiết lập và chạy

1. Cài .NET 8 SDK và restore solution.
2. Tạo JWT signing key cục bộ (tối thiểu 32 byte). Không lưu khóa trong source control:

   ```powershell
   dotnet user-secrets set "JwtSettings:Secret" "<chuỗi-ngẫu-nhiên-tối-thiểu-32-byte>" --project .\MiniSupermarket.API\MiniSupermarket.API.csproj
   ```

   Có thể dùng biến môi trường `JwtSettings__Secret` thay cho User Secrets. API dừng khi khóa chưa được cấu hình hoặc ngắn hơn 32 byte.
3. Chạy `MiniSupermarket.API` với profile HTTPS (`https://localhost:7123`) và chấp nhận/chứng thực ASP.NET Core development certificate nếu được yêu cầu.
4. Chạy `MiniSupermarket.WinForms` (hoặc chọn cả hai project làm Multiple startup projects trong Visual Studio). Đăng nhập bằng một trong hai tài khoản demo ở trên.
5. Mở `/swagger`, gọi `POST /api/auth/login`, sao chép token, nhấn **Authorize** và nhập token. Swagger tự thêm tiền tố `Bearer`.

## Kiểm thử phân quyền

| Tác vụ | Chưa đăng nhập | Cashier | Admin |
| --- | --- | --- | --- |
| `GET /api/categories` | 401 | 200 | 200 |
| `GET /api/categories/staff-pos` | 401 | 200 | 200 |
| `GET /api/categories/admin-dashboard` | 401 | 403 | 200 |
| `GET/POST/PUT /api/customers` | 401 | Được phép | Được phép |
| `DELETE /api/customers/{id}` | 401 | 403 | Được phép |
| Customer sai Data Annotations | 400 | 400 | 400 |

## Cấu trúc chính

- `MiniSupermarket.API/Controllers/AuthController.cs`: xác thực tài khoản demo và phát hành token.
- `MiniSupermarket.API/Controllers/CategoriesController.cs`, `CustomersController.cs`: API nghiệp vụ và authorization.
- `MiniSupermarket.API/Models/Customer.cs`: ràng buộc Data Annotations.
- `MiniSupermarket.API/Program.cs`: cấu hình JWT Bearer, authorization và Swagger.
- `MiniSupermarket.WinForms/FormLogin.cs`, `FormMainMenu.cs`: đăng nhập và chọn phân hệ.
- `MiniSupermarket.WinForms/SessionManager.cs`: quản lý token/role và API client gắn Bearer token.
- `MiniSupermarket.WinForms/FormCategoryManagement.cs`, `FormCustomerManagement.cs`: giao diện CRUD.

> Dữ liệu hiện vẫn lưu In-Memory và mất khi API khởi động lại. Không dùng tài khoản demo hoặc khóa phát triển cho hệ thống thật.
Nguyễn Thái Pnương-2124110329
