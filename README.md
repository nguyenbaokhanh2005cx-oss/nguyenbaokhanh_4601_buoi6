# nguyenbaokhanh_4601_buoi6

Dự án TMĐT ASP.NET Core MVC - Buổi 6 (Entity Framework Core + Identity).

## Yêu cầu

- .NET 8 SDK
- SQL Server (server: `DESKTOP-7UA8U75`, database: `QLBanHang`)

## Chạy project

```bash
cd nguyenbaokhanh_4601_buoi6
dotnet ef database update
dotnet run
```

## Tài khoản mẫu

| Role   | UserName | Mật khẩu   |
|--------|----------|------------|
| Admin  | admin    | Admin@123  |
| Member | member   | Member@123 |

## Chức năng

- **Cửa hàng** (`/Product`): xem sản phẩm theo danh mục, chi tiết (mọi người)
- **Admin** (`/Admin`): quản lý sản phẩm & danh mục (chỉ role Admin)
- **Đăng ký/Đăng nhập**: UserName, FullName, Address lưu trong `AspNetUsers`
