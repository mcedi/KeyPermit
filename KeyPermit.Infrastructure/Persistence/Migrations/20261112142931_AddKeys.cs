using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KeyPermit.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Keys",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ActivationCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    KeyCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KeyTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    KeyPublisherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Keys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Keys_KeyCategories_KeyCategoryId",
                        column: x => x.KeyCategoryId,
                        principalTable: "KeyCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Keys_KeyPublishers_KeyPublisherId",
                        column: x => x.KeyPublisherId,
                        principalTable: "KeyPublishers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Keys_KeyTypes_KeyTypeId",
                        column: x => x.KeyTypeId,
                        principalTable: "KeyTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Keys_ActivationCode",
                table: "Keys",
                column: "ActivationCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Keys_KeyCategoryId",
                table: "Keys",
                column: "KeyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Keys_KeyPublisherId",
                table: "Keys",
                column: "KeyPublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_Keys_KeyTypeId",
                table: "Keys",
                column: "KeyTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Keys");
        }
    }
}
