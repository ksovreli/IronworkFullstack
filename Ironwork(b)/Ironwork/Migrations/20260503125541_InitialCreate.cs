using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ironwork.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "ImageUrl", "Title" },
                values: new object[,]
                {
                    { 1, "კარი", "/images/kari1.jpeg", "კარი" },
                    { 2, "კარი", "/images/kari2.jpeg", "კარი" },
                    { 3, "კარი", "/images/kari3.jpeg", "კარი" },
                    { 4, "კარი", "/images/kari4.jpeg", "კარი" },
                    { 5, "კარი", "/images/kari5.jpeg", "კარი" },
                    { 6, "კარი", "/images/kari6.jpeg", "კარი" },
                    { 7, "კარი", "/images/kari7.jpeg", "კარი" },
                    { 8, "კარი", "/images/kari8.jpeg", "კარი" },
                    { 9, "კარი", "/images/kari9.jpeg", "კარი" },
                    { 10, "კარი", "/images/kari10.jpeg", "კარი" },
                    { 11, "კარი", "/images/kari11.jpeg", "კარი" },
                    { 12, "კარი", "/images/kari12.jpeg", "კარი" },
                    { 13, "კარი", "/images/kari13.jpeg", "კარი" },
                    { 14, "კარი", "/images/kari14.jpeg", "კარი" },
                    { 15, "კარი", "/images/kari15.jpeg", "კარი" },
                    { 16, "კარი", "/images/kari16.jpeg", "კარი" },
                    { 17, "კარი", "/images/kari17.jpeg", "კარი" },
                    { 18, "კარი", "/images/kari18.jpeg", "კარი" },
                    { 19, "კარი", "/images/kari19.jpeg", "კარი" },
                    { 20, "კარი", "/images/kari20.jpeg", "კარი" },
                    { 21, "ჭიშკარი", "/images/chishkari1.jpeg", "ჭიშკარი" },
                    { 22, "ჭიშკარი", "/images/chishkari2.jpeg", "ჭიშკარი" },
                    { 23, "ჭიშკარი", "/images/chishkari3.jpeg", "ჭიშკარი" },
                    { 24, "ჭიშკარი", "/images/chishkari4.jpeg", "ჭიშკარი" },
                    { 25, "ჭიშკარი", "/images/chishkari5.jpeg", "ჭიშკარი" },
                    { 26, "ჭიშკარი", "/images/chishkari6.jpeg", "ჭიშკარი" },
                    { 27, "ჭიშკარი", "/images/chishkari7.jpeg", "ჭიშკარი" },
                    { 28, "ჭიშკარი", "/images/chishkari8.jpeg", "ჭიშკარი" },
                    { 29, "მოაჯირი", "/images/moajiri1.jpeg", "მოაჯირი" },
                    { 30, "მოაჯირი", "/images/moajiri2.jpeg", "მოაჯირი" },
                    { 31, "მოაჯირი", "/images/moajiri3.jpeg", "მოაჯირი" },
                    { 32, "მოაჯირი", "/images/moajiri4.jpeg", "მოაჯირი" },
                    { 33, "მოაჯირი", "/images/moajiri5.jpeg", "მოაჯირი" },
                    { 34, "მოაჯირი", "/images/moajiri6.jpeg", "მოაჯირი" },
                    { 35, "მოაჯირი", "/images/moajiri7.jpeg", "მოაჯირი" },
                    { 36, "მოაჯირი", "/images/moajiri8.jpeg", "მოაჯირი" },
                    { 37, "მოაჯირი", "/images/moajiri9.jpeg", "მოაჯირი" },
                    { 38, "მოაჯირი", "/images/moajiri10.jpeg", "მოაჯირი" },
                    { 39, "გისოსი", "/images/gisosi1.jpeg", "გისოსი" },
                    { 40, "გისოსი", "/images/gisosi2.jpeg", "გისოსი" },
                    { 41, "გისოსი", "/images/gisosi3.jpeg", "გისოსი" },
                    { 42, "გისოსი", "/images/gisosi4.jpeg", "გისოსი" },
                    { 43, "გისოსი", "/images/gisosi5.jpeg", "გისოსი" },
                    { 44, "გისოსი", "/images/gisosi6.jpeg", "გისოსი" },
                    { 45, "გისოსი", "/images/gisosi7.jpeg", "გისოსი" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
