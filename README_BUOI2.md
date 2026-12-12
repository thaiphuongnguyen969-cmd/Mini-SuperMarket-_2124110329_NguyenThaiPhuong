# 🏪 MiniSupermarket - Hệ Thống Quản Lý Siêu Thị Mini

## 📋 Mô tả Dự Án
Dự án xây dựng hệ thống quản lý siêu thị mini sử dụng:
- **Backend:** ASP.NET Core Web API (.NET 8.0)
- **Frontend:** Windows Forms (.NET 8.0 Windows)
- **Bảo mật:** JWT (JSON Web Token) Authentication + Role-Based Authorization

---

## 🎯 Buổi 2: Bảo Mật & Phân Quyền JWT

### ✅ Nội dung đã hoàn thành:

#### 1. Backend - JWT Authentication
- ✅ Cài đặt NuGet packages: `System.IdentityModel.Tokens.Jwt` + `Microsoft.AspNetCore.Authentication.JwtBearer`
- ✅ Tạo `AuthController` với endpoint `/api/auth/login`
- ✅ Cấu hình JWT middleware trong `Program.cs`
- ✅ Thêm JWT Secret vào `appsettings.json`
- ✅ Tạo `AuthorizationOperationFilter` cho Swagger UI hỗ trợ JWT

#### 2. API Protection & Role-Based Access
- ✅ Áp dụng `[Authorize]` trên `CategoriesController`
- ✅ Áp dụng `[Authorize(Roles="Admin,Cashier")]` trên `CustomersController`
- ✅ Áp dụng `[Authorize(Roles="Admin")]` trên endpoint DELETE
- ✅ Tạo DTO classes với Data Annotations validation

#### 3. Frontend - Windows Forms Client
- ✅ Tạo `FormLogin` - Giao diện đăng nhập
- ✅ Tạo `SessionManager` - Quản lý JWT Token + User Role
- ✅ Tạo `ApiClientService` - HTTP Client tự động gắn Bearer Token
- ✅ Tạo `FormMainMenu` - Menu chính sau đăng nhập
- ✅ Tích hợp CRUD operations trên `FormCategoryManagement`
- ✅ Tích hợp CRUD operations trên `FormCustomerManagement`

---

## 🚀 Hướng Dẫn Nhanh

### 1. Chạy Backend (API)
```bash
# Mở Visual Studio
# → Nhấn chuột phải MiniSupermarket.API → Set as Startup Project
# → Nhấn F5

# API sẽ chạy tại: https://localhost:7123
# Swagger UI: https://localhost:7123/swagger/index.html
```

### 2. Test Swagger UI
1. **Đăng nhập lấy Token:**
   ```
   POST /api/auth/login
   {
	 "username": "admin",
	 "password": "123456"
   }
   ```

2. **Gắn Token vào Swagger:**
   - Nhấn nút "Authorize" (🔐) ở góc trên phải
   - Dán: `Bearer <token>`

3. **Test Endpoints:**
   - GET /api/categories - Lấy danh sách
   - DELETE /api/categories/{id} - Xóa (Admin only)
   - v.v...

### 3. Chạy WinForms Client
```bash
# Nhấn chuột phải MiniSupermarket.WinForms → Set as Startup Project
# Nhấn F5
# FormLogin sẽ hiện ra
# Đăng nhập: admin/123456 hoặc cashier/123456
```

---

## 📚 Tài Liệu Hướng Dẫn

| File | Mô tả |
|------|-------|
| **SWAGGER_QUICK_START.md** | 🚀 Hướng dẫn nhanh 3 bước xem Swagger |
| **SWAGGER_GUIDE.md** | 📖 Hướng dẫn chi tiết Swagger UI + Test API |
| **WINFORMS_GUIDE.md** | 📱 Hướng dẫn sử dụng WinForms Client |

---

## 🔐 Tài Khoản Mẫu

| Username | Password | Role    | Quyền Xóa |
|----------|----------|---------|-----------|
| admin    | 123456   | Admin   | ✅ Có    |
| cashier  | 123456   | Cashier | ❌ Không |

---

## 🌐 Các Endpoint Chính

### Authentication (Không cần Token)
```
POST /api/auth/login
  Input: { "username": "admin", "password": "123456" }
  Output: { "success": true, "token": "...", "role": "Admin" }
```

### Categories (Cần Token)
```
GET    /api/categories              Lấy danh sách
POST   /api/categories              Thêm mới
PUT    /api/categories/{id}         Sửa
DELETE /api/categories/{id}         Xóa (Admin only)
```

### Customers (Cần Token)
```
GET    /api/customers               Lấy danh sách
POST   /api/customers               Thêm mới
PUT    /api/customers/{id}          Sửa
DELETE /api/customers/{id}          Xóa (Admin only)
```

---

## 🏗️ Cấu Trúc Dự Án

```
Mini-SuperMarket-NguyenThaiPhuong-main/
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs           ✅ Cấp phát JWT Token
│   │   ├── CategoriesController.cs     ✅ [Authorize]
│   │   └── CustomersController.cs      ✅ [Authorize(Roles="...")]
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── CategoryDto.cs              ✅ Data Annotations
│   │   ├── Customer.cs
│   │   ├── CustomerDto.cs              ✅ Data Annotations
│   │   └── LoginRequestDto.cs
│   ├── AuthorizationOperationFilter.cs ✅ Swagger JWT support
│   ├── Program.cs                      ✅ JWT middleware
│   ├── appsettings.json                ✅ JWT Secret
│   └── MiniSupermarket.API.csproj      ✅ Packages updated
│
├── MiniSupermarket.WinForms/
│   ├── FormLogin.cs                    ✅ Giao diện đăng nhập
│   ├── FormMainMenu.cs                 ✅ Menu chính
│   ├── FormCategoryManagement.cs       ✅ Gọi API + Token
│   ├── FormCustomerManagement.cs       ✅ Gọi API + Token
│   ├── SessionManager.cs               ✅ Quản lý Token
│   ├── ApiClientService.cs             ✅ HTTP Client
│   └── MiniSupermarket.WinForms.csproj
│
└── Hướng Dẫn/
	├── SWAGGER_QUICK_START.md          📖 Quick guide
	├── SWAGGER_GUIDE.md                📖 Chi tiết
	└── WINFORMS_GUIDE.md               📖 Chi tiết
```

---

## ⚙️ Cấu Hình

### appsettings.json
```json
{
  "JwtSettings": {
	"Secret": "SupermarketSecretKeyDoAnMonHoc2026SecureString!!"
  }
}
```

### Program.cs - JWT Configuration
```csharp
builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
			ValidateIssuer = false,
			ValidateAudience = false,
			ValidateLifetime = true,
			ClockSkew = TimeSpan.FromMinutes(1)
		};
	});
```

---

## 🧪 Build & Test

### Build Projects
```bash
# Backend
dotnet build MiniSupermarket.API/MiniSupermarket.API.csproj

# Frontend
dotnet build MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

### Run Tests (Swagger)
1. Chạy API: `F5` trên MiniSupermarket.API
2. Truy cập: `https://localhost:7123/swagger`
3. Test các endpoint theo hướng dẫn

---

## 📝 Ghi Chú Quan Trọng

1. **Token Lifetime:** 2 giờ
2. **Port API:** 7123 (cấu hình trong launchSettings.json)
3. **Data Storage:** In-memory (RAM) - sẽ mất khi tắt ứng dụng
4. **Validation:** Data Annotations trên DTO classes
5. **Role-based Access:** Admin có toàn quyền, Cashier chỉ read & create

---

## 🐛 Khắc Phục Lỗi

### Lỗi 401 Unauthorized
- **Nguyên nhân:** Token hết hạn hoặc không gắn
- **Giải pháp:** Đăng nhập lại

### Lỗi 403 Forbidden
- **Nguyên nhân:** Quyền không đủ (Cashier cố xóa)
- **Giải pháp:** Sử dụng admin hoặc không xóa

### Lỗi kết nối từ WinForms
- **Nguyên nhân:** API chưa chạy
- **Giải pháp:** Chạy API trước rồi chạy WinForms

---

## 📦 NuGet Packages

| Package | Version | Mục đích |
|---------|---------|---------|
| System.IdentityModel.Tokens.Jwt | 8.3.3 | JWT token handling |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.22 | JWT middleware |
| Swashbuckle.AspNetCore | 6.6.2 | Swagger UI |

---

## 👨‍💻 Thông Tin

- **Giảng viên:** 
- **Học viên:** Nguyễn Thái Phương
- **Lớp:** Lập trình Ứng dụng .NET Core
- **Buổi:** 2 (Bảo Mật & Phân Quyền JWT)

---

## ✨ Trạng Thái

✅ **HOÀN THÀNH BUỔI 2**

Tất cả các yêu cầu của buổi 2 đã được thực hiện:
- Backend API có bảo mật JWT
- Controllers được bảo vệ bằng [Authorize]
- Role-based access control được áp dụng
- WinForms client tích hợp đầy đủ
- Swagger UI hoạt động với JWT

---

**Chúc bạn học tập tốt! 🎓**
