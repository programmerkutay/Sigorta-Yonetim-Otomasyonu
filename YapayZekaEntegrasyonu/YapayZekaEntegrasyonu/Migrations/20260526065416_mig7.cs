using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaEntegrasyonu.Migrations
{
    /// <inheritdoc />
    public partial class mig7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OdemePlanlariId1",
                table: "OdemePlanlaris",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OdemePlanlariItems",
                columns: table => new
                {
                    OdemePlanlariItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OdemePlanlariId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OdemePlanlariItems", x => x.OdemePlanlariItemId);
                    table.ForeignKey(
                        name: "FK_OdemePlanlariItems_OdemePlanlaris_OdemePlanlariId",
                        column: x => x.OdemePlanlariId,
                        principalTable: "OdemePlanlaris",
                        principalColumn: "OdemePlanlariId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OdemePlanlaris_OdemePlanlariId1",
                table: "OdemePlanlaris",
                column: "OdemePlanlariId1");

            migrationBuilder.CreateIndex(
                name: "IX_OdemePlanlariItems_OdemePlanlariId",
                table: "OdemePlanlariItems",
                column: "OdemePlanlariId");

            migrationBuilder.AddForeignKey(
                name: "FK_OdemePlanlaris_OdemePlanlaris_OdemePlanlariId1",
                table: "OdemePlanlaris",
                column: "OdemePlanlariId1",
                principalTable: "OdemePlanlaris",
                principalColumn: "OdemePlanlariId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OdemePlanlaris_OdemePlanlaris_OdemePlanlariId1",
                table: "OdemePlanlaris");

            migrationBuilder.DropTable(
                name: "OdemePlanlariItems");

            migrationBuilder.DropIndex(
                name: "IX_OdemePlanlaris_OdemePlanlariId1",
                table: "OdemePlanlaris");

            migrationBuilder.DropColumn(
                name: "OdemePlanlariId1",
                table: "OdemePlanlaris");
        }
    }
}
