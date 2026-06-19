using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaEntegrasyonu.Migrations
{
    /// <inheritdoc />
    public partial class mig18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiKategori",
                table: "Mesajlars",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OncelikPriority",
                table: "Mesajlars",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiKategori",
                table: "Mesajlars");

            migrationBuilder.DropColumn(
                name: "OncelikPriority",
                table: "Mesajlars");
        }
    }
}
