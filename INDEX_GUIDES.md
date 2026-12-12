# 📚 INDEX - Danh Sách Hướng Dẫn Buổi 2

## 🎯 Bắt Đầu Từ Đây

### 1. **SWAGGER_QUICK_START.md** ⭐ QUAN TRỌNG
   - **Thời gian:** 5 phút
   - **Nội dung:** 3 bước nhanh để xem Swagger UI
   - **Dành cho:** Những ai muốn test API nhanh chóng
   - **Bắt đầu:** Chạy API (F5) → Đăng nhập → Gắn Token → Test

---

## 📖 Hướng Dẫn Chi Tiết

### 2. **SWAGGER_GUIDE.md** 📊
   - **Thời gian:** 20-30 phút
   - **Nội dung:** Hướng dẫn Swagger UI chi tiết từng bước
   - **Bao gồm:**
	 - Cách chạy API
	 - Cách lấy JWT Token
	 - Cách gắn Token vào Swagger
	 - Test từng endpoint
	 - Kiểm thử phân quyền (Admin vs Cashier)
	 - Khắc phục lỗi
   - **Dành cho:** Những ai muốn hiểu rõ cách thức hoạt động

### 3. **WINFORMS_GUIDE.md** 📱
   - **Thời gian:** 20-30 phút
   - **Nội dung:** Hướng dẫn sử dụng WinForms Client
   - **Bao gồm:**
	 - Cách chạy WinForms
	 - Đăng nhập (FormLogin)
	 - Menu chính (FormMainMenu)
	 - Quản lý nhóm hàng (Categories)
	 - Quản lý khách hàng (Customers)
	 - Phân quyền (Admin vs Cashier)
	 - Khắc phục lỗi
   - **Dành cho:** Những ai muốn test WinForms Client

### 4. **README_BUOI2.md** 📋
   - **Thời gian:** 10 phút (Scan nhanh)
   - **Nội dung:** Tóm tắt toàn bộ buổi 2
   - **Bao gồm:**
	 - Mô tả dự án
	 - Các tính năng hoàn thành
	 - Cấu trúc folder
	 - Các endpoint
	 - Tài khoản mẫu
   - **Dành cho:** Tham khảo nhanh, review toàn cảnh

---

## 🗺️ Lộ Trình Học Tập Đề Nghị

### Lộ trình nhanh (15 phút)
```
1. SWAGGER_QUICK_START.md (5 phút)
   ↓
2. Chạy API + Test Swagger (10 phút)
```

### Lộ trình chi tiết (1 giờ)
```
1. README_BUOI2.md (10 phút) - Hiểu tổng quan
   ↓
2. SWAGGER_GUIDE.md (25 phút) - Test API chi tiết
   ↓
3. Chạy API + Test từng endpoint (15 phút)
   ↓
4. WINFORMS_GUIDE.md (10 phút) - Scan nhanh
```

### Lộ trình toàn diện (2 giờ)
```
1. README_BUOI2.md (15 phút)
   ↓
2. SWAGGER_GUIDE.md (30 phút)
   ↓
3. Test Swagger (20 phút)
   ↓
4. WINFORMS_GUIDE.md (20 phút)
   ↓
5. Test WinForms (20 phút)
   ↓
6. Review & Q&A (15 phút)
```

---

## 🎓 Nội Dung Cần Nắm Vững

### Lý Thuyết
- [ ] JWT Authentication là gì
- [ ] Bearer Token hoạt động như thế nào
- [ ] Role-Based Access Control (RBAC)
- [ ] Data Annotations Validation
- [ ] Stateless Authentication

### Thực Hành
- [ ] Đăng nhập nhận Token trên Swagger
- [ ] Gắn Token vào Authorization header
- [ ] Test endpoint yêu cầu authorization
- [ ] Kiểm thử phân quyền (Admin vs Cashier)
- [ ] Xử lý lỗi (401, 403, 400)

### Integration
- [ ] WinForms gọi API với Bearer Token
- [ ] Lưu Token trong SessionManager
- [ ] Hiển thị Role của user
- [ ] Phân quyền trên UI (vô hiệu hóa nút Delete)

---

## ⚡ Quick Reference

### Các Lệnh Nhanh

| Lệnh | Mục đích |
|------|---------|
| F5 on MiniSupermarket.API | Chạy API |
| F5 on MiniSupermarket.WinForms | Chạy WinForms |
| https://localhost:7123/swagger | Mở Swagger UI |
| POST /api/auth/login | Lấy Token |
| Click "Authorize" | Gắn Token |

### Tài Khoản Mẫu

| Username | Password | Quyền |
|----------|----------|-------|
| admin | 123456 | Toàn quyền |
| cashier | 123456 | Chỉ read & create |

### Các Endpoint Chính

| Method | Endpoint | Yêu cầu |
|--------|----------|---------|
| POST | /api/auth/login | Không |
| GET | /api/categories | Token |
| DELETE | /api/categories/{id} | Token + Admin |

---

## 🆘 Khắc Phục Lỗi Thường Gặp

### Swagger không mở
→ Truy cập: `https://localhost:7123/swagger/index.html`

### Lỗi 401 Unauthorized
→ Đăng nhập lại, copy token mới

### Lỗi 403 Forbidden
→ Dùng admin hoặc không xóa (nếu là Cashier)

### WinForms không kết nối
→ Chạy API trước rồi chạy WinForms

---

## 📞 Liên Hệ / Thắc Mắc

Nếu có vấn đề:
1. Kiểm tra file hướng dẫn tương ứng
2. Xem phần "Khắc phục lỗi" cuối mỗi guide
3. Build lại (Clean Solution → Rebuild)
4. Khởi động lại Visual Studio

---

## ✅ Checklist Hoàn Thành

Sau khi hoàn thành buổi 2, bạn sẽ có thể:

- [ ] Giải thích JWT Authentication
- [ ] Lấy Token từ Swagger
- [ ] Gắn Token vào request
- [ ] Test API với authorization
- [ ] Kiểm thử phân quyền
- [ ] Chạy WinForms client
- [ ] Đăng nhập từ WinForms
- [ ] Gọi API từ WinForms với Token
- [ ] Phân quyền trên giao diện
- [ ] Xử lý lỗi authorization

---

## 🎁 Bonus

### Tài Liệu Thêm
- Microsoft Learn: JWT Authentication in ASP.NET Core
- Swagger Documentation: https://swagger.io/
- Bearer Token Format: RFC 6750

### Thử Thách Thêm (Optional)
1. Thay đổi port API (cập nhật WinForms URL)
2. Thay đổi token lifetime (xem AuthController)
3. Thêm tài khoản mới (xem AuthController Login logic)
4. Thêm role mới (xem Controllers [Authorize(Roles=...)])

---

**Chúc bạn học tập hiệu quả! 🚀**
