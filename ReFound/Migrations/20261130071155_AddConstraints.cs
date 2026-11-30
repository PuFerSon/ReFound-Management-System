using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReFound.Migrations
{
    /// <inheritdoc />
    public partial class AddConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClaimRequests_ClaimantUserId",
                table: "ClaimRequests",
                column: "ClaimantUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClaimRequests_FoundItemId",
                table: "ClaimRequests",
                column: "FoundItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClaimRequests_FoundItems_FoundItemId",
                table: "ClaimRequests",
                column: "FoundItemId",
                principalTable: "FoundItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClaimRequests_Users_ClaimantUserId",
                table: "ClaimRequests",
                column: "ClaimantUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClaimRequests_FoundItems_FoundItemId",
                table: "ClaimRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_ClaimRequests_Users_ClaimantUserId",
                table: "ClaimRequests");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_ClaimRequests_ClaimantUserId",
                table: "ClaimRequests");

            migrationBuilder.DropIndex(
                name: "IX_ClaimRequests_FoundItemId",
                table: "ClaimRequests");
        }
    }
}
