# 📖 HƯỚNG DẪN SỬ DỤNG SWAGGER UI - MiniSupermarket.API

## 🚀 BƯỚC 1: KHỞI ĐỘNG API

### Cách 1: Từ Visual Studio
1. Mở project **MiniSupermarket.API** trong Visual Studio
2. Nhấn chuột phải vào project trong Solution Explorer
3. Chọn **"Set as Startup Project"**
4. Nhấn **F5** (hoặc Ctrl+F5) để chạy dự án
5. Swagger UI sẽ tự mở tại: **https://localhost:7123/swagger/index.html**

### Cách 2: Từ Command Line
```bash
cd C:\Mini-SuperMarket-NguyenThaiPhuong-main\MiniSupermarket.API
dotnet run
```

---

## 🔐 BƯỚC 2: TEST ĐĂNG NHẬP & LẤY TOKEN

### Endpoint: POST /api/auth/login

1. Tìm endpoint **POST /api/auth/login** trong Swagger
2. Nhấn nút **"Try it out"**
3. Chọn một tài khoản mẫu để đăng nhập:

#### Tài khoản Admin:
```json
{
  "username": "admin",
  "password": "123456"
}
```

#### Tài khoản Cashier:
```json
{
  "username": "cashier",
  "password": "123456"
}
```

4. Nhấn nút **"Execute"**
5. Bạn sẽ nhận được response:

```json
{
  "success": true,
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4iLCJodHRwOi8vc2NoZW1hcy5taWNyb3NvZnQuY29tL3dzLzIwMDgvMDYvaWRlbnRpdHkvY2xhaW1zL3JvbGUiOiJBZG1pbiIsImV4cCI6MTczMzMwODMyNiwiaXNzIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzEyMyIsImF1ZCI6Imh0dHBzOi8vbG9jYWxob3N0OjcxMjMifQ.abc123...",
  "role": "Admin"
}
```

6. **📋 COPY chuỗi token dài** (phần `"token": "..."`)

---

## 🔑 BƯỚC 3: GẮN TOKEN VÀO SWAGGER UI

1. Nhìn vào **góc trên cùng bên PHẢI** của trang Swagger
2. Bạn sẽ thấy nút **"Authorize"** (hình ổ khóa 🔐)
3. Nhấn vào nút **"Authorize"**
4. Một dialog sẽ hiện ra, dán token theo format:

```
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiYWRtaW4i...
```

⚠️ **Lưu ý:** Phải có chữ **`Bearer `** (khoảng trắng) ở đầu!

5. Nhấn nút **"Authorize"**
6. Nhấn **"Close"**
7. Giờ token đã được gắn vào tất cả các request

---

## ✅ BƯỚC 4: TEST CÁC ENDPOINT

### 🟢 GET /api/categories - Lấy danh sách nhóm hàng

1. Tìm endpoint **GET /api/categories**
2. Nhấn **"Try it out"**
3. Nhấn **"Execute"**
4. Kết quả sẽ trả về danh sách 5 nhóm hàng mẫu

**Response Example:**
```json
[
  {
	"categoryId": 1,
	"categoryName": "Bánh kẹo & Đồ ăn vặt",
	"description": "Snack, bánh quy, kẹo dẻo"
  },
  {
	"categoryId": 2,
	"categoryName": "Nước giải khát & Trà",
	"description": "Nước ngọt, nước khoáng, trà"
  }
]
```

---

### 🟢 GET /api/customers - Lấy danh sách khách hàng

1. Tìm endpoint **GET /api/customers**
2. Nhấn **"Try it out"**
3. Nhấn **"Execute"**
4. Kết quả sẽ trả về danh sách 5 khách hàng mẫu

---

### 🟡 POST /api/categories - Thêm nhóm hàng mới

1. Tìm endpoint **POST /api/categories**
2. Nhấn **"Try it out"**
3. Nhập dữ liệu:

```json
{
  "categoryName": "Mỹ phẩm & Chăm sóc",
  "description": "Dầu gội, xà phòng, kem chống nắng"
}
```

4. Nhấn **"Execute"**
5. Nếu thành công, sẽ nhận mã 201 Created với ID mới sinh ra

---

### 🟡 POST /api/customers - Thêm khách hàng mới

1. Tìm endpoint **POST /api/customers**
2. Nhấn **"Try it out"**
3. Nhập dữ liệu:

```json
{
  "customerName": "Nguyễn Thanh Long",
  "phoneNumber": "0912345678",
  "address": "Quận 7, TP. HCM",
  "rewardPoints": 100,
  "membershipRank": "Vàng"
}
```

4. Nhấn **"Execute"**

---

### 🔴 DELETE /api/categories/{id} - Xóa nhóm hàng

1. Tìm endpoint **DELETE /api/categories/{id}**
2. Nhấn **"Try it out"**
3. Nhập ID (ví dụ: `5`)
4. Nhấn **"Execute"**
5. ⚠️ **Lưu ý:** Chỉ tài khoản **Admin** mới được xóa!
   - Nếu dùng Cashier, sẽ nhận lỗi: `403 Forbidden`

---

## 🧪 BƯỚC 5: KIỂM THỬ PHÂN QUYỀN (ROLE-BASED ACCESS)

### Kịch bản 1: Cashier cố gắng xóa (Sẽ bị chặn)

1. Đăng nhập với **cashier / 123456**
2. Copy token của Cashier
3. Cập nhật token trong **"Authorize"** của Swagger
4. Thử DELETE /api/categories/1
5. **Kết quả:** Nhận lỗi `403 Forbidden` ✅

### Kịch bản 2: Admin xóa (Thành công)

1. Đăng nhập lại với **admin / 123456**
2. Copy token của Admin
3. Cập nhật token trong **"Authorize"**
4. Thử DELETE /api/categories/1
5. **Kết quả:** Nhận `204 No Content` (xóa thành công) ✅

---

## 🚫 BƯỚC 6: TEST TRƯỜNG HỢP KHÔNG CÓ TOKEN

### Cách loại bỏ token (Logout):

1. Nhấn nút **"Authorize"** (🔐)
2. Nhấn nút **"Logout"** (hoặc xóa token)
3. Nhấn **"Close"**
4. Giờ hãy thử GET /api/categories mà không có token
5. **Kết quả:** Nhận lỗi `401 Unauthorized` ✅

---

## 📝 TÓML TẮT CÁC TÀI KHOẢN

| Username | Password | Role    | Quyền                    |
|----------|----------|---------|--------------------------|
| admin    | 123456   | Admin   | Toàn quyền CRUD          |
| cashier  | 123456   | Cashier | Chỉ Read & Create        |

---

## 🎯 CÁC ENDPOINT ĐẦY ĐỦ

### 🔐 Có yêu cầu JWT Token:

| Method | Endpoint                      | Yêu cầu Role | Chức năng                |
|--------|-------------------------------|-------------|--------------------------|
| GET    | /api/categories               | Bất kỳ      | Lấy danh sách            |
| GET    | /api/categories/{id}          | Bất kỳ      | Lấy chi tiết             |
| POST   | /api/categories               | Bất kỳ      | Thêm mới                 |
| PUT    | /api/categories/{id}          | Bất kỳ      | Cập nhật                 |
| DELETE | /api/categories/{id}          | Admin only  | Xóa                      |
| GET    | /api/customers                | Bất kỳ      | Lấy danh sách            |
| GET    | /api/customers/{id}           | Bất kỳ      | Lấy chi tiết             |
| POST   | /api/customers                | Bất kỳ      | Thêm mới                 |
| PUT    | /api/customers/{id}           | Bất kỳ      | Cập nhật                 |
| DELETE | /api/customers/{id}           | Admin only  | Xóa                      |

### 🔓 Không yêu cầu Token:

| Method | Endpoint           | Chức năng     |
|--------|--------------------|---------------|
| POST   | /api/auth/login    | Đăng nhập lấy token |

---

## ⚠️ KHẮC PHỤC SỰ CỐ

### Lỗi: 401 Unauthorized
**Nguyên nhân:** Token hết hạn hoặc không gắn token  
**Giải pháp:** Đăng nhập lại và cập nhật token mới

### Lỗi: 403 Forbidden
**Nguyên nhân:** Tài khoản không đủ quyền  
**Giải pháp:** Sử dụng tài khoản Admin hoặc yêu cầu quyền cao hơn

### Lỗi: 400 Bad Request
**Nguyên nhân:** Dữ liệu nhập không hợp lệ  
**Giải pháp:** Kiểm tra lại format JSON và các validation rules

### Swagger không tự mở
**Giải pháp:** Truy cập thủ công: `https://localhost:7123/swagger/index.html`

---

## 💡 MẸOBỔ SUNG

- 📝 Các validation rules được định nghĩa trong **CategoryDto.cs** và **CustomerDto.cs**
- 🔑 JWT Token hết hạn sau **2 giờ** (xem cấu hình trong AuthController)
- 💾 Dữ liệu được lưu trữ **trong RAM**, sẽ mất khi tắt ứng dụng
- 🌐 Để từ WinForms gọi API, hãy chạy API trước, rồi chạy WinForms
- 🔗 Port API mặc định: **7123** (xem trong launchSettings.json nếu muốn thay đổi)

---

**Chúc bạn test thành công! 🎉**
