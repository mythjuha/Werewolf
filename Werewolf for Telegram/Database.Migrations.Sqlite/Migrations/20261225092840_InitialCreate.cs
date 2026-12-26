using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Werewolf.Database.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "db_owner");

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEndDateUtc = table.Column<DateTime>(type: "datetime", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BotStatus",
                schema: "db_owner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BotName = table.Column<string>(type: "TEXT", unicode: false, maxLength: 50, nullable: false),
                    BotStatus = table.Column<string>(type: "TEXT", unicode: false, maxLength: 50, nullable: false),
                    BotLink = table.Column<string>(type: "TEXT", unicode: false, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BotStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContestTerms",
                schema: "db_owner",
                columns: table => new
                {
                    TelegramId = table.Column<int>(type: "INTEGER", nullable: false),
                    AgreedTerms = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestTerms", x => x.TelegramId);
                });

            migrationBuilder.CreateTable(
                name: "DailyCount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Day = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Groups = table.Column<int>(type: "INTEGER", nullable: false),
                    Games = table.Column<int>(type: "INTEGER", nullable: false),
                    Users = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyCount", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DailyCountsResult",
                columns: table => new
                {
                    Day = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Games = table.Column<int>(type: "INTEGER", nullable: true),
                    Groups = table.Column<int>(type: "INTEGER", nullable: true),
                    players = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GetPlayTimeResult",
                columns: table => new
                {
                    Average = table.Column<int>(type: "INTEGER", nullable: true),
                    Minimum = table.Column<int>(type: "INTEGER", nullable: true),
                    Maximum = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GetRolesResult",
                columns: table => new
                {
                    name = table.Column<string>(type: "TEXT", nullable: true),
                    role = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GlobalBan",
                schema: "db_owner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", nullable: false),
                    Expires = table.Column<DateTime>(type: "datetime", nullable: false),
                    BannedBy = table.Column<string>(type: "TEXT", nullable: false),
                    BanDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalBan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GlobalDay1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GlobalDay1LynchResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GlobalNight1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GlobalStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GamesPlayed = table.Column<int>(type: "INTEGER", nullable: false),
                    PlayersKilled = table.Column<int>(type: "INTEGER", nullable: false),
                    PlayersSurvived = table.Column<int>(type: "INTEGER", nullable: false),
                    MostKilledFirstNight = table.Column<string>(type: "TEXT", nullable: true),
                    MostKilledFirstPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    MostLynchedFirstDay = table.Column<string>(type: "TEXT", nullable: true),
                    MostLynchedFirstPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    MostKilledFirstDay = table.Column<string>(type: "TEXT", nullable: true),
                    MostKilledFirstDayPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    BestSurvivor = table.Column<string>(type: "TEXT", nullable: true),
                    BestSurvivorPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    LastRun = table.Column<DateTime>(type: "datetime", nullable: true),
                    TotalPlayers = table.Column<int>(type: "INTEGER", nullable: true),
                    TotalGroups = table.Column<int>(type: "INTEGER", nullable: true),
                    MostKilledFirstNightId = table.Column<long>(type: "INTEGER", nullable: true),
                    MostLynchedFirstDayId = table.Column<long>(type: "INTEGER", nullable: true),
                    MostKilledFirstDayId = table.Column<long>(type: "INTEGER", nullable: true),
                    BestSurvivorId = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GlobalSt__3214EC071820A9D5", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GlobalSurvivorResult",
                columns: table => new
                {
                    pct = table.Column<decimal>(type: "TEXT", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Group",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    GroupId = table.Column<long>(type: "INTEGER", nullable: false),
                    Preferred = table.Column<bool>(type: "INTEGER", nullable: true),
                    Language = table.Column<string>(type: "TEXT", nullable: true),
                    DisableNotification = table.Column<bool>(type: "INTEGER", nullable: true),
                    UserName = table.Column<string>(type: "TEXT", nullable: true),
                    BotInGroup = table.Column<bool>(type: "INTEGER", nullable: true),
                    ShowRoles = table.Column<bool>(type: "INTEGER", nullable: true),
                    Mode = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    DayTime = table.Column<int>(type: "INTEGER", nullable: true),
                    NightTime = table.Column<int>(type: "INTEGER", nullable: true),
                    LynchTime = table.Column<int>(type: "INTEGER", nullable: true),
                    AllowTanner = table.Column<bool>(type: "INTEGER", nullable: true),
                    AllowFool = table.Column<bool>(type: "INTEGER", nullable: true),
                    AllowCult = table.Column<bool>(type: "INTEGER", nullable: true),
                    ShowRolesEnd = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    MaxPlayers = table.Column<int>(type: "INTEGER", nullable: true),
                    DisableFlee = table.Column<bool>(type: "INTEGER", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    ImageFile = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    GroupLink = table.Column<string>(type: "TEXT", nullable: true),
                    MemberCount = table.Column<int>(type: "INTEGER", nullable: true),
                    AllowExtend = table.Column<bool>(type: "INTEGER", nullable: true),
                    MaxExtend = table.Column<int>(type: "INTEGER", nullable: true),
                    EnableSecretLynch = table.Column<bool>(type: "INTEGER", nullable: true),
                    RandomModes = table.Column<bool>(type: "INTEGER", nullable: true),
                    Flags = table.Column<long>(type: "INTEGER", nullable: true),
                    BetaGroup = table.Column<bool>(type: "INTEGER", nullable: true),
                    RoleFlags = table.Column<long>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Group", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GroupDay1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GroupDay1LynchResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GroupNight1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "GroupRanking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GroupId = table.Column<int>(type: "INTEGER", nullable: false),
                    Language = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    PlayersCount = table.Column<int>(type: "INTEGER", nullable: false),
                    MinutesPlayed = table.Column<decimal>(type: "decimal(18, 10)", nullable: false),
                    LastRefresh = table.Column<DateTime>(type: "datetime", nullable: false),
                    Ranking = table.Column<decimal>(type: "decimal(18, 10)", nullable: true),
                    GamesPlayed = table.Column<int>(type: "INTEGER", nullable: false),
                    Show = table.Column<bool>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_groupranking", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GroupStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GroupId = table.Column<long>(type: "INTEGER", nullable: false),
                    GamesPlayed = table.Column<int>(type: "INTEGER", nullable: false),
                    MostKilledFirstNight = table.Column<string>(type: "TEXT", nullable: true),
                    MostKilledFirstPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    MostLynchedFirstNight = table.Column<string>(type: "TEXT", nullable: true),
                    MostLynchFirstPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    MostDeadFirstDay = table.Column<string>(type: "TEXT", nullable: true),
                    MostDeadFirstPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    BestSurvivor = table.Column<string>(type: "TEXT", nullable: true),
                    BestSurvivorPercent = table.Column<int>(type: "INTEGER", nullable: true),
                    LastRun = table.Column<DateTime>(type: "datetime", nullable: true),
                    GroupName = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GroupSta__3214EC07D0FE1CB9", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GroupSurvivorResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "KillMethod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KillMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LangPackGif",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LanguageName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    GifSet = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LangPackGif", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Base = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Variant = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    FileName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    IsDefault = table.Column<bool>(type: "INTEGER", nullable: false),
                    LangCode = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotifyGame",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    GroupId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Player",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Platform = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    PlatformId = table.Column<long>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", nullable: true),
                    Banned = table.Column<bool>(type: "INTEGER", nullable: true),
                    BannedBy = table.Column<string>(type: "TEXT", nullable: true),
                    HasPM = table.Column<bool>(type: "INTEGER", nullable: true),
                    BanReason = table.Column<string>(type: "TEXT", nullable: true),
                    ImageFile = table.Column<string>(type: "TEXT", nullable: true),
                    Language = table.Column<string>(type: "TEXT", nullable: true, defaultValue: "English"),
                    TempBanCount = table.Column<int>(type: "INTEGER", nullable: true),
                    HasPM2 = table.Column<bool>(type: "INTEGER", nullable: true),
                    HasDebugPM = table.Column<bool>(type: "INTEGER", nullable: true),
                    Achievements = table.Column<long>(type: "INTEGER", nullable: true),
                    WebUserId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                    DonationLevel = table.Column<int>(type: "INTEGER", nullable: true, defaultValue: 0),
                    Founder = table.Column<bool>(type: "INTEGER", nullable: true),
                    CustomGifSet = table.Column<string>(type: "TEXT", nullable: true),
                    GifPurchased = table.Column<bool>(type: "INTEGER", nullable: true, defaultValue: false),
                    NewAchievements = table.Column<byte[]>(type: "BLOB", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Player", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerMostKilledByResult",
                columns: table => new
                {
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false),
                    times = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "PlayerMostKilledResult",
                columns: table => new
                {
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    TelegramId = table.Column<long>(type: "INTEGER", nullable: false),
                    times = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "PlayerRolesResult",
                columns: table => new
                {
                    times = table.Column<int>(type: "INTEGER", nullable: true),
                    role = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "PlayerStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    GamesPlayed = table.Column<int>(type: "INTEGER", nullable: false),
                    GamesWon = table.Column<int>(type: "INTEGER", nullable: false),
                    GamesLost = table.Column<int>(type: "INTEGER", nullable: false),
                    MostCommonRole = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    MostKilled = table.Column<string>(type: "TEXT", nullable: true),
                    MostKilledBy = table.Column<string>(type: "TEXT", nullable: true),
                    MostCommonRolePercent = table.Column<int>(type: "INTEGER", nullable: false),
                    GamesSurvived = table.Column<int>(type: "INTEGER", nullable: false),
                    LastRun = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PlayerSt__3214EC07B1D226B3", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RefreshDate",
                columns: table => new
                {
                    Lock = table.Column<string>(type: "TEXT", unicode: false, fixedLength: true, maxLength: 1, nullable: false, defaultValue: "X"),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshDate", x => x.Lock);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey, x.UserId });
                    table.ForeignKey(
                        name: "FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Game",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GroupName = table.Column<string>(type: "TEXT", nullable: false),
                    GroupId = table.Column<long>(type: "INTEGER", nullable: false),
                    TimeStarted = table.Column<DateTime>(type: "datetime", nullable: true),
                    TimeEnded = table.Column<DateTime>(type: "datetime", nullable: true),
                    Winner = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    GrpId = table.Column<int>(type: "INTEGER", nullable: true),
                    Mode = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Beta = table.Column<bool>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Game", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Game_Group",
                        column: x => x.GrpId,
                        principalTable: "Group",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GroupAdmin",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "INTEGER", nullable: false),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK_GroupAdmin_Group",
                        column: x => x.GroupId,
                        principalTable: "Group",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupAdmin_Player",
                        column: x => x.PlayerId,
                        principalTable: "Player",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GameKill",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GameId = table.Column<int>(type: "INTEGER", nullable: false),
                    KillerId = table.Column<int>(type: "INTEGER", nullable: false),
                    VictimId = table.Column<int>(type: "INTEGER", nullable: false),
                    TimeStamp = table.Column<DateTime>(type: "datetime", nullable: false),
                    KillMethodId = table.Column<int>(type: "INTEGER", nullable: false),
                    Day = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameKill", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GameKill_Game",
                        column: x => x.GameId,
                        principalTable: "Game",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameKill_KillMethod",
                        column: x => x.KillMethodId,
                        principalTable: "KillMethod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameKill_Killer",
                        column: x => x.KillerId,
                        principalTable: "Player",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GamePlayer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    GameId = table.Column<int>(type: "INTEGER", nullable: false),
                    Survived = table.Column<bool>(type: "INTEGER", nullable: false),
                    Won = table.Column<bool>(type: "INTEGER", nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GamePlayer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GamePlayer_Game",
                        column: x => x.GameId,
                        principalTable: "Game",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GamePlayer_Player",
                        column: x => x.PlayerId,
                        principalTable: "Player",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Game_GrpId",
                table: "Game",
                column: "GrpId");

            migrationBuilder.CreateIndex(
                name: "IX_GameKill_GameId",
                table: "GameKill",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_GameKill_KillerId",
                table: "GameKill",
                column: "KillerId");

            migrationBuilder.CreateIndex(
                name: "IX_GameKill_KillMethodId",
                table: "GameKill",
                column: "KillMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_GamePlayer_GameId",
                table: "GamePlayer",
                column: "GameId");

            migrationBuilder.CreateIndex(
                name: "IX_GamePlayer_PlayerId",
                table: "GamePlayer",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAdmin_GroupId",
                table: "GroupAdmin",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAdmin_PlayerId",
                table: "GroupAdmin",
                column: "PlayerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "BotStatus",
                schema: "db_owner");

            migrationBuilder.DropTable(
                name: "ContestTerms",
                schema: "db_owner");

            migrationBuilder.DropTable(
                name: "DailyCount");

            migrationBuilder.DropTable(
                name: "DailyCountsResult");

            migrationBuilder.DropTable(
                name: "GameKill");

            migrationBuilder.DropTable(
                name: "GamePlayer");

            migrationBuilder.DropTable(
                name: "GetPlayTimeResult");

            migrationBuilder.DropTable(
                name: "GetRolesResult");

            migrationBuilder.DropTable(
                name: "GlobalBan",
                schema: "db_owner");

            migrationBuilder.DropTable(
                name: "GlobalDay1DeathResult");

            migrationBuilder.DropTable(
                name: "GlobalDay1LynchResult");

            migrationBuilder.DropTable(
                name: "GlobalNight1DeathResult");

            migrationBuilder.DropTable(
                name: "GlobalStats");

            migrationBuilder.DropTable(
                name: "GlobalSurvivorResult");

            migrationBuilder.DropTable(
                name: "GroupAdmin");

            migrationBuilder.DropTable(
                name: "GroupDay1DeathResult");

            migrationBuilder.DropTable(
                name: "GroupDay1LynchResult");

            migrationBuilder.DropTable(
                name: "GroupNight1DeathResult");

            migrationBuilder.DropTable(
                name: "GroupRanking");

            migrationBuilder.DropTable(
                name: "GroupStats");

            migrationBuilder.DropTable(
                name: "GroupSurvivorResult");

            migrationBuilder.DropTable(
                name: "LangPackGif");

            migrationBuilder.DropTable(
                name: "Language");

            migrationBuilder.DropTable(
                name: "NotifyGame");

            migrationBuilder.DropTable(
                name: "PlayerMostKilledByResult");

            migrationBuilder.DropTable(
                name: "PlayerMostKilledResult");

            migrationBuilder.DropTable(
                name: "PlayerRolesResult");

            migrationBuilder.DropTable(
                name: "PlayerStats");

            migrationBuilder.DropTable(
                name: "RefreshDate");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "KillMethod");

            migrationBuilder.DropTable(
                name: "Game");

            migrationBuilder.DropTable(
                name: "Player");

            migrationBuilder.DropTable(
                name: "Group");
        }
    }
}
