using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET: Lấy danh sách sản phẩm (hỗ trợ lọc theo từ khóa / mã vạch và danh mục)
        [HttpGet]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> GetAll([FromQuery] string? keyword, [FromQuery] int? categoryId)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(p => p.Barcode.Contains(kw) || p.ProductName.Contains(kw));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var list = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    p.CostPrice,
                    p.SellingPrice,
                    Price = p.SellingPrice,
                    p.StockQuantity,
                    p.Unit
                })
                .ToListAsync();

            return Ok(list);
        }

        // 2. GET: Lấy sản phẩm theo ID
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.ProductId == id)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    p.CostPrice,
                    p.SellingPrice,
                    Price = p.SellingPrice,
                    p.StockQuantity,
                    p.Unit
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            return Ok(product);
        }

        // 3. GET: Tra cứu sản phẩm theo mã vạch (Dùng cho quầy bán hàng POS)
        [HttpGet("barcode/{barcode}")]
        [Authorize(Roles = "Admin,Warehouse,Cashier")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            string code = barcode.Trim();
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.Barcode == code)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty,
                    p.CostPrice,
                    p.SellingPrice,
                    Price = p.SellingPrice,
                    p.StockQuantity,
                    p.Unit
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch '{code}'!" });
            }

            return Ok(product);
        }

        // 4. POST: Thêm sản phẩm mới (Chỉ Admin & Warehouse)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] ProductUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Barcode) || string.IsNullOrWhiteSpace(dto.ProductName))
            {
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });
            }

            string barcode = dto.Barcode.Trim();
            bool exists = await _context.Products.AnyAsync(p => p.Barcode == barcode);
            if (exists)
            {
                return Conflict(new { message = "Mã vạch sản phẩm đã tồn tại!" });
            }

            bool categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == dto.CategoryId);
            if (!categoryExists)
            {
                return BadRequest(new { message = "Danh mục sản phẩm không hợp lệ!" });
            }

            decimal sellingPrice = dto.SellingPrice > 0 ? dto.SellingPrice : dto.Price;
            decimal costPrice = dto.CostPrice > 0 ? dto.CostPrice : Math.Round(sellingPrice * 0.7m, 0);

            var product = new Product
            {
                Barcode = barcode,
                ProductName = dto.ProductName.Trim(),
                CategoryId = dto.CategoryId,
                CostPrice = costPrice,
                SellingPrice = sellingPrice,
                StockQuantity = Math.Max(0, dto.StockQuantity),
                Unit = string.IsNullOrWhiteSpace(dto.Unit) ? "Cái" : dto.Unit.Trim()
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, new
            {
                product.ProductId,
                product.Barcode,
                product.ProductName,
                product.CategoryId,
                product.CostPrice,
                product.SellingPrice,
                Price = product.SellingPrice,
                product.StockQuantity,
                product.Unit
            });
        }

        // 5. PUT: Cập nhật sản phẩm (Chỉ Admin & Warehouse)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductUpsertDto dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần cập nhật!" });
            }

            if (string.IsNullOrWhiteSpace(dto.Barcode) || string.IsNullOrWhiteSpace(dto.ProductName))
            {
                return BadRequest(new { message = "Mã vạch và tên sản phẩm không được để trống!" });
            }

            string barcode = dto.Barcode.Trim();
            bool duplicate = await _context.Products.AnyAsync(p => p.ProductId != id && p.Barcode == barcode);
            if (duplicate)
            {
                return Conflict(new { message = "Mã vạch đã thuộc về sản phẩm khác!" });
            }

            decimal sellingPrice = dto.SellingPrice > 0 ? dto.SellingPrice : dto.Price;
            product.Barcode = barcode;
            product.ProductName = dto.ProductName.Trim();
            product.CategoryId = dto.CategoryId;
            if (dto.CostPrice > 0)
            {
                product.CostPrice = dto.CostPrice;
            }
            product.SellingPrice = sellingPrice;
            product.StockQuantity = Math.Max(0, dto.StockQuantity);
            if (!string.IsNullOrWhiteSpace(dto.Unit))
            {
                product.Unit = dto.Unit.Trim();
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa sản phẩm (Chỉ Admin & Warehouse)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            bool hasOrderDetails = await _context.OrderDetails.AnyAsync(od => od.ProductId == id);
            if (hasOrderDetails)
            {
                return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh trong hóa đơn bán hàng!" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    public class ProductUpsertDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Unit { get; set; } = "Cái";
    }
}
