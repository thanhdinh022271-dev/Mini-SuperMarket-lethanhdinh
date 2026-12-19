using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.Security.Claims;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. POST: Thanh toán giỏ hàng POS (Admin & Cashier)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            string cashierUsername = !string.IsNullOrWhiteSpace(request.CashierUsername)
                ? request.CashierUsername.Trim()
                : (User.FindFirstValue(ClaimTypes.Name) ?? "cashier01");

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    string phone = request.CustomerPhone.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                }

                int totalItems = 0;
                decimal finalAmount = 0m;
                var orderDetails = new List<OrderDetail>();

                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
                    }

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });
                    }

                    decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : product.SellingPrice;
                    decimal lineTotal = unitPrice * item.Quantity;

                    product.StockQuantity -= item.Quantity;
                    totalItems += item.Quantity;
                    finalAmount += lineTotal;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                int rewardPoints = (int)(finalAmount / 10000m);

                var order = new Order
                {
                    OrderCode = $"HD-{DateTime.Now:yyyyMMdd-HHmmss}",
                    CreatedDate = DateTime.Now,
                    CashierUsername = cashierUsername,
                    CustomerId = customer?.CustomerId,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = rewardPoints,
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);

                if (customer != null)
                {
                    customer.RewardPoints += rewardPoints;
                    customer.MembershipRank = customer.RewardPoints >= 500 ? "Bạch Kim"
                        : customer.RewardPoints >= 150 ? "Vàng"
                        : customer.RewardPoints >= 50 ? "Bạc"
                        : "Chuẩn";
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    order.OrderId,
                    order.OrderCode,
                    order.CreatedDate,
                    order.CashierUsername,
                    CustomerName = customer?.CustomerName ?? "Khách vãng lai",
                    order.TotalItems,
                    order.FinalAmount,
                    order.RewardPoints
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi khi thanh toán hóa đơn: " + ex.Message });
            }
        }

        // 2. GET: Báo cáo doanh thu nhanh theo ngày hoặc toàn bộ (Chỉ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date, [FromQuery] bool allTime = false)
        {
            var ordersQuery = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails!)
                .ThenInclude(od => od.Product)
                .AsQueryable();

            DateTime targetDate = (date ?? DateTime.Today).Date;
            if (!allTime)
            {
                DateTime nextDay = targetDate.AddDays(1);
                ordersQuery = ordersQuery.Where(o => o.CreatedDate >= targetDate && o.CreatedDate < nextDay);
            }

            var orders = await ordersQuery
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            int totalOrders = orders.Count;
            decimal totalRevenue = orders.Sum(o => o.FinalAmount);

            var bestSeller = orders
                .SelectMany(o => o.OrderDetails ?? Enumerable.Empty<OrderDetail>())
                .GroupBy(od => od.Product != null ? od.Product.ProductName : $"SP #{od.ProductId}")
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQuantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .FirstOrDefault();

            return Ok(new
            {
                ReportDate = targetDate,
                AllTime = allTime,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSellerName = bestSeller != null ? bestSeller.ProductName : "Chưa có dữ liệu",
                BestSellerQuantity = bestSeller?.TotalQuantity ?? 0,
                Orders = orders.Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    o.CashierUsername,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.TotalItems,
                    o.FinalAmount
                }).ToList()
            });
        }
    }

    public class CheckoutRequestDto
    {
        public string? CashierUsername { get; set; }
        public string? CustomerPhone { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
