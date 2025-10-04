using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WS.Migrations
{
    public partial class Add_NotifySettingUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NotifySettingUsers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NotifiSettingId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifySettingUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotifySettingUsers_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotifySettingUsers_NotifiSettings_NotifiSettingId",
                        column: x => x.NotifiSettingId,
                        principalTable: "NotifiSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PK_NotifySettingUsers",
                table: "NotifySettingUsers",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_NotifySettingUsers_NotifiSettingId",
                table: "NotifySettingUsers",
                column: "NotifiSettingId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifySettingUsers_UserId",
                table: "NotifySettingUsers",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotifySettingUsers");
        }
    }
}
