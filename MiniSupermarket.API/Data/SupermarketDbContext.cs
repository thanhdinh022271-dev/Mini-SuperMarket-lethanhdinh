using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo đủ 6 bảng theo lược đồ chuẩn
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. BẢNG USERS (15 Nhân viên & Phân quyền)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "123456", FullName = "Lê Thanh Dinh", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "admin02", PasswordHash = "123456", FullName = "Nguyễn Hoàng Minh", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "123456", FullName = "Trần Thị Thu Hà", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "123456", FullName = "Phạm Ngọc Ánh", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "123456", FullName = "Võ Minh Tuấn", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "123456", FullName = "Đặng Thùy Linh", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "123456", FullName = "Bùi Quốc Bảo", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier06", PasswordHash = "123456", FullName = "Huỳnh Thanh Trúc", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier07", PasswordHash = "123456", FullName = "Ngô Gia Huy", Role = "Cashier", IsActive = false },
                new User { UserId = 10, Username = "warehouse01", PasswordHash = "123456", FullName = "Đỗ Văn Hùng", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "warehouse02", PasswordHash = "123456", FullName = "Lý Thị Mai Phương", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse03", PasswordHash = "123456", FullName = "Trịnh Công Sơn", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "warehouse04", PasswordHash = "123456", FullName = "Phan Hữu Phước", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "warehouse05", PasswordHash = "123456", FullName = "Dương Ngọc Diệp", Role = "Warehouse", IsActive = false },
                new User { UserId = 15, Username = "supervisor01", PasswordHash = "123456", FullName = "Hoàng Anh Tuấn", Role = "Admin", IsActive = true }
            );

            // 2. BẢNG CATEGORIES (15 Nhóm hàng Tạp hóa Phố Thị)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Thức ăn nhanh & Đồ ăn tiện lợi", Description = "Cơm nắm, bánh mì tươi, xúc xích, sandwich chế biến sẵn" },
                new Category { CategoryId = 2, CategoryName = "Đồ uống & Cà phê mang đi", Description = "Nước suối, nước tăng lực, trà đóng chai, cà phê lon/pha sẵn" },
                new Category { CategoryId = 3, CategoryName = "Sữa, Kem & Chế phẩm từ sữa", Description = "Sữa tươi tiệt trùng, sữa chua uống, kem cây, phô mai" },
                new Category { CategoryId = 4, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack khoai tây, bánh quy, kẹo dẻo, hạt dinh dưỡng" },
                new Category { CategoryId = 5, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ly, phở gói, cháo ăn liền, miến hộp" },
                new Category { CategoryId = 6, CategoryName = "Hóa mỹ phẩm & Chăm sóc cá nhân", Description = "Khăn giấy ướt, bàn chải, kem đánh răng, dầu gội gói" },
                new Category { CategoryId = 7, CategoryName = "Gia vị & Dầu ăn gia đình", Description = "Nước mắm, nước tương, hạt nêm, dầu thực vật, đường muối" },
                new Category { CategoryId = 8, CategoryName = "Đồ dùng gia đình & Tiện ích đô thị", Description = "Túi đựng rác, pin tiểu, bật lửa, áo mưa tiện lợi, khẩu trang" },
                new Category { CategoryId = 9, CategoryName = "Trái cây tươi & Nông sản đóng hộp", Description = "Trái cây cắt sẵn, chuối tươi, táo nhập khẩu, ngô ngọt đóng hộp" },
                new Category { CategoryId = 10, CategoryName = "Thực phẩm đông lạnh & Chế biến", Description = "Xúc xích tiệt trùng, cá viên, há cảo, bánh bao đông lạnh" },
                new Category { CategoryId = 11, CategoryName = "Ngũ cốc & Đồ uống dinh dưỡng", Description = "Yến mạch, ngũ cốc ăn sáng, sữa đậu nành, nước yến" },
                new Category { CategoryId = 12, CategoryName = "Văn phòng phẩm & Học cụ", Description = "Bút bi, vở học sinh, băng keo, kéo văn phòng, sổ tay" },
                new Category { CategoryId = 13, CategoryName = "Chăm sóc mẹ và bé", Description = "Tã giấy gói nhỏ, sữa bột pha sẵn, khăn khô đa năng" },
                new Category { CategoryId = 14, CategoryName = "Bia & Đồ uống có cồn nhẹ", Description = "Bia lon các loại, nước trái cây lên men nồng độ nhẹ" },
                new Category { CategoryId = 15, CategoryName = "Hàng khuyến mãi & Combo Phố Thị", Description = "Các gói combo tiết kiệm bữa sáng và đồ dùng thiết yếu" }
            );

            // 3. BẢNG PRODUCTS (15 Sản phẩm)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936011110011", ProductName = "Cơm nắm cá hồi Teriyaki Phố Thị", CategoryId = 1, CostPrice = 12000m, SellingPrice = 18000m, StockQuantity = 45, Unit = "Gói" },
                new Product { ProductId = 2, Barcode = "8934588012112", ProductName = "Cà phê sữa đá lon Highlands 235ml", CategoryId = 2, CostPrice = 10500m, SellingPrice = 15000m, StockQuantity = 80, Unit = "Lon" },
                new Product { ProductId = 3, Barcode = "8934673100125", ProductName = "Sữa tươi tiệt trùng Vinamilk 100% 180ml", CategoryId = 3, CostPrice = 6200m, SellingPrice = 8500m, StockQuantity = 120, Unit = "Hộp" },
                new Product { ProductId = 4, Barcode = "8936036021148", ProductName = "Snack khoai tây Lay's vị tự nhiên 52g", CategoryId = 4, CostPrice = 8000m, SellingPrice = 12000m, StockQuantity = 65, Unit = "Gói" },
                new Product { ProductId = 5, Barcode = "8934563138165", ProductName = "Mì ly Hảo Hảo tôm chua cay 67g", CategoryId = 5, CostPrice = 6500m, SellingPrice = 10000m, StockQuantity = 95, Unit = "Ly" },
                new Product { ProductId = 6, Barcode = "8934868152341", ProductName = "Khăn giấy ướt bỏ túi Puri 10 tờ", CategoryId = 6, CostPrice = 3500m, SellingPrice = 6000m, StockQuantity = 110, Unit = "Gói" },
                new Product { ProductId = 7, Barcode = "8934602001071", ProductName = "Nước mắm Nam Ngư Đệ Nhị 500ml", CategoryId = 7, CostPrice = 19000m, SellingPrice = 26000m, StockQuantity = 40, Unit = "Chai" },
                new Product { ProductId = 8, Barcode = "8935001245789", ProductName = "Vỉ 2 viên pin tiểu AA Energizer", CategoryId = 8, CostPrice = 15000m, SellingPrice = 22000m, StockQuantity = 50, Unit = "Vỉ" },
                new Product { ProductId = 9, Barcode = "8936123450091", ProductName = "Hộp trái cây cắt sẵn Mix Tươi Mát 250g", CategoryId = 9, CostPrice = 16000m, SellingPrice = 25000m, StockQuantity = 20, Unit = "Hộp" },
                new Product { ProductId = 10, Barcode = "8934712005514", ProductName = "Xúc xích tiệt trùng Vissan 5 cây 200g", CategoryId = 10, CostPrice = 17500m, SellingPrice = 24000m, StockQuantity = 55, Unit = "Gói" },
                new Product { ProductId = 11, Barcode = "8934680011228", ProductName = "Sữa đậu nành Fami nguyên chất 200ml", CategoryId = 11, CostPrice = 4200m, SellingPrice = 6000m, StockQuantity = 140, Unit = "Hộp" },
                new Product { ProductId = 12, Barcode = "8935001812345", ProductName = "Bút bi Thiên Long TL-027 mực xanh", CategoryId = 12, CostPrice = 3000m, SellingPrice = 5000m, StockQuantity = 150, Unit = "Cây" },
                new Product { ProductId = 13, Barcode = "8934868119900", ProductName = "Sữa bột pha sẵn Similac 180ml", CategoryId = 13, CostPrice = 13000m, SellingPrice = 17500m, StockQuantity = 48, Unit = "Hộp" },
                new Product { ProductId = 14, Barcode = "8934822101336", ProductName = "Bia Tiger Crystal lon cao 330ml", CategoryId = 14, CostPrice = 14500m, SellingPrice = 19500m, StockQuantity = 72, Unit = "Lon" },
                new Product { ProductId = 15, Barcode = "8936011119999", ProductName = "Combo Bữa Sáng Phố Thị (Cơm nắm + Cà phê)", CategoryId = 15, CostPrice = 21000m, SellingPrice = 29000m, StockQuantity = 30, Unit = "Combo" }
            );

            // 4. BẢNG CUSTOMERS (15 Khách hàng thân thiết)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901122334", Address = "12 Nguyễn Huệ, Phường Sài Gòn, TP.HCM", RewardPoints = 180, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích Ngọc", PhoneNumber = "0918877665", Address = "45 Lê Lợi, Phường Sài Gòn, TP.HCM", RewardPoints = 75, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn Cường", PhoneNumber = "0983344556", Address = "78 Hai Bà Trưng, Phường Xuân Hòa, TP.HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Điện Biên Phủ, Phường Gia Định, TP.HCM", RewardPoints = 540, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "33 Phan Xích Long, Phường Cầu Kiệu, TP.HCM", RewardPoints = 90, MembershipRank = "Bạc" },
                new Customer { CustomerId = 6, CustomerName = "Đặng Minh Khoa", PhoneNumber = "0937112244", Address = "215 Võ Văn Ngân, Phường Thủ Đức, TP.HCM", RewardPoints = 220, MembershipRank = "Vàng" },
                new Customer { CustomerId = 7, CustomerName = "Bùi Thị Thanh Thảo", PhoneNumber = "0974223355", Address = "89 Quang Trung, Phường Gò Vấp, TP.HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Huỳnh Quốc Việt", PhoneNumber = "0912334466", Address = "14 Nguyễn Thị Minh Khai, Phường Sài Gòn, TP.HCM", RewardPoints = 610, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 9, CustomerName = "Ngô Thị Kim Yến", PhoneNumber = "0903445577", Address = "56 Cách Mạng Tháng 8, Phường Hòa Hưng, TP.HCM", RewardPoints = 65, MembershipRank = "Bạc" },
                new Customer { CustomerId = 10, CustomerName = "Đỗ Hoàng Long", PhoneNumber = "0945556688", Address = "190 Hoàng Văn Thụ, Phường Tân Sơn Nhất, TP.HCM", RewardPoints = 25, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 11, CustomerName = "Lý Minh Thư", PhoneNumber = "0966778899", Address = "77 Trần Hưng Đạo, Phường An Đông, TP.HCM", RewardPoints = 310, MembershipRank = "Vàng" },
                new Customer { CustomerId = 12, CustomerName = "Trịnh Gia Hân", PhoneNumber = "0908119922", Address = "240 Lê Văn Sỹ, Phường Nhiêu Lộc, TP.HCM", RewardPoints = 40, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 13, CustomerName = "Phan Tuấn Kiệt", PhoneNumber = "0919228833", Address = "15 Nguyễn Hữu Cảnh, Phường Thạnh Mỹ Tây, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Dương Thị Mỹ Linh", PhoneNumber = "0987337744", Address = "62 Đỗ Xuân Hợp, Phường Phước Long, TP.HCM", RewardPoints = 480, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 15, CustomerName = "Hoàng Đức Anh", PhoneNumber = "0932446655", Address = "310 Trường Chinh, Phường Tây Thạnh, TP.HCM", RewardPoints = 10, MembershipRank = "Chuẩn" }
            );

            // 5. BẢNG ORDERS (15 Hóa đơn bán hàng)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD-20261201-001", CreatedDate = new DateTime(2026, 12, 1, 8, 15, 0), CashierUsername = "cashier01", CustomerId = 1, TotalItems = 1, FinalAmount = 18000m, RewardPoints = 1 },
                new Order { OrderId = 2, OrderCode = "HD-20261201-002", CreatedDate = new DateTime(2026, 12, 1, 9, 30, 0), CashierUsername = "cashier01", CustomerId = 2, TotalItems = 3, FinalAmount = 25500m, RewardPoints = 2 },
                new Order { OrderId = 3, OrderCode = "HD-20261202-003", CreatedDate = new DateTime(2026, 12, 2, 11, 10, 0), CashierUsername = "cashier02", CustomerId = 3, TotalItems = 2, FinalAmount = 24000m, RewardPoints = 2 },
                new Order { OrderId = 4, OrderCode = "HD-20261202-004", CreatedDate = new DateTime(2026, 12, 2, 14, 45, 0), CashierUsername = "cashier02", CustomerId = 4, TotalItems = 3, FinalAmount = 30000m, RewardPoints = 3 },
                new Order { OrderId = 5, OrderCode = "HD-20261203-005", CreatedDate = new DateTime(2026, 12, 3, 16, 20, 0), CashierUsername = "cashier03", CustomerId = 5, TotalItems = 2, FinalAmount = 12000m, RewardPoints = 1 },
                new Order { OrderId = 6, OrderCode = "HD-20261204-006", CreatedDate = new DateTime(2026, 12, 4, 10, 5, 0), CashierUsername = "cashier03", CustomerId = 6, TotalItems = 2, FinalAmount = 52000m, RewardPoints = 5 },
                new Order { OrderId = 7, OrderCode = "HD-20261205-007", CreatedDate = new DateTime(2026, 12, 5, 17, 40, 0), CashierUsername = "cashier04", CustomerId = 7, TotalItems = 2, FinalAmount = 44000m, RewardPoints = 4 },
                new Order { OrderId = 8, OrderCode = "HD-20261206-008", CreatedDate = new DateTime(2026, 12, 6, 8, 50, 0), CashierUsername = "cashier04", CustomerId = 8, TotalItems = 2, FinalAmount = 50000m, RewardPoints = 5 },
                new Order { OrderId = 9, OrderCode = "HD-20261207-009", CreatedDate = new DateTime(2026, 12, 7, 19, 15, 0), CashierUsername = "cashier05", CustomerId = 9, TotalItems = 2, FinalAmount = 48000m, RewardPoints = 4 },
                new Order { OrderId = 10, OrderCode = "HD-20261208-010", CreatedDate = new DateTime(2026, 12, 8, 12, 25, 0), CashierUsername = "cashier05", CustomerId = 10, TotalItems = 4, FinalAmount = 24000m, RewardPoints = 2 },
                new Order { OrderId = 11, OrderCode = "HD-20261209-011", CreatedDate = new DateTime(2026, 12, 9, 15, 10, 0), CashierUsername = "cashier06", CustomerId = 11, TotalItems = 5, FinalAmount = 25000m, RewardPoints = 2 },
                new Order { OrderId = 12, OrderCode = "HD-20261210-012", CreatedDate = new DateTime(2026, 12, 10, 18, 0, 0), CashierUsername = "cashier06", CustomerId = 12, TotalItems = 2, FinalAmount = 35000m, RewardPoints = 3 },
                new Order { OrderId = 13, OrderCode = "HD-20261211-013", CreatedDate = new DateTime(2026, 12, 11, 20, 30, 0), CashierUsername = "cashier07", CustomerId = 13, TotalItems = 3, FinalAmount = 58500m, RewardPoints = 5 },
                new Order { OrderId = 14, OrderCode = "HD-20261212-014", CreatedDate = new DateTime(2026, 12, 12, 7, 45, 0), CashierUsername = "cashier01", CustomerId = 14, TotalItems = 2, FinalAmount = 58000m, RewardPoints = 5 },
                new Order { OrderId = 15, OrderCode = "HD-20261212-015", CreatedDate = new DateTime(2026, 12, 12, 13, 15, 0), CashierUsername = "cashier02", CustomerId = 15, TotalItems = 2, FinalAmount = 36000m, RewardPoints = 3 }
            );

            // 6. BẢNG ORDERDETAILS (15 Chi tiết hóa đơn)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 18000m, LineTotal = 18000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 3, Quantity = 3, UnitPrice = 8500m, LineTotal = 25500m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 4, Quantity = 2, UnitPrice = 12000m, LineTotal = 24000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 5, Quantity = 3, UnitPrice = 10000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 6, Quantity = 2, UnitPrice = 6000m, LineTotal = 12000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 7, Quantity = 2, UnitPrice = 26000m, LineTotal = 52000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 8, Quantity = 2, UnitPrice = 22000m, LineTotal = 44000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 9, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 10, Quantity = 2, UnitPrice = 24000m, LineTotal = 48000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 11, Quantity = 4, UnitPrice = 6000m, LineTotal = 24000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 12, Quantity = 5, UnitPrice = 5000m, LineTotal = 25000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 13, Quantity = 2, UnitPrice = 17500m, LineTotal = 35000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 14, Quantity = 3, UnitPrice = 19500m, LineTotal = 58500m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 15, Quantity = 2, UnitPrice = 29000m, LineTotal = 58000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 1, Quantity = 2, UnitPrice = 18000m, LineTotal = 36000m }
            );
        }
    }
}