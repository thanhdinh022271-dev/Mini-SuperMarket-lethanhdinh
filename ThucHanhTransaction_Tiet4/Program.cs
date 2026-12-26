/*
 * Họ tên sinh viên: Lê Thanh Dinh
 * Mã sinh viên: 2124110222
 * Đề tài: Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị
 * Buổi 5 - Tiết 4: Chuẩn ACID & Chương trình kiểm chứng cơ chế Rollback của SqlTransaction
 */

using System;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ThucHanhTransaction_Tiet4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string connString = "Server=localhost;Database=LeThanhDinh_TapHoaPhoThiDb;Trusted_Connection=True;TrustServerCertificate=True;";

            Console.WriteLine("=== THỬ NGHIỆM ĐIỀU KHIỂN SQLTRANSACTION (BUỔI 5 - TIẾT 4) ===");
            Console.WriteLine("Đề tài: Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị\n");

            using (SqlConnection connection = new SqlConnection(connString))
            {
                connection.Open();

                // Đọc tồn kho ban đầu của SP 1 trước khi mở giao dịch để đối chiếu
                (string productName, int stockBefore) = GetProductStock(connection, 1);
                Console.WriteLine($"-> [TRƯỚC GIAO DỊCH] SP ID=1 ({productName}) | Tồn kho ban đầu: {stockBefore}");

                // 1. Khởi tạo SqlTransaction từ connection đã mở
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch (BeginTransaction)...");

                    // 2. Thao tác 1: Trừ 5 đơn vị tồn kho của Sản phẩm ID = 1 (Hợp lệ)
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (SqlCommand cmd1 = new SqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.Add("@Qty", SqlDbType.Int).Value = 5;
                        cmd1.Parameters.Add("@Id", SqlDbType.Int).Value = 1;

                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã trừ 5 đơn vị tồn kho SP 1 trong Transaction (Số dòng tác động: {r1}).");
                    }

                    // 3. Thao tác 2: Cố tình gây lỗi giả lập ở mặt hàng thứ 2 để kiểm chứng Rollback
                    Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");

                    // Giả lập tình huống kiểm tra logic bị lỗi: Ném ngoại lệ thủ công
                    bool isInventoryShortage = true; // Giả lập mặt hàng thứ 2 bị hết kho
                    if (isInventoryShortage)
                    {
                        throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                    }

                    // 4. Nếu chạy đến đây không có lỗi thì mới xác nhận lưu vĩnh viễn (Commit)
                    transaction.Commit();
                    Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                }
                catch (Exception ex)
                {
                    // 5. Khi bắt được bất kỳ lỗi nào -> Lập tức hoàn tác toàn bộ (Rollback)
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    try
                    {
                        transaction.Rollback();
                        Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                        Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP 1 không bị trừ!");
                    }
                    catch (Exception rollbackEx)
                    {
                        Console.WriteLine($"[LỖI NGHIÊM TRỌNG KHI ROLLBACK]: {rollbackEx.Message}");
                    }
                }

                // Kiểm chứng lại tồn kho SP 1 sau khi Rollback
                (_, int stockAfter) = GetProductStock(connection, 1);
                Console.WriteLine($"\n-> [SAU ROLLBACK] SP ID=1 ({productName}) | Tồn kho thực tế trên SQL Server: {stockAfter}");
                Console.WriteLine(stockBefore == stockAfter
                    ? "-> [XÁC NHẬN ACID]: Tồn kho giữ nguyên 100% — Rollback hoạt động chính xác!"
                    : "-> [CẢNH BÁO]: Tồn kho đã bị thay đổi!");
            }

            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("\n-> Nhấn phím bất kỳ để kết thúc Tiết 4...");
                Console.ReadKey();
            }
        }

        private static (string ProductName, int StockQuantity) GetProductStock(SqlConnection connection, int productId)
        {
            const string sql = "SELECT ProductName, StockQuantity FROM Products WHERE ProductId = @Id";
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string name = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!;
                        int stock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);
                        return (name, stock);
                    }
                }
            }
            return (string.Empty, 0);
        }
    }
}
