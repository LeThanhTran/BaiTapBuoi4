# Student Management API - Clean Architecture

## 📋 Mô tả đề bài
Xây dựng Backend API quản lý sinh viên và lớp học theo kiến trúc Clean Architecture / Layered Architecture với:
- RESTful API đầy đủ CRUD operations
- EF Core In-Memory Database
- Tách lớp rõ ràng: Controller → Service → Repository → Database
- Không truy cập DbContext trực tiếp từ Controller

## 🏗️ Kiến trúc dự án

```
StudentManagement/
├── Domain/                      # Domain Layer (Entities)
│   └── Entities/
│       ├── Class.cs            # Entity Lớp học
│       └── Student.cs          # Entity Sinh viên
│
├── Application/                # Application Layer (Business Logic)
│   ├── Interfaces/
│   │   ├── IClassRepository.cs
│   │   ├── IStudentRepository.cs
│   │   ├── IClassService.cs
│   │   └── IStudentService.cs
│   └── Services/
│       ├── ClassService.cs     # Business logic cho Class
│       └── StudentService.cs   # Business logic cho Student
│
├── Infrastructure/             # Infrastructure Layer (Data Access)
│   ├── Data/
│   │   └── AppDbContext.cs    # EF Core DbContext
│   └── Repositories/
│       ├── ClassRepository.cs  # Data access cho Class
│       └── StudentRepository.cs # Data access cho Student
│
├── Controllers/                # API Layer (Presentation)
│   ├── ClassesController.cs   # API endpoints cho Classes
│   └── StudentsController.cs  # API endpoints cho Students
│
└── Program.cs                  # Dependency Injection configuration
```

## 🗄️ Cấu trúc Database

### Bảng Classes
| Cột         | Kiểu dữ liệu | Mô tả    |
|-------------|--------------|----------|
| Id          | int (PK)     | Mã lớp   |
| Name        | varchar      | Tên lớp  |
| Description | varchar      | Mô tả    |

### Bảng Students
| Cột         | Kiểu dữ liệu | Mô tả           |
|-------------|--------------|-----------------|
| Id          | int (PK)     | Mã sinh viên    |
| FullName    | varchar      | Họ tên          |
| Email       | varchar      | Email           |
| DateOfBirth | date         | Ngày sinh       |
| ClassId     | int (FK)     | Liên kết lớp    |

## 🔌 API Endpoints

### Classes (Lớp học)
| Method | Endpoint           | Mô tả                |
|--------|-------------------|----------------------|
| GET    | /api/classes      | Lấy danh sách lớp    |
| GET    | /api/classes/{id} | Xem chi tiết lớp     |
| POST   | /api/classes      | Tạo lớp mới          |

### Students (Sinh viên)
| Method | Endpoint            | Mô tả                    |
|--------|---------------------|--------------------------|
| GET    | /api/students       | Lấy danh sách sinh viên  |
| GET    | /api/students/{id}  | Xem chi tiết sinh viên   |
| POST   | /api/students       | Thêm sinh viên           |
| PUT    | /api/students/{id}  | Cập nhật sinh viên       |
| DELETE | /api/students/{id}  | Xóa sinh viên            |

## 🚀 Cách chạy dự án

### Yêu cầu
- .NET 10.0 SDK trở lên
- Visual Studio Code hoặc Visual Studio
- Postman (để test API)

### Bước 1: Chạy ứng dụng
```bash
cd c:\baithuchanh4\StudentManagement
dotnet run --urls "http://localhost:5000"
```

### Bước 2: Truy cập Swagger UI
Mở trình duyệt và truy cập:
```
http://localhost:5000
```
Swagger UI sẽ hiển thị với đầy đủ API documentation

### Bước 3: Test với Postman
1. Mở Postman
2. Import file: `StudentManagement_Postman_Collection.json`
3. Chạy các request trong collection

## 📊 Luồng xử lý yêu cầu

```
Client (Postman/Swagger)
         ↓
    Controller
         ↓
Service (Application Layer) ← Business Logic Validation
         ↓
Repository (Infrastructure Layer) ← Data Access
         ↓
    DbContext
         ↓
In-Memory Database
```

## 🔍 Kiểm thử với Postman

### Test Cases cơ bản:

1. **GET /api/classes** - Lấy danh sách lớp (có 2 lớp seed data)
2. **POST /api/classes** - Tạo lớp mới "Lớp 12A3"
3. **GET /api/classes/1** - Xem chi tiết lớp 1
4. **GET /api/students** - Lấy danh sách sinh viên (có 2 sinh viên seed data)
5. **POST /api/students** - Thêm sinh viên mới
6. **GET /api/students/1** - Xem chi tiết sinh viên
7. **PUT /api/students/1** - Cập nhật thông tin sinh viên
8. **DELETE /api/students/2** - Xóa sinh viên

### Sample Request Bodies:

**Create Class:**
```json
{
  "name": "Lớp 12A3",
  "description": "Lớp 12 chuyên Hóa"
}
```

**Create Student:**
```json
{
  "fullName": "Lê Văn C",
  "email": "lvc@example.com",
  "dateOfBirth": "2005-03-10",
  "classId": 1
}
```

**Update Student:**
```json
{
  "fullName": "Nguyễn Văn A - Updated",
  "email": "nva.updated@example.com",
  "dateOfBirth": "2005-05-15",
  "classId": 2
}
```

## ✨ Đặc điểm kỹ thuật

### 1. Clean Architecture
- **Domain Layer**: Chứa entities thuần túy, không phụ thuộc framework
- **Application Layer**: Business logic, interfaces, services
- **Infrastructure Layer**: Implementation cụ thể (EF Core, Repositories)
- **API Layer**: Controllers chỉ gọi services, không truy cập DbContext

### 2. Dependency Injection
- Tất cả dependencies được config trong `Program.cs`
- Sử dụng interfaces để loose coupling
- Dễ dàng test và maintain

### 3. Repository Pattern
- Tách biệt data access logic
- Dễ dàng thay đổi database provider
- Testable code

### 4. Service Layer
- Chứa business logic validation
- Tách biệt giữa controller và repository
- Single Responsibility Principle

### 5. EF Core In-Memory Database
- Không cần cài đặt SQL Server
- Dữ liệu seed sẵn để test
- Mỗi lần chạy sẽ reset data

## 📦 Packages sử dụng

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="10.0.2" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="10.1.0" />
```

## 🎯 Đánh giá theo yêu cầu đề bài

✅ Áp dụng Layered Architecture / Clean Architecture  
✅ Không truy cập DbContext trực tiếp từ Controller  
✅ Thiết kế đúng 2 bảng Classes và Students với FK  
✅ Đầy đủ CRUD operations theo yêu cầu  
✅ RESTful API chuẩn  
✅ EF Core In-Memory Database  
✅ Code sạch, có tổ chức  
✅ Có Postman Collection để test  
✅ Có Swagger UI để documentation  

## 📸 Screenshots

Sau khi chạy các test cases trong Postman, chụp screenshots các response để nộp bài:
1. GET all classes
2. GET class by ID
3. POST create class
4. GET all students
5. POST create student
6. PUT update student
7. DELETE student

## 👨‍💻 Tác giả
Bài thực hành Backend cơ bản - Clean Architecture

---
**Lưu ý**: Dự án sử dụng In-Memory Database nên dữ liệu sẽ bị xóa khi restart application.
