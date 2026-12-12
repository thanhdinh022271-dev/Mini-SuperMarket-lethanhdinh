using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thức ăn nhanh & Đồ ăn tiện lợi", "Cơm nắm, bánh mì tươi, xúc xích, mì ly, đồ ăn chế biến sẵn" },
                    { 2, "Đồ uống & Cà phê mang đi", "Nước suối, nước tăng lực, trà đóng chai, cà phê lon/pha sẵn" },
                    { 3, "Sữa, Kem & Đồ ăn vặt", "Sữa tươi tiệt trùng, sữa chua uống, snack, bánh quy, kem" },
                    { 4, "Hóa mỹ phẩm & Chăm sóc cá nhân", "Khăn giấy ướt, bàn chải, kem đánh răng, dầu gội gói, khẩu trang" },
                    { 5, "Nhu yếu phẩm & Tiện ích đô thị", "Gia vị cơ bản, túi rác, pin, bật lửa, văn phòng phẩm nhỏ" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8936011110011", 1, 18000m, "Cơm nắm cá hồi Teriyaki", 25 },
                    { 2, "8934588012112", 2, 15000m, "Cà phê sữa đá lon Highlands 235ml", 60 },
                    { 3, "8934673100125", 3, 8500m, "Sữa tươi tiệt trùng Vinamilk 100% 180ml", 100 },
                    { 4, "8934868152341", 4, 6000m, "Khăn giấy ướt bỏ túi 10 tờ", 80 },
                    { 5, "8935001245789", 5, 22000m, "Vỉ 2 viên pin tiểu AA Energizer", 40 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
