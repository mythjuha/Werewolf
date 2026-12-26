using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Werewolf.Database.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "db_owner");

            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.UserId);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AspNetRoles", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    Email = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: true),
                    SecurityStamp = table.Column<string>(type: "longtext", nullable: true),
                    PhoneNumber = table.Column<string>(type: "longtext", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LockoutEndDateUtc = table.Column<DateTime>(type: "datetime", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dbo.AspNetUsers", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "BotStatus",
                schema: "db_owner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    BotName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    BotStatus = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    BotLink = table.Column<string>(type: "longtext", unicode: false, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BotStatus", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ContestTerms",
                schema: "db_owner",
                columns: table => new
                {
                    TelegramId = table.Column<int>(type: "int", nullable: false),
                    AgreedTerms = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestTerms", x => x.TelegramId);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DailyCount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Day = table.Column<DateOnly>(type: "date", nullable: false),
                    Groups = table.Column<int>(type: "int", nullable: false),
                    Games = table.Column<int>(type: "int", nullable: false),
                    Users = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyCount", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DailyCountsResult",
                columns: table => new
                {
                    Day = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Games = table.Column<int>(type: "int", nullable: true),
                    Groups = table.Column<int>(type: "int", nullable: true),
                    players = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GetPlayTimeResult",
                columns: table => new
                {
                    Average = table.Column<int>(type: "int", nullable: true),
                    Minimum = table.Column<int>(type: "int", nullable: true),
                    Maximum = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GetRolesResult",
                columns: table => new
                {
                    name = table.Column<string>(type: "longtext", nullable: true),
                    role = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalBan",
                schema: "db_owner",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false),
                    Reason = table.Column<string>(type: "longtext", nullable: false),
                    Expires = table.Column<DateTime>(type: "datetime", nullable: false),
                    BannedBy = table.Column<string>(type: "longtext", nullable: false),
                    BanDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalBan", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalDay1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalDay1LynchResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalNight1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    GamesPlayed = table.Column<int>(type: "int", nullable: false),
                    PlayersKilled = table.Column<int>(type: "int", nullable: false),
                    PlayersSurvived = table.Column<int>(type: "int", nullable: false),
                    MostKilledFirstNight = table.Column<string>(type: "longtext", nullable: true),
                    MostKilledFirstPercent = table.Column<int>(type: "int", nullable: true),
                    MostLynchedFirstDay = table.Column<string>(type: "longtext", nullable: true),
                    MostLynchedFirstPercent = table.Column<int>(type: "int", nullable: true),
                    MostKilledFirstDay = table.Column<string>(type: "longtext", nullable: true),
                    MostKilledFirstDayPercent = table.Column<int>(type: "int", nullable: true),
                    BestSurvivor = table.Column<string>(type: "longtext", nullable: true),
                    BestSurvivorPercent = table.Column<int>(type: "int", nullable: true),
                    LastRun = table.Column<DateTime>(type: "datetime", nullable: true),
                    TotalPlayers = table.Column<int>(type: "int", nullable: true),
                    TotalGroups = table.Column<int>(type: "int", nullable: true),
                    MostKilledFirstNightId = table.Column<long>(type: "bigint", nullable: true),
                    MostLynchedFirstDayId = table.Column<long>(type: "bigint", nullable: true),
                    MostKilledFirstDayId = table.Column<long>(type: "bigint", nullable: true),
                    BestSurvivorId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GlobalSt__3214EC071820A9D5", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GlobalSurvivorResult",
                columns: table => new
                {
                    pct = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Group",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "longtext", nullable: false),
                    GroupId = table.Column<long>(type: "bigint", nullable: false),
                    Preferred = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    Language = table.Column<string>(type: "longtext", nullable: true),
                    DisableNotification = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    UserName = table.Column<string>(type: "longtext", nullable: true),
                    BotInGroup = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ShowRoles = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    Mode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    DayTime = table.Column<int>(type: "int", nullable: true),
                    NightTime = table.Column<int>(type: "int", nullable: true),
                    LynchTime = table.Column<int>(type: "int", nullable: true),
                    AllowTanner = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    AllowFool = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    AllowCult = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    ShowRolesEnd = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    MaxPlayers = table.Column<int>(type: "int", nullable: true),
                    DisableFlee = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    ImageFile = table.Column<string>(type: "longtext", nullable: true),
                    Description = table.Column<string>(type: "longtext", nullable: true),
                    GroupLink = table.Column<string>(type: "longtext", nullable: true),
                    MemberCount = table.Column<int>(type: "int", nullable: true),
                    AllowExtend = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    MaxExtend = table.Column<int>(type: "int", nullable: true),
                    EnableSecretLynch = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    RandomModes = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    Flags = table.Column<long>(type: "bigint", nullable: true),
                    BetaGroup = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    RoleFlags = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Group", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GroupDay1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GroupDay1LynchResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GroupNight1DeathResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GroupRanking",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    Language = table.Column<string>(type: "varchar(450)", maxLength: 450, nullable: false),
                    PlayersCount = table.Column<int>(type: "int", nullable: false),
                    MinutesPlayed = table.Column<decimal>(type: "decimal(18,10)", nullable: false),
                    LastRefresh = table.Column<DateTime>(type: "datetime", nullable: false),
                    Ranking = table.Column<decimal>(type: "decimal(18,10)", nullable: true),
                    GamesPlayed = table.Column<int>(type: "int", nullable: false),
                    Show = table.Column<bool>(type: "tinyint(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_groupranking", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GroupStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    GroupId = table.Column<long>(type: "bigint", nullable: false),
                    GamesPlayed = table.Column<int>(type: "int", nullable: false),
                    MostKilledFirstNight = table.Column<string>(type: "longtext", nullable: true),
                    MostKilledFirstPercent = table.Column<int>(type: "int", nullable: true),
                    MostLynchedFirstNight = table.Column<string>(type: "longtext", nullable: true),
                    MostLynchFirstPercent = table.Column<int>(type: "int", nullable: true),
                    MostDeadFirstDay = table.Column<string>(type: "longtext", nullable: true),
                    MostDeadFirstPercent = table.Column<int>(type: "int", nullable: true),
                    BestSurvivor = table.Column<string>(type: "longtext", nullable: true),
                    BestSurvivorPercent = table.Column<int>(type: "int", nullable: true),
                    LastRun = table.Column<DateTime>(type: "datetime", nullable: true),
                    GroupName = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GroupSta__3214EC07D0FE1CB9", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GroupSurvivorResult",
                columns: table => new
                {
                    pct = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "KillMethod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KillMethod", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LangPackGif",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    LanguageName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    GifSet = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LangPackGif", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Language",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Base = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Variant = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    FileName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    IsDefault = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    LangCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Language", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "NotifyGame",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Player",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Platform = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    PlatformId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "longtext", nullable: false),
                    UserName = table.Column<string>(type: "longtext", nullable: true),
                    Banned = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    BannedBy = table.Column<string>(type: "longtext", nullable: true),
                    HasPM = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    BanReason = table.Column<string>(type: "longtext", nullable: true),
                    ImageFile = table.Column<string>(type: "longtext", nullable: true),
                    Language = table.Column<string>(type: "longtext", nullable: true, defaultValue: "English"),
                    TempBanCount = table.Column<int>(type: "int", nullable: true),
                    HasPM2 = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    HasDebugPM = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    Achievements = table.Column<long>(type: "bigint", nullable: true),
                    WebUserId = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    DonationLevel = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    Founder = table.Column<bool>(type: "tinyint(1)", nullable: true),
                    CustomGifSet = table.Column<string>(type: "longtext", nullable: true),
                    GifPurchased = table.Column<bool>(type: "tinyint(1)", nullable: true, defaultValue: false),
                    NewAchievements = table.Column<byte[]>(type: "varbinary(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Player", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlayerMostKilledByResult",
                columns: table => new
                {
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false),
                    times = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlayerMostKilledResult",
                columns: table => new
                {
                    Name = table.Column<string>(type: "longtext", nullable: true),
                    TelegramId = table.Column<long>(type: "bigint", nullable: false),
                    times = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlayerRolesResult",
                columns: table => new
                {
                    times = table.Column<int>(type: "int", nullable: true),
                    role = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PlayerStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    GamesPlayed = table.Column<int>(type: "int", nullable: false),
                    GamesWon = table.Column<int>(type: "int", nullable: false),
                    GamesLost = table.Column<int>(type: "int", nullable: false),
                    MostCommonRole = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    MostKilled = table.Column<string>(type: "longtext", nullable: true),
                    MostKilledBy = table.Column<string>(type: "longtext", nullable: true),
                    MostCommonRolePercent = table.Column<int>(type: "int", nullable: false),
                    GamesSurvived = table.Column<int>(type: "int", nullable: false),
                    LastRun = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PlayerSt__3214EC07B1D226B3", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RefreshDate",
                columns: table => new
                {
                    Lock = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: false, defaultValue: "X"),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshDate", x => x.Lock);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    ClaimType = table.Column<string>(type: "longtext", nullable: true),
                    ClaimValue = table.Column<string>(type: "longtext", nullable: true)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    UserId = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false),
                    RoleId = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Game",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    GroupName = table.Column<string>(type: "longtext", nullable: false),
                    GroupId = table.Column<long>(type: "bigint", nullable: false),
                    TimeStarted = table.Column<DateTime>(type: "datetime", nullable: true),
                    TimeEnded = table.Column<DateTime>(type: "datetime", nullable: true),
                    Winner = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    GrpId = table.Column<int>(type: "int", nullable: true),
                    Mode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Beta = table.Column<bool>(type: "tinyint(1)", nullable: true)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GroupAdmin",
                columns: table => new
                {
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    PlayerId = table.Column<int>(type: "int", nullable: false)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GameKill",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    GameId = table.Column<int>(type: "int", nullable: false),
                    KillerId = table.Column<int>(type: "int", nullable: false),
                    VictimId = table.Column<int>(type: "int", nullable: false),
                    TimeStamp = table.Column<DateTime>(type: "datetime", nullable: false),
                    KillMethodId = table.Column<int>(type: "int", nullable: false),
                    Day = table.Column<int>(type: "int", nullable: false)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GamePlayer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    PlayerId = table.Column<int>(type: "int", nullable: false),
                    GameId = table.Column<int>(type: "int", nullable: false),
                    Survived = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Won = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Role = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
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
                })
                .Annotation("MySQL:Charset", "utf8mb4");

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
