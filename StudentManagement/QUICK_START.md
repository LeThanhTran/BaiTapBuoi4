# ⚡ QUICK START GUIDE

## 🚀 Chạy dự án trong 30 giây

### Bước 1: Mở Terminal/CMD
```bash
cd c:\baithuchanh4\StudentManagement
```

### Bước 2: Chạy API
```bash
dotnet run --urls "http://localhost:5000"
```

### Bước 3: Mở Browser
```
http://localhost:5000
```

✅ **DONE!** Swagger UI sẽ hiện ra với tất cả API endpoints

---

## 🧪 Test nhanh với Swagger UI

1. **GET /api/classes** - Click "Try it out" → "Execute"
   - Kết quả: Danh sách 2 lớp học

2. **POST /api/classes** - Click "Try it out"
   ```json
   {
     "name": "Lớp 12A3",
     "description": "Lớp 12 chuyên Hóa"
   }
   ```
   - Click "Execute" → Lớp mới được tạo

3. **GET /api/students** - Click "Try it out" → "Execute"
   - Kết quả: Danh sách 2 sinh viên

4. **POST /api/students** - Click "Try it out"
   ```json
   {
     "fullName": "Lê Văn C",
     "email": "lvc@example.com",
     "dateOfBirth": "2005-03-10",
     "classId": 1
   }
   ```
   - Click "Execute" → Sinh viên mới được tạo

---

## 📮 Test với Postman

### Bước 1: Import Collection
1. Mở Postman
2. Import → File: `StudentManagement_Postman_Collection.json`

### Bước 2: Run Collection
1. Click vào collection
2. Click "Run Collection"
3. Click "Run Student Management API"
4. ✅ Xem tất cả tests pass!

---

## 📁 Cấu trúc thư mục ngắn gọn

```
StudentManagement/
├── Domain/Entities/           ← Models
├── Application/
│   ├── Interfaces/           ← Contracts
│   └── Services/             ← Business Logic
├── Infrastructure/
│   ├── Data/                 ← DbContext
│   └── Repositories/         ← Data Access
└── Controllers/              ← API Endpoints
```

---

## 🔌 API Endpoints cheat sheet

### Classes
- `GET    /api/classes`      → Danh sách lớp
- `GET    /api/classes/1`    → Chi tiết lớp 1
- `POST   /api/classes`      → Tạo lớp mới

### Students
- `GET    /api/students`     → Danh sách sinh viên
- `GET    /api/students/1`   → Chi tiết sinh viên 1
- `POST   /api/students`     → Tạo sinh viên mới
- `PUT    /api/students/1`   → Cập nhật sinh viên 1
- `DELETE /api/students/1`   → Xóa sinh viên 1

---

## 💡 Tips

- **Swagger UI**: Test trực quan, không cần Postman
- **Seed Data**: Đã có sẵn 2 lớp và 2 sinh viên
- **In-Memory DB**: Dữ liệu reset khi restart app
- **JSON Cycle**: Đã fix, API trả về dữ liệu OK
- **Validation**: Service layer kiểm tra input

---

## ❓ Troubleshooting

**Port 5000 đã được sử dụng?**
```bash
dotnet run --urls "http://localhost:5001"
```

**API không chạy?**
```bash
cd c:\baithuchanh4\StudentManagement
dotnet build
dotnet run
```

**Cannot find project?**
- Đảm bảo đang ở đúng thư mục `StudentManagement`
- Check file `StudentManagement.csproj` có tồn tại

---

## 📖 Đọc thêm

- **README.md** - Hướng dẫn chi tiết architecture
- **POSTMAN_GUIDE.md** - Hướng dẫn test API
- **COMPLETE_SUMMARY.md** - Tổng hợp đầy đủ
- **NOI_DUNG_NOP_BAI.md** - Nội dung nộp bài

---

**🎉 Happy Testing!**
