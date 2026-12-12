# 📤 HƯỚNG DẪN ĐẨY CODE BUỔI 2 LÊN GITHUB - VISUAL STUDIO

## ⭐ CÁCH NHANH NHẤT (5 phút)

### Bước 1: Mở Git Changes Panel
```
Menu → View → Git Changes
hoặc: Ctrl+G
```

**Bạn sẽ thấy:**
```
GIT CHANGES

[Changes]
Modified:
  ✓ MiniSupermarket.API/Program.cs
  ✓ MiniSupermarket.API/appsettings.json
  ✓ MiniSupermarket.API/MiniSupermarket.API.csproj
  ✓ ... (tất cả file thay đổi)

[Branch]
  Current: main
```

---

### Bước 2: Viết Commit Message

Trong ô **"Commit Message"**, nhập:
```
Buổi 2: JWT Authentication & Authorization
```

---

### Bước 3: (Tùy chọn) Thêm Mô Tả Chi Tiết

Click vào dòng "..." hoặc tìm nút mở rộng, thêm mô tả:

```
Implement Buổi 2 - Bảo Mật & Phân Quyền JWT

Backend (MiniSupermarket.API):
- Add JWT Authentication with AuthController
- Implement Bearer Token generation
- Add [Authorize] attributes on API endpoints
- Implement Role-Based Access Control (RBAC)
  - Admin: Full CRUD permissions
  - Cashier: Read & Create only
- Add Data Annotations validation on DTOs
- Create CategoryDto & CustomerDto
- Configure JWT middleware in Program.cs
- Add AuthorizationOperationFilter for Swagger UI
- Configure JWT Secret in appsettings.json

Frontend (MiniSupermarket.WinForms):
- Create FormLogin for user authentication
- Implement SessionManager for token storage
- Create ApiClientService with Bearer token
- Integrate CRUD with API in FormCategoryManagement
- Integrate CRUD with API in FormCustomerManagement
- Implement role-based UI (disable delete for Cashier)
- Add FormMainMenu for navigation

Documentation:
- Add comprehensive guides:
  - SWAGGER_QUICK_START.md
  - SWAGGER_GUIDE.md
  - WINFORMS_GUIDE.md
  - README_BUOI2.md
  - INDEX_GUIDES.md
```

---

### Bước 4: Commit

Nhấn **Ctrl+Enter** hoặc click nút **"Commit All"**

**Kết quả:** 
```
✓ Commit successful
  Buổi 2: JWT Authentication & Authorization
```

---

### Bước 5: Push lên GitHub

**Cách 1:** 
```
Menu → Git → Push
hoặc: Ctrl+Shift+B
```

**Cách 2:** Click nút **"Push"** ở Git Changes panel

**Chờ upload hoàn thành...**

```
✓ Pushing to origin/main...
✓ Push completed successfully
```

---

## 🎯 TÓMSẮT - CHỈ 5 BƯỚC

| Bước | Hành động | Phím tắt |
|------|-----------|----------|
| 1 | Mở Git Changes | Ctrl+G |
| 2 | Nhập commit message | - |
| 3 | Nhập mô tả (optional) | - |
| 4 | Commit | Ctrl+Enter |
| 5 | Push | Ctrl+Shift+B |

---

## 📸 HÌNH ẢNH TỪNG BƯỚC

### Bước 1: Git Changes Panel
```
┌─────────────────────────────┐
│ GIT CHANGES        (Ctrl+G) │
├─────────────────────────────┤
│ ☐ Modified (12)             │
│   ☑ Program.cs              │
│   ☑ appsettings.json        │
│   ☑ MiniSupermarket.API...  │
│   ☑ FormLogin.cs            │
│   ...                       │
│                             │
│ Commit Message:             │
│ [Buổi 2: JWT Auth...]       │
│                             │
│ [Commit All] [Push]         │
└─────────────────────────────┘
```

---

## ✅ CHECKLIST TRƯỚC PUSH

- [ ] Tất cả file thay đổi đã được review
- [ ] Commit message rõ ràng
- [ ] Không có file không cần thiết
- [ ] Build thành công
- [ ] Mô tả đủ chi tiết

---

## 🔍 KIỂM TRA SAU KHI PUSH

### Trên GitHub Website
1. Truy cập: https://github.com/[your-username]/Mini-SuperMarket-NguyenThaiPhuong-main
2. Xem mục "Commits" → Commit vừa push
3. Kiểm tra danh sách file thay đổi

---

## 🚀 CÁCH KHÁC (Nếu muốn tạo Branch riêng)

### Tạo Branch mới cho Buổi 2
```
Menu → Git → New Branch
Name: buoi-2
Base: main
Create
```

### Thêm vào commit message
```
[buoi-2] Buổi 2: JWT Authentication & Authorization
```

### Push
```
Ctrl+Shift+B
hoặc: Git → Push
```

### Tạo Pull Request trên GitHub
1. Truy cập GitHub
2. Click "Compare & pull request"
3. Viết mô tả chi tiết
4. Merge vào main khi sẵn sàng

---

## ⚠️ KHẮC PHỤC LỖI THƯỜNG GẶP

### Lỗi: "No commits on the current branch"
**Giải pháp:** Đảm bảo đã commit trước khi push

### Lỗi: "Failed to push"
**Giải pháp:** 
1. Kiểm tra internet kết nối
2. Kiểm tra GitHub credentials (đăng nhập lại)
3. Xóa .git folder → Clone lại

### Lỗi: Conflict khi pull
**Giải pháp:**
1. Resolve conflicts trong editor
2. Commit lại
3. Push

---

## 💡 MẸO & THỰC HÀNH TỐT

✅ **Nên làm:**
- Commit thường xuyên (mỗi tính năng = 1 commit)
- Viết commit message rõ ràng
- Thêm mô tả chi tiết cho các thay đổi lớn
- Push cuối ngày để backup code

❌ **Không nên làm:**
- Commit tất cả cùng lúc không có message rõ
- Push code chưa test
- Quên commit trước khi tắt VS
- Thay đổi code trực tiếp trên GitHub

---

## 📝 COMMIT MESSAGE - CẨU TRÚC CHUẨN

### Format
```
[Loại] Tiêu đề (50 ký tự)

Mô tả chi tiết (tối đa 72 ký tự mỗi dòng)
- Điểm 1
- Điểm 2
- Điểm 3
```

### Ví dụ
```
[Feature] Add JWT Authentication

Implement stateless authentication with JWT tokens:
- Create AuthController with login endpoint
- Configure JWT middleware in Program.cs
- Add [Authorize] attributes on API endpoints
- Implement role-based access control
```

### Loại Commit
- `[Feature]` - Tính năng mới
- `[Fix]` - Sửa lỗi
- `[Docs]` - Thay đổi documentation
- `[Refactor]` - Tái cấu trúc code
- `[Style]` - Format, style code
- `[Test]` - Thêm test

---

## 🎓 LỆNH GIT THƯỜNG DÙNG

```bash
# Kiểm tra status
git status

# Xem history commit
git log --oneline

# Revert commit gần nhất (nếu cần)
git revert HEAD

# Xem thay đổi chi tiết
git diff

# Tạo tag version
git tag -a v2.0 -m "Buổi 2 hoàn thành"
git push origin v2.0
```

---

## 🎉 SAU KHI PUSH THÀNH CÔNG

✅ Code của bạn đã được lưu trữ trên GitHub
✅ Có thể access từ bất kỳ máy nào
✅ Có history commit đầy đủ
✅ An toàn backup (GitHub servers)

---

**Chúc bạn push code thành công! 🚀**
