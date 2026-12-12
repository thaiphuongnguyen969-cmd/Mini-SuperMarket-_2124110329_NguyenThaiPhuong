# 🌐 QUICK START - SWAGGER UI

## ⚡ 3 BƯỚC NHANH

### 1️⃣ Chạy API
```
F5 trên MiniSupermarket.API
→ https://localhost:7123/swagger/index.html sẽ tự mở
```

### 2️⃣ Lấy Token
```
POST /api/auth/login → Try it out

Nhập:
{
  "username": "admin",
  "password": "123456"
}

Execute → Copy token từ response
```

### 3️⃣ Gắn Token & Test
```
Nút "Authorize" (🔐) ở góc trên phải
Dán: Bearer <token>
→ Bây giờ có thể test tất cả endpoint!
```

---

## 📸 HÌNH ẢNH TỪNG BƯỚC

### Bước 1: Chạy API
```
Visual Studio Solution Explorer
→ Chuột phải MiniSupermarket.API
→ Set as Startup Project
→ F5
```

### Bước 2: Swagger UI sẽ hiển thị như sau
```
MiniSupermarket.API v1

📍 https://localhost:7123/api/

ENDPOINTS:
├── POST   /api/auth/login          🔓 Public
├── GET    /api/categories          🔒 Authorize
├── POST   /api/categories          🔒 Authorize
├── PUT    /api/categories/{id}     🔒 Authorize
├── DELETE /api/categories/{id}     🔒 Admin only
├── GET    /api/customers           🔒 Authorize
├── POST   /api/customers           🔒 Authorize
├── PUT    /api/customers/{id}      🔒 Authorize
└── DELETE /api/customers/{id}      🔒 Admin only
```

### Bước 3: Đăng nhập
```
1. Tìm: POST /api/auth/login

2. Click: "Try it out"
   ┌─────────────────────────────┐
   │ { "username": "admin",      │
   │   "password": "123456" }    │
   └─────────────────────────────┘

3. Click: "Execute"

4. Response:
   {
	 "success": true,
	 "token": "eyJhbGciOiJIUzI1NiIs...",  ← COPY CÁI NÀY
	 "role": "Admin"
   }
```

### Bước 4: Gắn Token
```
1. Góc phải: Nút "Authorize" (🔐)

2. Click vào nó

3. Dialog hiện ra, dán:
   Bearer eyJhbGciOiJIUzI1NiIs...

   ⚠️ Phải có "Bearer " ở đầu!

4. Click "Authorize"

5. Click "Close"
```

### Bước 5: Test Endpoint
```
✅ Giờ có thể test:

GET /api/categories → "Try it out" → "Execute"
↓
Sẽ hiển thị danh sách 5 nhóm hàng

[
  {
	"categoryId": 1,
	"categoryName": "Bánh kẹo & Đồ ăn vặt",
	"description": "Snack, bánh quy, kẹo dẻo"
  },
  ...
]
```

---

## 🔄 QUICK TEST SCENARIOS

### Scenario 1: Test Phân quyền Cashier
```
1. Đăng nhập: cashier / 123456
2. Copy token
3. Update "Authorize" với token mới
4. DELETE /api/categories/1
5. Kết quả: 403 Forbidden ❌ (Cashier không được xóa)
```

### Scenario 2: Test Phân quyền Admin
```
1. Đăng nhập: admin / 123456
2. Copy token
3. Update "Authorize" với token mới
4. DELETE /api/categories/1
5. Kết quả: 204 No Content ✅ (Xóa thành công)
```

### Scenario 3: Test Không có Token
```
1. Logout (Xóa token trong "Authorize")
2. GET /api/categories
3. Kết quả: 401 Unauthorized ❌
```

---

## 📋 CHEAT SHEET - Các Endpoint Chính

### Authentication (Không cần Token)
```
POST /api/auth/login
  Input: { "username": "admin", "password": "123456" }
  Output: { "success": true, "token": "...", "role": "Admin" }
```

### Categories (Cần Token)
```
GET    /api/categories              → Lấy danh sách
GET    /api/categories/{id}         → Lấy chi tiết
POST   /api/categories              → Thêm mới
PUT    /api/categories/{id}         → Sửa
DELETE /api/categories/{id}         → Xóa (Admin only)
```

### Customers (Cần Token)
```
GET    /api/customers               → Lấy danh sách
GET    /api/customers/{id}          → Lấy chi tiết
POST   /api/customers               → Thêm mới
PUT    /api/customers/{id}          → Sửa
DELETE /api/customers/{id}          → Xóa (Admin only)
```

---

## 🎁 SAMPLE DATA

### Test Login
```json
Admin:
{
  "username": "admin",
  "password": "123456"
}

Cashier:
{
  "username": "cashier",
  "password": "123456"
}
```

### Test POST /api/categories
```json
{
  "categoryName": "Mỹ phẩm & Chăm sóc",
  "description": "Dầu gội, xà phòng, kem chống nắng"
}
```

### Test POST /api/customers
```json
{
  "customerName": "Nguyễn Thanh Long",
  "phoneNumber": "0912345678",
  "address": "Quận 7, TP. HCM",
  "rewardPoints": 100,
  "membershipRank": "Vàng"
}
```

---

## ✅ CHECKLIST HOÀN THÀNH

- [ ] API chạy trên port 7123
- [ ] Swagger UI mở được
- [ ] Đăng nhập với admin lấy được token
- [ ] Gắn token vào "Authorize"
- [ ] GET /api/categories trả về danh sách
- [ ] GET /api/customers trả về danh sách
- [ ] POST /api/categories thêm được mới
- [ ] DELETE /api/categories xóa được (Admin)
- [ ] DELETE /api/categories không xóa được (Cashier)

---

**Mọi thắc mắc, xem chi tiết: SWAGGER_GUIDE.md** 📖
