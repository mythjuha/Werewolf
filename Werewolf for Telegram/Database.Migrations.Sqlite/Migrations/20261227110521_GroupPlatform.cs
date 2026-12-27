using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Werewolf.Database.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class GroupPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GroupId",
                table: "Group",
                newName: "PlatformId");

            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "Group",
                type: "TEXT",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Platform",
                table: "Group");

            migrationBuilder.RenameColumn(
                name: "PlatformId",
                table: "Group",
                newName: "GroupId");
        }
    }
}
