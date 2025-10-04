using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WS.Migrations
{
    public partial class Delete_ScreenId_In_NotifiActions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotifiActions_Screens_ScreenId",
                table: "NotifiActions");

            migrationBuilder.DropIndex(
                name: "IX_NotifiActions_ScreenId",
                table: "NotifiActions");

            migrationBuilder.DropColumn(
                name: "ScreenId",
                table: "NotifiActions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ScreenId",
                table: "NotifiActions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_NotifiActions_ScreenId",
                table: "NotifiActions",
                column: "ScreenId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotifiActions_Screens_ScreenId",
                table: "NotifiActions",
                column: "ScreenId",
                principalTable: "Screens",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
