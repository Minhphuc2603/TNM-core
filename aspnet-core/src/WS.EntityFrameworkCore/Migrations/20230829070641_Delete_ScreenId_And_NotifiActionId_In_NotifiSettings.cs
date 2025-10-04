using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WS.Migrations
{
    public partial class Delete_ScreenId_And_NotifiActionId_In_NotifiSettings : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotifiSettings_NotifiActions_NotifiActionId",
                table: "NotifiSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_NotifiSettings_Screens_ScreenId",
                table: "NotifiSettings");

            migrationBuilder.DropIndex(
                name: "IX_NotifiSettings_NotifiActionId",
                table: "NotifiSettings");

            migrationBuilder.DropIndex(
                name: "IX_NotifiSettings_ScreenId",
                table: "NotifiSettings");

            migrationBuilder.DropColumn(
                name: "NotifiActionId",
                table: "NotifiSettings");

            migrationBuilder.DropColumn(
                name: "ScreenId",
                table: "NotifiSettings");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "NotifiActionId",
                table: "NotifiSettings",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ScreenId",
                table: "NotifiSettings",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettings_NotifiActionId",
                table: "NotifiSettings",
                column: "NotifiActionId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettings_ScreenId",
                table: "NotifiSettings",
                column: "ScreenId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotifiSettings_NotifiActions_NotifiActionId",
                table: "NotifiSettings",
                column: "NotifiActionId",
                principalTable: "NotifiActions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NotifiSettings_Screens_ScreenId",
                table: "NotifiSettings",
                column: "ScreenId",
                principalTable: "Screens",
                principalColumn: "Id");
        }
    }
}
