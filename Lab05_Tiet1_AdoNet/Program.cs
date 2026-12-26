/*
 * Họ tên sinh viên: Lê Thanh Dinh
 * Mã sinh viên: 2124110222
 * Đề tài: Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị
 * Buổi 5 - Tiết 1: Kiến trúc ADO.NET căn bản và các thành phần cốt lõi
 */

using System;
using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string connString = "Server=localhost;Database=LeThanhDinh_TapHoaPhoThiDb;Trusted_Connection=True;TrustServerCertificate=True;";

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - BUỔI 5 - TIẾT 1 (TẠP HÓA PHỐ THỊ) ---");
    Console.WriteLine("1. Bài 1: Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Bài 2: Cập nhật tồn kho (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("3. Bài 3: Đọc danh sách (SqlDataReader)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");

    string? choice = Console.ReadLine()?.Trim().Trim('\uFEFF');
    switch (choice)
    {
        case "1":
            Bai1_DemSanPham_Scalar.Run(connString);
            break;
        case "2":
            Bai2_CapNhatTonKho_NonQuery.Run(connString);
            break;
        case "3":
            Bai3_DocDanhSach_DataReader.Run(connString);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Lựa chọn không hợp lệ.");
            break;
    }
}
