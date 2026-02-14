using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurants.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceCategoryStringWithNonNullableIdFKInRestaurant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE Restaurants
                SET CategoryId = c.Id
                FROM Restaurants r
                JOIN Categories c ON r.Category = c.Name
            ");
            
            //Sets to Uncategorized
            migrationBuilder.Sql(@"
                UPDATE Restaurants 
                SET CategoryId = 1 
                WHERE CategoryId IS NULL
            ");
            
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Restaurants");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Restaurants",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Restaurants",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Restaurants",
                type: "nvarchar(max)",
                nullable: true);
            
            migrationBuilder.Sql(@"
                UPDATE Restaurants
                SET Category = c.Name
                FROM Restaurants r
                JOIN Categories c ON r.CategoryId = c.Id
            ");

            migrationBuilder.Sql(@"
                UPDATE Restaurants 
                SET Category = 'Uncategorized' 
                WHERE Category IS NULL
            ");
            
            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Restaurants",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
