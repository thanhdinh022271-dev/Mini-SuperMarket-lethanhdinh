using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedFullSixTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Products",
                newName: "SellingPrice");

            migrationBuilder.AddColumn<decimal>(
                name: "CostPrice",
                table: "Products",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Products",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "Description",
                value: "Cơm nắm, bánh mì tươi, xúc xích, sandwich chế biến sẵn");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa, Kem & Chế phẩm từ sữa", "Sữa tươi tiệt trùng, sữa chua uống, kem cây, phô mai" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Bánh kẹo & Đồ ăn vặt", "Snack khoai tây, bánh quy, kẹo dẻo, hạt dinh dưỡng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mì gói & Thực phẩm ăn liền", "Mì ly, phở gói, cháo ăn liền, miến hộp" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Hóa mỹ phẩm & Chăm sóc cá nhân", "Khăn giấy ướt, bàn chải, kem đánh răng, dầu gội gói" },
                    { 7, "Gia vị & Dầu ăn gia đình", "Nước mắm, nước tương, hạt nêm, dầu thực vật, đường muối" },
                    { 8, "Đồ dùng gia đình & Tiện ích đô thị", "Túi đựng rác, pin tiểu, bật lửa, áo mưa tiện lợi, khẩu trang" },
                    { 9, "Trái cây tươi & Nông sản đóng hộp", "Trái cây cắt sẵn, chuối tươi, táo nhập khẩu, ngô ngọt đóng hộp" },
                    { 10, "Thực phẩm đông lạnh & Chế biến", "Xúc xích tiệt trùng, cá viên, há cảo, bánh bao đông lạnh" },
                    { 11, "Ngũ cốc & Đồ uống dinh dưỡng", "Yến mạch, ngũ cốc ăn sáng, sữa đậu nành, nước yến" },
                    { 12, "Văn phòng phẩm & Học cụ", "Bút bi, vở học sinh, băng keo, kéo văn phòng, sổ tay" },
                    { 13, "Chăm sóc mẹ và bé", "Tã giấy gói nhỏ, sữa bột pha sẵn, khăn khô đa năng" },
                    { 14, "Bia & Đồ uống có cồn nhẹ", "Bia lon các loại, nước trái cây lên men nồng độ nhẹ" },
                    { 15, "Hàng khuyến mãi & Combo Phố Thị", "Các gói combo tiết kiệm bữa sáng và đồ dùng thiết yếu" }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "RewardPoints" },
                values: new object[] { "12 Nguyễn Huệ, Quận 1, TP.HCM", "Nguyễn Văn An", 180 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "RewardPoints" },
                values: new object[] { "45 Lê Lợi, Quận 1, TP.HCM", "Trần Thị Bích Ngọc", 75 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "RewardPoints" },
                values: new object[] { "78 Hai Bà Trưng, Quận 3, TP.HCM", "Lê Văn Cường", 15 });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "102 Điện Biên Phủ, Bình Thạnh, TP.HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 540 },
                    { 5, "33 Phan Xích Long, Phú Nhuận, TP.HCM", "Võ Thành Nam", "Bạc", "0909567890", 90 },
                    { 6, "215 Võ Văn Ngân, Thủ Đức, TP.HCM", "Đặng Minh Khoa", "Vàng", "0937112244", 220 },
                    { 7, "89 Quang Trung, Gò Vấp, TP.HCM", "Bùi Thị Thanh Thảo", "Chuẩn", "0974223355", 30 },
                    { 8, "14 Nguyễn Thị Minh Khai, Quận 1, TP.HCM", "Huỳnh Quốc Việt", "Bạch Kim", "0912334466", 610 },
                    { 9, "56 Cách Mạng Tháng 8, Quận 10, TP.HCM", "Ngô Thị Kim Yến", "Bạc", "0903445577", 65 },
                    { 10, "190 Hoàng Văn Thụ, Tân Bình, TP.HCM", "Đỗ Hoàng Long", "Chuẩn", "0945556688", 25 },
                    { 11, "77 Trần Hưng Đạo, Quận 5, TP.HCM", "Lý Minh Thư", "Vàng", "0966778899", 310 },
                    { 12, "240 Lê Văn Sỹ, Quận 3, TP.HCM", "Trịnh Gia Hân", "Chuẩn", "0908119922", 40 },
                    { 13, "15 Nguyễn Hữu Cảnh, Bình Thạnh, TP.HCM", "Phan Tuấn Kiệt", "Bạc", "0919228833", 120 },
                    { 14, "62 Đỗ Xuân Hợp, Thủ Đức, TP.HCM", "Dương Thị Mỹ Linh", "Bạch Kim", "0987337744", 480 },
                    { 15, "310 Trường Chinh, Tân Phú, TP.HCM", "Hoàng Đức Anh", "Chuẩn", "0932446655", 10 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 8, 15, 0, 0, DateTimeKind.Unspecified), 1, 18000m, "HD-20261201-001", 1, 1 },
                    { 2, "cashier01", new DateTime(2026, 12, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), 2, 25500m, "HD-20261201-002", 2, 3 },
                    { 3, "cashier02", new DateTime(2026, 12, 2, 11, 10, 0, 0, DateTimeKind.Unspecified), 3, 24000m, "HD-20261202-003", 2, 2 }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "CostPrice", "ProductName", "StockQuantity", "Unit" },
                values: new object[] { 12000m, "Cơm nắm cá hồi Teriyaki Phố Thị", 45, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "CostPrice", "StockQuantity", "Unit" },
                values: new object[] { 10500m, 80, "Lon" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "CostPrice", "StockQuantity", "Unit" },
                values: new object[] { 6200m, 120, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8936036021148", 8000m, "Snack khoai tây Lay's vị tự nhiên 52g", 12000m, 65, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "8934563138165", 6500m, "Mì ly Hảo Hảo tôm chua cay 67g", 10000m, 95, "Ly" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Lê Thanh Dinh", true, "123456", "Admin", "admin" },
                    { 2, "Nguyễn Hoàng Minh", true, "123456", "Admin", "admin02" },
                    { 3, "Trần Thị Thu Hà", true, "123456", "Cashier", "cashier01" },
                    { 4, "Phạm Ngọc Ánh", true, "123456", "Cashier", "cashier02" },
                    { 5, "Võ Minh Tuấn", true, "123456", "Cashier", "cashier03" },
                    { 6, "Đặng Thùy Linh", true, "123456", "Cashier", "cashier04" },
                    { 7, "Bùi Quốc Bảo", true, "123456", "Cashier", "cashier05" },
                    { 8, "Huỳnh Thanh Trúc", true, "123456", "Cashier", "cashier06" },
                    { 9, "Ngô Gia Huy", false, "123456", "Cashier", "cashier07" },
                    { 10, "Đỗ Văn Hùng", true, "123456", "Warehouse", "warehouse01" },
                    { 11, "Lý Thị Mai Phương", true, "123456", "Warehouse", "warehouse02" },
                    { 12, "Trịnh Công Sơn", true, "123456", "Warehouse", "warehouse03" },
                    { 13, "Phan Hữu Phước", true, "123456", "Warehouse", "warehouse04" },
                    { 14, "Dương Ngọc Diệp", false, "123456", "Warehouse", "warehouse05" },
                    { 15, "Hoàng Anh Tuấn", true, "123456", "Admin", "supervisor01" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 18000m, 1, 1, 1, 18000m },
                    { 2, 25500m, 2, 3, 3, 8500m },
                    { 3, 24000m, 3, 4, 2, 12000m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 4, "cashier02", new DateTime(2026, 12, 2, 14, 45, 0, 0, DateTimeKind.Unspecified), 4, 30000m, "HD-20261202-004", 3, 3 },
                    { 5, "cashier03", new DateTime(2026, 12, 3, 16, 20, 0, 0, DateTimeKind.Unspecified), 5, 12000m, "HD-20261203-005", 1, 2 },
                    { 6, "cashier03", new DateTime(2026, 12, 4, 10, 5, 0, 0, DateTimeKind.Unspecified), 6, 52000m, "HD-20261204-006", 5, 2 },
                    { 7, "cashier04", new DateTime(2026, 12, 5, 17, 40, 0, 0, DateTimeKind.Unspecified), 7, 44000m, "HD-20261205-007", 4, 2 },
                    { 8, "cashier04", new DateTime(2026, 12, 6, 8, 50, 0, 0, DateTimeKind.Unspecified), 8, 50000m, "HD-20261206-008", 5, 2 },
                    { 9, "cashier05", new DateTime(2026, 12, 7, 19, 15, 0, 0, DateTimeKind.Unspecified), 9, 48000m, "HD-20261207-009", 4, 2 },
                    { 10, "cashier05", new DateTime(2026, 12, 8, 12, 25, 0, 0, DateTimeKind.Unspecified), 10, 24000m, "HD-20261208-010", 2, 4 },
                    { 11, "cashier06", new DateTime(2026, 12, 9, 15, 10, 0, 0, DateTimeKind.Unspecified), 11, 25000m, "HD-20261209-011", 2, 5 },
                    { 12, "cashier06", new DateTime(2026, 12, 10, 18, 0, 0, 0, DateTimeKind.Unspecified), 12, 35000m, "HD-20261210-012", 3, 2 },
                    { 13, "cashier07", new DateTime(2026, 12, 11, 20, 30, 0, 0, DateTimeKind.Unspecified), 13, 58500m, "HD-20261211-013", 5, 3 },
                    { 14, "cashier01", new DateTime(2026, 12, 12, 7, 45, 0, 0, DateTimeKind.Unspecified), 14, 58000m, "HD-20261212-014", 5, 2 },
                    { 15, "cashier02", new DateTime(2026, 12, 12, 13, 15, 0, 0, DateTimeKind.Unspecified), 15, 36000m, "HD-20261212-015", 3, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 6, "8934868152341", 6, 3500m, "Khăn giấy ướt bỏ túi Puri 10 tờ", 6000m, 110, "Gói" },
                    { 7, "8934602001071", 7, 19000m, "Nước mắm Nam Ngư Đệ Nhị 500ml", 26000m, 40, "Chai" },
                    { 8, "8935001245789", 8, 15000m, "Vỉ 2 viên pin tiểu AA Energizer", 22000m, 50, "Vỉ" },
                    { 9, "8936123450091", 9, 16000m, "Hộp trái cây cắt sẵn Mix Tươi Mát 250g", 25000m, 20, "Hộp" },
                    { 10, "8934712005514", 10, 17500m, "Xúc xích tiệt trùng Vissan 5 cây 200g", 24000m, 55, "Gói" },
                    { 11, "8934680011228", 11, 4200m, "Sữa đậu nành Fami nguyên chất 200ml", 6000m, 140, "Hộp" },
                    { 12, "8935001812345", 12, 3000m, "Bút bi Thiên Long TL-027 mực xanh", 5000m, 150, "Cây" },
                    { 13, "8934868119900", 13, 13000m, "Sữa bột pha sẵn Similac 180ml", 17500m, 48, "Hộp" },
                    { 14, "8934822101336", 14, 14500m, "Bia Tiger Crystal lon cao 330ml", 19500m, 72, "Lon" },
                    { 15, "8936011119999", 15, 21000m, "Combo Bữa Sáng Phố Thị (Cơm nắm + Cà phê)", 29000m, 30, "Combo" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 4, 30000m, 4, 5, 3, 10000m },
                    { 5, 12000m, 5, 6, 2, 6000m },
                    { 6, 52000m, 6, 7, 2, 26000m },
                    { 7, 44000m, 7, 8, 2, 22000m },
                    { 8, 50000m, 8, 9, 2, 25000m },
                    { 9, 48000m, 9, 10, 2, 24000m },
                    { 10, 24000m, 10, 11, 4, 6000m },
                    { 11, 25000m, 11, 12, 5, 5000m },
                    { 12, 35000m, 12, 13, 2, 17500m },
                    { 13, 58500m, 13, 14, 3, 19500m },
                    { 14, 58000m, 14, 15, 2, 29000m },
                    { 15, 36000m, 15, 1, 2, 18000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DropColumn(
                name: "CostPrice",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "SellingPrice",
                table: "Products",
                newName: "Price");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "Description",
                value: "Cơm nắm, bánh mì tươi, xúc xích, mì ly, đồ ăn chế biến sẵn");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa, Kem & Đồ ăn vặt", "Sữa tươi tiệt trùng, sữa chua uống, snack, bánh quy, kem" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Hóa mỹ phẩm & Chăm sóc cá nhân", "Khăn giấy ướt, bàn chải, kem đánh răng, dầu gội gói, khẩu trang" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nhu yếu phẩm & Tiện ích đô thị", "Gia vị cơ bản, túi rác, pin, bật lửa, văn phòng phẩm nhỏ" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName", "RewardPoints" },
                values: new object[] { "12 Nguyễn Huệ, TP.HCM", "Nguyễn Văn A", 150 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName", "RewardPoints" },
                values: new object[] { "45 Lê Lợi, TP.HCM", "Trần Thị B", 50 });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName", "RewardPoints" },
                values: new object[] { "78 Hai Bà Trưng, TP.HCM", "Lê Văn C", 10 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "ProductName", "StockQuantity" },
                values: new object[] { "Cơm nắm cá hồi Teriyaki", 25 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "StockQuantity",
                value: 60);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "StockQuantity",
                value: 100);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "Price", "ProductName", "StockQuantity" },
                values: new object[] { "8934868152341", 6000m, "Khăn giấy ướt bỏ túi 10 tờ", 80 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "Price", "ProductName", "StockQuantity" },
                values: new object[] { "8935001245789", 22000m, "Vỉ 2 viên pin tiểu AA Energizer", 40 });
        }
    }
}
