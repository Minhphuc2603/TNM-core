using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WS.Migrations
{
    public partial class Add_Notification : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Screens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScreenName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ScreenCode = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifiActions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ScreenId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifiActions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotifiActions_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NotifiSettingTokens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TenantId = table.Column<int>(type: "integer", nullable: true),
                    Code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Label = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ScreenId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifiSettingTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotifiSettingTokens_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NotifiSettings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TenantId = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    IsParticipant = table.Column<bool>(type: "boolean", nullable: false),
                    IsCreated = table.Column<bool>(type: "boolean", nullable: false),
                    IsPersonIncharge = table.Column<bool>(type: "boolean", nullable: false),
                    IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                    SystemTitle = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    SystemContent = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    IsEmail = table.Column<bool>(type: "boolean", nullable: false),
                    EmailTitle = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    EmailContent = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    ScreenId = table.Column<long>(type: "bigint", nullable: true),
                    NotifiActionId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifiSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotifiSettings_NotifiActions_NotifiActionId",
                        column: x => x.NotifiActionId,
                        principalTable: "NotifiActions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotifiSettings_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PK_Screens",
                table: "Screens",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PK_NotifiActions",
                table: "NotifiActions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PK_NotifiSettingTokens",
                table: "NotifiSettingTokens",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_PK_NotifiSettings",
                table: "NotifiSettings",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiActions_ScreenId",
                table: "NotifiActions",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettings_NotifiActionId",
                table: "NotifiSettings",
                column: "NotifiActionId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettings_ScreenId",
                table: "NotifiSettings",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettings_TenantId",
                table: "NotifiSettings",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettingTokens_ScreenId",
                table: "NotifiSettingTokens",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettingTokens_TenantId",
                table: "NotifiSettingTokens",
                column: "TenantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotifiSettings");

            migrationBuilder.DropTable(
                name: "NotifiSettingTokens");

            migrationBuilder.DropTable(
                name: "NotifiActions");

            migrationBuilder.DropTable(
                name: "Screens");
        }
    }
}
