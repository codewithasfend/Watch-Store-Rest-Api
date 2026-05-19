using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WatchStoreApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShoppingCartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoppingCartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShoppingCartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShoppingCartItems_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Luxury" },
                    { 2, "Smart" },
                    { 3, "Digital" },
                    { 4, "Classic" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "Gender", "ImageUrl", "Material", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Sveston doroly is a gents stainless steel watch having 38mm dial and comes with luxury watch case", "Male", "c83f3c45-9a69-49ea-ac0a-120caea075d9.jpg", "Steel", "Doroly", 799.99m },
                    { 2, 1, "Sveston aristos is a gents stainless-steel watch having 38mm dial and comes with luxury watch case", "Male", "7805c732-7807-4b8f-b10d-0bfc702d3443.jpg", "Steel", "Aristos", 749.99m },
                    { 3, 1, "Sveston modicci is the perfect choice for the modern men, featuring a 39mm stainless steel dial and arriving in a luxury watch case.", "Male", "120efd71-0fdc-4ac8-8170-b1cc9bebacd7.jpg", "Steel", "Modicci", 849.99m },
                    { 4, 1, "Sveston aurum automatic watch for men featuring a 36mm stainless steel design this automatic timepiece effortlessly combines sophistication with functionality it comes in a luxury watch case", "Male", "ea02c06d-7a4f-4806-aa17-9c4d836f7714.jpg", "Steel", "Aurum", 949.99m },
                    { 5, 1, "Sveston Aeri is a chic and modern stainless steel watch designed for women featuring a sleek 29mm dial and elegantly presented in a luxury watch case for a sophisticated touch", "Female", "146c4329-9e66-4c95-a2d0-a883114fe0fc.jpg", "Steel", "Aeri", 649.99m },
                    { 6, 1, "Sveston hope is a feminine stainless-steel watch having 21mm dial comes with luxury watch case", "Female", "7bd94c1d-d56f-408e-8d19-2b59558bf95a.jpg", "Steel", "Hope", 699.99m },
                    { 7, 2, "Torque chain is a stainless-steel smart watch having 21mm dial comes with luxury watch case", "Male", "4015f2c5-748d-42a4-aa12-f80221443549.jpg", "Steel", "Torque Chain", 499.99m },
                    { 8, 2, "Force Pro is a smart watch having 21mm dial comes with rubber straps", "Male", "617e44e2-8607-4c24-996a-84b69d4ccd22.jpg", "Steel", "Force Pro", 399.99m },
                    { 9, 2, "Maxfit smart watch is a unisex smart watch having 21mm dial comes with rubber straps", "Unisex", "c22d1bb0-530d-47ad-95be-a628203aa6cc.jpg", "Steel", "Maxfit", 299.99m },
                    { 10, 2, "Valentina is a feminine smart watch having 21mm dial comes with rubber straps", "Female", "c751821a-3a5b-47c0-a959-df1e417bb6eb.jpg", "Steel", "Valentina", 249.99m },
                    { 11, 2, "Ace smart watch is a feminine smart watch having 21mm dial comes with rubber straps", "Female", "4d78d7d9-0212-431d-9849-4d6b7a722dc1.jpg", "Steel", "Ace", 349.99m },
                    { 12, 3, "The Sveston Favous is a distinguished men's watch, featuring a 46mm dial and a genuine leather strap. It comes presented in a luxurious watch case", "Male", "6c742a50-3a6a-4ffb-b274-3fbecb0a01d2.jpg", "Steel", "Favous", 899.99m },
                    { 13, 3, "The Sveston Highlight is a sophisticated men's stainless steel watch, featuring a 41mm dial and presented in a luxury watch case.", "Male", "8f35477e-36f1-4700-aa40-5c7292501fb4.jpg", "Steel", "Highlight", 999.99m },
                    { 14, 3, "The Sveston Vanesio is a sophisticated men's stainless steel watch, featuring a 39mm dial and dual time functionality. It comes presented in a matching stainless steel watch case.", "Male", "f81ce64b-ad50-47a3-af75-6edc1b1b869d.jpg", "Steel", "Vanesio", 999.99m },
                    { 15, 3, "The Sveston Diesel is a robust men's stainless steel watch, featuring a 41mm dial and practical dual time functionality. It comes presented in a matching stainless steel watch case.", "Male", "c86adbbe-96f2-4904-887b-0db3a5d40f89.jpg", "Steel", "Diesel", 799.99m },
                    { 16, 4, "The Sveston Spectrum is a sophisticated men's gold watch, featuring a 41mm dial and presented in a matching titanium watch case.", "Male", "db056207-bcfb-4c05-b2c9-678fd9ae9ccc.jpg", "Gold", "Spectrum", 999.99m },
                    { 17, 4, "The Sveston Wondrous is a sophisticated men's platinum watch, featuring a 37mm dial and practical dual time functionality. It comes presented in a matching stainless steel watch case.", "Male", "02217dda-2723-447f-a96a-ca06f63f39d6.jpg", "Platinum", "Wondrous", 999.99m },
                    { 18, 4, "The Sveston Chrono 1.0 is a high-performance gold watch for men, featuring a 34mm dial. It's designed for those who seek both elegance and functionality.", "Male", "7c7ef13f-2174-4b74-8704-ab88ff22641c.jpg", "Gold", "Chrono", 999.99m },
                    { 19, 4, "Sveston Ironman is designed for the contemporary man, boasting a 37mm stainless steel dial and presented in a luxury watch case", "Male", "116edfec-8d81-455a-a147-c92b8aaeba03.jpg", "Steel", "Ironman", 899.99m },
                    { 20, 4, "The Sveston Royal is the perfect choice for the modern man, featuring a bronze dial and presented in a luxury watch case.", "Male", "cc710219-18f5-403c-87b7-0f60c3ae4fc0.jpg", "Bronze", "Royal", 599.99m }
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
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartItems_ProductId",
                table: "ShoppingCartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoppingCartItems_UserId",
                table: "ShoppingCartItems",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "ShoppingCartItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
