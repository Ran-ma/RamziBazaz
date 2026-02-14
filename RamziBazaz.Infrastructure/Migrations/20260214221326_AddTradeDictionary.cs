using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RamziBazaz.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTradeDictionary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TradeDictionaryCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NameEn = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NameZh = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NameKu = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeDictionaryCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TradeDictionaryTerms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    TermEn = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TermAr = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TermZh = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TermKu = table.Column<string>(type: "text", nullable: true),
                    DefinitionEn = table.Column<string>(type: "text", nullable: false),
                    DefinitionAr = table.Column<string>(type: "text", nullable: false),
                    DefinitionZh = table.Column<string>(type: "text", nullable: false),
                    DefinitionKu = table.Column<string>(type: "text", nullable: true),
                    AudioEnUrl = table.Column<string>(type: "text", nullable: true),
                    AudioArUrl = table.Column<string>(type: "text", nullable: true),
                    AudioZhUrl = table.Column<string>(type: "text", nullable: true),
                    AudioKuUrl = table.Column<string>(type: "text", nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TradeDictionaryTerms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TradeDictionaryTerms_TradeDictionaryCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "TradeDictionaryCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TradeDictionaryTerms_CategoryId",
                table: "TradeDictionaryTerms",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TradeDictionaryTerms_TermAr",
                table: "TradeDictionaryTerms",
                column: "TermAr");

            migrationBuilder.CreateIndex(
                name: "IX_TradeDictionaryTerms_TermEn",
                table: "TradeDictionaryTerms",
                column: "TermEn");

            migrationBuilder.CreateIndex(
                name: "IX_TradeDictionaryTerms_TermZh",
                table: "TradeDictionaryTerms",
                column: "TermZh");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TradeDictionaryTerms");

            migrationBuilder.DropTable(
                name: "TradeDictionaryCategories");
        }
    }
}
