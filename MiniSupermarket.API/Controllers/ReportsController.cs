/*
 * Họ tên sinh viên: Lê Thanh Dinh
 * Mã sinh viên: 2124110222
 * Đề tài: Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị
 * Ngày tạo: 26/12/2026
 * Mô tả: Buổi 5 - Tiết 3: Controller ADO.NET thực thi Stored Procedure xuất báo cáo doanh thu ca bán
 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        // Dependency Injection lấy chuỗi kết nối từ appsettings.json
        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // GET: api/Reports/revenue-by-cashier
        // Chức năng: Gọi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            // 1. Khởi tạo SqlConnection trong khối using đảm bảo tự động đóng kết nối
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // 2. Gán CommandText là CHÍNH XÁC tên Stored Procedure trên SQL Server
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
                {
                    // 3. ĐIỂM KỸ THUẬT QUAN TRỌNG: Thiết lập CommandType là StoredProcedure
                    // Nếu thiếu dòng này, SQL Server sẽ hiểu nhầm đây là chuỗi SQL thường và báo lỗi cú pháp!
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        // 4. Mở kết nối vật lý tới SQL Server
                        connection.Open();

                        // 5. Thực thi bằng ExecuteReader(): Nhận về luồng dữ liệu forward-only
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // 6. Vòng lặp đọc từng dòng kết quả của Stored Procedure
                            while (reader.Read())
                            {
                                // Ánh xạ từng cột dữ liệu từ reader vào đối tượng DTO (xử lý an toàn DBNull.Value)
                                var item = new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"] != DBNull.Value
                                        ? reader["CashierUsername"].ToString() ?? string.Empty
                                        : string.Empty,
                                    TotalOrders = reader["TotalOrders"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalOrders"])
                                        : 0,
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["TotalRevenue"])
                                        : 0m,
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                        : 0
                                };
                                reportList.Add(item);
                            }
                        } // reader tự động Close() tại đây
                    }
                    catch (SqlException ex)
                    {
                        // Bắt lỗi nếu quên tạo Stored Procedure trên CSDL hoặc sai chuỗi kết nối
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                        });
                    }
                }
            } // connection tự động Close() và Dispose() tại đây

            // 7. Trả về mã 200 OK kèm danh sách báo cáo đã tổng hợp
            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.1: GET api/Reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31
        // Chức năng: Gọi Stored Procedure sp_GetRevenueByDateRange có 2 tham số ngày
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            DateTime start = fromDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime end = toDate ?? DateTime.Now;

            if (end.TimeOfDay == TimeSpan.Zero)
            {
                end = end.Date.AddDays(1).AddSeconds(-1);
            }

            if (start > end)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Ngày bắt đầu (fromDate) không được lớn hơn ngày kết thúc (toDate)!"
                });
            }

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = start;
                    command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = end;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportList.Add(new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"] != DBNull.Value
                                        ? reader["CashierUsername"].ToString() ?? string.Empty
                                        : string.Empty,
                                    TotalOrders = reader["TotalOrders"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalOrders"])
                                        : 0,
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                        ? Convert.ToDecimal(reader["TotalRevenue"])
                                        : 0m,
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                        ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                        : 0
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure sp_GetRevenueByDateRange: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                fromDate = start.ToString("yyyy-MM-dd HH:mm:ss"),
                toDate = end.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.2: GET api/Reports/top5-selling-products
        // Chức năng: Gọi Stored Procedure sp_GetTop5SellingProducts thống kê Top 5 bán chạy
        // =========================================================================
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topProducts = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                topProducts.Add(new TopSellingProductDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"] != DBNull.Value ? reader["Barcode"].ToString() ?? string.Empty : string.Empty,
                                    ProductName = reader["ProductName"] != DBNull.Value ? reader["ProductName"].ToString() ?? string.Empty : string.Empty,
                                    Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m,
                                    TotalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value ? Convert.ToInt32(reader["TotalQuantitySold"]) : 0,
                                    TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure sp_GetTop5SellingProducts: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalItems = topProducts.Count,
                data = topProducts
            });
        }
    }
}
