using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaEntegrasyonu.Migrations
{
    /// <inheritdoc />
    public partial class mig9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppUserId",
                table: "Makalelers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Makalelers_AppUserId",
                table: "Makalelers",
                column: "AppUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Makalelers_AspNetUsers_AppUserId",
                table: "Makalelers",
                column: "AppUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Makalelers_AspNetUsers_AppUserId",
                table: "Makalelers");

            migrationBuilder.DropIndex(
                name: "IX_Makalelers_AppUserId",
                table: "Makalelers");

            migrationBuilder.DropColumn(
                name: "AppUserId",
                table: "Makalelers");
        }
    }
}
