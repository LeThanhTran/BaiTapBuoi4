# HƯỚNG DẪN SỬ DỤNG POSTMAN

## Bước 1: Import Collection vào Postman

1. Mở Postman
2. Click **Import** ở góc trên bên trái
3. Chọn file: `StudentManagement_Postman_Collection.json`
4. Click **Import**

## Bước 2: Chạy API Tests

### A. Test Classes API

#### 1. GET All Classes (Lấy danh sách lớp)
- Endpoint: `GET http://localhost:5000/api/classes`
- Expected Response: Status 200 OK
```json
[
  {
    "id": 1,
    "name": "Lớp 12A1",
    "description": "Lớp 12 chuyên Toán",
    "students": [...]
  },
  {
    "id": 2,
    "name": "Lớp 12A2",
    "description": "Lớp 12 chuyên Lý",
    "students": []
  }
]
```

#### 2. GET Class By ID (Chi tiết lớp)
- Endpoint: `GET http://localhost:5000/api/classes/1`
- Expected Response: Status 200 OK
```json
{
  "id": 1,
  "name": "Lớp 12A1",
  "description": "Lớp 12 chuyên Toán",
  "students": [
    {
      "id": 1,
      "fullName": "Nguyễn Văn A",
      "email": "nva@example.com",
      "dateOfBirth": "2005-05-15T00:00:00",
      "classId": 1
    }
  ]
}
```

#### 3. POST Create Class (Tạo lớp mới)
- Endpoint: `POST http://localhost:5000/api/classes`
- Headers: `Content-Type: application/json`
- Body (raw JSON):
```json
{
  "name": "Lớp 12A3",
  "description": "Lớp 12 chuyên Hóa"
}
```
- Expected Response: Status 201 Created
```json
{
  "id": 3,
  "name": "Lớp 12A3",
  "description": "Lớp 12 chuyên Hóa",
  "students": []
}
```

---

### B. Test Students API

#### 1. GET All Students (Lấy danh sách sinh viên)
- Endpoint: `GET http://localhost:5000/api/students`
- Expected Response: Status 200 OK
```json
[
  {
    "id": 1,
    "fullName": "Nguyễn Văn A",
    "email": "nva@example.com",
    "dateOfBirth": "2005-05-15T00:00:00",
    "classId": 1,
    "class": {
      "id": 1,
      "name": "Lớp 12A1",
      "description": "Lớp 12 chuyên Toán"
    }
  },
  {
    "id": 2,
    "fullName": "Trần Thị B",
    "email": "ttb@example.com",
    "dateOfBirth": "2005-08-20T00:00:00",
    "classId": 1,
    "class": {...}
  }
]
```

#### 2. GET Student By ID (Chi tiết sinh viên)
- Endpoint: `GET http://localhost:5000/api/students/1`
- Expected Response: Status 200 OK
```json
{
  "id": 1,
  "fullName": "Nguyễn Văn A",
  "email": "nva@example.com",
  "dateOfBirth": "2005-05-15T00:00:00",
  "classId": 1,
  "class": {
    "id": 1,
    "name": "Lớp 12A1",
    "description": "Lớp 12 chuyên Toán"
  }
}
```

#### 3. POST Create Student (Thêm sinh viên mới)
- Endpoint: `POST http://localhost:5000/api/students`
- Headers: `Content-Type: application/json`
- Body (raw JSON):
```json
{
  "fullName": "Lê Văn C",
  "email": "lvc@example.com",
  "dateOfBirth": "2005-03-10",
  "classId": 1
}
```
- Expected Response: Status 201 Created
```json
{
  "id": 3,
  "fullName": "Lê Văn C",
  "email": "lvc@example.com",
  "dateOfBirth": "2005-03-10T00:00:00",
  "classId": 1,
  "class": {...}
}
```

#### 4. PUT Update Student (Cập nhật sinh viên)
- Endpoint: `PUT http://localhost:5000/api/students/1`
- Headers: `Content-Type: application/json`
- Body (raw JSON):
```json
{
  "fullName": "Nguyễn Văn A - Updated",
  "email": "nva.updated@example.com",
  "dateOfBirth": "2005-05-15",
  "classId": 2
}
```
- Expected Response: Status 200 OK
```json
{
  "id": 1,
  "fullName": "Nguyễn Văn A - Updated",
  "email": "nva.updated@example.com",
  "dateOfBirth": "2005-05-15T00:00:00",
  "classId": 2,
  "class": {
    "id": 2,
    "name": "Lớp 12A2",
    "description": "Lớp 12 chuyên Lý"
  }
}
```

#### 5. DELETE Student (Xóa sinh viên)
- Endpoint: `DELETE http://localhost:5000/api/students/2`
- Expected Response: Status 200 OK
```json
{
  "message": "Xóa sinh viên thành công"
}
```

---

## Bước 3: Test Error Cases

### 1. GET Student không tồn tại
- Endpoint: `GET http://localhost:5000/api/students/999`
- Expected Response: Status 404 Not Found
```json
{
  "message": "Không tìm thấy sinh viên với Id = 999"
}
```

### 2. POST Student với dữ liệu không hợp lệ
- Endpoint: `POST http://localhost:5000/api/students`
- Body:
```json
{
  "fullName": "",
  "email": "",
  "dateOfBirth": "2030-01-01",
  "classId": 1
}
```
- Expected Response: Status 400 Bad Request
```json
{
  "message": "Họ tên không được để trống"
}
```

---

## Bước 4: Chụp Screenshots

Chụp màn hình kết quả các API calls:
1. ✅ GET All Classes - Response hiển thị danh sách lớp
2. ✅ GET Class By ID - Response chi tiết 1 lớp
3. ✅ POST Create Class - Response lớp mới được tạo
4. ✅ GET All Students - Response danh sách sinh viên
5. ✅ POST Create Student - Response sinh viên mới
6. ✅ PUT Update Student - Response sinh viên đã cập nhật
7. ✅ DELETE Student - Response xóa thành công
8. ✅ Error case - Response 404 Not Found

---

## Tips:

1. **Chạy theo thứ tự**: Test GET → POST → GET By ID → PUT → DELETE
2. **Save Response**: Click "Save Response" để lưu kết quả
3. **Environment Variables**: Có thể tạo biến `{{baseUrl}}` = `http://localhost:5000`
4. **Run Collection**: Click "Run Collection" để chạy tất cả requests một lúc
5. **Export Results**: Postman cho phép export test results

---

## Lưu ý:

- Đảm bảo API đang chạy trước khi test (`dotnet run`)
- Dữ liệu sẽ reset mỗi khi restart API (In-Memory Database)
- Nếu gặp lỗi kết nối, kiểm tra port 5000 đã được sử dụng chưa
