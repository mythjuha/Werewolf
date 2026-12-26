using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Werewolf.Database.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class LinkStatisticsToEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE GroupStats
                SET GroupId = (
                    SELECT groups.Id
                    FROM "Group" AS groups
                    WHERE groups.GroupId = GroupStats.GroupId
                )
                WHERE EXISTS (
                    SELECT 1
                    FROM "Group" AS groups
                    WHERE groups.GroupId = GroupStats.GroupId
                );
                """);

            migrationBuilder.CreateIndex(
                name: "IX_PlayerStats_PlayerId",
                table: "PlayerStats",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupStats_GroupId",
                table: "GroupStats",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupStats_Group",
                table: "GroupStats",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerStats_Player",
                table: "PlayerStats",
                column: "PlayerId",
                principalTable: "Player",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupStats_Group",
                table: "GroupStats");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerStats_Player",
                table: "PlayerStats");

            migrationBuilder.DropIndex(
                name: "IX_PlayerStats_PlayerId",
                table: "PlayerStats");

            migrationBuilder.DropIndex(
                name: "IX_GroupStats_GroupId",
                table: "GroupStats");

            migrationBuilder.Sql("""
                UPDATE GroupStats
                SET GroupId = (
                    SELECT groups.GroupId
                    FROM "Group" AS groups
                    WHERE groups.Id = GroupStats.GroupId
                )
                WHERE EXISTS (
                    SELECT 1
                    FROM "Group" AS groups
                    WHERE groups.Id = GroupStats.GroupId
                );
                """);
        }
    }
}
