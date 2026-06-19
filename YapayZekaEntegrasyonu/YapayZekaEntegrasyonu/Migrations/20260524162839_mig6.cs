using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaEntegrasyonu.Migrations
{
    /// <inheritdoc />
    public partial class mig6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MakaleId",
                table: "Comments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_MakaleId",
                table: "Comments",
                column: "MakaleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Makalelers_MakaleId",
                table: "Comments",
                column: "MakaleId",
                principalTable: "Makalelers",
                principalColumn: "MakaleId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Makalelers_MakaleId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_MakaleId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "MakaleId",
                table: "Comments");
        }
    }
}
