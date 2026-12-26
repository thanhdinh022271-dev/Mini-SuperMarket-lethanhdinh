/*
 * Họ tên sinh viên: Lê Thanh Dinh
 * Mã sinh viên: 2124110222
 * Đề tài: Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị
 * Buổi 5 - Tiết 1: Bài 3 - Duyệt danh sách sản phẩm bằng SqlDataReader (Forward-Only, Read-Only)
 */

using System;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai3_DocDanhSach_DataReader
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM TẠP HÓA PHỐ THỊ (SqlDataReader) ===");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                try
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, SellingPrice, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        // SqlDataReader cần connection mở trong suốt quá trình đọc
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            Console.WriteLine(new string('-', 98));
                            Console.WriteLine($"{"MÃ SP",-6} | {"MÃ VẠCH",-14} | {"TÊN SẢN PHẨM",-43} | {"ĐƠN GIÁ",12} | {"TỒN",6}");
                            Console.WriteLine(new string('-', 98));

                            int count = 0;
                            while (reader.Read()) // Tiến từng dòng từ đầu đến cuối
                            {
                                count++;
                                int id = reader.GetInt32(reader.GetOrdinal("ProductId"));
                                string barcode = reader["Barcode"] == DBNull.Value ? "" : reader["Barcode"].ToString()!;
                                string name = reader["ProductName"] == DBNull.Value ? "" : reader["ProductName"].ToString()!;
                                decimal price = reader["SellingPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["SellingPrice"]);
                                int stock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);

                                Console.WriteLine($"{id,-6} | {barcode,-14} | {name,-43} | {price,12:N0} | {stock,6}");
                            }

                            Console.WriteLine(new string('-', 98));
                            Console.WriteLine($"-> Đã đọc thành công {count} mặt hàng.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"[LỖI SQL]: {ex.Message}");
                }
            }
        }
    }
}
