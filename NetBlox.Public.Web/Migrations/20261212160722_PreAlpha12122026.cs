using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetBlox.Public.Web.Migrations
{
    /// <inheritdoc />
    public partial class PreAlpha12122026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRelationships",
                table: "UserRelationships");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemRelationships",
                table: "ItemRelationships");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "UserRelationships",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "ItemRelationships",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.CreateTable(
                name: "UserSecondaries",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Biography = table.Column<string>(type: "TEXT", nullable: false),
                    SocialLink0 = table.Column<string>(type: "TEXT", nullable: false),
                    SocialLink1 = table.Column<string>(type: "TEXT", nullable: false),
                    SocialLink2 = table.Column<string>(type: "TEXT", nullable: false),
                    SocialLink3 = table.Column<string>(type: "TEXT", nullable: false),
                    SocialLink4 = table.Column<string>(type: "TEXT", nullable: false),
                    WebDbUserId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSecondaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSecondaries_Users_WebDbUserId",
                        column: x => x.WebDbUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserSecondaries_WebDbUserId",
                table: "UserSecondaries",
                column: "WebDbUserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserSecondaries");

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "UserRelationships",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AlterColumn<long>(
                name: "Id",
                table: "ItemRelationships",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRelationships",
                table: "UserRelationships",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemRelationships",
                table: "ItemRelationships",
                column: "Id");
        }
    }
}
