using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WordCollector.Api.Migrations
{
    /// <inheritdoc />
    public partial class RenameWordType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Words_WordTypes_Type",
                table: "Words");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Words",
                newName: "WordType");

            migrationBuilder.RenameIndex(
                name: "IX_Words_Type",
                table: "Words",
                newName: "IX_Words_WordType");

            migrationBuilder.AddForeignKey(
                name: "FK_Words_WordTypes_WordType",
                table: "Words",
                column: "WordType",
                principalTable: "WordTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Words_WordTypes_WordType",
                table: "Words");

            migrationBuilder.RenameColumn(
                name: "WordType",
                table: "Words",
                newName: "Type");

            migrationBuilder.RenameIndex(
                name: "IX_Words_WordType",
                table: "Words",
                newName: "IX_Words_Type");

            migrationBuilder.AddForeignKey(
                name: "FK_Words_WordTypes_Type",
                table: "Words",
                column: "Type",
                principalTable: "WordTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
