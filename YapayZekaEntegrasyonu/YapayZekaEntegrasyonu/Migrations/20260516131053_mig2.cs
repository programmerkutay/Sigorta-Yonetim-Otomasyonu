using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaEntegrasyonu.Migrations
{
    /// <inheritdoc />
    public partial class mig2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kategorilers_Kategorilers_KategoriId1",
                table: "Kategorilers");

            migrationBuilder.DropIndex(
                name: "IX_Kategorilers_KategoriId1",
                table: "Kategorilers");

            migrationBuilder.DropColumn(
                name: "KategoriId1",
                table: "Kategorilers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KategoriId1",
                table: "Kategorilers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kategorilers_KategoriId1",
                table: "Kategorilers",
                column: "KategoriId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Kategorilers_Kategorilers_KategoriId1",
                table: "Kategorilers",
                column: "KategoriId1",
                principalTable: "Kategorilers",
                principalColumn: "KategoriId");
        }
    }
}
