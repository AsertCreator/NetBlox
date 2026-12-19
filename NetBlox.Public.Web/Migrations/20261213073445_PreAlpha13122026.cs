using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetBlox.Public.Web.Migrations
{
    /// <inheritdoc />
    public partial class PreAlpha13122026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdministrativeRightsFlags",
                table: "Users",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdministrativeRightsFlags",
                table: "Users");
        }
    }
}
