using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding) cho đề tài Tạp hóa Phố Thị
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Nạp sẵn 5 nhóm hàng đặc trưng của Cửa hàng Tiện lợi Tạp hóa Phố Thị
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Thức ăn nhanh & Đồ ăn tiện lợi", Description = "Cơm nắm, bánh mì tươi, xúc xích, mì ly, đồ ăn chế biến sẵn" },
                new Category { CategoryId = 2, CategoryName = "Đồ uống & Cà phê mang đi", Description = "Nước suối, nước tăng lực, trà đóng chai, cà phê lon/pha sẵn" },
                new Category { CategoryId = 3, CategoryName = "Sữa, Kem & Đồ ăn vặt", Description = "Sữa tươi tiệt trùng, sữa chua uống, snack, bánh quy, kem" },
                new Category { CategoryId = 4, CategoryName = "Hóa mỹ phẩm & Chăm sóc cá nhân", Description = "Khăn giấy ướt, bàn chải, kem đánh răng, dầu gội gói, khẩu trang" },
                new Category { CategoryId = 5, CategoryName = "Nhu yếu phẩm & Tiện ích đô thị", Description = "Gia vị cơ bản, túi rác, pin, bật lửa, văn phòng phẩm nhỏ" }
            );

            // 2. Nạp sẵn 5 sản phẩm mẫu tương ứng với 5 nhóm hàng trên
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8936011110011", ProductName = "Cơm nắm cá hồi Teriyaki", Price = 18000m, StockQuantity = 25, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8934588012112", ProductName = "Cà phê sữa đá lon Highlands 235ml", Price = 15000m, StockQuantity = 60, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8934673100125", ProductName = "Sữa tươi tiệt trùng Vinamilk 100% 180ml", Price = 8500m, StockQuantity = 100, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8934868152341", ProductName = "Khăn giấy ướt bỏ túi 10 tờ", Price = 6000m, StockQuantity = 80, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8935001245789", ProductName = "Vỉ 2 viên pin tiểu AA Energizer", Price = 22000m, StockQuantity = 40, CategoryId = 5 }
            );

            // 3. Nạp sẵn 3 khách hàng thân thiết mẫu
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    CustomerId = 1,
                    CustomerName = "Nguyễn Văn A",
                    PhoneNumber = "0901122334",
                    Address = "12 Nguyễn Huệ, TP.HCM",
                    MembershipRank = "Vàng",
                    RewardPoints = 150
                },
                new Customer
                {
                    CustomerId = 2,
                    CustomerName = "Trần Thị B",
                    PhoneNumber = "0918877665",
                    Address = "45 Lê Lợi, TP.HCM",
                    MembershipRank = "Bạc",
                    RewardPoints = 50
                },
                new Customer
                {
                    CustomerId = 3,
                    CustomerName = "Lê Văn C",
                    PhoneNumber = "0983344556",
                    Address = "78 Hai Bà Trưng, TP.HCM",
                    MembershipRank = "Chuẩn",
                    RewardPoints = 10
                }
            );
        }
    }
}