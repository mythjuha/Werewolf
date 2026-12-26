using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Werewolf.Database.Migrations.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class LinkStatisticsToEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM [GroupStats] AS stats
                    LEFT JOIN [Group] AS groups ON groups.[GroupId] = stats.[GroupId]
                    WHERE groups.[Id] IS NULL
                )
                BEGIN
                    ;THROW 51000, 'Cannot migrate GroupStats.GroupId: a statistic does not match a group external ID.', 1;
                END;

                UPDATE stats
                SET [GroupId] = groups.[Id]
                FROM [GroupStats] AS stats
                INNER JOIN [Group] AS groups ON groups.[GroupId] = stats.[GroupId];
                """);

            migrationBuilder.AlterColumn<int>(
                name: "GroupId",
                table: "GroupStats",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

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
                UPDATE stats
                SET [GroupId] = groups.[GroupId]
                FROM [GroupStats] AS stats
                INNER JOIN [Group] AS groups ON groups.[Id] = stats.[GroupId];
                """);

            migrationBuilder.AlterColumn<long>(
                name: "GroupId",
                table: "GroupStats",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
