using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Werewolf.Database.Migrations.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class NotifyPlayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "GroupId",
                table: "NotifyGame",
                type: "int",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NotifyGame",
                table: "NotifyGame",
                columns: new[] { "UserId", "GroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_NotifyGame_GroupId",
                table: "NotifyGame",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotifyGame_Group_GroupId",
                table: "NotifyGame",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NotifyGame_Player_UserId",
                table: "NotifyGame",
                column: "UserId",
                principalTable: "Player",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotifyGame_Group_GroupId",
                table: "NotifyGame");

            migrationBuilder.DropForeignKey(
                name: "FK_NotifyGame_Player_UserId",
                table: "NotifyGame");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NotifyGame",
                table: "NotifyGame");

            migrationBuilder.DropIndex(
                name: "IX_NotifyGame_GroupId",
                table: "NotifyGame");

            migrationBuilder.AlterColumn<long>(
                name: "GroupId",
                table: "NotifyGame",
                type: "bigint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
