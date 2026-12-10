using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MixFlowWebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddSessionPublicCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PublicCode",
                table: "Sessions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            // Backfill existing sessions with a random 32-char hex code (GUID without
            // dashes) BEFORE creating the unique index — otherwise every pre-existing
            // row shares the '' default and index creation fails.
            migrationBuilder.Sql(
                "UPDATE [Sessions] SET [PublicCode] = REPLACE(CONVERT(varchar(36), NEWID()), '-', '') WHERE [PublicCode] IS NULL OR [PublicCode] = '';");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_PublicCode",
                table: "Sessions",
                column: "PublicCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sessions_PublicCode",
                table: "Sessions");

            migrationBuilder.DropColumn(
                name: "PublicCode",
                table: "Sessions");
        }
    }
}
