using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReFound.Migrations
{
    /// <inheritdoc />
    public partial class AddReporterUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReporterUserId",
                table: "LostItemReports",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LostItemReports_ReporterUserId",
                table: "LostItemReports",
                column: "ReporterUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_LostItemReports_Users_ReporterUserId",
                table: "LostItemReports",
                column: "ReporterUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LostItemReports_Users_ReporterUserId",
                table: "LostItemReports");

            migrationBuilder.DropIndex(
                name: "IX_LostItemReports_ReporterUserId",
                table: "LostItemReports");

            migrationBuilder.DropColumn(
                name: "ReporterUserId",
                table: "LostItemReports");
        }
    }
}
