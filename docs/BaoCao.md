# Dàn ý báo cáo — Đề tài 11: Tìm hiểu MariaDB và ứng dụng quản lý vé xem phim

> Thức ghép báo cáo cuối. Mỗi người viết phần của mình rồi gửi lại.

## Chương 1. Tổng quan về MariaDB — *Phong*
1.1. Lịch sử ra đời (tách từ MySQL năm 2009)
1.2. Đặc điểm nổi bật
1.3. So sánh MariaDB và MySQL (bảng so sánh: giấy phép, storage engine, tính năng riêng, hiệu năng)
1.4. Storage engine: InnoDB, Aria, MyISAM, ColumnStore, MEMORY...
1.5. Cài đặt MariaDB trên Windows

## Chương 2. Phân tích và thiết kế CSDL — *Thức*
2.1. Mô tả bài toán rạp chiếu phim
2.2. Xác định thực thể và mối quan hệ
2.3. Sơ đồ ERD
2.4. Lược đồ quan hệ, chuẩn hóa
2.5. Mô tả chi tiết 10 bảng (tên cột, kiểu dữ liệu, ràng buộc)

## Chương 3. Cài đặt CSDL trên MariaDB
3.1. Tạo bảng, ràng buộc — *Thức*
3.2. Procedure tìm suất chiếu; Index và so sánh EXPLAIN trước/sau — *Phong*
3.3. Procedure đặt/hủy vé; Trigger chặn trùng ghế; Transaction thanh toán — *Thức*
3.4. View, Function doanh thu; Phân quyền user (ROLE); Backup/Restore — *Hoàng*

## Chương 4. Xây dựng ứng dụng & Demo — *Hoàng*
4.1. Công nghệ sử dụng (C# Windows Forms .NET 8, MySqlConnector, Visual Studio)
4.2. Giao diện các chức năng (ảnh chụp màn hình)
4.3. Kịch bản demo

## Chương 5. Kết luận
5.1. Kết quả đạt được
5.2. Hạn chế và hướng phát triển

## Tài liệu tham khảo
