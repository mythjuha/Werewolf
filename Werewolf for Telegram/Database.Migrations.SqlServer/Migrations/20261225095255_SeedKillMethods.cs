using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Werewolf.Database.Migrations.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class SeedKillMethods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "KillMethod",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Lynch" },
                    { 2, "Eat" },
                    { 3, "Shoot" },
                    { 4, "VisitWolf" },
                    { 5, "VisitVictim" },
                    { 6, "GuardWolf" },
                    { 7, "Detected" },
                    { 8, "Flee" },
                    { 9, "Hunt" },
                    { 10, "HunterShot" },
                    { 11, "LoverDied" },
                    { 12, "SerialKilled" },
                    { 13, "HunterCult" },
                    { 14, "GuardKiller" },
                    { 15, "VisitKiller" },
                    { 16, "Idle" },
                    { 17, "Suicide" },
                    { 18, "StealKiller" },
                    { 19, "Chemistry" },
                    { 20, "FallGrave" },
                    { 21, "Spotted" },
                    { 22, "Burn" },
                    { 23, "VisitBurning" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "KillMethod",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23 });
        }
    }
}
