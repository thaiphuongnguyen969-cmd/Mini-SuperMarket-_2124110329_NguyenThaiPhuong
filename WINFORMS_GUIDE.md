# 📱 HƯỚNG DẪN SỬ DỤNG WINFORMS CLIENT - MiniSupermarket.WinForms

## 🚀 BƯỚC 1: CHUẨN BỊ

### Trước tiên, hãy chạy API:
```
1. Mở MiniSupermarket.API
2. Nhấn F5 để chạy
3. API sẽ khởi động tại: https://localhost:7123
4. Giữ cửa sổ này chạy ở chế độ nền
```

---

## 🏃 BƯỚC 2: CHẠY WINFORMS APPLICATION

### Từ Visual Studio:
1. Mở **Solution Explorer**
2. Nhấn chuột phải vào project **MiniSupermarket.WinForms**
3. Chọn **"Set as Startup Project"**
4. Nhấn **F5** (hoặc Ctrl+F5)
5. Cửa sổ **FormLogin** sẽ hiện ra

---

## 🔐 BƯỚC 3: ĐĂNG NHẬP

### Màn hình FormLogin

```
┌─────────────────────────────────┐
│   ĐĂNG NHẬP HỆ THỐNG            │
├─────────────────────────────────┤
│ Tài khoản: [                  ] │
│ Mật khẩu:  [                  ] │
│                                 │
│    [ Đăng nhập hệ thống ]       │
└─────────────────────────────────┘
```

### Nhập thông tin:

**Tài khoản Admin:**
- Username: `admin`
- Password: `123456`
- Nhấn **"Đăng nhập hệ thống"**

**hoặc Tài khoản Cashier:**
- Username: `cashier`
- Password: `123456`
- Nhấn **"Đăng nhập hệ thống"**

### Kết quả:
```
┌────────────────────────────┐
│ ✅ Đăng nhập thành công    │
│ với quyền: Admin           │
├────────────────────────────┤
│        [OK]                │
└────────────────────────────┘
```

---

## 📊 BƯỚC 4: MENU CHÍNH

Sau khi đăng nhập thành công, bạn sẽ thấy **FormMainMenu**:

```
┌────────────────────────────────────────┐
│ MiniSupermarket - Chọn phân hệ         │
├────────────────────────────────────────┤
│ Đang đăng nhập: Admin                  │
│                                        │
│  ┌──────────────┐  ┌──────────────┐   │
│  │ Quản lý      │  │ Quản lý      │   │
│  │ nhóm hàng    │  │ khách hàng   │   │
│  └──────────────┘  └──────────────┘   │
└────────────────────────────────────────┘
```

---

## 📦 BƯỚC 5: QUẢN LÝ NHÓM HÀNG (CATEGORIES)

### Mở FormCategoryManagement:
Nhấn nút **"Quản lý nhóm hàng"** từ Menu chính

### Giao diện:
```
┌──────────────────────────────────────────────────┐
│ Quản lý nhóm hàng - Quyền hiện tại: Admin       │
├──────────────────────────────────────────────────┤
│ Mã nhóm: [1]          Tên nhóm: [Bánh kẹo...]  │
│ Mô tả: [Snack, bánh quy, kẹo dẻo]             │
│                                                  │
│  ┌────────┐ ┌────────┐ ┌────────┐ ┌──────────┐ │
│  │ Tải lại│ │ Thêm   │ │ Sửa    │ │  Xóa    │ │
│  └────────┘ └────────┘ └────────┘ └──────────┘ │
│                                                  │
│  Tìm: [                                     ] [ Tìm kiếm ] │
│                                                  │
│  ┌────────────────────────────────────────────┐ │
│  │ ID │ Tên nhóm                 │ Mô tả      │ │
│  ├────┼────────────────────────────┼────────────┤ │
│  │ 1  │ Bánh kẹo & Đồ ăn vặt      │ Snack... │ │
│  │ 2  │ Nước giải khát & Trà       │ Nước... │ │
│  │ 3  │ Sữa & Sản phẩm từ sữa      │ Sữa...  │ │
│  └────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────┘
```

### Các chức năng:

#### 1️⃣ **Tải lại dữ liệu**
- Nhấn nút **"Tải lại"**
- Dữ liệu sẽ được tải lại từ API

#### 2️⃣ **Thêm nhóm hàng mới**
1. Nhập **Tên nhóm** (ví dụ: "Mỹ phẩm")
2. Nhập **Mô tả** (tùy chọn)
3. Nhấn nút **"Thêm"**
4. Nhóm mới sẽ được thêm vào bảng

#### 3️⃣ **Sửa nhóm hàng**
1. Click vào dòng cần sửa trong bảng
2. Dữ liệu sẽ hiện lên ở trên
3. Thay đổi **Tên nhóm** hoặc **Mô tả**
4. Nhấn nút **"Sửa"**
5. Thay đổi sẽ được lưu

#### 4️⃣ **Xóa nhóm hàng**
1. Click vào dòng cần xóa
2. Nhấn nút **"Xóa"**
3. ⚠️ **Lưu ý:** Chỉ tài khoản Admin mới được xóa!

#### 5️⃣ **Tìm kiếm**
1. Nhập từ khóa tìm kiếm (ví dụ: "Bánh")
2. Nhấn **"Tìm kiếm"**
3. Bảng sẽ hiển thị kết quả tìm kiếm

---

## 👥 BƯỚC 6: QUẢN LÝ KHÁCH HÀNG (CUSTOMERS)

### Mở FormCustomerManagement:
Nhấn nút **"Quản lý khách hàng"** từ Menu chính

### Giao diện:
```
┌──────────────────────────────────────────────────┐
│ Quản lý Khách hàng - Quyền hiện tại: Admin      │
├──────────────────────────────────────────────────┤
│ Mã KH: [1]      Họ tên: [Nguyễn Văn A]         │
│ Điện thoại: [0901122334]                        │
│ Địa chỉ: [Quận 1, TP. HCM]                     │
│ Điểm tích lũy: [150]      Hạng thẻ: [Vàng]    │
│                                                  │
│  ┌────────┐ ┌────────┐ ┌────────┐ ┌──────────┐ │
│  │ Tải lại│ │ Thêm   │ │ Sửa    │ │  Xóa    │ │
│  └────────┘ └────────┘ └────────┘ └──────────┘ │
│                                                  │
│  Tìm: [                                     ] [ Tìm kiếm ] │
│                                                  │
│  ┌────────────────────────────────────────────┐ │
│  │ID│ Họ tên      │ Điện thoại│ Hạng thẻ   │ │
│  ├──┼─────────────┼───────────┼────────────┤ │
│  │1 │ Nguyễn Văn A│ 0901122334│ Vàng      │ │
│  │2 │ Trần Thị B  │ 0918877665│ Bạc       │ │
│  │3 │ Lê Văn C    │ 0983344556│ Chuẩn     │ │
│  └────────────────────────────────────────────┘ │
└──────────────────────────────────────────────────┘
```

### Các chức năng tương tự như Nhóm hàng:

#### 1️⃣ **Tải lại danh sách khách hàng**
- Nhấn **"Tải lại"**

#### 2️⃣ **Thêm khách hàng mới**
1. Nhập **Họ tên** (bắt buộc)
2. Nhập **Số điện thoại** (bắt buộc, format: 0xxxxxxxxx)
3. Nhập **Địa chỉ** (tùy chọn)
4. Nhập **Điểm tích lũy** (mặc định: 0)
5. Chọn **Hạng thẻ** từ ComboBox: Chuẩn / Bạc / Vàng / Bạch Kim
6. Nhấn **"Thêm"**

#### 3️⃣ **Sửa thông tin khách hàng**
1. Click vào dòng khách hàng cần sửa
2. Thay đổi thông tin
3. Nhấn **"Sửa"**

#### 4️⃣ **Xóa khách hàng**
1. Click vào dòng cần xóa
2. Nhấn **"Xóa"**
3. ⚠️ Chỉ Admin mới được xóa

#### 5️⃣ **Tìm kiếm khách hàng**
- Hỗ trợ tìm kiếm theo **Tên** hoặc **Số điện thoại**
- Nhập từ khóa → Nhấn **"Tìm kiếm"**

---

## ⚙️ BƯỚC 7: PHÂN QUYỀN (ROLE-BASED ACCESS)

### Quyền Admin:
- ✅ Xem danh sách
- ✅ Thêm mới
- ✅ Sửa
- ✅ Xóa

### Quyền Cashier:
- ✅ Xem danh sách
- ✅ Thêm mới
- ✅ Sửa
- ❌ Xóa (Nút sẽ bị vô hiệu hoá)

### Cách kiểm tra:
1. Đăng nhập với **cashier**
2. Truy cập **Quản lý nhóm hàng** hoặc **Quản lý khách hàng**
3. Nhấn nút **"Xóa"**
4. Sẽ nhận được thông báo lỗi hoặc nút bị vô hiệu hoá

---

## 🔐 BƯỚC 8: ĐĂNG XUẤT

### Cách đăng xuất:
1. Từ bất kỳ màn hình nào, hãy đóng FormMainMenu hoặc các form con
2. FormLogin sẽ hiện lên lại
3. Token sẽ bị xóa và phiên làm việc kết thúc

---

## ⚠️ KHẮC PHỤC SỰ CỐ

### Lỗi: "Không thể đăng nhập vào Server"
**Nguyên nhân:** API chưa chạy hoặc port sai  
**Giải pháp:**
1. Kiểm tra xem API có đang chạy không
2. Kiểm tra port: **7123** (xem trong launchSettings.json)
3. Nếu port khác, sửa URL trong **ApiClientService.cs**:
   ```csharp
   BaseAddress = new Uri("https://localhost:YOUR_PORT/api/")
   ```

### Lỗi: "Sai tài khoản hoặc mật khẩu"
**Nguyên nhân:** Username hoặc password sai  
**Giải pháp:** 
- Tài khoản mẫu: `admin` / `123456` hoặc `cashier` / `123456`

### Lỗi: "Không tìm thấy các nút có tên: ..."
**Nguyên nhân:** Các control trong Designer có tên không khớp  
**Giải pháp:** 
1. Mở **Designer** của Form
2. Chọn từng Button/TextBox
3. Kiểm tra tên **(Name)** trong Properties
4. Đảm bảo tên khớp với code

### Lỗi: "Phiên làm việc hết hạn"
**Nguyên nhân:** Token hết hạn (2 giờ)  
**Giải pháp:** Đăng nhập lại

---

## 📝 TÓM TẮT CÁC TÀI KHOẢN

| Username | Password | Role    | Quyền Xóa |
|----------|----------|---------|-----------|
| admin    | 123456   | Admin   | ✅ Có    |
| cashier  | 123456   | Cashier | ❌ Không |

---

## 🎯 CÁC TÍNH NĂNG

| Tính năng | CRUD |
|-----------|------|
| Quản lý nhóm hàng | C: Thêm, R: Xem, U: Sửa, D: Xóa (Admin) |
| Quản lý khách hàng | C: Thêm, R: Xem, U: Sửa, D: Xóa (Admin) |
| Tìm kiếm | ✅ Hỗ trợ cả 2 màn hình |
| Phân quyền | ✅ Admin vs Cashier |

---

## 💡 MẸO & THỦ THUẬT

### 1. Reload dữ liệu nhanh
- Luôn nhấn **"Tải lại"** trước khi thao tác
- Dữ liệu được lưu trên RAM, chỉ tồn tại khi API đang chạy

### 2. Thử nghiệm Phân quyền
1. Đăng nhập với **cashier**
2. Thử xóa một mục → Sẽ bị chặn
3. Đăng nhập lại với **admin** → Có thể xóa

### 3. Validation dữ liệu
- **Tên**: Phải 3-100 ký tự
- **Số điện thoại**: Format 0xxxxxxxxx
- **Mã không nhập tay**: Tự động sinh từ server

### 4. Nếu muốn reset dữ liệu
- Tắt API (Ctrl+C)
- Chạy lại API
- Dữ liệu sẽ reset về dữ liệu mẫu ban đầu

---

**Chúc bạn sử dụng thành công! 🎉**
