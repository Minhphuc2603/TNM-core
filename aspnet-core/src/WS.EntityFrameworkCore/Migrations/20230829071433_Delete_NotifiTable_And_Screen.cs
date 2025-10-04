using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WS.Migrations
{
    public partial class Delete_NotifiTable_And_Screen : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotifiActions");

            migrationBuilder.DropTable(
                name: "NotifiSettings");

            migrationBuilder.DropTable(
                name: "NotifiSettingTokens");

            migrationBuilder.DropTable(
                name: "NotifySettingUsers");

            migrationBuilder.DropTable(
                name: "Screens");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NotifiActions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifiActions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifiSettings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    EmailContent = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    EmailTitle = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: false),
                    IsCreated = table.Column<bool>(type: "boolean", nullable: false),
                    IsEmail = table.Column<bool>(type: "boolean", nullable: false),
                    IsParticipant = table.Column<bool>(type: "boolean", nullable: false),
                    IsPersonIncharge = table.Column<bool>(type: "boolean", nullable: false),
                    IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SystemContent = table.Column<string>(type: "character varying(3000)", maxLength: 3000, nullable: true),
                    SystemTitle = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    TenantId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifiSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifiSettingTokens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Label = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotifiSettingTokens", x => x.Id);
                });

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
                });

            migrationBuilder.CreateTable(
                name: "Screens",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScreenCode = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ScreenName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screens", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettings_TenantId",
                table: "NotifiSettings",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_NotifiSettingTokens_TenantId",
                table: "NotifiSettingTokens",
                column: "TenantId");
        }
    }
}
