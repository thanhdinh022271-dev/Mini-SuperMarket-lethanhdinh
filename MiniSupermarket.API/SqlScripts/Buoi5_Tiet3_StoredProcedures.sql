-- =========================================================================
-- Họ tên sinh viên: Lê Thanh Dinh
-- Mã sinh viên: 2124110222
-- Đề tài: Thiết kế và Thi công Phần mềm Quản lý Cửa hàng Tiện lợi thông minh -- Tạp hóa Phố Thị
-- Buổi 5 - Tiết 3: Tối ưu truy vấn với Stored Procedure & Báo cáo Doanh thu ca bán lẻ
-- Cơ sở dữ liệu: LeThanhDinh_TapHoaPhoThiDb
-- =========================================================================

USE LeThanhDinh_TapHoaPhoThiDb;
GO

-- =========================================================================
-- 1. STORED PROCEDURE CHÍNH: sp_GetRevenueByCashier
-- Thống kê tổng hợp doanh thu, số hóa đơn và điểm thưởng theo từng thu ngân
-- =========================================================================
IF OBJECT_ID('dbo.sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByCashier;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    -- SET NOCOUNT ON: Ngăn SQL Server gửi thông báo số dòng bị ảnh hưởng (DoneInProc)
    -- Giúp tối ưu tốc độ truyền gói tin qua mạng cho SqlDataReader
    SET NOCOUNT ON;

    -- Truy vấn gom nhóm theo tên đăng nhập thu ngân (CashierUsername)
    -- Tính tổng hóa đơn, tổng doanh thu và tổng điểm thưởng đã phát hành
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM dbo.Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC; -- Sắp xếp doanh thu từ cao xuống thấp
END
GO

-- =========================================================================
-- 2. BÀI TẬP 3.1: sp_GetRevenueByDateRange
-- Báo cáo doanh thu theo khoảng thời gian (@FromDate .. @ToDate)
-- =========================================================================
IF OBJECT_ID('dbo.sp_GetRevenueByDateRange', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate   DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM dbo.Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- =========================================================================
-- 3. BÀI TẬP 3.2: sp_GetTop5SellingProducts
-- Thống kê Top 5 sản phẩm bán chạy nhất tại Tạp hóa Phố Thị
-- =========================================================================
IF OBJECT_ID('dbo.sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        p.SellingPrice AS Price,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM dbo.OrderDetails od
    INNER JOIN dbo.Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName, p.SellingPrice
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
END
GO
