using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessApp.Migrations
{
    /// <inheritdoc />
    public partial class HizmetGuncellemesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Hizmetler_HizmetId",
                table: "Randevular");

            migrationBuilder.DropIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "HizmetId",
                table: "Randevular");

            migrationBuilder.RenameColumn(
                name: "Sure",
                table: "Hizmetler",
                newName: "VarsayilanSureDakika");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Hizmetler",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "HizmetId1",
                table: "Dersler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_HizmetId1",
                table: "Dersler",
                column: "HizmetId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Dersler_Hizmetler_HizmetId1",
                table: "Dersler",
                column: "HizmetId1",
                principalTable: "Hizmetler",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dersler_Hizmetler_HizmetId1",
                table: "Dersler");

            migrationBuilder.DropIndex(
                name: "IX_Dersler_HizmetId1",
                table: "Dersler");

            migrationBuilder.DropColumn(
                name: "HizmetId1",
                table: "Dersler");

            migrationBuilder.RenameColumn(
                name: "VarsayilanSureDakika",
                table: "Hizmetler",
                newName: "Sure");

            migrationBuilder.AddColumn<int>(
                name: "HizmetId",
                table: "Randevular",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Hizmetler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular",
                column: "HizmetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Hizmetler_HizmetId",
                table: "Randevular",
                column: "HizmetId",
                principalTable: "Hizmetler",
                principalColumn: "Id");
        }
    }
}
