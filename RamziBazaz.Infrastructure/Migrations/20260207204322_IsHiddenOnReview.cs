using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RamziBazaz.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IsHiddenOnReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHidden",
                table: "Reviews",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsHidden",
                table: "Reviews");
        }
    }
}
