using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaEntegrasyonu.Migrations
{
    /// <inheritdoc />
    public partial class mig13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sender",
                table: "Mesajlars");

            migrationBuilder.CreateTable(
                name: "SendOpenAis",
                columns: table => new
                {
                    SendOpenAiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageDetail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AliciMail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AliciAdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SendOpenAis", x => x.SendOpenAiId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SendOpenAis");

            migrationBuilder.AddColumn<string>(
                name: "Sender",
                table: "Mesajlars",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
