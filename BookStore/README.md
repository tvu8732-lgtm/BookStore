# BookStore – Mô phỏng Website bán sách trực tuyến

## 1. Giới thiệu

BookStore là dự án website bán sách trực tuyến được xây dựng bằng ASP.NET Core MVC trên nền tảng .NET 8.

Dự án mô phỏng hoạt động của một cửa hàng sách trực tuyến, cho phép người dùng đăng ký tài khoản, đăng nhập, tìm kiếm sách, quản lý giỏ hàng và thực hiện quy trình mua sách.

Hệ thống được chia thành hai vai trò chính là Admin và Customer, với các chức năng và quyền truy cập riêng biệt.

## 2. Demo

- **Website:** https://bookstore-ieg5.onrender.com/
- **Source Code:** https://github.com/tvu8732-lgtm/BookStore

**Lưu ý:** Website được triển khai trên Render Free. Nếu không có lượt truy cập trong một khoảng thời gian, server sẽ tự động chuyển sang trạng thái ngủ. Vì vậy, lần truy cập đầu tiên sau thời gian này có thể mất một lúc để khởi động.

## 3. Công nghệ sử dụng

- **Ngôn ngữ lập trình:** C#
- **Framework:** ASP.NET Core MVC (.NET 8)
- **ORM:** Entity Framework Core 8
- **Cơ sở dữ liệu:** PostgreSQL
- **Xác thực và phân quyền:** ASP.NET Core Identity
- **Giao diện:** HTML, CSS, Bootstrap, Razor Views
- **Triển khai:** Docker, Render
- **Database Hosting:** Supabase

## 4. Các chức năng chính

### 4.1. Admin

- Đăng nhập bằng tài khoản Admin.
- Xem danh sách sách và thông tin chi tiết.
- Thêm sách mới.
- Chỉnh sửa thông tin sách.
- Xóa sách.
- Quản lý thông tin sách: tên sách, tác giả, giá, số lượng, thể loại, mô tả và ảnh bìa.
- Các chức năng quản trị được giới hạn bằng phân quyền Admin.

### 4.2. Customer

- Đăng ký và đăng nhập tài khoản.
- Xem danh sách sách.
- Tìm kiếm và lọc sách theo các tiêu chí.
- Xem thông tin chi tiết sách.
- Thêm sách vào giỏ hàng và quản lý giỏ hàng.
- Đặt hàng và thanh toán mô phỏng bằng số dư ví.
- Nạp tiền mô phỏng vào ví.
- Xem lịch sử đơn hàng.
- Xem lịch sử giao dịch.

### 4.3. Xác thực và phân quyền

- Sử dụng ASP.NET Core Identity để quản lý tài khoản.
- Phân chia hai vai trò Admin và Customer.
- Giới hạn quyền truy cập các chức năng quản trị.
- Customer không được phép thực hiện các thao tác quản lý sách dành riêng cho Admin.

## 5. Cơ sở dữ liệu

Dự án sử dụng PostgreSQL để lưu trữ và quản lý dữ liệu. Entity Framework Core được sử dụng để tương tác với database thông qua các Model và DbContext.

Các nhóm bảng dữ liệu chính:

- **Sách và thể loại:** Sachs, TheLoais.
- **Tài khoản và phân quyền:** AspNetUsers, AspNetRoles và các bảng liên quan của ASP.NET Core Identity.
- **Giỏ hàng:** Carts, CartItems.
- **Đơn hàng:** DonHangs, ChiTietDonHangs.
- **Ví và giao dịch:** ViTiens, GiaoDichVis.

Việc thay đổi cấu trúc database được quản lý thông qua Entity Framework Core Migrations.

## 6. Hướng dẫn sử dụng

### 6.1. Đối với Customer

1. Truy cập website BookStore.
2. Chọn Register để tạo tài khoản mới.
3. Đăng nhập bằng tài khoản vừa đăng ký.
4. Trải nghiệm các chức năng xem sách, tìm kiếm, giỏ hàng, đặt hàng và quản lý tài khoản.

### 6.2. Đối với Admin

1. Truy cập website BookStore.
2. Đăng nhập bằng tài khoản Admin được cung cấp.
3. Sử dụng các chức năng quản lý sách và kiểm tra các chức năng quản trị.

**Lưu ý:** Tài khoản Admin được cung cấp riêng để phục vụ việc kiểm tra và trải nghiệm dự án.


## 7. Thông tin dự án

- **Tên dự án:** BookStore
- **Loại dự án:** Bài tập thực hành Backend
- **Nền tảng:** ASP.NET Core MVC (.NET 8)
- **Mục đích:** Vận dụng kiến thức C# và ASP.NET Core MVC để xây dựng website bán sách trực tuyến.