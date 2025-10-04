using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WS.Migrations
{
    public partial class Delete_NotifiSettingFK_And_UserFK_In_NotifySettingUsers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotifySettingUsers_AbpUsers_UserId",
                table: "NotifySettingUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_NotifySettingUsers_NotifiSettings_NotifiSettingId",
                table: "NotifySettingUsers");

            migrationBuilder.DropIndex(
                name: "IX_NotifySettingUsers_NotifiSettingId",
                table: "NotifySettingUsers");

            migrationBuilder.DropIndex(
                name: "IX_NotifySettingUsers_UserId",
                table: "NotifySettingUsers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_NotifySettingUsers_NotifiSettingId",
                table: "NotifySettingUsers",
                column: "NotifiSettingId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifySettingUsers_UserId",
                table: "NotifySettingUsers",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotifySettingUsers_AbpUsers_UserId",
                table: "NotifySettingUsers",
                column: "UserId",
                principalTable: "AbpUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NotifySettingUsers_NotifiSettings_NotifiSettingId",
                table: "NotifySettingUsers",
                column: "NotifiSettingId",
                principalTable: "NotifiSettings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
