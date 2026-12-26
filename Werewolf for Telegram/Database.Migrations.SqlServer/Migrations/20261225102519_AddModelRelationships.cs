using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Werewolf.Database.Migrations.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddModelRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GroupAdmin_GroupId",
                table: "GroupAdmin");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GroupAdmin",
                table: "GroupAdmin",
                columns: new[] { "GroupId", "PlayerId" });

            migrationBuilder.CreateIndex(
                name: "IX_GroupRanking_GroupId",
                table: "GroupRanking",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_GameKill_VictimId",
                table: "GameKill",
                column: "VictimId");

            migrationBuilder.AddForeignKey(
                name: "FK_GameKill_Victim",
                table: "GameKill",
                column: "VictimId",
                principalTable: "Player",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupRanking_Group",
                table: "GroupRanking",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GameKill_Victim",
                table: "GameKill");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupRanking_Group",
                table: "GroupRanking");

            migrationBuilder.DropIndex(
                name: "IX_GroupRanking_GroupId",
                table: "GroupRanking");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GroupAdmin",
                table: "GroupAdmin");

            migrationBuilder.DropIndex(
                name: "IX_GameKill_VictimId",
                table: "GameKill");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAdmin_GroupId",
                table: "GroupAdmin",
                column: "GroupId");
        }
    }
}
