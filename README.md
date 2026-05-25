# PRN232 - Learning Management System (LMS) API (Lab 01)

Dự án này là API RESTful cho hệ thống Quản lý Học tập (LMS) được xây dựng bằng **ASP.NET Core (.NET 8)** tuân thủ cấu trúc **3 lớp (3-layer architecture)** nghiêm ngặt.

## 🛠️ Công nghệ sử dụng
- **.NET 8** (ASP.NET Core Web API)
- **Entity Framework Core** (EF Core)
- **SQL Server** chạy trên Docker
- **Docker & Docker Compose** để container hóa toàn bộ hệ thống
- **Swagger / OpenAPI** để tài liệu hóa và chạy thử nghiệm các API

## 📁 Cấu trúc Dự án
Dự án được chia thành 3 phần chính như yêu cầu:
1. **`PRN232.LMS.API`**: Lớp API chứa Controllers, thiết lập Swagger, đăng ký Dependency Injection, Middleware và ánh xạ HTTP Status Code. Lớp này không chứa logic nghiệp vụ.
2. **`PRN232.LMS.Services`**: Lớp dịch vụ chứa logic nghiệp vụ (business logic), ánh xạ giữa Request/Response/Business/Entity Models và xử lý phân trang, lọc, sắp xếp, mở rộng dữ liệu (expansion), lựa chọn trường (field selection).
3. **`PRN232.LMS.Repositories`**: Lớp truy cập dữ liệu chứa Entity Models, DbContext, các câu lệnh EF Core và logic kết nối cơ sở dữ liệu. Lớp này độc lập hoàn toàn với Request/Response Models.

---

## 🚀 Hướng dẫn Chạy dự án

### 🐳 Cách 1: Chạy bằng Docker Compose (Khuyên dùng)
Dự án hỗ trợ chạy song song cả API và SQL Server Database thông qua Docker Compose.

1. Đảm bảo bạn đã cài đặt và khởi động **Docker Desktop**.
2. Mở terminal tại thư mục gốc của dự án và chạy lệnh sau để build và khởi động các container:
   ```bash
   docker-compose up --build -d
   ```
3. Sau khi chạy thành công, bạn có thể truy cập Swagger UI tại địa chỉ:
   ```http
   http://localhost:8080/swagger/index.html
   ```

### 💻 Cách 2: Chạy cục bộ (Local Development)
Nếu muốn chạy trực tiếp trên máy không dùng Docker cho ứng dụng API:
1. Đảm bảo database SQL Server đang chạy (có thể dùng container database từ Docker Compose).
2. Kiểm tra và cấu hình lại Connection String trong file `PRN232.LMS.API/appsettings.json`.
3. Chạy lệnh:
   ```bash
   dotnet restore
   dotnet run --project PRN232.LMS.API
   ```

---

## 📡 Các tính năng RESTful API nổi bật
Tất cả các collection API hỗ trợ đầy đủ:
*   **Searching**: Tìm kiếm nâng cao qua query parameter `search` (ví dụ: `?search=nguyen`).
*   **Sorting**: Sắp xếp theo nhiều thuộc tính tăng/giảm (ví dụ: `?sort=fullName,-dateOfBirth`).
*   **Paging**: Phân trang linh hoạt kèm metadata trong phản hồi (ví dụ: `?page=2&size=10`).
*   **Field Selection**: Lọc chỉ lấy các trường cần thiết để tối ưu hóa băng thông (ví dụ: `?fields=studentId,fullName,email`).
*   **Expansion**: Tự động tải kèm dữ liệu của các mối quan hệ liên quan để giảm số lượng request (ví dụ: `?expand=student,course`).
*   **Consistent Response Format**: Mọi phản hồi thành công hay thất bại đều tuân theo cấu trúc JSON chuẩn hóa:
    ```json
    {
      "success": true,
      "message": "...",
      "data": {},
      "errors": null
    }
    ```
