using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessApp.Migrations
{
    /// <inheritdoc />
    public partial class EgitmenCokluUzmanlik : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Egitmenler_UzmanlikAlanlari_UzmanlikAlaniId",
                table: "Egitmenler");

            migrationBuilder.AlterColumn<int>(
                name: "UzmanlikAlaniId",
                table: "Egitmenler",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "EgitmenUzmanliklari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EgitmenId = table.Column<int>(type: "int", nullable: false),
                    UzmanlikAlaniId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EgitmenUzmanliklari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EgitmenUzmanliklari_Egitmenler_EgitmenId",
                        column: x => x.EgitmenId,
                        principalTable: "Egitmenler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EgitmenUzmanliklari_UzmanlikAlanlari_UzmanlikAlaniId",
                        column: x => x.UzmanlikAlaniId,
                        principalTable: "UzmanlikAlanlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EgitmenUzmanliklari_EgitmenId",
                table: "EgitmenUzmanliklari",
                column: "EgitmenId");

            migrationBuilder.CreateIndex(
                name: "IX_EgitmenUzmanliklari_UzmanlikAlaniId",
                table: "EgitmenUzmanliklari",
                column: "UzmanlikAlaniId");

            migrationBuilder.AddForeignKey(
                name: "FK_Egitmenler_UzmanlikAlanlari_UzmanlikAlaniId",
                table: "Egitmenler",
                column: "UzmanlikAlaniId",
                principalTable: "UzmanlikAlanlari",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Egitmenler_UzmanlikAlanlari_UzmanlikAlaniId",
                table: "Egitmenler");

            migrationBuilder.DropTable(
                name: "EgitmenUzmanliklari");

            migrationBuilder.AlterColumn<int>(
                name: "UzmanlikAlaniId",
                table: "Egitmenler",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Egitmenler_UzmanlikAlanlari_UzmanlikAlaniId",
                table: "Egitmenler",
                column: "UzmanlikAlaniId",
                principalTable: "UzmanlikAlanlari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
