using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WS.Migrations
{
    public partial class Delete_ScreenId_In_NotifiSettingTokens : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotifiSettingTokens_Screens_ScreenId",
                table: "NotifiSettingTokens");

            migrationBuilder.DropIndex(
                name: "IX_NotifiSettingTokens_ScreenId",
                table: "NotifiSettingTokens");

            migrationBuilder.DropColumn(
                name: "ScreenId",
                table: "NotifiSettingTokens");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ScreenId",
                table: "NotifiSettingTokens",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettingTokens_ScreenId",
                table: "NotifiSettingTokens",
                column: "ScreenId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotifiSettingTokens_Screens_ScreenId",
                table: "NotifiSettingTokens",
                column: "ScreenId",
                principalTable: "Screens",
                principalColumn: "Id");
        }
    }
}
