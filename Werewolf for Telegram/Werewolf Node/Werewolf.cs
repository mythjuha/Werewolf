using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Database;
using Shared;
using Shared.Commands;
using Shared.Commands.Actions.GameActions;
using Shared.Commands.Actions.GameActions.DayActions;
using Shared.Enumerations;
using Shared.Extensions;
using Shared.Helpers;
using Shared.Interfaces;
using static Shared.Commands.SelectionActionRequest;

using DevPlayerPlatform;

using Werewolf_Node.Enumerations;
using Werewolf_Node.Extensions;
using Werewolf_Node.Helpers;
using Werewolf_Node.Models;
using Azure.Identity;
using Werewolf_Node.Models.Roles;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

// ReSharper disable PossibleMultipleEnumeration warning
#pragma warning disable 4014

namespace Werewolf_Node
{
    internal partial class Werewolf : IDisposable
    {
        #region Base game information
        public Node Node { get; }

        private IServiceProvider ServiceProvider { get; }
        private ILogger Log { get; }

        /// <summary>
        /// Platform on which the game is played (Telegram, Discord, ...)
        /// </summary>
        public IGamePlatform Platform { get; }

        /// <summary>
        /// Platform channel the game is played in
        /// </summary>
        public IChannel Channel { get; }

        /// <summary>
        /// User who started the game
        /// </summary>
        public IUser User { get; }

        public Guid Id { get; }
        public Int32 DatabaseId { get; set; } // Do we need a seperate ID and DatabaseID ?
        public Group DbGroup;

        #endregion

        #region Configuration
        public const String DefaultLanguage = "English SFW";

        public LangFile Language { get; set; }
        public LangFile FallbackLanguage { get; set; }

        public Boolean RandomMode { get; set; } = false;
        public Boolean ShowRolesOnDeath { get; set; }
        public Boolean SecretLynch { get; set; }
        public Boolean ShowIDs { get; set; }
        public Boolean AllowNSFW { get; set; }
        public Boolean ThiefFull { get; set; }
        public Boolean AllowArsonist { get; set; }
        public Boolean BurningOverkill { get; set; }
        public Boolean SecretLynchShowVoters { get; set; }
        public Boolean SecretLynchShowVotes { get; set; }
        public Boolean ShufflePlayerList { get; set; }
        public String ShowRolesEnd { get; set; }
        #endregion

        #region GameState
        public GameMode GameMode { get; set; }
        public GameState State { get; set; }
        public List<IPlayer> Players { get; } = new List<IPlayer>();

        internal List<IRole> PossibleRoles { get; set; }

        /// <summary>
        /// Day (round) counter of the game
        /// </summary>
        public Int32 GameDay { get; set; }

        /// <summary>
        /// Current round phase/time
        /// </summary>
        public GameTime Time { get; set; }
        #endregion

        #region Technical / Inner workings
        /// <summary>
        /// Special object used to lock certain critical parts of the game initialization sequence
        /// </summary>
        public AsyncLock StateLock { get; } = new();

        public Boolean MessageQueueing { get; set; } = true;
        #endregion

        #region Temporary properties (mainly used by game logic)
        private Boolean _playerListChanged = true;

        /// <summary>
        /// List of players that joined since the last announcement
        /// </summary>
        private List<IPlayer> RecentlyJoinedPlayers { get; } = new List<IPlayer>();

        private Int32 _secondsToAdd = 0;

        /// <summary>
        /// List of players who have extended the game joining time, to prevent endless extending or game blocking behaviour
        /// </summary>
        private List<Int64> HaveExtended = new List<Int64>(); // TODO: Hold IPlayer instead of ID?

        /// <summary>
        /// If true, dnds the join timer and starts the game. Can be triggered because the game is full or through game commands
        /// </summary>
        private Boolean ForceStartGame { get; set; }

        /// <summary>
        ///  Set to true if the game has run for a long period of time (1h). Used to reward achievements.
        /// </summary>
        private Boolean LongHaulReached { get; set; }


        #region Game related properties
        internal Boolean WolfCubKilled { get; set; }
        private Boolean NoOneCastLynch { get; set; }
        internal Boolean SilverSpread { get; set; }
        internal Boolean SandmanSleep { get; set; }
        private Boolean PacifistUsed { get; set; }
        private Boolean DoubleLynch { get; set; }
        internal DateTime LastGrave { get; set; } = DateTime.MinValue;
        internal DateTime SecondLastGrave { get; set; } = DateTime.MinValue;
        #endregion
        #endregion

        private ActionRequest JoinButton { get; set; }

        /// <summary>
        /// The message that shows the current player list. Needed to update the message as players join/leave.
        /// </summary>
        private IMessage PlayerListMessage { get; set; } = null;

        /// <summary>
        /// The message that gets send when a new game is created. This message also holds a join button but should not get removed on game start/end
        /// </summary>
        private IMessage GameStartMessage { get; set; }

        /// <summary>
        /// Messages that have a 'join' button. Needed to remove the buttons once the game starts.
        /// </summary>
        private List<IMessage> JoinMessages { get; } = new List<IMessage>();

        public DateTime LastPlayersOutput = DateTime.Now;


        private DateTime _timeStarted;
        private TimeSpan? _timePlayed = null;

        private String FirstMessage { get; set; } = String.Empty;
        private DateTime LastJoinButtonShowed = DateTime.MinValue;

        private const String GifPrefix = "https://tgwerewolf.com/gifs/";

        public List<String> VillagerDieImages,
            WolfWin,
            WolvesWin,
            VillagersWin,
            NoWinner,
            StartGame,
            StartChaosGame,
            TannerWin,
            CultWins,
            SerialKillerWins,
            LoversWin,
            SKKilled,
            ArsonistWins,
            BurnToDeath;

        public Dictionary<int, string> CustomWinMessages = new Dictionary<int, string>
        {
            // Permanent
            { 786889199, "Kindness is like snow, it beautifies everything it covers ❄️" }, // As a reward for insane donations to keep up our bots :)

            // Expires 04 May 2021, Christmas Event Prize
            { 927424174, "در تو، من نیست \nو در من سراسر توست\nدر انتها؛ \nآنچه رفته ست میان من و تو\nتو خالی شده ای و من سراسر پُر\nآری!\nتو باخته ای و من سراسر بُرد ...\n\nیه بازی دیگه، یه بار دیگه اثبات پرو بودن ℳεɦ∂ɨ❤️{ ωσℓƒ }❤️ رو مشاهده میکنید...😎\nبار دیگر شاهد برد بی نظیر مهدی و مهارت اون توی بازی بودید\nبرید برا بچه محلاتون تعریف کنید🤞" },

            // Expires 04 May 2021, Christmas Event Prize
            { 588510620, "Whether you win or lose… You can always come out ahead by learning from the experience\n~ Kinnice" }
        };

        #region Constructor
        /// <summary>
        /// Starts a new instance of a werewolf game
        /// </summary>
        public Werewolf(IServiceProvider serviceProvider, Node node, IGamePlatform gamePlatform, IChannel channel, IUser user, Guid gameId, GameMode gameMode)
        {
            this.ServiceProvider = serviceProvider;
            this.Log = serviceProvider.GetRequiredService<ILogger<Werewolf>>();

            this.Node = node;
            this.Platform = gamePlatform;
            this.Channel = channel;
            this.User = user;

            this.Id = gameId;
            this.GameMode = gameMode;

            this.FallbackLanguage = LanguageHelper.GetLanguage(DefaultLanguage);

            VillagerDieImages = Settings.VillagerDieImages.ToList();
            WolfWin = Settings.WolfWin.ToList();
            WolvesWin = Settings.WolvesWin.ToList();
            VillagersWin = Settings.VillagersWin.ToList();
            NoWinner = Settings.NoWinner.ToList();
            StartGame = Settings.StartGame.ToList();
            StartChaosGame = Settings.StartChaosGame.ToList();
            TannerWin = Settings.TannerWin.ToList();
            CultWins = Settings.CultWins.ToList();
            SerialKillerWins = Settings.SerialKillerWins.ToList();
            LoversWin = Settings.LoversWin.ToList();
            SKKilled = Settings.SKKilled.ToList();
            ArsonistWins = Settings.ArsonistWins.ToList();
            BurnToDeath = Settings.BurnToDeath.ToList();
        }

        public async Task Start()
        {
            try
            {
                Task.Run(GroupQueue);

                using (var db = new WWCoreContext())
                {
                    this.DbGroup = db.Groups.FirstOrDefault(x => x.GroupId == this.Channel.Id);

                    if (this.DbGroup == null)
                    {
                        this.MessageQueueing = false;
                        this.Node.RemoveGame(this);
                        return;
                    }

                    try
                    {
                        var memberCount = await this.Platform.GetChannelMemberCount(this.Channel); // Program.Bot.SendRequest(new GetChatMemberCountRequest { ChatId = chatid }).Result;
                        this.DbGroup.MemberCount = memberCount;
                        db.SaveChanges();
                    }
                    catch
                    {
                        // ignored
                    }


                    this.Language = LanguageHelper.GetLanguage(this.DbGroup.Language, this.DbGroup.HasFlag(GroupConfig.RandomLangVariant));
                    this.AllowNSFW = this.DbGroup.HasFlag(GroupConfig.AllowNSFW);

                    var player = db.Players.FirstOrDefault(x => x.PlatformId == this.User.PlatformId);

                    if (player?.CustomGifSet != null)
                    {
                        var gifset = JsonSerializer.Deserialize<CustomGifData>(player.CustomGifSet);

                        if (gifset.Approved == true)
                        {
                            if (!(gifset.NSFW == true && !AllowNSFW))
                            {
                                if (gifset.StartChaosGame != null)
                                {
                                    StartChaosGame.Clear();
                                    StartChaosGame.Add(gifset.StartChaosGame);
                                }

                                if (gifset.StartGame != null)
                                {
                                    StartGame.Clear();
                                    StartGame.Add(gifset.StartGame);
                                }
                            }
                        }
                    }

                    this.DbGroup.UpdateFlags();
                    this.ShowIDs = DbGroup.HasFlag(GroupConfig.ShowIDs);
                    this.ShufflePlayerList = DbGroup.HasFlag(GroupConfig.ShufflePlayerList);
                    this.RandomMode = DbGroup.HasFlag(GroupConfig.RandomMode);

                    db.SaveChanges();

                    var modes = Enum.GetValues(typeof(GameMode)).Cast<GameMode>();

                    if (this.RandomMode)
                    {
                        this.GameMode = modes.ElementAt(Random.Shared.Next(modes.Count()));

                        this.ThiefFull = Random.Shared.Next(100) < 50;
                        this.SecretLynch = Random.Shared.Next(100) < 50;
                        this.ShowRolesOnDeath = Random.Shared.Next(100) < 50;
                        this.SecretLynchShowVotes = Random.Shared.Next(100) < 50;
                        this.SecretLynchShowVoters = Random.Shared.Next(100) < 50;
                        this.AllowArsonist = Random.Shared.Next(100) < 50;
                        this.BurningOverkill = Random.Shared.Next(100) < 1;

                        var r = Random.Shared.Next(100);

                        if (r < 33)
                            this.ShowRolesEnd = "None";
                        else if (r < 67)
                            this.ShowRolesEnd = "Living";
                        else
                            this.ShowRolesEnd = "All";

                    }
                    else
                    {
                        //decide if chaos or not
                        this.GameMode = DbGroup.Mode == "Player" ? this.GameMode : modes.FirstOrDefault(x => x.ToString() == DbGroup.Mode);
                        this.ShowRolesEnd = DbGroup.ShowRolesEnd;
                        this.ThiefFull = DbGroup.HasFlag(GroupConfig.ThiefFull);
                        this.SecretLynch = DbGroup.HasFlag(GroupConfig.EnableSecretLynch);
                        this.ShowRolesOnDeath = DbGroup.HasFlag(GroupConfig.ShowRolesDeath);
                        this.SecretLynchShowVotes = DbGroup.HasFlag(GroupConfig.SecretLynchShowVotes);
                        this.SecretLynchShowVoters = DbGroup.HasFlag(GroupConfig.SecretLynchShowVoters);
                        this.AllowArsonist = DbGroup.HasFlag(GroupConfig.AllowArsonist);
                        this.BurningOverkill = DbGroup.HasFlag(GroupConfig.BurningOverkill);
                    }
                }

                await this.AddPlayer(this.User);

                //var deeplink = $"{Program.ClientId}{Guid}";
                //JoinButton = new InlineKeyboardMarkup(new[] { InlineKeyboardButton.WithUrl(this.GetLocaleString("JoinButton"), $"https://t.me/{Node.Me.Username}?start=join" + deeplink) });

                this.JoinButton = new JoinGameAction(this.GetLocaleString("JoinButton"));

                //RequestPMButton = new InlineKeyboardMarkup(new[] { InlineKeyboardButton.WithUrl("Start Me", "http://t.me/" + Node.Me.Name) });

                switch (GameMode)
                {
                    case GameMode.Chaos:
                        this.FirstMessage = this.GetLocaleString("PlayerStartedChaosGame", this.Platform.GetUserHandle(this.User));

                        //< a href = '{GifPrefix}{GetRandomImage(StartChaosGame)}.mp4' >\u200C</ a >
                        this.GameStartMessage = await this.Platform.SendMessageToChannel(this.Channel,
                            new GameMessage($"{this.FirstMessage}")
                            {
                                Actions = [this.JoinButton],
                                ImageUrl = $"{GifPrefix}{GetRandomImage(StartChaosGame)}.mp4"
                            });

                        break;
                    default:
                        this.FirstMessage = this.GetLocaleString("PlayerStartedGame", this.Platform.GetUserHandle(this.User));

                        this.GameStartMessage = await this.Platform.SendMessageToChannel(this.Channel,
                            new GameMessage($"{this.FirstMessage}")
                            {
                                Actions = [this.JoinButton],
                                ImageUrl = $"{GifPrefix}{GetRandomImage(StartGame)}.mp4"
                            });

                        break;
                }

                // This can stay turned off now I think. Can enable it again if players don't get it at all
                // SendWithQueue(GetLocaleString("NoAutoJoin", u.Username != null ? ("@" + u.Username) : u.FirstName.ToBold()));
                await SendPlayerList();

                Task.Run(GameTimer);
                //new Thread(GameTimer).Start();
            }
            catch (Exception ex)
            {
                while (ex.InnerException != null)
                    ex = ex.InnerException;

                await this.Platform.SendMessageToChannel(this.Channel, new GameMessage("Hmm.. something went wrong, please try starting the game again...\n" + ex.Message));

//#if DEBUG
//                await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(ex.StackTrace));
//#else
//                await this.Platform.SendMessageToChannel(this.Platform.ErrorChannel, 
//                    new GameMessage(Program.Version.FileVersion + $"\nGroup: {ChatId} ({ChatGroup})\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{ex.Message}\n{ex.StackTrace}"));
//#endif
                Node.RemoveGame(this);
            }
        }
        #endregion

        #region Main bits
        /// <summary>
        /// The main timer for the game
        /// </summary>
        private async Task GameTimer()
        {
            try
            {
                //Send($"{Settings.GameJoinTime} seconds to join!");
                //start with the joining time
                var count = Players.Count;
                int secondsElapsed = 0;

                for (var i = 0; i < Settings.GameJoinTime; i++)
                {
                    if (Players == null) //killed extra game
                        return;

                    if (this.ForceStartGame)
                    {
                        this.ForceStartGame = false;
                        break;
                    }

                    _requestPlayerListUpdate = true;

                    if (count != Players.Count) //if a player joined, add time
                    {
                        i = Math.Min(i, Math.Max(120, i - 30));
                        count = Players.Count;
                    }

                    if (secondsElapsed++ % 30 == 0 && RecentlyJoinedPlayers.Any()) //every 30 seconds, say in group who have joined
                    {
                        SendWithQueue(this.GetLocaleString("HaveJoined", RecentlyJoinedPlayers.Aggregate("", (cur, p) => cur + p.GetName() + (ShowIDs ? $" (ID: <code>{p.User.PlatformId}</code>)\n" : ", ")).TrimEnd(',', ' ') + (ShowIDs ? "" : " ")));
                        RecentlyJoinedPlayers.Clear();
                    }

                    try
                    {
                        IMessage r = null;

                        var importantSeconds = new[] { 10, 30, 60 }; //notify when time is running out

                        foreach (var s in importantSeconds)
                        {
                            if (i == Settings.GameJoinTime - s)
                            {
                                var str = s == 60 ? this.GetLocaleString("MinuteLeftToJoin") : this.GetLocaleString("SecondsLeftToJoin", s.ToString().ToBold(TextMode.Markdown));
                                r = await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(str, TextMode.Markdown) { Actions = [JoinButton] });
                                break;
                            }
                        }

                        if (_secondsToAdd != 0)
                        {
                            i = Math.Max(i - _secondsToAdd, Settings.GameJoinTime - Settings.MaxJoinTime);

                            if (Settings.GameJoinTime > i)
                            {
                                r = await this.Platform.SendMessageToChannel(this.Channel,
                                    new GameMessage(this.GetLocaleString(_secondsToAdd > 0 ? "SecondsAdded" : "SecondsRemoved",
                                                                    Math.Abs(_secondsToAdd).ToString().ToBold(TextMode.Markdown),
                                                                    TimeSpan.FromSeconds(Settings.GameJoinTime - i).ToString(@"mm\:ss").ToBold(TextMode.Markdown)
                                    ), TextMode.Markdown)
                                    { Actions = [JoinButton] });
                            }

                            _secondsToAdd = 0;
                        }

                        if (r != null)
                            JoinMessages.Add(r);
                    }
                    catch
                    {
                        // ignored
                    }

                    Thread.Sleep(1000);
                }

                this.GameStartMessage.Actions = [];
                await this.Platform.ModifyMessage(this.Channel, GameStartMessage);

                //Program.Bot.SendRequest(new EditMessageReplyMarkupRequest { ChatId = this.Channel, MessageId = _joinMessage });

                using (await this.StateLock.LockAsync()) // Multithreaded lock mechanism. Make sure no players are in the middle of joining before switching the game state (see AddPlayer())
                {
                    this.State = GameState.Initializing;
                }

                //IsJoining = false;
                //IsInitializing = true;

                Thread.Sleep(2000); //wait for last second joins

                await RemoveJoinMessages();

                //check we have enough players...
                if (Players.Count < Settings.MinPlayers)
                {
                    SendWithQueue(this.GetLocaleString("NotEnoughPlayers"));

                    Node.RemoveGame(this);
                    return;
                }

                SendWithQueue(this.GetLocaleString("StartingGameWait"));
                _playerListChanged = true;

                if (Players.Count(x => (x.GifPack?.Approved ?? false) && x.DonationLevel >= 10) > 0)
                {
                    var cMsg = "Players with custom gif packs:\n";
                    var customs = Players.Where(x => (x.GifPack?.Approved ?? false) && x.DonationLevel >= 10);
                    if (!AllowNSFW)
                        customs = customs.Where(x => !x.GifPack.NSFW);
                    if (customs.Any(x => x.GifPack.CultWins != null))
                        CultWins = customs.Where(x => x.GifPack.CultWins != null).Select(x => x.GifPack.CultWins).ToList();
                    if (customs.Any(x => x.GifPack.LoversWin != null))
                        LoversWin = customs.Where(x => x.GifPack.LoversWin != null).Select(x => x.GifPack.LoversWin).ToList();
                    if (customs.Any(x => x.GifPack.NoWinner != null))
                        NoWinner = customs.Where(x => x.GifPack.NoWinner != null).Select(x => x.GifPack.NoWinner).ToList();
                    if (customs.Any(x => x.GifPack.SerialKillerWins != null))
                        SerialKillerWins = customs.Where(x => x.GifPack.SerialKillerWins != null).Select(x => x.GifPack.SerialKillerWins).ToList();
                    if (customs.Any(x => x.GifPack.TannerWin != null))
                        TannerWin = customs.Where(x => x.GifPack.TannerWin != null).Select(x => x.GifPack.TannerWin).ToList();
                    if (customs.Any(x => x.GifPack.VillagerDieImage != null))
                        VillagerDieImages = customs.Where(x => x.GifPack.VillagerDieImage != null).Select(x => x.GifPack.VillagerDieImage).ToList();
                    if (customs.Any(x => x.GifPack.VillagersWin != null))
                        VillagersWin = customs.Where(x => x.GifPack.VillagersWin != null).Select(x => x.GifPack.VillagersWin).ToList();
                    if (customs.Any(x => x.GifPack.WolfWin != null))
                        WolfWin = customs.Where(x => x.GifPack.WolfWin != null).Select(x => x.GifPack.WolfWin).ToList();
                    if (customs.Any(x => x.GifPack.WolvesWin != null))
                        WolvesWin = customs.Where(x => x.GifPack.WolvesWin != null).Select(x => x.GifPack.WolvesWin).ToList();
                    if (customs.Any(x => x.GifPack.SKKilled != null))
                        SKKilled = customs.Where(x => x.GifPack.SKKilled != null).Select(x => x.GifPack.SKKilled).ToList();
                    if (customs.Any(x => x.GifPack.ArsonistWins != null))
                        ArsonistWins = customs.Where(x => x.GifPack.ArsonistWins != null).Select(x => x.GifPack.ArsonistWins).ToList();
                    if (customs.Any(x => x.GifPack.BurnToDeath != null))
                        BurnToDeath = customs.Where(x => x.GifPack.BurnToDeath != null).Select(x => x.GifPack.BurnToDeath).ToList();

                    foreach (var p in customs)
                    {
                        cMsg += p.GetName() + Environment.NewLine;
                    }

                    await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(cMsg));

                    //Send(cMsg);
                }

                //IsRunning = true;

                if (!await AssignRoles())
                    return; // Game failed to assign roles.

                //create new game for database
                using (var db = new WWCoreContext())
                {
                    _timeStarted = DateTime.Now;

                    var game = new Database.Game
                    {
                        GroupName = this.Channel.Name,
                        TimeStarted = _timeStarted,
                        GroupId = this.Channel.Id,
                        GrpId = int.Parse(DbGroup.Id.ToString()),
                        Mode = GameMode.ToString(),
#if BETA
                        Beta = true,
#endif
                    };

                    db.SaveChanges();
                    db.Games.Add(game);
                    db.SaveChanges();

                    foreach (var p in this.Players)
                    {
                        //make sure they have DB entries
                        var dbp = db.Players.FirstOrDefault(x => x.PlatformId == p.PlatformId);

                        if (dbp == null)
                        {
                            dbp = new Player { PlatformId = p.PlatformId, Language = this.Language.Name };
                            db.Players.Add(dbp);
                        }

                        dbp.Name = p.Name;
                        dbp.UserName = p.User.Name;

                        p.Language = dbp.Language;

                        db.SaveChanges();

                        var gamePlayer = new GamePlayer
                        {
                            GameId = game.Id,
                            Survived = true,
                            Role = p.PlayerRole.ToString()
                        };

                        dbp.GamePlayers.Add(gamePlayer);
                        db.SaveChanges();

                        //new Task(() => { ImageHelper.GetUserImage(p.TeleUser.Id); }).Start();
                    }

                    DatabaseId = db.Games.Where(x => x.GroupId == this.Channel.Id).OrderByDescending(x => x.Id).FirstOrDefault()?.Id ?? 0;

                    db.ExecuteSql($"DELETE FROM NotifyGame WHERE GroupId = {this.Channel.Id}");
                }



                //IsInitializing = false;

                //disable Inconspicuous achievement if less than 20 players
                if (Players.Count < 20)
                {
                    foreach (var p in this.Players.Where(x => x != null))
                    {
                        p.HasBeenVoted = true;
                    }
                }

                await NotifyRoles();

                this.Time = GameTime.Night;
                this.State = GameState.Active;

                while (this.State == GameState.Active)
                {
                    this.GameDay++;

                    if (this.State != GameState.Active) 
                        break;

                    await CheckRoleChanges();
                    await CheckLongHaul();
                    await NightCycle();

                    if (this.State != GameState.Active) 
                        break;

                    await CheckRoleChanges();
                    await CheckLongHaul();
                    await DayCycle();

                    if (this.State != GameState.Active) 
                        break;

                    await CheckRoleChanges();
                    await CheckLongHaul();
                    await LynchCycle();
                }
            }
            catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
            {
                var msg = "";
                if (ex.InnerException != null)
                    msg += ex.InnerException.Message;

                await this.Platform.SendMessageToChannel(this.Channel, new GameMessage("Something just went terribly wrong, I had to cancel the game...."));

                if (this.Platform.ErrorChannel != null)
                {
                    await this.Platform.SendMessageToChannel(this.Platform.ErrorChannel, new GameMessage(
                        Program.Version.FileVersion +
                        $"\nGroup: {this.Channel.Id} ({this.Channel.Name})\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{ex.Message}\n{msg}\n{ex.StackTrace}"));
                }

                //Send("Something just went terribly wrong, I had to cancel the game....");
                //Send(
                //    Program.Version.FileVersion +
                //    $"\nGroup: {this.Channel.Id} ({this.Channel.Name})\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{ex.Message}\n{msg}\n{ex.StackTrace}",
                //    Program.ErrorGroup);
            }
            catch (Exception ex)
            {
                await LogAllExceptions(ex);
                await this.Platform.SendMessageToChannel(this.Channel, new GameMessage("Something just went terribly wrong, I had to cancel the game....\n" + ex.Message));
#if DEBUG
                if (this.Platform.ErrorChannel != null)
                    await this.Platform.SendMessageToChannel(this.Platform.ErrorChannel, new GameMessage(ex.StackTrace));
#else
                //this would be a duplicate
                //Send(Program.Version.FileVersion + $"\nGroup: {ChatId} ({ChatGroup})\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{ex.Message}\n{ex.StackTrace}", Program.ErrorGroup);
#endif
            }
            finally
            {
                Node.RemoveGame(this);
            }
        }

        /// <summary>
        /// Add (Join) a player to the game
        /// </summary>
        /// <param name="u">Telegram user who is joining</param>
        /// <param name="notify">Should we announce the join?</param>
        public async Task AddPlayer(IUser u, ICallbackSource source = null)
        {
            try
            {
                IPlayer p;

                using (var asyncLock = await this.StateLock.LockAsync()) // Lock the game state. Used to prevent multiple people joining at the same time (and messing up max player limits), or to prevent the game from starting while a player is joining
                {
                    if (this.State != GameState.Joining) // !IsJoining || IsInitializing)
                    {
                        //SendWithQueue(GetLocaleString("NoJoinGameRunning"));
                        return;
                    }

                    //first check the player hasn't already joined
                    if (this.Players.Any(x => x.PlatformName == u.PlatformName && x.PlatformId == u.PlatformId))
                    {
                        //SendWithQueue(GetLocaleString("AlreadyJoined"));
                        return;
                    }

                    p = new IPlayer
                    {
                        User = u,
                        HasPM = false,
                    };

                    //if ()
                    //{
                    //    var dbuser = GetDBPlayer(p);
                    //    if (dbuser != null)
                    //    {
                    //        dbuser.Banned = true;
                    //        DB.SaveChanges();
                    //        Send(GetLocaleString("BannedForExploit", p.Name));
                    //    }
                    //}

                    if (p.Name.StartsWith("/") || String.IsNullOrEmpty(p.Name) || p.Name.Trim().ToLower() == "skip" || p.Name.Trim().ToLower() == this.GetLocaleString("Skip").ToLower())
                    {
                        asyncLock.Release(); // Release the lock early, no need to wait for the message to be sent

                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("ChangeNameToJoin", u.Name))
                        {
                            ReplySource = source
                        });
                        //Send(GetLocaleString("ChangeNameToJoin",
                        //    String.IsNullOrWhiteSpace(u.Username) ? u.FirstName + " " + u.LastName : "@" + u.Username), p.Id);
                        return;
                    }

                    if (this.Players.Any(x => x.Name == p.Name))
                    {
                        asyncLock.Release(); // Release the lock early, no need to wait for the message to be sent

                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("NameExists", p.GetName(), p.User.Name))
                        {
                            ReplySource = source
                        });

                        return;
                    }

                    if (this.Players.Count >= Settings.MaxPlayers)
                    {
                        asyncLock.Release(); // Release the lock early, no need to wait for the message to be sent

                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("PlayerLimitReached"))
                        {
                            ReplySource = source
                        });

                        return;
                    }

                    //add player
                    this.Players.Add(p);

                    if (p.User != this.User) // Do not add the game starter to the recently joined list
                        this.RecentlyJoinedPlayers.Add(p);
                }

                var groupname = String.IsNullOrWhiteSpace(DbGroup.GroupLink) ? this.Channel.Name : $"<a href=\"{DbGroup.GroupLink}\">{this.Channel.Name.FormatHTML()}</a>";

                //Send(GetLocaleString("YouJoined", groupname), p.Id);

                //var msg = GetLocaleString("PlayerJoined", p.GetName(), Players.Count.ToBold(), Settings.MinPlayers.ToBold(),
                //    DbGroup.MaxPlayers.ToBold() ?? Settings.MaxPlayers.ToBold());

                //bool sendPM = false;

                using (var db = new WWCoreContext())
                {
                    var user = db.Players.FirstOrDefault(x => x.PlatformName == u.PlatformName && x.PlatformId == u.PlatformId);

                    if (user == null)
                    {
                        user = new Player
                        {
                            PlatformId = u.PlatformId,
                            Language = "English",
                            HasPM = false,
                            HasPM2 = false,
                            HasDebugPM = false
                        };

                        db.Players.Add(user);
                    }

                    p.DonationLevel = user.DonationLevel ?? 0;
                    p.Founder = user.Founder ?? false;
                    user.UserName = u.Name;
                    user.Name = u.Name; // $"{u.FirstName} {u.LastName}".Trim();

                    if (!String.IsNullOrEmpty(user.CustomGifSet))
                        p.GifPack = JsonSerializer.Deserialize<CustomGifData>(user.CustomGifSet);

                    if (user.NewAchievements == null)
                        user.NewAchievements = new BitArray(200).ToByteArray();

                    db.SaveChanges();
                }

                _playerListChanged = true;

                if (this.Players.Count == (DbGroup.MaxPlayers ?? Settings.MaxPlayers))
                    this.ForceStartGame = true;

                await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("YouJoined", groupname))
                {
                    ReplySource = source
                });
            }
            catch (Exception e)
            {
                this.Log.LogError(e, $"Error in AddPlayer");
            }
        }

        /// <summary>
        /// Removes (flees) player from the game
        /// </summary>
        /// <param name="u">The telegram user to remove</param>
        public async Task RemovePlayer(IUser u)
        {
            try
            {
                using (var asyncLock = await this.StateLock.LockAsync())
                {
                    if (this.State == GameState.Initializing)
                        throw new Exception("Cannot flee while game is initializing.  Try again once game is done starting.");

                    if (!DbGroup.HasFlag(GroupConfig.AllowFlee) && this.State == GameState.Active)
                    {
                        SendWithQueue(this.GetLocaleString("FleeDisabled"));
                        return;
                    }

                    var p = Players.FirstOrDefault(x => x.PlatformId == u.PlatformId);

                    if (p == null)
                        return;

                    if (p.IsDead)
                    {
                        SendWithQueue(this.GetLocaleString("DeadFlee"));
                        return;
                    }

                    SendWithQueue(this.GetLocaleString("Flee", p.GetName()));

                    if (this.State == GameState.Active)
                    {
                        //kill the player
                        p.IsDead = true;
                        p.TimeDied = DateTime.Now;
                        p.Fled = true;

                        if (DbGroup.HasFlag(GroupConfig.ShowRolesDeath))
                            SendWithQueue(this.GetLocaleString("PlayerRoleWas", p.GetName(), GetDescription(p.PlayerRole)));

                        await CheckRoleChanges();
                        //add the 'kill'
                        await this.DBKill(p, p, Enumerations.KillMethod.Flee);
                        await CheckForGameEnd();
                    }
                    else if (this.State == GameState.Joining)// really, should never be both joining and initializing but....
                    {
                        Players.Remove(p);
                        _playerListChanged = true;
                        SendWithQueue(this.GetLocaleString("CountPlayersRemain", Players.Count.ToBold(TextMode.Markdown)));
                    }
                }
            }
            catch (Exception e)
            {
                this.Log.LogError(e, $"Error in RemovePlayer");
            }
        }
        #endregion

        #region Communications
        internal void SendWithQueue(string text, string gif = null)
        {
            _messageQueue.Enqueue(new Message(text, gif));
        }

        private void SendWithQueue(Message m)
        {
            _messageQueue.Enqueue(m);
        }

        //TODO move the message queue elsewhere and make use of existing IMessage objects?
        class Message
        {
            public string Msg { get; }
            public string GifId { get; }

            public bool PlayerList { get; set; }
            public bool Joining { get; set; } = false;
            public bool Notify { get; set; }

            public Message(string msg, string gifid = null, bool notify = false)
            {
                Msg = msg;
                GifId = gifid;
                Notify = notify;
            }
        }

        private readonly Queue<Message> _messageQueue = new Queue<Message>();
        private Boolean _requestPlayerListUpdate = false;

        private async Task GroupQueue()
        {
            try
            {
                String final;

                while (MessageQueueing)
                {
                    if (_requestPlayerListUpdate)
                    {
                        await SendPlayerList();
                        _requestPlayerListUpdate = false;
                    }

                    final = "";
                    bool byteMax = false;
                    bool pList = false;
                    var i = 0;

                    while (_messageQueue.Count > 0 && !byteMax)
                    {
                        i++;
                        var m = _messageQueue.Peek();

                        if (m == null)
                            continue;

                        if (m.Joining)
                        {
                            _messageQueue.Dequeue();

                            if (this.PlayerListMessage == null)
                            {
                                try
                                {
                                    // _playerListId = Send(m.Msg).Result.MessageId;
                                    this.PlayerListMessage = await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(m.Msg));
                                }
                                catch
                                {
                                    //ignored
                                }
                            }
                            else
                            {
                                this.PlayerListMessage.Text = m.Msg;

                                await this.Platform.ModifyMessage(this.Channel, this.PlayerListMessage);

                                //Program.Bot.EditMessageTextAsync(chatId: ChatId, messageId: _playerListId, text: m.Msg, parseMode: ParseMode.Html, disableWebPagePreview: true);
                            }

                            continue;
                        }

                        if (!String.IsNullOrEmpty(m.GifId))
                        {
                            if (!String.IsNullOrEmpty(final))
                                await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(final));

                            await Task.Delay(1000);

                            _messageQueue.Dequeue();

                            await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(m.Msg) { ImageUrl = m.GifId, ShowPreview = false });

                            await Task.Delay(1000);
                            final = "";
                        }
                        else
                        {
                            var temp = final + m.Msg + Environment.NewLine + Environment.NewLine;

                            if ((Encoding.UTF8.GetByteCount(temp) > 512 && i > 1))
                            {
                                byteMax = true; //break and send
                            }
                            else
                            {
                                _messageQueue.Dequeue(); //remove the message, we are sending it.

                                final += m.Msg + Environment.NewLine + Environment.NewLine;

                                if (m.PlayerList)
                                    pList = true;
                            }

                        }
                    }

                    if (!String.IsNullOrEmpty(final))
                    {

                        if (pList)
                        {
                            try
                            {
                                // var result = Send(final).Result;
                                this.PlayerListMessage = await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(final));
                            }
                            catch
                            {
                                PlayerListMessage = null;
                            }
                        }
                        else if (this.State == GameState.Joining)
                        {
                            this.JoinMessages.Add(await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(final)
                            {
                                Actions = [JoinButton]
                            }));
                            //Send(final, notify: true, preview: true);
                        }
                        else
                        {
                            this.JoinMessages.Add(await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(final)));
                        }
                    }

                    await Task.Delay(4000);
                }

                //do one last send
                final = "";

                while (_messageQueue.Count > 0)
                {
                    var m = _messageQueue.Dequeue();

                    if (m == null)
                        continue;

                    if (m.GifId != null)
                    {
                        if (!String.IsNullOrEmpty(final))
                        {
                            // Send(final);
                            await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(final));
                        }

                        await Task.Delay(500);

                        await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(m.Msg) { ImageUrl = m.GifId, ShowPreview = false });
                        //SendGif(m.Msg, m.GifId);

                        await Task.Delay(500);
                        final = "";
                    }
                    else
                    {
                        final += m.Msg + Environment.NewLine;
                    }
                }

                if (!String.IsNullOrEmpty(final))
                {
                    await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(final));
                    //{
                    //    DisableWebPagePreview = false
                    //});
                    //Send(final, preview: true);
                }

            }
            catch (Exception e)
            {
                await LogAllExceptions(e);
            }
        }

        private async Task SendPlayerList()
        {
            if (!_playerListChanged && (!ShufflePlayerList || this.State == GameState.Joining))
                return;

            if (Players == null)
                return;

            try
            {
                Task.Run(async () =>
                {
                    try
                    {
                        var players = new List<IPlayer>(Players);

                        var msg = "";

                        if (this.State == GameState.Joining)
                        {
                            msg = $"#players: {players.Count}\n" +
                            players.Aggregate("", (current, p) => current + ($"{p.GetName()}\n"));
                        }
                        else
                        {
                            LastPlayersOutput = DateTime.Now;
                            msg = $"{this.GetLocaleString("PlayersAlive")}: {players.Count(x => !x.IsDead)}/{players.Count}\n";
                            var loveEmojiList = new List<String> { "❤️", "🧡", "💛", "💚", "💙", "💜", "🤎" };
                            var loveEmoji = GameBalancing.IsDateAnywhere(14, 2, 2021) ? loveEmojiList[Random.Shared.Next(0, loveEmojiList.Count)] : "❤️";

                            if (ShufflePlayerList)
                            {
                                msg += players.Where(x => x.IsDead).OrderBy(x => x.TimeDied)
                                    .Aggregate("",
                                        (current, p) =>
                                            current +
                                            p.GetName(dead: true) + ": " + (p.Fled ? this.GetLocaleString("RanAway") : this.GetLocaleString("Dead")) + (DbGroup.HasFlag(GroupConfig.ShowRolesDeath) ? " - " + GetDescription(p.PlayerRole) + (p.InLove ? loveEmoji : "") : "") + "\n");

                                msg += players.Where(x => !x.IsDead).OrderBy(x => Random.Shared.Next())
                                    .Aggregate("",
                                        (current, p) =>
                                            current +
                                            p.GetName() + ": " + this.GetLocaleString("Alive") + "\n");
                            }
                            else
                            {
                                //Thread.Sleep(4500); //wait a moment before sending
                                msg +=
                                   players.OrderBy(x => x.TimeDied)
                                       .Aggregate("",
                                           (current, p) =>
                                               current +
                                               ($"{p.GetName(dead: p.IsDead)}: {(p.IsDead ? ((p.Fled ? this.GetLocaleString("RanAway") : this.GetLocaleString("Dead")) + (DbGroup.HasFlag(GroupConfig.ShowRolesDeath) ? " - " + GetDescription(p.PlayerRole) + (p.InLove ? "❤️" : "") : "")) : this.GetLocaleString("Alive"))}\n"));
                                //{(p.HasUsedAbility & !p.IsDead && new[] { IRole.Prince, IRole.Mayor, IRole.Gunner, IRole.Blacksmith }.Contains(p.PlayerRole) ? " - " + GetDescription(p.PlayerRole) : "")}  //OLD CODE SHOWING KNOWN ROLES
                            }
                        }
                        _playerListChanged = false;
                        SendWithQueue(new Message(msg) { PlayerList = true, Joining = this.State == GameState.Joining });
                    }
                    catch (Exception exc)
                    {
                        await LogException(exc);
                    }
                });
            }
            catch (Exception ex)
            {
                await LogAllExceptions(ex);
            }
        }

        public async Task ShowJoinButton(ICallbackSource source)
        {
            if (this.State != GameState.Joining)
                return;

            if (!((DateTime.Now - this.LastJoinButtonShowed).TotalSeconds > (15)))
                return;

            this.LastJoinButtonShowed = DateTime.Now;

            try
            {
                var message = await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(this.GetLocaleString("JoinByButton"), TextMode.Html)
                {
                    Actions = [JoinButton],
                    ReplySource = source
                });

                this.JoinMessages.Add(message);
            }
            catch
            {
                // ignored
            }

        }
        #endregion

        #region Roles
        public string GetDescription(IRole en)
        {
            return this.GetLocaleString(en.ToString()).ToBold(TextMode.Markdown);
        }

        private async Task<Boolean> AssignRoles()
        {
            try
            {
                var roleflags = (IRole)(DbGroup.RoleFlags ?? 0);

                var rolesToAssign = GameBalancing.Balance(roleflags, Players.Count, GameMode == Shared.GameMode.Chaos, BurningOverkill, out var possibleRoles);
                this.PossibleRoles = possibleRoles;

                //shuffle things
                Players.ShuffleList();
                Players.ShuffleList();
                Players.ShuffleList();
                Players.ShuffleList();
                Players.ShuffleList();
                rolesToAssign.ShuffleList();
                rolesToAssign.ShuffleList();

                // special roles for events
                // valentines this time
                if (GameBalancing.IsDateAnywhere(14, 02) && !rolesToAssign.Any(x => x == IRole.Cupid))
                {
                    var toReplace = rolesToAssign.FindIndex(x => x == IRole.Villager || x == IRole.Mason);

                    if (toReplace != -1)
                        rolesToAssign[toReplace] = IRole.Cupid;
                }


#if DEBUG
                //force roles for testing
                IRole[] requiredRoles = new IRole[]
                {
                    //IRole.Wolf,
                    //IRole.Oracle
                    //IRole.Chef,
                    //IRole.Harlot
                    //IRole.Villager,
                };

                if (requiredRoles.Length != 0)
                {
                    if (Players.Any(o => o.User is BotUser)) // Move the players to the front to give them the testing roles
                        Players.Sort((a, b) => (a.User is BotUser).CompareTo(b.User is BotUser));

                    int requiredCount = requiredRoles.Length;

                    for (int i = 0; i < rolesToAssign.Count; i++)
                    {
                        if (i < requiredCount)
                            rolesToAssign[i] = requiredRoles[i];
                        else
                            rolesToAssign[i] = IRole.Villager;
                    }

                    //SendWithQueue("<b>DEBUG MODE!</b>\nAssigned roles:\n" +
                    //    string.Join("\n", Enumerable.Range(0, Players.Count).Select(i => $"{Players[i].GetName()}: {rolesToAssign[i]}")));
                }
#endif

                //assign the roles 
                for (var i = 0; i < Players.Count; i++)
                {
                    Players[i].PlayerRole = rolesToAssign[i];
                }

                //SetRoleAttributes();

                //shuffle again
                for (var i = 0; i < 10; i++)
                {
                    try
                    {
                        Players.ShuffleList();
                    }
                    catch
                    {
                        // ignored
                    }
                }

                foreach (var p in Players)
                {
                    p.CultLeader = p.PlayerRole == IRole.Cultist;
                }

                return true;
            }
            catch (Exception ex)
            {
                await this.Platform.SendMessageToChannel(this.Channel, new GameMessage($"Error while assigning roles: {ex.Message}\nPlease start a new game"));
                //Send($"Error while assigning roles: {ex.Message}\nPlease start a new game");
                await LogException(ex);
                await Task.Delay(1000);
                Node.RemoveGame(this);

                return false;
            }
        }

        //private void SetRoleAttributes()
        //{
        //    foreach (var p in Players)
        //    {
        //        SetTeam(p);
        //    }
        //}

        //private static void SetTeam(IPlayer p)
        //{
        //    switch (p.PlayerRole)
        //    {
        //        case IRole.Villager:
        //        case IRole.Cursed:
        //        case IRole.Drunk:
        //        case IRole.Beholder:
        //        case IRole.ApprenticeSeer:
        //        case IRole.Traitor:
        //        case IRole.Mason:
        //        case IRole.Hunter:
        //        case IRole.Mayor:
        //        case IRole.ClumsyGuy:
        //        case IRole.Prince:
        //        case IRole.WolfMan:
        //        case IRole.Pacifist:
        //        case IRole.WiseElder:
        //        case IRole.Blacksmith:
        //        case IRole.Troublemaker:
        //        case IRole.Fool:
        //        case IRole.Harlot:
        //        case IRole.CultistHunter:
        //        case IRole.Seer:
        //        case IRole.GuardianAngel:
        //        case IRole.WildChild:
        //        case IRole.Cupid:
        //        case IRole.Sandman:
        //        case IRole.Oracle:
        //        case IRole.Chemist:
        //        case IRole.Detective:
        //        case IRole.Gunner:
        //        case IRole.Spumpkin:
        //        case IRole.Augur:
        //        case IRole.GraveDigger:
        //        case IRole.Chef:
        //        case IRole.Barkeep:
        //            p.Team = Team.Village;
        //            break;
        //        case IRole.Doppelgänger:
        //        case IRole.Thief:
        //            p.Team = Team.Thief;
        //            break;
        //        case IRole.Sorcerer:
        //        case IRole.AlphaWolf:
        //        case IRole.WolfCub:
        //        case IRole.Wolf:
        //        case IRole.Lycan:
        //        case IRole.SnowWolf:
        //            p.Team = Team.Wolf;
        //            break;
        //        case IRole.Tanner:
        //            p.Team = Team.Tanner;
        //            break;
        //        case IRole.Cultist:
        //            p.Team = Team.Cult;
        //            break;
        //        case IRole.SerialKiller:
        //            p.Team = Team.SerialKiller;
        //            break;
        //        case IRole.Arsonist:
        //            p.Team = Team.Arsonist;
        //            break;
        //        default:
        //            throw new ArgumentOutOfRangeException();
        //    }
        //}

        private async Task NotifyRoles()
        {
            if (this.Players == null)
                return; //how the hell?

            if (this.Channel.Id == -1001341772435) //publish roles in alpha testing group
            {
                SendWithQueue(string.Join("\n", Players.Select(x => x.Name + ": " + x.PlayerRole.ToString())));
            }

            //notify each player
            foreach (var p in Players.ToList())
            {
                if (p?.PlayerRole == null)
                    continue;

                var msg = await GetRoleInfo(p.PlayerRole);

                try
                {
                    // TODO: Remove the custom telegram keyboard. Where is it set however?
                    //this.Platform.SendMessageToUser(p.User, new TelegramMessage(msg)
                    //{
                    //    ReplyMarkup = new ReplyKeyboardRemove()
                    //});

                    await p.Platform.SendMessageToUser(p.User, new GameMessage(msg));

                    //var result = Program.Send(msg, p.Id, true).Result;

                    if (p.PlayerRole == IRole.Spumpkin)
                        await AddAchievement(p, AchievementsReworked.TodaysSpecial);
                }
                catch (AggregateException ae)
                {
                    await LogException(ae);
                }
                catch (Exception e)
                {
                    await LogAllExceptions(e);
                }

                Thread.Sleep(50);
            }
        }

        private async Task<String> GetRoleInfo(IRole role)
        {
            try
            {
                string msg;
                switch (role)
                {
                    case IRole.Fool:
                        return this.GetLocaleString("RoleInfoSeer");
                    case IRole.Beholder:
                        msg = this.GetLocaleString("RoleInfoBeholder");
                        var seer = Players?.FirstOrDefault(x => x.PlayerRole == IRole.Seer && !x.IsDead);
                        if (seer != null)
                            msg += this.GetLocaleString("BeholderSeer", $"{seer.GetName()}");
                        else
                            msg += "  " + this.GetLocaleString("NoSeer");
                        return msg;
                    case IRole.Mason:
                        msg = this.GetLocaleString("RoleInfoMason");
                        if (Players?.Count(x => x?.PlayerRole == IRole.Mason && !x.IsDead) > 1)
                        {
                            msg += " " + this.GetLocaleString("MasonTeam", Players.Where(x => x.PlayerRole == IRole.Mason && !x.IsDead).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next)).Trim();
                        }
                        return msg;
                    case IRole.Doppelgänger:
                        return this.GetLocaleString("RoleInfoDoppelganger");
                    case IRole.Thief:
                        if (ThiefFull)
                            return this.GetLocaleString("RoleInfoThiefFull");
                        else
                            return this.GetLocaleString("RoleInfoThief");
                    case IRole.Wolf:
                    case IRole.WolfCub:
                    case IRole.AlphaWolf:
                    case IRole.Lycan:
                    case IRole.SnowWolf:
                        msg = this.GetLocaleString($"RoleInfo{role}");
                        var wolves = Players?.Where(x => !x.IsDead && (RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf));
                        if (wolves?.Count() > 1)
                        {
                            if (wolves.Any(x => x.PlayerRole == IRole.SnowWolf))
                            {
                                msg += " " + this.GetLocaleString("WolfPackSnowList",
                                    wolves.Where(x => RoleHelper.WolfRoles.Contains(x.PlayerRole)).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next),
                                    wolves.First(x => x.PlayerRole == IRole.SnowWolf).GetName());
                            }
                            else
                            {
                                msg += " " + this.GetLocaleString("WolfPackList",
                                    wolves.Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next));
                            }
                        }
                        return msg;
                    case IRole.Cultist:
                        msg = this.GetLocaleString("RoleInfoCultist");
                        if (Players?.Count(x => x.PlayerRole == IRole.Cultist && !x.IsDead) > 1)
                        {
                            msg += " " + this.GetLocaleString("CultistsList",
                                Players?.Where(x => x.PlayerRole == IRole.Cultist && !x.IsDead).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next));
                        }
                        return msg;
                    default:
                        return this.GetLocaleString($"RoleInfo{role}");
                }
            }
            catch (Exception e)
            {
                await this.Platform.SendMessageToChannel(this.Platform.ErrorChannel, new GameMessage("Error in get role info: \n" + e.Message + "\n" + e.StackTrace));
                //Send("Error in get role info: \n" + e.Message + "\n" + e.StackTrace, Program.ErrorGroup);
            }

            return "";
        }

        public async Task CheckRoleChanges(bool checkbitten = false)
        {
            if (this.Players == null)
                return;

            //check Apprentice Seer
            var aps = this.Players?.FirstOrDefault(x => x.PlayerRole == IRole.ApprenticeSeer & !x.IsDead);

            if (aps != null && (!checkbitten || !aps.Bitten))
            {
                //check if seer is alive
                if (!this.Players.Any(x => x.PlayerRole == IRole.Seer & !x.IsDead))
                {
                    //get the dead seer
                    var ds = this.Players.FirstOrDefault(x => x.PlayerRole == IRole.Seer && x.IsDead);

                    //seer is dead, promote app seer
                    await this.Transform(aps, IRole.Seer, TransformationMethod.ApprenticeSeer, roleModel: ds);
                }
            }

            await CheckWildChild(checkbitten);
            await CheckDoppelganger(checkbitten);

            var wolves = Players.GetPlayersForRoles(RoleHelper.WolfRoles.Concat(new[] { IRole.SnowWolf }).ToArray());

            if (wolves.Count() >= 7)
            {
                foreach (var w in wolves)
                {
                    await AddAchievement(w, AchievementsReworked.PackHunter);
                }
            }

            var seers = Players.GetPlayersForRoles(new[] { IRole.Seer });

            if (seers.Count() > 1)
            {
                foreach (var s in seers)
                    await AddAchievement(s, AchievementsReworked.DoubleVision);
            }
        }

        private async Task ValidateSpecialRoleChoices()
        {
            if (GameDay != 1) return;

            //Wild Child
            var wc = Players.GetPlayerForRole(IRole.WildChild);

            if (wc != null && wc.RoleModel == 0)
            {
                var choiceid = await ChooseRandomPlayerId(wc);
                var choice = Players.FirstOrDefault(x => x.PlatformId == choiceid);

                if (choice != null)
                {
                    wc.RoleModel = choice.PlatformId;

                    await wc.Platform.SendMessageToUser(wc.User, new GameMessage(this.GetLocaleString("RoleModelChosen", choice.GetName())));

                    //Send(GetLocaleString("RoleModelChosen", choice.GetName()), wc.Id);
                }
            }

            var dg = Players.FirstOrDefault(x => x.PlayerRole == IRole.Doppelgänger);

            if (dg != null && dg.RoleModel == 0)
            {
                var choiceid = await ChooseRandomPlayerId(dg);
                var choice = Players.FirstOrDefault(x => x.PlatformId == choiceid);

                if (choice != null)
                {
                    dg.RoleModel = choice.PlatformId;

                    await dg.Platform.SendMessageToUser(dg.User, new GameMessage(this.GetLocaleString("RoleModelChosen", choice.GetName())));
                    //Send(GetLocaleString("RoleModelChosen", choice.GetName()), dg.Id);
                }
            }

            //first, make sure there even IS a cupid
            if (Players.Any(x => x.PlayerRole == IRole.Cupid))
            {
                //CreateLovers();, will already be called in NotifyLovers
                await NotifyLovers();
            }
        }

        private async Task CreateLovers()
        {
            //REDO
            //how many lovers do we have?
            var count = Players.Count(x => x.InLove);
            //Console.ForegroundColor = ConsoleColor.Magenta;
            //Console.WriteLine($"{count} Lovers found");
            //Console.ForegroundColor = ConsoleColor.Gray;

            if (count == 2)
                return;

            if (count > 2) //how?!?
            {
                var lovers = Players.Where(x => x.InLove).ToList(); //to list, we have broken off
                var l1 = Players.FirstOrDefault(x => x.PlatformId == lovers[0].PlatformId);
                var l2 = Players.FirstOrDefault(x => x.PlatformId == lovers[1].PlatformId);
                if (l1 == null || l2 == null)
                {
                    //WTF IS GOING ON HERE?!
                    if (l1 != null)
                        await AddLover(l1);
                    if (l2 != null)
                        await AddLover(l2);
                    //if both are null..
                    if (l1 == null && l2 == null)
                    {
                        //so lost....
                        l1 = await AddLover();
                        l2 = await AddLover(l1);
                    }
                }
                if (l1 != null && l2 != null)
                {
                    l1.LoverId = l2.PlatformId;
                    l2.LoverId = l1.PlatformId;
                }
                foreach (var p in lovers.Skip(2))
                {
                    var foreverAlone = Players.FirstOrDefault(x => x.PlatformId == p.PlatformId);
                    if (foreverAlone != null)
                    {
                        foreverAlone.InLove = false;
                        foreverAlone.LoverId = 0;
                    }
                }
                //Console.ForegroundColor = ConsoleColor.Magenta;
                //Console.WriteLine($"Step 1: {Players.Count(x => x.InLove)} Lovers found");
                //Console.ForegroundColor = ConsoleColor.Gray;
            }

            if (count < 2)
            {
                //ok, missing lovers.
                var exist = Players.FirstOrDefault(x => x.InLove) ?? await AddLover();
                await AddLover(exist);

                //Console.ForegroundColor = ConsoleColor.Magenta;
                //Console.WriteLine($"Step 2: {Players.Count(x => x.InLove)} Lovers found");
                //Console.ForegroundColor = ConsoleColor.Gray;
            }
            ////cupid stuffs
            //var lovers = Players.Where(x => x.InLove);
            //while (lovers.Count() != 2)
            //{
            //    //ok, missing lover, create one
            //    var choiceid = ChooseRandomPlayerId(lovers);
            //    var newLover = Players.FirstOrDefault(x => x.Id == choiceid);
            //    if (newLover != null)
            //    {
            //        newLover.InLove = true;
            //        var otherLover = lovers.FirstOrDefault(x => x.Id != newLover.Id);
            //        if (otherLover != null)
            //        {
            //            otherLover.LoverId = newLover.Id;
            //            newLover.LoverId = otherLover.Id;
            //        }
            //    }
            //}
        }

        private async Task NotifyLovers()
        {
            var loversNotify = Players.Where(x => x.InLove).ToList();

            if (loversNotify.Count != 2)
            {
                await CreateLovers();
                loversNotify = Players.Where(x => x.InLove).ToList();
            }

            foreach (var lover in loversNotify)
            {
                if (lover.SpeedDating)
                    await AddAchievement(lover, AchievementsReworked.OnlineDating);
                if (lover.PlayerRole == IRole.Doppelgänger && lover.RoleModel == lover.LoverId)
                    await AddAchievement(lover, AchievementsReworked.DeepLove);
                if (loversNotify.Any(x => x.PlayerRole == IRole.Seer) && loversNotify.Any(x => x.PlayerRole == IRole.Sorcerer))
                    await AddAchievement(lover, AchievementsReworked.SeeingBetweenTeams);
            }

            await loversNotify[0].Platform.SendMessageToUser(loversNotify[0].User, new GameMessage(this.GetLocaleString("CupidChosen", loversNotify[1].GetName())));
            await loversNotify[1].Platform.SendMessageToUser(loversNotify[1].User, new GameMessage(this.GetLocaleString("CupidChosen", loversNotify[0].GetName())));
            //Send(GetLocaleString("CupidChosen", loversNotify[0].GetName()), loversNotify[1].Id);
            //Send(GetLocaleString("CupidChosen", loversNotify[1].GetName()), loversNotify[0].Id);
        }

        private async Task<IPlayer> AddLover(IPlayer existing = null)
        {
            var loverId = await ChooseRandomPlayerId(existing);
            var lover = Players.FirstOrDefault(x => x.PlatformId == loverId);
            //Console.ForegroundColor = ConsoleColor.Magenta;
            //Console.WriteLine($"AddLover: {lover?.Name} picked");
            //Console.ForegroundColor = ConsoleColor.Gray;
            if (lover == null) return null;
            lover.InLove = true;
            lover.SpeedDating = true;
            if (existing == null) return lover;
            existing.LoverId = lover.PlatformId;
            lover.LoverId = existing.PlatformId;
            return lover;
        }

        private async Task CheckWildChild(bool checkbitten = false)
        {
            var wc = Players?.FirstOrDefault(x => x.PlayerRole == IRole.WildChild & !x.IsDead);

            // Check Wild Child
            if (wc != null && (!checkbitten || !wc.Bitten))
            {
                var rm = Players.FirstOrDefault(x => x.PlatformId == wc.RoleModel);

                if (rm != null)
                {
                    if (rm.IsDead)
                    {
                        await this.Transform(wc, IRole.Wolf, TransformationMethod.WildChild, roleModel: rm);
                    }
                }
            }
        }

        private async Task CheckDoppelganger(bool checkbitten = false)
        {
            var p = Players?.FirstOrDefault(x => x.PlayerRole == IRole.Doppelgänger & !x.IsDead);
            //var aps = Players.FirstOrDefault(x => x.PlayerRole == IRole.ApprenticeSeer & !x.IsDead);
            //var traitor = Players.FirstOrDefault(x => x.PlayerRole == IRole.Traitor & !x.IsDead);

            // Check DG
            if (p != null && (!checkbitten || !p.Bitten))
            {
                var rm = Players.FirstOrDefault(x => x.PlatformId == p.RoleModel);
                if (rm != null && rm.IsDead)
                {
                    await this.Transform(p, rm.PlayerRole, TransformationMethod.Doppelgänger,
                        newRoleModel: rm.RoleModel, bullet: new[] { IRole.Spumpkin, IRole.Gunner }.Contains(rm.PlayerRole) ? (int?)2 : null, hasUsedAbility: false, roleModel: rm);
                }
            }
        }

        internal async Task BitePlayer(IPlayer target, string alpha)
        {
            target.Bitten = true;

            foreach (var wolf in Players.GetPlayersForRoles(RoleHelper.WolfRoles.Concat(new[] { IRole.SnowWolf }).ToArray()))
            {
                await wolf.User.Platform.SendMessageToUser(wolf.User, new GameMessage(this.GetLocaleString("PlayerBittenWolves", target.GetName(), alpha)));
            }
        }

        /// <summary>
        /// Transforms the player to a new role, checks for achievements before and after and notifies the player and possible teammates
        /// </summary>
        /// <param name="p">The player whose role is to be changed</param>
        /// <param name="toRole">New role for the player</param>
        /// <param name="method">Method of transformation</param>
        /// <param name="newRoleModel">New role model of player. Since role models are mandatory if there are any, defaults to 0 (no role model)</param>
        /// <param name="newTeamMembers">Team members to notify, depending on transformation method, if any</param>
        /// <param name="bullet">new bullet count of player, or null if it shouldn't change</param>
        /// <param name="hasUsedAbility">new HasUsedAbility value of player, or null if it shouldn't change</param>
        /// <param name="roleModel">The role model of the player to transform if they were DG or WC, or the old seer if they were apprentice, or the victim if they were thief</param>
        internal async Task Transform(IPlayer p, IRole toRole, TransformationMethod method, long newRoleModel = 0, IEnumerable<IPlayer> newTeamMembers = null, int? bullet = null, bool? hasUsedAbility = null, IPlayer roleModel = null, IEnumerable<IPlayer> oldTeamMates = null)
        {            
            if (p.IsDead)
            {
                // most transformations don't work for dead people
                switch (method)
                {
                    case TransformationMethod.KillElder:
                    case TransformationMethod.AutoConvertToCult:
                        break;
                    default:
                        return;
                }
            }

            if (toRole == IRole.Thief && !ThiefFull)
                toRole = IRole.Villager;

            // increase change roles count
            p.ChangedRolesCount++;

            // check for possible achievements before transformation
            if (p.PlayerRole == IRole.WiseElder)
                await AddAchievement(p, AchievementsReworked.ILostMyWisdom);

            if (p.PlayerRole == IRole.WolfMan && method == TransformationMethod.AlphaBitten)
                await AddAchievement(p, AchievementsReworked.JustABeardyGuy);

            if (p.PlatformId == newRoleModel)
                await AddAchievement(p, AchievementsReworked.Indestructible);

            // transformation specific additions
            if (method == TransformationMethod.ConvertToCult)
            {
                p.ConvertedToCult = true;
                p.DayCult = GameDay;
            }

            if (method == TransformationMethod.AutoConvertToCult)
                p.ConvertedToCult = true;

            // notify masons if given
            if (p.PlayerRole == IRole.Mason && toRole != IRole.Mason && oldTeamMates != null)
            {
                foreach (var m in oldTeamMates)
                {
                    await m.Platform.SendMessageToUser(m.User, new GameMessage(this.GetLocaleString("MasonConverted", p.GetName())));
                }
            }

            // notify cultists if given
            if (p.PlayerRole == IRole.Cultist && toRole != IRole.Cultist && oldTeamMates != null)
            {
                foreach (var c in oldTeamMates)
                {
                    await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultistBitten", p.GetName())));
                }
            }

            // actually transform the player
            if (bullet.HasValue)
                p.Bullet = bullet.Value;

            if (hasUsedAbility.HasValue)
                p.HasUsedAbility = hasUsedAbility.Value;

            p.RoleModel = newRoleModel;
            p.PlayerRole = toRole;

            //SetTeam(p);

            // role specific after-actions
            #region Method-specific
            switch (method)
            {
                #region Cursed
                case TransformationMethod.BiteCursed:
                    var msg = this.GetLocaleString("CursedBitten");
                    var snowwolf = Players.GetPlayerForRole(IRole.SnowWolf);

                    if (snowwolf != null)
                    {
                        await snowwolf.Platform.SendMessageToUser(snowwolf.User, new GameMessage(this.GetLocaleString("CursedBittenToWolves", p.GetName())));

                        msg += " " + this.GetLocaleString("WolfPackSnowList",
                            newTeamMembers.Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next),
                            snowwolf.GetName());
                    }
                    else
                    {
                        msg += " " + this.GetLocaleString("WolfPackList",
                            newTeamMembers.Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next));
                    }

                    try
                    {
                        await p.Platform.SendMessageToUser(p.User, new GameMessage(msg));
                    }
                    catch
                    {
                        //ignored
                    }

                    foreach (var w in newTeamMembers)
                    {
                        await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("CursedBittenToWolves", p.GetName())));
                    }

                    break;
                #endregion
                #region Traitor
                case TransformationMethod.Traitor:
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("TraitorTurnWolf")));
                    break;
                #endregion
                #region Apprentice Seer
                case TransformationMethod.ApprenticeSeer:
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("ApprenticeNowSeer", roleModel?.GetName() ?? GetDescription(IRole.Seer))));

                    var beholder = Players.FirstOrDefault(x => x.PlayerRole == IRole.Beholder & !x.IsDead);

                    if (beholder != null)
                        await beholder.Platform.SendMessageToUser(beholder.User, new GameMessage(this.GetLocaleString("BeholderNewSeer", p.GetName(), roleModel?.GetName() ?? GetDescription(IRole.Seer))));

                    break;
                #endregion
                #region Cult
                case TransformationMethod.ConvertToCult:
                    var cultists = Players.GetPlayersForRoles(new[] { IRole.Cultist }, exceptPlayer: p);

                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("CultConvertYou")));
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("CultTeam", cultists.Select(x => x.GetName()).Aggregate((a, b) => a + ", " + b))));

                    var cultMsg = this.GetLocaleString("CultJoin", $"{p.GetName()}");
                    cultMsg += "\n" + this.GetLocaleString("CultistsList", Players?.Where(x => x.PlayerRole == IRole.Cultist && !x.IsDead).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next));

                    foreach (var c in cultists)
                    {
                        await c.Platform.SendMessageToUser(c.User, new GameMessage(cultMsg));
                    }
                    break;
                #endregion
                #region Wild Child
                case TransformationMethod.WildChild:
                    var wolves = Players.GetPlayersForRoles(RoleHelper.WolfRoles, exceptPlayer: p);
                    var snowwolf1 = Players.GetPlayerForRole(IRole.SnowWolf);
                    var teammates = string.Join(", ", wolves.Select(x => x.GetName()));

                    //notify other wolves
                    foreach (var w in wolves)
                    {
                        await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("WildChildToWolves", p.GetName())));
                    }

                    if (snowwolf1 != null)
                    {
                        await snowwolf1.Platform.SendMessageToUser(snowwolf1.User, new GameMessage(this.GetLocaleString("WildChildToWolves", p.GetName())));
                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("WildChildSnowTransform", roleModel.GetName(), teammates, snowwolf1.GetName())));
                    }
                    else
                    {
                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("WildChildTransform", roleModel.GetName(), teammates)));
                    }

                    break;
                #endregion
                #region Doppelgänger
                case TransformationMethod.Doppelgänger:
                    var teammates2 = "";

                    if (!new[] { IRole.Mason, IRole.Wolf, IRole.AlphaWolf, IRole.WolfCub, IRole.Cultist, IRole.WildChild, IRole.Lycan, IRole.SnowWolf }.Contains(p.PlayerRole))
                    {
                        //tell them their new role
                        await p.Platform.SendMessageToUser(p.User, new GameMessage(await GetRoleInfo(p.PlayerRole)));
                    }

                    switch (p.PlayerRole)
                    {
                        case IRole.Mason:
                            foreach (var w in Players.Where(x => x.PlayerRole == IRole.Mason & !x.IsDead && x.PlatformId != p.PlatformId))
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("DGToMason", $"{p.GetName()}")));
                                teammates2 += $"{w.GetName()}" + ", ";
                            }

                            await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToMason", roleModel.GetName(), teammates2)));
                            break;
                        case IRole.Seer:
                            var bh = Players.FirstOrDefault(x => x.PlayerRole == IRole.Beholder & !x.IsDead);

                            if (bh != null)
                                await bh.Platform.SendMessageToUser(bh.User, new GameMessage(this.GetLocaleString("BeholderNewSeer", $"{p.GetName()}", roleModel.GetName() ?? GetDescription(IRole.Seer))));

                            break;
                        case IRole.AlphaWolf:
                        case IRole.WolfCub:
                        case IRole.Wolf:
                        case IRole.Lycan:
                            var wolves2 = Players.GetPlayersForRoles(RoleHelper.WolfRoles, exceptPlayer: p);
                            var snowwolf2 = Players.GetPlayerForRole(IRole.SnowWolf);
                            teammates2 = String.Join(", ", wolves2.Select(x => x.GetName()));

                            foreach (var w in wolves2)
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString($"DGToWolf", p.GetName())));
                            }

                            if (snowwolf2 != null)
                            {
                                await snowwolf2.Platform.SendMessageToUser(snowwolf2.User, new GameMessage(this.GetLocaleString($"DGToWolf", p.GetName())));

                                switch (p.PlayerRole)
                                {
                                    case IRole.AlphaWolf:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToAlphaWithSnow", roleModel.GetName(), teammates2, snowwolf2.GetName())));
                                        break;
                                    case IRole.WolfCub:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToWolfCubWithSnow", roleModel.GetName(), teammates2, snowwolf2.GetName())));
                                        break;
                                    case IRole.Wolf:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToWolfWithSnow", roleModel.GetName(), teammates2, snowwolf2.GetName())));
                                        break;
                                    case IRole.Lycan:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToLycanWithSnow", roleModel.GetName(), teammates2, snowwolf2.GetName())));
                                        break;
                                }
                            }
                            else
                            {
                                switch (p.PlayerRole)
                                {
                                    case IRole.AlphaWolf:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToAlpha", roleModel.GetName(), teammates2)));
                                        break;
                                    case IRole.WolfCub:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToWolfCub", roleModel.GetName(), teammates2)));
                                        break;
                                    case IRole.Wolf:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToWolf", roleModel.GetName(), teammates2)));
                                        break;
                                    case IRole.Lycan:
                                        await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToLycan", roleModel.GetName(), teammates2)));
                                        break;
                                }
                            }
                            break;
                        case IRole.SnowWolf:
                            wolves = Players.GetPlayersForRoles(RoleHelper.WolfRoles);
                            teammates2 = string.Join(", ", wolves.Select(x => x.GetName()));

                            foreach (var w in wolves)
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString($"DGToSnowWolf", p.GetName())));
                            }

                            await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToSnowWolf", roleModel.GetName(), teammates2)));
                            break;
                        case IRole.Cultist:
                            foreach (var w in Players.Where(x => x.PlayerRole == IRole.Cultist & !x.IsDead && x.PlatformId != p.PlatformId))
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("DGToCult", p.GetName())));
                                teammates2 += $"{w.GetName()}" + ", ";
                            }

                            await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("DGTransformToCult", roleModel.GetName(), teammates2)));
                            break;
                        default:
                            break;
                    }
                    break;
                #endregion
                #region Alpha
                case TransformationMethod.AlphaBitten:
                    if (p.PlayerRole == IRole.Cultist)
                    {
                        foreach (var m in Players.Where(x => x.PlayerRole == IRole.Cultist & !x.IsDead && x.PlatformId != p.PlatformId))
                        {
                            await m.Platform.SendMessageToUser(m.User, new GameMessage(this.GetLocaleString("CultistBitten", p.GetName())));
                        }
                    }

                    var msg1 = this.GetLocaleString("BittenTurned");

                    if (newTeamMembers?.Count() > 1)
                    {
                        if (newTeamMembers.Any(x => x.PlayerRole == IRole.SnowWolf))
                        {
                            msg1 += " " + this.GetLocaleString("WolfPackSnowList",
                                newTeamMembers.Where(x => RoleHelper.WolfRoles.Contains(x.PlayerRole)).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next),
                                newTeamMembers.First(x => x.PlayerRole == IRole.SnowWolf).GetName());
                        }
                        else
                        {
                            msg1 += " " + this.GetLocaleString("WolfPackList",
                                newTeamMembers.Where(x => RoleHelper.WolfRoles.Contains(x.PlayerRole)).Select(x => x.GetName()).Aggregate((current, next) => current + ", " + next));
                        }
                    }

                    Players.GetPlayerForRole(IRole.AlphaWolf, false).AlphaConvertCount++;
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(msg1));

                    break;
                #endregion
                #region Thief
                case TransformationMethod.ThiefSteal:
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("ThiefStoleRole", roleModel.GetName())));
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(await GetRoleInfo(p.PlayerRole)));

                    switch (p.PlayerRole)
                    {
                        case IRole.Mason:
                            foreach (var w in Players.Where(x => x.PlayerRole == IRole.Mason & !x.IsDead && x.PlatformId != p.PlatformId))
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("ThiefToMason", roleModel.GetName(), p.GetName())));
                            }
                            break;
                        case IRole.Seer:
                            var bh = Players.FirstOrDefault(x => x.PlayerRole == IRole.Beholder & !x.IsDead);

                            if (bh != null)
                                await bh.Platform.SendMessageToUser(bh.User, new GameMessage(this.GetLocaleString("BeholderSeerStolen", p.GetName(), roleModel.GetName())));
                            break;
                        case IRole.AlphaWolf:
                        case IRole.WolfCub:
                        case IRole.Wolf:
                        case IRole.Lycan:
                            foreach (var w in Players.Where(x => !x.IsDead && x.PlatformId != p.PlatformId && (RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf)))
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("ThiefToWolf", roleModel.GetName(), p.GetName())));
                            }
                            break;
                        case IRole.SnowWolf:
                            foreach (var w in Players.GetPlayersForRoles(RoleHelper.WolfRoles))
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("ThiefToSnowWolf", roleModel.GetName(), p.GetName())));
                            }
                            break;
                        case IRole.Cultist:
                            foreach (var w in Players.Where(x => x.PlayerRole == IRole.Cultist & !x.IsDead && x.PlatformId != p.PlatformId))
                            {
                                await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("ThiefToCult", roleModel.GetName(), p.GetName())));
                            }
                            break;
                        case IRole.Doppelgänger:
                            await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("NewDGRoleModel", Players.First(x => x.PlatformId == p.RoleModel).GetName())));
                            break;
                        case IRole.WildChild:
                            await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("NewWCRoleModel", Players.First(x => x.PlatformId == p.RoleModel).GetName())));
                            break;
                        default:
                            break;
                    }
                    break;
                case TransformationMethod.ThiefStolen:
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString((ThiefFull == true ? "ThiefStoleYourRoleThief" : "ThiefStoleYourRoleVillager"))));
                    break;
                    #endregion
            }
            #endregion

            #region General
            switch (p.PlayerRole)
            {
                case IRole.ApprenticeSeer:
                    if (!this.Players.Any(x => !x.IsDead && x.PlayerRole == IRole.Seer))
                        await this.Transform(p, IRole.Seer, TransformationMethod.ApprenticeSeer, roleModel: roleModel);

                    break;
                case IRole.Traitor:
                    if (!this.Players.Any(x => !x.IsDead && RoleHelper.WolfRoles.Contains(x.PlayerRole)))
                        await this.Transform(p, IRole.Wolf, TransformationMethod.Traitor);

                    break;
                case IRole.WildChild:
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("NewWCRoleModel", Players.FirstOrDefault(x => x.PlatformId == p.RoleModel)?.GetName() ?? "None was chosen!")));
                    
                    break;
                case IRole.Mayor:
                case IRole.Pacifist:
                    if (!p.HasUsedAbility && (GameDay != 1 || Time != GameTime.Night))
                        await p.Role.SendFirstDayAction(this, p, Players);

                    break;
            }
            #endregion
        }

        /// <summary>
        /// Method to put together all general visiting code (achievements, grave digger...). Does NOT check for guardian angel.
        /// </summary>
        /// <param name="visitor">The visiting player</param>
        /// <param name="visited">The visited player</param>
        /// <returns>true if the player surived the visit</returns>
        internal async Task<VisitResult> VisitPlayer(IPlayer visitor, IPlayer visited)
        {
            if (visited == null) 
                return VisitResult.TargetNull;

            // increment visit counts
            visitor.VisitingSameNightCount++;
            visited.BeingVisitedSameNightCount++;

            // If someone's dead, they're dead.
            if (visited.IsDead && !visited.Burning && (ThiefFull || visitor.PlayerRole != IRole.Thief))
                return VisitResult.AlreadyDead;

            // A serial killer never misses their target. They might stumble into a grave, though.
            if (visitor.PlayerRole == IRole.SerialKiller && visited.PlayerRole != IRole.GraveDigger) 
                return visited.IsDead ? VisitResult.AlreadyDead : VisitResult.Success;

            // if the visited person is burning, everyone but the SK burns with them
            if (visited.Burning)
            {
                if (visitor.PlayerRole == IRole.SerialKiller) 
                    return VisitResult.AlreadyDead;

                await this.KillPlayer(visitor, Enumerations.KillMethod.VisitBurning, killer: this.Players.GetPlayerForRole(IRole.Arsonist, false), diedByVisitingVictim: true);

                return VisitResult.VisitorDied;
            }

            // if the visited person is a serial killer, say goodbye to your lives, unless you are a wolf and very lucky
            if (visited.PlayerRole == IRole.SerialKiller)
            {
                if ((!RoleHelper.WolfRoles.Contains(visitor.PlayerRole) && visitor.PlayerRole != IRole.SnowWolf) || visited.Choice == 0 || visited.Choice == -1 || visited.Frozen || Random.Shared.Next(100) < 80)
                {
                    await this.KillPlayer(visitor, Enumerations.KillMethod.VisitKiller, killer: visited, diedByVisitingKiller: true);
                    return VisitResult.VisitorDied;
                }
                else return VisitResult.Success;
            }

            if (visitor.PlayerRole == IRole.Thief && !ThiefFull) 
                return VisitResult.Success;

            // A snow wolf can only maybe not freeze a serial killer
            if (visitor.PlayerRole == IRole.SnowWolf) 
                return VisitResult.Success;

            // If the visited player is a wolf, only certain roles might die
            if ((RoleHelper.WolfRoles.Contains(visited.PlayerRole) || visited.PlayerRole == IRole.SnowWolf)
                && (new IRole[] { IRole.Harlot, IRole.GuardianAngel }.Contains(visitor.PlayerRole) || (ThiefFull && visitor.PlayerRole == IRole.Thief)))
            {
                switch (visitor.PlayerRole)
                {
                    case IRole.Harlot:
                        await this.KillPlayer(visitor, Enumerations.KillMethod.VisitWolf, killer: visited, diedByVisitingKiller: true, killedByRole: IRole.Wolf);
                        return VisitResult.VisitorDied;
                    case IRole.GuardianAngel:
                        if (visited.WasSavedLastNight) // if the wolf is actually attacked, the GA will never die!
                        {
                            visitor.InMiddleOfTrouble = true;
                            return VisitResult.Success;
                        }
                        else if (Random.Shared.Next(100) < 50)
                        {
                            await this.KillPlayer(visitor, Enumerations.KillMethod.GuardWolf, killer: visited, diedByVisitingKiller: true, killedByRole: IRole.Wolf);
                            return VisitResult.VisitorDied;
                        }
                        else return VisitResult.Success;
                    case IRole.Thief:
                        return VisitResult.Fail;
                }
            }
            // If the visited player is a grave digger, prepare for parkour!
            if (visited.PlayerRole == IRole.GraveDigger)
            {
                if (visited.DugGravesLastNight < 1)
                    return VisitResult.Success;

                if (visitor.PlayerRole == IRole.SerialKiller)
                {
                    visitor.StumbledGrave = GameDay;
                    // Send(GetLocaleString("KillerStumbled", visited.GetName()), visitor.Id);
                    await visitor.Platform.SendMessageToUser(visitor.User, new GameMessage(this.GetLocaleString("KillerStumbled", visited.GetName())));
                    return VisitResult.Success;
                }

                // GA won't fall if they protected grave digger
                if (visitor.PlayerRole == IRole.GuardianAngel && visited.WasSavedLastNight)
                    return VisitResult.Success;

                var fallChance = 20 + (30 - (30 * Math.Pow(0.5, visited.DugGravesLastNight - 1)));

                if (visitor.Team == Team.Village)
                    fallChance /= 2;

                if (Random.Shared.Next(100) < fallChance)
                {
                    await this.KillPlayer(visitor, Enumerations.KillMethod.FallGrave, killer: visited, diedByVisitingKiller: true, hunterFinalShot: false);
                    switch (visitor.PlayerRole)
                    {
                        case IRole.AlphaWolf:
                        case IRole.Lycan:
                        case IRole.Wolf:
                        case IRole.WolfCub:
                            // Send(GetLocaleString("WolfFell", visitor.GetName()), visited.Id);
                            await visited.Platform.SendMessageToUser(visited.User, new GameMessage(this.GetLocaleString("WolfFell", visitor.GetName())));
                            break;
                        case IRole.CultistHunter:
                            // Send(GetLocaleString("HunterFellDigger", visitor.GetName()), visited.Id);
                            await visited.Platform.SendMessageToUser(visited.User, new GameMessage(this.GetLocaleString("HunterFellDigger", visitor.GetName())));
                            break;
                        case IRole.Cultist:
                            // Send(GetLocaleString("CultFell", visitor.GetName()), visited.Id);
                            await visited.Platform.SendMessageToUser(visited.User, new GameMessage(this.GetLocaleString("CultFell", visitor.GetName())));
                            break;
                        case IRole.GuardianAngel:
                            // Send(GetLocaleString("GAFellDigger", visitor.GetName()), visited.Id);
                            await visited.Platform.SendMessageToUser(visited.User, new GameMessage(this.GetLocaleString("GAFellDigger", visitor.GetName())));
                            break;
                        default:
                            // Send(GetLocaleString($"{visitor.PlayerRole}FellDigger", visitor.GetName()), visited.Id);
                            await visited.Platform.SendMessageToUser(visited.User, new GameMessage(this.GetLocaleString($"{visitor.PlayerRole}FellDigger", visitor.GetName())));
                            break;
                    }
                    return VisitResult.VisitorDied;
                }
                //If an Arsonist is a lucky guy and avoided all the traps of GraveDigger - he will be able to burn him, not fail after avoiding.
                else if (visitor.PlayerRole != IRole.Arsonist)
                    return VisitResult.Fail;
            }

            // An arsonist also usually doesn't care whether harlot or GA or GD are home
            if (visitor.PlayerRole == IRole.Arsonist) 
                return VisitResult.Success;

            // Checks for harlot or GA not home visited
            if ((visited.PlayerRole == IRole.Harlot || (visited.PlayerRole == IRole.GuardianAngel && !RoleHelper.WolfRoles.Contains(visitor.PlayerRole))) && visited.Choice != 0 && visited.Choice != -1 && !visited.Frozen)
            {
                if (visitor.PlayerRole == IRole.Thief && !ThiefFull) return VisitResult.Success;
                else return VisitResult.Fail;
            }
            return VisitResult.Success;
        }


        #endregion

        #region Cycles

        public async Task ForceStart(IUser user, ICallbackSource source)
        {
            this.ForceStartGame = true;

            if (user != null && source != null)
            {
                await user.Platform.SendMessageToUser(user, new GameMessage("Forcing the game to start")
                {
                    ReplySource = source
                });
            }
        }

        private async Task LynchCycle()
        {
            if (this.State != GameState.Active)
                return;

            Time = GameTime.Lynch;

            if (this.Players == null)
                return;

            int lynchAttempt = 0;
            bool doubleLynch = DoubleLynch;
            DoubleLynch = false;

            do
            {
                lynchAttempt++;

                foreach (var p in this.Players)
                {
                    p.CurrentQuestion = null;
                    p.VotedBy.Clear();
                    p.Votes = 0;
                }

                if (await CheckForGameEnd())
                    return;

                if (PacifistUsed)
                {
                    SendWithQueue(this.GetLocaleString("PacifistNoLynchNow"));
                    PacifistUsed = false;
                    return;
                }

                if (lynchAttempt == 2)
                    SendWithQueue(this.GetLocaleString("TroubleDoubleLynchNow"));

                SendWithQueue(this.GetLocaleString("LynchTime", DbGroup.LynchTime.ToBold(TextMode.Markdown) ?? Settings.TimeLynch.ToBold(TextMode.Markdown)));

                await SendPlayerList();
                await SendLynchMenu();

                for (var i = 0; i < (DbGroup.LynchTime ?? Settings.TimeLynch); i++)
                {
                    await Task.Delay(1000);

                    if (await CheckForGameEnd())
                        return;

                    if (PacifistUsed)
                    {
                        SendWithQueue(this.GetLocaleString("PacifistNoLynchNow"));
                        PacifistUsed = false;

                        foreach (var p in Players.Where(x => x.CurrentQuestion != null))
                        {
                            try
                            {
                                if (p.CurrentQuestion.Message != null)
                                {
                                    p.CurrentQuestion.Message.Text = this.GetLocaleString("LynchPeaceTimeout");
                                    p.CurrentQuestion.Message.Actions = [];

                                    await this.Platform.ModifyPlayerMessage(p.User, p.CurrentQuestion.Message);
                                    //Program.Bot.EditMessageTextAsync(chatId: p.Id, messageId: p.CurrentQuestion.MessageId, text: GetLocaleString("LynchPeaceTimeout"));
                                }
                            }
                            catch { } // ignored

                            p.CurrentQuestion = null;
                        }

                        var pacifist = Players.FirstOrDefault(x => x.PlayerRole == IRole.Pacifist & !x.IsDead);

                        if (pacifist != null)
                        {
                            if (Players.Count(x => x.Choice == pacifist.PlatformId) > (double)Players.Count(x => !x.IsDead) / 2)
                            {
                                await AddAchievement(pacifist, AchievementsReworked.EveryManForHimself);
                            }
                            else if (pacifist.LoverId != 0 && Players.Count(x => x.Choice == pacifist.LoverId) > (double)Players.Count(x => !x.IsDead) / 2)
                            {
                                await AddAchievement(Players.First(x => x.PlatformId == pacifist.LoverId), AchievementsReworked.MySweetieSoStrong);
                            }
                        }

                        return;
                    }

                    //check if all votes are cast
                    var livePlayers = Players.Where(x => !x.IsDead);

                    if (livePlayers.All(x => x.Choice != 0))
                        break;
                }

                //remove menus
                try
                {
                    foreach (var p in Players.Where(x => x.CurrentQuestion != null))
                    {
                        try
                        {
                            if (p.CurrentQuestion.Message != null)
                            {
                                //Program.MessagesSent++;
                                p.CurrentQuestion.Message.Text = this.GetLocaleString("TimesUp");
                                p.CurrentQuestion.Message.Actions = [];

                                await p.Platform.ModifyPlayerMessage(p.User, p.CurrentQuestion.Message);

                                //Program.Bot.EditMessageTextAsync(chatId: p.Id, messageId: p.CurrentQuestion.MessageId, text: GetLocaleString("TimesUp"));
                            }
                        }
                        catch
                        {
                            // ignored
                        }

                        p.CurrentQuestion = null;
                    }
                }
                catch
                {
                    // ignored
                }

                //Log.WriteLine("Lynch time ended, adding up votes");
                if (await CheckForGameEnd())
                    return;

                foreach (var p in this.Players.Where(x => !x.IsDead))
                {
                    if (p.Choice != 0 && p.Choice != -1)
                    {
                        var target = this.Players.FirstOrDefault(x => x.PlatformId == p.Choice);

                        if (target != null)
                        {
                            target.HasBeenVoted = true;
                            target.Votes++;

                            if (SecretLynch && SecretLynchShowVotes && SecretLynchShowVoters && !target.VotedBy.ContainsKey(p))
                                target.VotedBy.Add(p, 1);

                            if (p.PlayerRole == IRole.Mayor && p.HasUsedAbility) //Mayor counts twice
                            {
                                p.MayorLynchAfterRevealCount++;
                                target.Votes++;

                                if (SecretLynch && SecretLynchShowVotes && SecretLynchShowVoters)
                                    target.VotedBy[p]++;
                            }
                        }

                        p.NonVote = 0;
                    }
                    else if (!p.IsDead && lynchAttempt < 2)
                    {
                        p.NonVote++;

                        if (p.NonVote < 2)
                            continue;

                        var idles24 = 0;
                        var groupIdles24 = 0;

                        try
                        {
                            // TODO
                            //using (var db = new WWCoreContext())
                            //{
                            //    idles24 = db.GetIdleKills24Hours(p.Id).FirstOrDefault() ?? 0;
                            //    groupIdles24 = db.GetGroupIdleKills24Hours(p.Id, this.Channel.Id).FirstOrDefault() ?? 0;
                            //}
                        }
                        catch
                        {
                            // ignored
                        }

                        SendWithQueue(this.GetLocaleString("IdleKill", p.GetName(), (DbGroup.HasFlag(GroupConfig.ShowRolesDeath) ? $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}\n" : "") + this.GetLocaleString("IdleCount", p.GetName() + $"(id: <code>{p.User.PlatformId}</code>)", idles24 + 1) + " " + this.GetLocaleString("GroupIdleCount", groupIdles24 + 1)));

                        //if hunter has died from AFK, too bad....
                        await this.KillPlayer(p, Enumerations.KillMethod.Idle, killer: p, isNight: false, hunterFinalShot: false);
                        await CheckRoleChanges();
                    }
                }

                try
                {
                    var maxVotes = Players.Max(x => x.Votes);
                    var choices = Players.Where(x => x.Votes == maxVotes).ToList();
                    IPlayer lynched = new IPlayer() { Votes = -1 }; // -1 = tie // -2 = no votes at all //

                    if (Players.All(x => x.Votes == 0))
                    {
                        lynched.Votes = -2;
                    }
                    else if (choices.Count > 1)
                    {
                        //Log.WriteLine("Lynch tie");
                        if (Settings.RandomLynch)
                        {
                            //select one at random now
                            choices.ShuffleList();
                            choices.ShuffleList();
                            lynched = Players.First(x => x.PlatformId == choices.First().PlatformId);
                        }
                    }
                    else
                    {
                        lynched = Players.First(x => x.PlatformId == choices.First().PlatformId);
                    }

                    //Log.WriteLine("lynched Votes = " + lynched.Votes);

                    // if secret lynch is on and show votes
                    if (SecretLynch && SecretLynchShowVotes)
                    {
                        string sendMsg = "";
                        // secret lynch vote results..
                        var playerGotVoted = Players.Where(x => x.Votes > 0).OrderByDescending(x => x.Votes);

                        foreach (IPlayer p in playerGotVoted)
                        {
                            if (SecretLynchShowVoters == true)
                            {
                                List<string> voterList = new List<string>();
                                string voterNames = "";
                                foreach (KeyValuePair<IPlayer, int> pp in p.VotedBy)
                                {
                                    voterList.Add(pp.Value > 1 ? $"{pp.Key.GetName()} ({pp.Value})" : pp.Key.GetName());
                                }
                                voterNames = voterList.Aggregate((x, y) => x + ", " + y);
                                sendMsg += this.GetLocaleString("SecretLynchResultEach", p.Votes, p.GetName(), voterNames) + "\n";
                            }
                            else
                            {
                                sendMsg += this.GetLocaleString("SecretLynchResultNumber", p.Votes, p.GetName()) + "\n";
                            }
                        }
                        SendWithQueue(this.GetLocaleString("SecretLynchResultFull", sendMsg));
                    }

                    if (lynched.Votes > 0)
                    {
                        if (lynched.PlayerRole == IRole.Prince & !lynched.HasUsedAbility) //can only do this once
                        {
                            SendWithQueue(this.GetLocaleString("PrinceLynched", lynched.GetName()));
                            lynched.HasUsedAbility = true;
                        }
                        else
                        {
                            if (lynched.PlayerRole == IRole.Tanner)
                            {
                                if (Players.Count(x => !x.IsDead) == 3)
                                    await AddAchievement(lynched, AchievementsReworked.ThatCameUnexpected);

                                if (lynched.InLove)
                                    await AddAchievement(Players.First(x => x.PlatformId == lynched.LoverId), AchievementsReworked.RomeoAndJuliet);
                            }

                            if (lynched.PlayerRole == IRole.Seer && GameDay == 1)
                                await AddAchievement(lynched, AchievementsReworked.LackOfTrust);
                            if (lynched.PlayerRole == IRole.Prince && lynched.HasUsedAbility)
                                await AddAchievement(lynched, AchievementsReworked.SpoiledRichBrat);

                            SendWithQueue(this.GetLocaleString("LynchKill", lynched.GetName(), DbGroup.HasFlag(GroupConfig.ShowRolesDeath) ? $"{lynched.GetName()} {this.GetLocaleString("Was")} {GetDescription(lynched.PlayerRole)}" : ""));

                            await this.KillPlayer(lynched, Enumerations.KillMethod.Lynch, killers: this.Players.Where(x => x.Choice == lynched.PlatformId), isNight: false);
                            //effects on game depending on the lynched's role
                            switch (lynched.PlayerRole)
                            {
                                case IRole.Tanner:
                                    //check for overkill
                                    if (Players.Where(x => !x.IsDead).All(x => x.Choice == lynched.PlatformId))
                                        await AddAchievement(lynched, AchievementsReworked.TannerOverkill);
                                    //end game
                                    lynched.DiedLastNight = true; //store the tanner who should win (DG is too complicated to handle)
                                    await DoGameEnd(Team.Tanner);
                                    return;
                            }

                            await CheckRoleChanges(true);
                        }
                    }
                    else if (lynched.Votes == -1) // Lynch tie
                    {
                        SendWithQueue(this.GetLocaleString("LynchTie"));

                        var t = choices.FirstOrDefault(x => x.PlayerRole == IRole.Tanner);

                        if (t != null && t.Votes > 0)
                            await AddAchievement(t, AchievementsReworked.SoClose);
                    }
                    else // if (lynched.Votes == -2) // No lynch votes at all
                    {
                        SendWithQueue(this.GetLocaleString("NoLynchVotes"));
                    }

                    if (await CheckForGameEnd(true)) return;
                }
                catch (Exception e)
                {
                    while (e.InnerException != null)
                        e = e.InnerException;

                    await this.Platform.SendMessageToChannel(this.Channel, new GameMessage("Oh no, something went wrong :( Error report is being sent to the developers\n" + e.Message));
                    //Send("Oh no, something went wrong :( Error report is being sent to the developers\n" + e.Message);
#if DEBUG
                    // Send(e.StackTrace);
                    await this.Platform.SendMessageToChannel(this.Channel, new GameMessage(e.StackTrace));
#else
                    LogException(e);
#endif
                    Node.RemoveGame(this);
                }
            }
            while (lynchAttempt < (doubleLynch ? 2 : 1));
        }

        private async Task DayCycle()
        {
            if (this.State != GameState.Active)
                return;

            Time = GameTime.Day;

            //see who died over night
            if (Players == null)
                return;

            foreach (var p in this.Players)
                p.CurrentQuestion = null;

            var timeToAdd = Math.Max(((Players.Count(x => !x.IsDead) / 5) - 1) * 30, 60);
#if DEBUG
            Settings.TimeDay = 20;
            timeToAdd = 0;
#endif
            SendWithQueue(this.GetLocaleString("DayTime", ((DbGroup.DayTime ?? Settings.TimeDay) + timeToAdd).ToBold(TextMode.Markdown)));
            SendWithQueue(this.GetLocaleString("Day", GameDay.ToBold(TextMode.Markdown)));

            await SendPlayerList();

            await SendDayActions();

            //incremental sleep time for large players....
            await Task.Delay(TimeSpan.FromSeconds((DbGroup.DayTime ?? Settings.TimeDay) + timeToAdd));

            if (this.State != GameState.Active)
                return;

            try
            {
                // Inform players who haven't responded to their actions yet, that the time is up
                foreach (var p in this.Players.Where(x => x.CurrentQuestion != null).ToList())
                {
                    try
                    {
                        if (p.CurrentQuestion.Message != null)
                        {
                            p.CurrentQuestion.Message.Text = this.GetLocaleString("TimesUp");
                            p.CurrentQuestion.Message.Actions = [];

                            await p.User.Platform.ModifyPlayerMessage(p.User, p.CurrentQuestion.Message);
                        }
                    }
                    catch
                    {
                        // ignored
                    }

                    p.CurrentQuestion = null;
                }
            }
            catch
            {
                // ignored
            }

            if (this.Players == null)
                return;

            foreach (var p in this.Players.Where(o => o.Role.DayActionOrder != null).OrderBy(o => o.Role.DayActionOrder).ToList())
            {
                if (p.ActionCompleted)
                    continue;

                if (p.IsDead)
                    continue; // Dead players can't do actions

                await p.Role.PerformDayAction(this, p, this.Players);

                p.ActionCompleted = true;
            }

            await CheckRoleChanges(); // this stays after detective snooping so he still gets the "old" roles. Since he is using the game day for his snooping when the roles haven't changed yet
        }

        private async Task NightCycle()
        {
            if (this.State != GameState.Active)
                return;

            //FUN!
            this.Time = GameTime.Night;
            var nightStart = DateTime.Now;

            if (await this.CheckForGameEnd(true))
                return;

            // Reset votes/choices/...
            foreach (var p in Players)
            {
                p.Reset();

                if (p.Bitten)
                {
                    // p.Bitten may also still be true if the bitten player was wc or dg and turned ww by rm death the same day - in that case, do nothing
                    p.Bitten = false;

                    if (!p.IsDead && !RoleHelper.WolfRoles.Contains(p.PlayerRole) && p.PlayerRole != IRole.SnowWolf)
                    {
                        List<IPlayer> oldTeamMembers = p.PlayerRole == IRole.Cultist
                            ? Players.Where(x => x.PlayerRole == IRole.Cultist && !x.IsDead && x.PlatformId != p.PlatformId).ToList()
                            : Players.Where(x => x.PlayerRole == IRole.Mason && !x.IsDead && x.PlatformId != p.PlatformId).ToList();

                        await this.Transform(p, IRole.Wolf, TransformationMethod.AlphaBitten, oldTeamMates: oldTeamMembers,
                            newTeamMembers: Players.Where(x => !x.IsDead && (RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf)));
                    }
                }
            }

            await CheckRoleChanges();     //so maybe if seer got converted to wolf, appseer will promote here

            if (await CheckForGameEnd())
                return;

            var nightTime = (this.DbGroup.NightTime ?? Settings.TimeNight);

            if (this.GameDay == 1)
            {
                // Why modify the time for these roles? This already gives a clue to the the players about which possible roles are in the game ...

                if (this.Players.Any(x => new[] { IRole.Cupid, IRole.Doppelgänger, IRole.WildChild }.Contains(x.PlayerRole)))
                    nightTime = Math.Max(nightTime, 120);

                if (!this.ThiefFull && this.Players.Any(x => x.PlayerRole == IRole.Thief))
                    nightTime = Math.Max(nightTime, 120);
            }

            if (this.SandmanSleep)
            {
                // The sandman has put everyone to sleep. There will be no night time actions

                this.SandmanSleep = false;
                this.SilverSpread = false; //reset blacksmith
                this.WolfCubKilled = false; //reset double kill

                foreach (var p in Players)
                {
                    p.Drunk = false; //reset drunk
                }

                this.SendWithQueue(this.GetLocaleString("SandmanNight"));

                return;
            }

            var aliveWolves = this.Players.GetPlayersForRoles(RoleHelper.WolfRoles, true);

            if (aliveWolves.Any(x => x.Drunk))
            {
                // Grants 'ThanksJunior' achievements to all drunk wolves

                foreach (var w in aliveWolves.Where(x => !x.Drunk))
                {
                    await AddAchievement(w, AchievementsReworked.ThanksJunior);
                }
            }

            // Inform the players of nigh time
            this.SendWithQueue(this.GetLocaleString("NightTime", nightTime.ToBold(TextMode.Markdown)));

            // Update the player list with the alive players
            await SendPlayerList();

            // Send all night roles their actions
            await SendNightActions();

            var nightPlayers = Players.Where(x => !x.IsDead && !x.Drunk && x.CurrentQuestion != null).ToList();

            // ReSharper disable once LoopVariableIsNeverChangedInsideLoop
            for (var i = 0; i < nightTime; i++)
            {
                await Task.Delay(1000);

                if (await CheckForGameEnd())
                    return;

                //check if all votes are cast
                if (nightPlayers.All(x => x.CurrentQuestion == null))
                    break;
            }

            try
            {
                // Inform players who haven't responded to their actions yet, that the time is up
                foreach (var p in nightPlayers.Where(x => x.CurrentQuestion != null).ToList())
                {
                    try
                    {
                        if (p.CurrentQuestion.Message != null)
                        {
                            p.CurrentQuestion.Message.Text = this.GetLocaleString("TimesUp");
                            p.CurrentQuestion.Message.Actions = [];

                            await p.User.Platform.ModifyPlayerMessage(p.User, p.CurrentQuestion.Message);

                            //Program.Bot.EditMessageTextAsync(chatId: p.Id, messageId: p.CurrentQuestion.MessageId, text: GetLocaleString("TimesUp"));
                        }
                    }
                    catch
                    {
                        // ignored
                    }

                    p.CurrentQuestion = null;
                }
            }
            catch
            {
                // ignored
            }

            //if first night, make sure cupid / wc / dg have picked
            await ValidateSpecialRoleChoices();

            var nightData = new NightData();

            // Store the original list of players and their roles. This was mainly implemented to suport the Chef role.
            // TODO: Study the impact of this method. How often and when exactly can a role change during these loops, and what is the impact of running the loop based on their original roles?
            // Should we compare their current role with their original before executing role actions?
            var originalPlayerRoles = this.Players
                .Where(o => o.Role.NightActionOrder != null)
                .OrderBy(o => o.Role.NightActionOrder)
                .Select(o => new KeyValuePair<IPlayer, PlayerRole>(o, o.Role)).ToList();

            foreach (var playerRole in originalPlayerRoles)
            {
                // Perform night time initialization actions, like keeping in memory who the Guardian Angel is/was
                await playerRole.Value.NightInitialization(this, playerRole.Key, this.Players, nightData);
            }

            foreach (var playerRole in originalPlayerRoles)
            {
                if (playerRole.Key.ActionCompleted)
                    continue;

                if (playerRole.Key.IsDead && (playerRole.Value.RoleValue != IRole.Barkeep || !playerRole.Key.Burning))
                    continue; // Dead players can't do actions, except the barkeep if he's burning

                await playerRole.Value.PerformNightAction(this, playerRole.Key, this.Players, nightData);

                playerRole.Key.ActionCompleted = true;
            }

            foreach (var playerRole in originalPlayerRoles)
            {
                // Perform night end actions, like the chef
                await playerRole.Value.NightFinalization(this, playerRole.Key, this.Players, nightData);
            }

            await CheckRoleChanges();

            #region Old night cycle code
            //var ga = Players.FirstOrDefault(x => x.PlayerRole == IRole.GuardianAngel & !x.IsDead && x.Choice != 0 && x.Choice != -1);

            //#region Snow Wolf Night
            //var snowwolf = Players.FirstOrDefault(x => x.PlayerRole == IRole.SnowWolf & !x.IsDead);

            //if (snowwolf != null && snowwolf.Choice != -1 && snowwolf.Choice != 0)
            //{
            //    var target = Players.FirstOrDefault(x => x.PlatformId == snowwolf.Choice);

            //    switch (await VisitPlayer(snowwolf, target))
            //    {
            //        case VisitResult.Success:
            //            if (target.PlayerRole == IRole.SerialKiller)
            //            {
            //                target.Frozen = true;
            //                // Send(GetLocaleString("SKFrozen"), target.Id);
            //                await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("SKFrozen")));
            //                // Send(GetLocaleString("SuccessfulFreeze", target.GetName()), snowwolf.Id);
            //                await snowwolf.Platform.SendMessageToUser(snowwolf.User, new GameMessage(this.GetLocaleString("SuccessfulFreeze", target.GetName())));
            //            }
            //            else if (ga != null && ga.Choice == target.PlatformId) // GA protects from being frozen
            //            {
            //                target.WasSavedLastNight = true;
            //                // Send(this.GetLocaleString("GuardBlockedSnowWolf", target.GetName()), snowwolf.Id);
            //                await snowwolf.Platform.SendMessageToUser(snowwolf.User, new GameMessage(this.GetLocaleString("GuardBlockedSnowWolf", target.GetName())));
            //            }
            //            else if (target.PlayerRole == IRole.Hunter)
            //            {
            //                if (Random.Shared.Next(100) < 50)
            //                {
            //                    target.Frozen = true;
            //                    // Send(this.GetLocaleString("DefaultFrozen"), target.Id);
            //                    await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("DefaultFrozen")));
            //                    // Send(this.GetLocaleString("SuccessfulFreeze", target.GetName()), snowwolf.Id);
            //                    await snowwolf.Platform.SendMessageToUser(snowwolf.User, new GameMessage(this.GetLocaleString("SuccessfulFreeze", target.GetName())));
            //                }
            //                else
            //                {
            //                    await this.KillPlayer(snowwolf, Enumerations.KillMethod.HunterShot, killer: target, diedByVisitingKiller: true);
            //                }
            //            }
            //            else // go and freeze that player!
            //            {
            //                target.Frozen = true;

            //                switch (target.PlayerRole)
            //                {
            //                    case IRole.Harlot:
            //                        snowwolf.FrozeHarlot = true;
            //                        // Send(this.GetLocaleString("HarlotFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("HarlotFrozen")));
            //                        break;
            //                    case IRole.Chemist:
            //                        // Send(this.GetLocaleString("ChemistFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ChemistFrozen")));
            //                        break;
            //                    case IRole.Cultist:
            //                        // Send(this.GetLocaleString("CultistFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("CultistFrozen")));
            //                        break;
            //                    case IRole.CultistHunter:
            //                        // Send(this.GetLocaleString("CHFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("CHFrozen")));
            //                        break;
            //                    case IRole.Fool:
            //                    case IRole.Seer:
            //                    case IRole.Sorcerer:
            //                    case IRole.Oracle:
            //                    case IRole.Augur:
            //                        // Send(this.GetLocaleString("SeeingFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("SeeingFrozen")));
            //                        break;
            //                    case IRole.GuardianAngel:
            //                        // Send(this.GetLocaleString("GAFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("GAFrozen")));
            //                        ga = null;
            //                        break;
            //                    case IRole.Thief:
            //                        if (ThiefFull)
            //                            // Send(this.GetLocaleString("ThiefFrozen"), target.Id);
            //                            await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ThiefFrozen")));
            //                        else
            //                            // Send(this.GetLocaleString("DefaultFrozen"), target.Id);
            //                            await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("DefaultFrozen")));
            //                        break;
            //                    case IRole.GraveDigger:
            //                        if (target.DugGravesLastNight < 1)
            //                            // Send(this.GetLocaleString("DefaultFrozen"), target.Id);
            //                            await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("DefaultFrozen")));
            //                        else
            //                        {
            //                            LastGrave = SecondLastGrave; // tonight's graves have never been dug
            //                            // Send(this.GetLocaleString("GraveDiggerFrozen"), target.Id);
            //                            await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("GraveDiggerFrozen")));
            //                            target.DugGravesLastNight = 0;
            //                        }
            //                        break;
            //                    case IRole.Chef:
            //                        // Send(this.GetLocaleString("ChefFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ChefFrozen")));
            //                        break;
            //                    case IRole.Barkeep:
            //                        // Send(this.GetLocaleString("BarkeepFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("BarkeepFrozen")));
            //                        break;
            //                    case IRole.Arsonist:
            //                        // Arsonist can act despite being frozen.
            //                        // target.Frozen is still true, so the snow wolf cannot freeze them a second time in a row.
            //                        // Send(this.GetLocaleString("ArsonistNotFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ArsonistNotFrozen")));
            //                        break;
            //                    default:
            //                        // Send(this.GetLocaleString("DefaultFrozen"), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("DefaultFrozen")));
            //                        break;
            //                }

            //                // Send(this.GetLocaleString("SuccessfulFreeze", target.GetName()), snowwolf.Id);
            //                await snowwolf.Platform.SendMessageToUser(snowwolf.User, new GameMessage(this.GetLocaleString("SuccessfulFreeze", target.GetName())));
            //            }
            //            break;
            //    }
            //}
            //#endregion

            //#region Arsonist Night
            //var arsonist = Players.FirstOrDefault(x => !x.IsDead && x.PlayerRole == IRole.Arsonist);

            //if (arsonist != null) // Arsonist can *not* be frozen! Fire beats ice!
            //{
            //    if (arsonist.Choice == -2) //Spark
            //    {
            //        var burning = Players.Where(x => !x.IsDead && x.Doused && x.PlayerRole != IRole.Arsonist).ToList();

            //        foreach (var burn in burning)
            //        {
            //            if (ga?.Choice == burn.PlatformId)
            //                burn.WasSavedLastNight = true;
            //            else
            //            {
            //                await this.KillPlayer(burn, Enumerations.KillMethod.Burn, killer: arsonist, hunterFinalShot: false,
            //                    dyingSimultaneously: burning.Where(x => (ga?.Choice ?? 0) != x.PlatformId).ToList());

            //                burn.Doused = false;
            //                burn.Burning = true;

            //                await burn.Platform.SendMessageToUser(burn.User, new GameMessage(this.GetLocaleString("Burn")) { ImageUrl = GetRandomImage(BurnToDeath), ShowPreview = false });
            //                //SendGif(this.GetLocaleString("Burn"), GetRandomImage(BurnToDeath), burn.Id);
            //            }
            //        }

            //        if (Players.Count(x => x.Burning) >= 5)
            //        {
            //            await AddAchievement(arsonist, AchievementsReworked.PlayingWithTheFire);

            //            if (Players.Count(x => x.Burning) >= 10)
            //                await AddAchievement(arsonist, AchievementsReworked.Firework);
            //        }
            //    }
            //    else
            //    {
            //        var doused = Players.FirstOrDefault(x => x.PlatformId == arsonist.Choice);

            //        if (doused != null)
            //        {
            //            if (await VisitPlayer(arsonist, doused) == VisitResult.Success)
            //            {
            //                doused.Doused = true;
            //                // Send(this.GetLocaleString("Doused", doused.GetName()), arsonist.Id);
            //                await arsonist.Platform.SendMessageToUser(arsonist.User, new GameMessage(this.GetLocaleString("Doused", doused.GetName())));
            //            }
            //        }
            //    }
            //}
            //#endregion

            //#region Wolf Night - Non-snow wolves
            //var wolves = nightPlayers.GetPlayersForRoles(RoleHelper.WolfRoles).ToList();
            //var voteWolves = wolves.Where(x => !x.Drunk).ToList();
            //var voteWolvesCount = voteWolves.Count;

            //this.WolfCubKilled = false;
            //List<long> wolfChoices = new List<long>();

            //if (voteWolves.Count != 0)
            //{
            //    var votechoice = voteWolves.Where(x => (x.Choice != 0 && x.Choice != -1) || (x.Choice2 != 0 && x.Choice2 != -1));

            //    //choice1
            //    foreach (var w in votechoice)
            //    {
            //        var p = Players.Where(x => x.PlatformId == w.Choice);

            //        foreach (var pl in p)
            //            pl.Votes++;
            //    }

            //    wolfChoices.Add(Players.Where(x => x.Votes > 0).OrderByDescending(x => x.Votes).FirstOrDefault()?.PlatformId ?? 0);


            //    //choice2 (will be 0 if wolfcub wasn't killed)
            //    foreach (var p in Players)
            //        p.Votes = 0;

            //    foreach (var w in votechoice)
            //    {
            //        var p = Players.Where(x => x.PlatformId == w.Choice2 && x.PlatformId != wolfChoices[0]);
            //        foreach (var pl in p)
            //            pl.Votes++;
            //    }

            //    wolfChoices.Add(Players.Where(x => x.Votes > 0).OrderByDescending(x => x.Votes).FirstOrDefault()?.PlatformId ?? 0);
            //    int eatCount = 0;

            //    foreach (var choice in wolfChoices.Where(x => x != 0 && x != -1))
            //    {
            //        voteWolves = wolves.Where(x => !x.Drunk && !x.IsDead).ToList();

            //        if (!voteWolves.Any()) break; //if wolf dies from first choice, and was alone...

            //        var target = Players.FirstOrDefault(x => x.PlatformId == choice);
            //        IPlayer visitorWuff;

            //        try
            //        {
            //            visitorWuff = voteWolves.ElementAt(Random.Shared.Next(voteWolves.Count));
            //        }
            //        catch
            //        {
            //            visitorWuff = voteWolves.FirstOrDefault();
            //        }

            //        switch (await VisitPlayer(visitorWuff, target))
            //        {
            //            case VisitResult.Success:
            //                if (ga?.Choice == target.PlatformId)
            //                {
            //                    foreach (var wolf in voteWolves)
            //                    {
            //                        // Send(this.GetLocaleString("GuardBlockedWolf", target.GetName()), wolf.Id);
            //                        await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(this.GetLocaleString("GuardBlockedWolf", target.GetName())));
            //                    }

            //                    target.WasSavedLastNight = true;
            //                }
            //                else
            //                {
            //                    var bitten = voteWolves.Any(x => x.PlayerRole == IRole.AlphaWolf) && Random.Shared.Next(100) < Settings.AlphaWolfConversionChance;
            //                    var alpha = "";

            //                    if (bitten)
            //                        alpha = voteWolves.FirstOrDefault(x => x.PlayerRole == IRole.AlphaWolf).GetName();

            //                    //check if they are the harlot, and were home
            //                    switch (target.PlayerRole)
            //                    {
            //                        case IRole.Harlot:
            //                            foreach (var w in voteWolves)
            //                            {
            //                                await AddAchievement(w, AchievementsReworked.DontStayHome);
            //                            }

            //                            goto default;
            //                        case IRole.Cursed:
            //                            await this.Transform(target, IRole.Wolf, TransformationMethod.BiteCursed, newTeamMembers: wolves.Where(x => !x.IsDead));
            //                            break;
            //                        case IRole.Drunk:
            //                            if (bitten)
            //                            {
            //                                await AddAchievement(voteWolves.First(x => x.PlayerRole == IRole.AlphaWolf), AchievementsReworked.LuckyDay);
            //                                await BitePlayer(target, alpha);
            //                            }
            //                            else
            //                            {
            //                                await this.KillPlayer(target, Enumerations.KillMethod.Eat, killers: voteWolves, killedByRole: IRole.Wolf);

            //                                await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("WolvesEatYou")) { ImageUrl = GetRandomImage(VillagerDieImages), ShowPreview = false });
            //                                //SendGif(this.GetLocaleString("WolvesEatYou"), GetRandomImage(VillagerDieImages), target.Id);

            //                                foreach (var w in voteWolves)
            //                                {
            //                                    var secondvictim = Players.FirstOrDefault(x => x.PlatformId == wolfChoices[1]);
            //                                    var message = target != (secondvictim ?? target) ? //if the drunk is the first victim out of two, they block the second one. let's tell wolves
            //                                        this.GetLocaleString("WolvesEatDrunkBlockSecondKill", target.GetName(), secondvictim.GetName()) :
            //                                        this.GetLocaleString("WolvesEatDrunk", target.GetName());

            //                                    await w.Platform.SendMessageToUser(w.User, new GameMessage(message));

            //                                    //Send(
            //                                    //    target != (secondvictim ?? target) ? //if the drunk is the first victim out of two, they block the second one. let's tell wolves
            //                                    //    this.GetLocaleString("WolvesEatDrunkBlockSecondKill", target.GetName(), secondvictim.GetName()) :
            //                                    //    this.GetLocaleString("WolvesEatDrunk", target.GetName()), w.Id);

            //                                    w.Drunk = true;
            //                                }
            //                            }
            //                            break;
            //                        case IRole.Hunter:
            //                            //hunter has a chance to kill....
            //                            voteWolvesCount = voteWolves.Count;
            //                            //figure out what chance they have...
            //                            var chance = Settings.HunterKillWolfChanceBase + ((voteWolves.Count() - 1) * 20);

            //                            if (Random.Shared.Next(100) < chance)
            //                            {
            //                                //wolf dies!
            //                                IPlayer shotWuff;
            //                                try
            //                                {
            //                                    shotWuff = voteWolves.ElementAt(Random.Shared.Next(voteWolves.Count()));
            //                                }
            //                                catch
            //                                {
            //                                    shotWuff = voteWolves.FirstOrDefault();
            //                                }

            //                                if (shotWuff != null)
            //                                {
            //                                    target.HasShotHunterAttacker++;

            //                                    if (target.HasShotHunterAttacker == 2)
            //                                        await AddAchievement(target, AchievementsReworked.HelpfulParanoia);

            //                                    if (target.HasShotHunterAttackerThisNight)
            //                                        await AddAchievement(target, AchievementsReworked.STierHunter);

            //                                    target.HasShotHunterAttackerThisNight = true;

            //                                    if (voteWolves.Count() > 1)
            //                                    {
            //                                        await target.User.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("WolvesEatYou")) { ImageUrl = GetRandomImage(VillagerDieImages), ShowPreview = false });
            //                                        //SendGif(this.GetLocaleString("WolvesEatYou"), GetRandomImage(VillagerDieImages), target.Id);

            //                                        await this.KillPlayer(target, Enumerations.KillMethod.Eat, killers: voteWolves, killedByRole: IRole.Wolf, hunterFinalShot: false);
            //                                    }

            //                                    await this.KillPlayer(shotWuff, Enumerations.KillMethod.HunterShot, killer: target, diedByVisitingKiller: true);
            //                                }
            //                            }
            //                            else
            //                            {
            //                                goto default;
            //                            }
            //                            break;
            //                        case IRole.SerialKiller:
            //                            if (bitten)
            //                            {
            //                                await BitePlayer(target, alpha);
            //                                voteWolves.First(x => x.PlayerRole == IRole.AlphaWolf).StrongestAlpha = true;
            //                            }
            //                            else
            //                            {
            //                                goto default;
            //                            }
            //                            break;
            //                        case IRole.WiseElder:
            //                            if (bitten)
            //                                await BitePlayer(target, alpha);
            //                            else
            //                            {
            //                                // If WiseElder was eaten once already
            //                                if (target.HasUsedAbility)
            //                                {
            //                                    goto default;
            //                                }
            //                                else
            //                                {
            //                                    target.HasUsedAbility = true;

            //                                    foreach (var wolf in voteWolves)
            //                                    {
            //                                        // Send(this.GetLocaleString("WolvesTriedToEatWiseElder", target.GetName()), wolf.Id);
            //                                        await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(this.GetLocaleString("WolvesTriedToEatWiseElder", target.GetName())));
            //                                    }

            //                                    // Send(this.GetLocaleString("WolvesAteWiseElderPM"), target.Id);
            //                                    await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("WolvesAteWiseElderPM")));
            //                                }
            //                            }
            //                            break;
            //                        case IRole.Traitor:
            //                            if (bitten)
            //                            {
            //                                await BitePlayer(target, alpha);
            //                            }
            //                            else
            //                            {
            //                                if (Players.Count(x => !x.IsDead && (RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf)) == 1) // just looking for voteWolves is not enough because of drunk wolves
            //                                    await AddAchievement(voteWolves.First(), AchievementsReworked.ConditionRed);

            //                                goto default;
            //                            }
            //                            break;
            //                        default:
            //                            if (bitten)
            //                            {
            //                                await BitePlayer(target, alpha);
            //                            }
            //                            else
            //                            {
            //                                await this.KillPlayer(target, Enumerations.KillMethod.Eat, killers: voteWolves, killedByRole: IRole.Wolf, hunterFinalShot: false);

            //                                if (target.PlayerRole == IRole.Sorcerer)
            //                                {
            //                                    foreach (var w in voteWolves)
            //                                        await AddAchievement(w, AchievementsReworked.NoSorcery);
            //                                }

            //                                await target.User.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("WolvesEatYou")) { ImageUrl = GetRandomImage(VillagerDieImages), ShowPreview = false });
            //                                //SendGif(this.GetLocaleString("WolvesEatYou"),
            //                                //    GetRandomImage(VillagerDieImages), target.Id);
            //                            }

            //                            break;
            //                    }
            //                }

            //                eatCount++;
            //                break;
            //            case VisitResult.Fail:
            //                //no success, why?
            //                switch (target.PlayerRole)
            //                {
            //                    case IRole.Harlot:
            //                        foreach (var wolf in voteWolves)
            //                        {
            //                            // Send(this.GetLocaleString("HarlotNotHome", target.GetName()), wolf.Id);
            //                            await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(this.GetLocaleString("HarlotNotHome", target.GetName())));
            //                        }
            //                        break;
            //                    case IRole.GraveDigger:
            //                        foreach (var wolf in voteWolves)
            //                        {
            //                            // Send(this.GetLocaleString("GraveDiggerNotHome", target.GetName()), wolf.Id);
            //                            await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(this.GetLocaleString("GraveDiggerNotHome", target.GetName())));
            //                        }
            //                        break;
            //                }
            //                break;
            //            case VisitResult.VisitorDied:
            //                // The poor visiting wolf died...
            //                // if (target.Burning) foreach (var wolf in voteWolves) Send(this.GetLocaleString("WolvesVisitBurn", target.GetName(), visitorWuff.GetName()), wolf.Id);
            //                if (target.Burning)
            //                {
            //                    foreach (var wolf in voteWolves)
            //                    {
            //                        await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(this.GetLocaleString("WolvesVisitBurn", target.GetName(), visitorWuff.GetName())));
            //                    }
            //                }
            //                else
            //                {
            //                    switch (target.PlayerRole)
            //                    {
            //                        case IRole.SerialKiller:
            //                            // no need to notify
            //                            break;
            //                        case IRole.GraveDigger:
            //                            // foreach (var wolf in voteWolves) Send(this.GetLocaleString("WolfFellWolves", target.GetName(), visitorWuff.GetName()), wolf.Id);
            //                            foreach (var wolf in voteWolves)
            //                            {
            //                                await wolf.Platform.SendMessageToUser(wolf.User, new GameMessage(this.GetLocaleString("WolfFellWolves", target.GetName(), visitorWuff.GetName())));
            //                            }
            //                            break;
            //                    }
            //                }
            //                break;
            //        }

            //        var gd = Players.FirstOrDefault(x => x.PlayerRole == IRole.GraveDigger && !x.IsDead && x.DugGravesLastNight > 0);

            //        if (gd != null)
            //        {
            //            //give wolves a chance to spot and kill grave digger
            //            var spotChance = (20 + (30 - (30 * Math.Pow(0.5, gd.DugGravesLastNight - 1)))) / 2;

            //            if (Random.Shared.Next(100) < spotChance)
            //            {
            //                await this.KillPlayer(gd, Enumerations.KillMethod.Spotted, killers: voteWolves, diedByVisitingKiller: true, killedByRole: IRole.Wolf);

            //                foreach (var w in voteWolves)
            //                {
            //                    // Send(this.GetLocaleString("WolvesSpotted", gd.GetName()), w.Id);
            //                    await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("WolvesSpotted", gd.GetName())));
            //                }

            //                await gd.Platform.SendMessageToUser(gd.User, new GameMessage(this.GetLocaleString("WolvesSpottedYou")) { ImageUrl = GetRandomImage(VillagerDieImages), ShowPreview = false });
            //                //SendGif(this.GetLocaleString("WolvesSpottedYou"), GetRandomImage(VillagerDieImages), gd.Id);
            //            }
            //        }
            //    }

            //    if (eatCount == 2)
            //    {
            //        var cub = Players.GetPlayersForRoles(new[] { IRole.WolfCub }, false).OrderByDescending(x => x.TimeDied).FirstOrDefault(x => x.IsDead);

            //        if (cub != null)
            //            await AddAchievement(cub, AchievementsReworked.IHelped);

            //        if (Players.Count(x => wolfChoices.Contains(x.PlatformId) && x.Bitten) == 2)
            //            await AddAchievement(voteWolves.FirstOrDefault(x => x.PlayerRole == IRole.AlphaWolf), AchievementsReworked.IncreaseThePack);
            //    }

            //    eatCount = 0;
            //}
            //#endregion

            //#region Serial Killer Night

            ////give serial killer a chance!
            //var sk = Players.FirstOrDefault(x => x.PlayerRole == IRole.SerialKiller & !x.IsDead);

            //if (sk != null && !sk.Frozen)
            //{
            //    var skilled = Players.FirstOrDefault(x => x.PlatformId == sk.Choice);

            //    switch (await VisitPlayer(sk, skilled))
            //    {
            //        // otherwise player is already dead
            //        case VisitResult.Success:
            //            IPlayer oldSkilled = null;

            //            if (sk.StumbledGrave > 0 && sk.StumbledGrave + 1 == GameDay && Random.Shared.Next(100) < 50)
            //            {
            //                oldSkilled = skilled;
            //                skilled = Players.Where(x => x.PlayerRole != IRole.SerialKiller && !x.IsDead).ElementAt(Random.Shared.Next(Players.Count(x => x.PlayerRole != IRole.SerialKiller && !x.IsDead)));

            //                await VisitPlayer(sk, skilled);

            //                await sk.User.Platform.SendMessageToUser(sk.User, new GameMessage(this.GetLocaleString("KillerRandomKill", oldSkilled.GetName(), skilled.GetName())));
            //            }

            //            if (ga?.Choice == skilled.PlatformId && skilled.PlayerRole != IRole.Harlot) //GA doesn't find Harlot at home, therefore can't protect them
            //            {
            //                if (oldSkilled == null)
            //                {
            //                    await sk.User.Platform.SendMessageToUser(sk.User, new GameMessage(this.GetLocaleString("GuardBlockedKiller", skilled.GetName())));
            //                }
            //                else
            //                {
            //                    // Send(this.GetLocaleString("GuardBlockedRandomKiller", skilled.GetName()), sk.Id);
            //                    await sk.User.Platform.SendMessageToUser(sk.User, new GameMessage(this.GetLocaleString("GuardBlockedRandomKiller", skilled.GetName())));
            //                    await AddAchievement(sk, AchievementsReworked.ReallyBadLuck);
            //                }

            //                skilled.WasSavedLastNight = true;
            //            }
            //            else
            //            {
            //                await this.KillPlayer(skilled, Enumerations.KillMethod.SerialKilled, killer: sk);

            //                if (RoleHelper.WolfRoles.Contains(skilled.PlayerRole) || skilled.PlayerRole == IRole.SnowWolf)
            //                    sk.SerialKilledWolvesCount++;

            //                await skilled.User.Platform.SendMessageToUser(skilled.User, new GameMessage(this.GetLocaleString("SerialKillerKilledYou")) { ImageUrl = GetRandomImage(SKKilled), ShowPreview = false });
            //            }

            //            break;
            //    }

            //    var gd = Players.FirstOrDefault(x => x.PlayerRole == IRole.GraveDigger && !x.IsDead && x.DugGravesLastNight > 0);

            //    if (gd != null)
            //    {
            //        //give sk a chance to spot and kill grave digger
            //        var spotChance = (20 + (30 - (30 * Math.Pow(0.5, gd.DugGravesLastNight - 1)))) / 2;

            //        if (Random.Shared.Next(100) < spotChance)
            //        {
            //            await this.KillPlayer(gd, Enumerations.KillMethod.Spotted, killer: sk, diedByVisitingKiller: true);
            //            await sk.User.Platform.SendMessageToUser(sk.User, new GameMessage(this.GetLocaleString("SerialKillerSpotted", gd.GetName())));
            //            await gd.User.Platform.SendMessageToUser(gd.User, new GameMessage(this.GetLocaleString("SerialKillerSpottedYou")) { ImageUrl = GetRandomImage(SKKilled), ShowPreview = false });
            //        }
            //    }
            //}
            //#endregion

            //if (Players == null)
            //    return;

            //#region Cult Hunter Night

            ////cult hunter
            //var hunter = Players.GetPlayerForRole(IRole.CultistHunter);

            //if (hunter != null && !hunter.Frozen)
            //{
            //    var hunted = Players.FirstOrDefault(x => x.PlatformId == hunter.Choice);
            //    // if ch died, everything will already be handled
            //    switch (await VisitPlayer(hunter, hunted))
            //    {
            //        case VisitResult.Success:
            //            if (hunted.PlayerRole == IRole.Cultist)
            //            {
            //                // Send(this.GetLocaleString("HunterFindCultist", hunted.GetName()), hunter.Id);
            //                await hunter.Platform.SendMessageToUser(hunter.User, new GameMessage(this.GetLocaleString("HunterFindCultist", hunted.GetName())));
            //                // Send(this.GetLocaleString("CHHuntedYou"), hunted.Id);
            //                await hunted.Platform.SendMessageToUser(hunted.User, new GameMessage(this.GetLocaleString("CHHuntedYou")));
            //                await this.KillPlayer(hunted, Enumerations.KillMethod.Hunt, killer: hunter);
            //                hunter.CHHuntedCultCount++;
            //            }
            //            else
            //            {
            //                goto fail;
            //            }
            //            break;
            //        case VisitResult.Fail:
            //        fail:
            //            // Send(this.GetLocaleString("HunterFailedToFind", hunted.GetName()), hunter.Id);
            //            await hunter.Platform.SendMessageToUser(hunter.User, new GameMessage(this.GetLocaleString("HunterFailedToFind", hunted.GetName())));
            //            break;
            //        case VisitResult.AlreadyDead:
            //            // Send(this.GetLocaleString("HunterVisitDead", hunted.GetName()), hunter.Id);
            //            await hunter.Platform.SendMessageToUser(hunter.User, new GameMessage(this.GetLocaleString("HunterVisitDead", hunted.GetName())));
            //            break;
            //    }
            //}

            //#endregion

            //#region Cult Night

            ////CULT
            //var voteCult = Players.Where(x => x.PlayerRole == IRole.Cultist & !x.IsDead & !x.Frozen);

            //if (voteCult.Any())
            //{
            //    var votechoice = voteCult.Where(x => x.Choice != 0 && x.Choice != -1);
            //    long choice = 0;

            //    if (votechoice.Any())
            //        choice = votechoice.GroupBy(x => x.Choice).OrderByDescending(x => x.Count()).First().Key;

            //    if (choice != 0 && choice != -1)
            //    {
            //        var target = Players.FirstOrDefault(x => x.PlatformId == choice);
            //        var newbie = voteCult.OrderByDescending(x => x.DayCult).First();

            //        switch (await VisitPlayer(newbie, target))
            //        {
            //            case VisitResult.Success:
            //                //check if they are the hunter
            //                switch (target.PlayerRole)
            //                {
            //                    case IRole.Hunter:
            //                        //first, check if they got converted....
            //                        if (Random.Shared.Next(100) < Settings.HunterConversionChance)
            //                        {
            //                            await ConvertToCult(target, voteCult);
            //                        }
            //                        else
            //                        {
            //                            if (Random.Shared.Next(100) < Settings.HunterKillCultChance)
            //                            {
            //                                target.HasShotHunterAttacker++;

            //                                if (target.HasShotHunterAttacker == 2)
            //                                    await AddAchievement(target, AchievementsReworked.HelpfulParanoia);

            //                                if (target.HasShotHunterAttackerThisNight)
            //                                    await AddAchievement(target, AchievementsReworked.STierHunter);

            //                                target.HasShotHunterAttackerThisNight = true;

            //                                await this.KillPlayer(newbie, Enumerations.KillMethod.HunterCult, killer: target, diedByVisitingKiller: true);

            //                                //notify everyone
            //                                foreach (var c in voteCult)
            //                                {
            //                                    // Send(this.GetLocaleString("CultConvertHunter", newbie.GetName(), target.GetName()), c.Id);
            //                                    await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultConvertHunter", newbie.GetName(), target.GetName())));
            //                                }
            //                            }
            //                            else
            //                            {
            //                                foreach (var c in voteCult)
            //                                {
            //                                    // Send(this.GetLocaleString("CultUnableToConvert", newbie.GetName(), target.GetName()), c.Id);
            //                                    await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultUnableToConvert", newbie.GetName(), target.GetName())));
            //                                }

            //                                // Send(this.GetLocaleString("CultAttempt"), target.Id);
            //                                await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("CultAttempt")));
            //                            }
            //                        }
            //                        break;
            //                    case IRole.CultistHunter:
            //                        //kill the newest cult member
            //                        await this.KillPlayer(newbie, Enumerations.KillMethod.Hunt, killer: target, diedByVisitingKiller: true);
            //                        await AddAchievement(newbie, AchievementsReworked.CultFodder);

            //                        //notify everyone
            //                        foreach (var c in voteCult)
            //                        {
            //                            // Send(this.GetLocaleString("CultConvertCultHunter", newbie.GetName(), target.GetName()), c.Id);
            //                            await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultConvertCultHunter", newbie.GetName(), target.GetName())));
            //                        }

            //                        // Send(this.GetLocaleString("CultHunterKilledCultVisit", newbie.GetName(), CountCultistsAlive()), target.Id);
            //                        await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("CultHunterKilledCultVisit", newbie.GetName(), CountCultistsAlive())));
            //                        break;
            //                    case IRole.Wolf:
            //                    case IRole.AlphaWolf:
            //                    case IRole.WolfCub:
            //                    case IRole.Lycan:
            //                        if (voteWolves.Any(x => (x.Choice != 0 && x.Choice != -1) || (x.Choice2 != 0 && x.Choice2 != -1))) //did wolves go eating?
            //                        {
            //                            foreach (var c in voteCult)
            //                            {
            //                                // Send(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName()), c.Id);
            //                                await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
            //                            }
            //                        }
            //                        else //stayed home!
            //                        {
            //                            //kill the newest cult member
            //                            await this.KillPlayer(newbie, Enumerations.KillMethod.VisitWolf, killer: target, diedByVisitingKiller: true, killedByRole: IRole.Wolf);

            //                            foreach (var c in voteCult)
            //                            {
            //                                // Send(this.GetLocaleString("CultConvertWolf", newbie.GetName(), target.GetName()), c.Id);
            //                                await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultConvertWolf", newbie.GetName(), target.GetName())));
            //                            }

            //                            // Send(this.GetLocaleString("CultAttempt"), target.Id); //only notify if they were home
            //                            await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("CultAttempt"))); //only notify if they were home
            //                        }
            //                        break;
            //                    case IRole.SnowWolf:
            //                        if (target.Choice != -1 && target.Choice != 0) // did snow wolf go freezing?
            //                        {
            //                            foreach (var c in voteCult)
            //                            {
            //                                // Send(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName()), c.Id);
            //                                await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
            //                            }
            //                        }
            //                        else // stayed home!
            //                        {
            //                            await this.KillPlayer(newbie, Enumerations.KillMethod.VisitWolf, killer: target, diedByVisitingKiller: true, killedByRole: IRole.Wolf);

            //                            foreach (var c in voteCult)
            //                            {
            //                                // Send(this.GetLocaleString("CultConvertWolf", newbie.GetName(), target.GetName()), c.Id);
            //                                await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultConvertWolf", newbie.GetName(), target.GetName())));
            //                            }

            //                            // Send(this.GetLocaleString("CultAttempt"), target.Id); //only notify if they were home
            //                            await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("CultAttempt"))); //only notify if they were home
            //                        }
            //                        break;
            //                    case IRole.GuardianAngel:
            //                        await ConvertToCult(target, voteCult, Settings.GuardianAngelConversionChance);
            //                        break;
            //                    case IRole.Harlot:
            //                        await ConvertToCult(target, voteCult, Settings.HarlotConversionChance);
            //                        break;
            //                    case IRole.Arsonist:
            //                        if (target.Choice == -1 || target.Frozen)
            //                            await ConvertToCult(target, voteCult, 0);
            //                        else
            //                        {
            //                            foreach (var c in voteCult)
            //                            {
            //                                // Send(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName()), c.Id);
            //                                await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
            //                            }
            //                        }
            //                        break;
            //                    case IRole.Seer:
            //                        await ConvertToCult(target, voteCult, Settings.SeerConversionChance);
            //                        break;
            //                    case IRole.Sorcerer:
            //                        await ConvertToCult(target, voteCult, Settings.SorcererConversionChance);
            //                        break;
            //                    case IRole.Blacksmith:
            //                        await ConvertToCult(target, voteCult, Settings.BlacksmithConversionChance);
            //                        break;
            //                    case IRole.Detective:
            //                        await ConvertToCult(target, voteCult, Settings.DetectiveConversionChance);
            //                        break;
            //                    case IRole.Cursed:
            //                        await ConvertToCult(target, voteCult, Settings.CursedConversionChance);
            //                        break;
            //                    case IRole.Doppelgänger:
            //                    case IRole.Thief:
            //                    case IRole.Spumpkin:
            //                        await ConvertToCult(target, voteCult, 0);
            //                        break;
            //                    case IRole.Oracle:
            //                        await ConvertToCult(target, voteCult, Settings.OracleConversionChance);
            //                        break;
            //                    case IRole.Sandman:
            //                        await ConvertToCult(target, voteCult, Settings.SandmanConversionChance);
            //                        break;
            //                    case IRole.WiseElder:
            //                        await ConvertToCult(target, voteCult, Settings.WiseElderConversionChance);
            //                        break;
            //                    case IRole.Pacifist:
            //                        await ConvertToCult(target, voteCult, Settings.PacifistConversionChance);
            //                        break;
            //                    case IRole.GraveDigger:
            //                        await ConvertToCult(target, voteCult, Settings.GraveDiggerConversionChance);
            //                        break;
            //                    case IRole.Augur:
            //                        await ConvertToCult(target, voteCult, Settings.AugurConversionChance);
            //                        break;
            //                    default:
            //                        await ConvertToCult(target, voteCult);
            //                        break;
            //                }
            //                break;
            //            case VisitResult.AlreadyDead:
            //                if (!target.Burning)
            //                {
            //                    foreach (var c in voteCult)
            //                    {
            //                        // Send(this.GetLocaleString("CultTargetDead", target.GetName()), c.Id);
            //                        await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultTargetDead", target.GetName())));
            //                    }
            //                }
            //                break;
            //            case VisitResult.VisitorDied:
            //                switch (target.PlayerRole)
            //                {
            //                    case IRole.SerialKiller:
            //                        // foreach (var c in voteCult) Send(this.GetLocaleString("CultConvertSerialKiller", newbie.GetName(), target.GetName()), c.Id);
            //                        foreach (var c in voteCult)
            //                        {
            //                            await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultConvertSerialKiller", newbie.GetName(), target.GetName())));
            //                        }
            //                        break;
            //                    case IRole.GraveDigger:
            //                        // foreach (var c in voteCult) Send(this.GetLocaleString("CultConvertGraveDigger", newbie.GetName(), target.GetName()), c.Id);
            //                        foreach (var c in voteCult)
            //                        {
            //                            await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultConvertGraveDigger", newbie.GetName(), target.GetName())));
            //                        }

            //                        break;
            //                }
            //                break;
            //            case VisitResult.Fail:
            //                foreach (var c in voteCult)
            //                {
            //                    // Send(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName()), c.Id);
            //                    await c.Platform.SendMessageToUser(c.User, new GameMessage(this.GetLocaleString("CultVisitEmpty", newbie.GetName(), target.GetName())));
            //                }

            //                break;
            //        }
            //    }
            //}
            //#endregion

            //#region Chemist Night
            //var chemist = Players.FirstOrDefault(x => x.PlayerRole == IRole.Chemist & !x.IsDead);
            //if (chemist != null && !chemist.Frozen)
            //{
            //    var target = Players.FirstOrDefault(x => x.PlatformId == chemist.Choice);
            //    switch (await VisitPlayer(chemist, target))
            //    {
            //        case VisitResult.Success:
            //            if (Random.Shared.Next(100) < Settings.ChemistSuccessChance) // chemist kills his target
            //            {
            //                chemist.HasUsedAbility = false;
            //                await this.KillPlayer(target, Enumerations.KillMethod.Chemistry, killer: chemist);
            //                // Send(this.GetLocaleString("ChemistVisitYouSuccess"), target.Id);
            //                await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ChemistVisitYouSuccess")));
            //                // Send(this.GetLocaleString("ChemistSuccess", target.GetName()), chemist.Id);
            //                await chemist.Platform.SendMessageToUser(chemist.User, new GameMessage(this.GetLocaleString("ChemistSuccess", target.GetName())));

            //                if (++chemist.ChemistVisitSurviveCount == 3)
            //                    await AddAchievement(chemist, AchievementsReworked.GoodChoiceForYou);
            //                if (target.WasSavedLastNight && ga != null)
            //                    await AddAchievement(ga, AchievementsReworked.AtLeastYouTried);
            //            }
            //            else // chemist commits suicide by accident... oops!
            //            {
            //                chemist.HasUsedAbility = false;
            //                await this.KillPlayer(chemist, Enumerations.KillMethod.Chemistry, killer: chemist);
            //                chemist.ChemistFailed = true;
            //                // Send(this.GetLocaleString("ChemistVisitYouFail", chemist.GetName()), target.Id);
            //                await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ChemistVisitYouFail", chemist.GetName())));
            //                // Send(this.GetLocaleString("ChemistFail", target.GetName()), chemist.Id);
            //                await chemist.Platform.SendMessageToUser(chemist.User, new GameMessage(this.GetLocaleString("ChemistFail", target.GetName())));
            //            }
            //            break;
            //        case VisitResult.AlreadyDead:
            //            // Send(this.GetLocaleString("ChemistTargetDead", target.GetName()), chemist.Id);
            //            await chemist.Platform.SendMessageToUser(chemist.User, new GameMessage(this.GetLocaleString("ChemistTargetDead", target.GetName())));
            //            break;
            //        case VisitResult.Fail:
            //            // Send(this.GetLocaleString("ChemistTargetEmpty", target.GetName()), chemist.Id);
            //            await chemist.Platform.SendMessageToUser(chemist.User, new GameMessage(this.GetLocaleString("ChemistTargetEmpty", target.GetName())));
            //            break;
            //        case VisitResult.VisitorDied:
            //            switch (target.PlayerRole)
            //            {
            //                case IRole.SerialKiller:
            //                    // Send(this.GetLocaleString("ChemistVisitYouSK", chemist.GetName()), target.Id);
            //                    await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ChemistVisitYouSK", chemist.GetName())));
            //                    // Send(this.GetLocaleString("ChemistSK", target.GetName()), chemist.Id);
            //                    await chemist.Platform.SendMessageToUser(chemist.User, new GameMessage(this.GetLocaleString("ChemistSK", target.GetName())));
            //                    break;
            //                case IRole.GraveDigger:
            //                    // Send(this.GetLocaleString("ChemistFellDigger", chemist.GetName()), target.Id);
            //                    await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("ChemistFellDigger", chemist.GetName())));
            //                    // Send(this.GetLocaleString("ChemistFell", target.GetName()), chemist.Id);
            //                    await chemist.Platform.SendMessageToUser(chemist.User, new GameMessage(this.GetLocaleString("ChemistFell", target.GetName())));
            //                    break;
            //            }
            //            break;
            //    }
            //}
            //#endregion

            //#region Barkeep Night
            //var barkeep = this.Players.FirstOrDefault(x => x.PlayerRole == IRole.Barkeep && (!x.IsDead || x.Burning)); // if the bar is on flames, people do visit it (and die)

            //if (barkeep != null && !barkeep.Frozen)
            //{
            //    var goToBarChance = 1000.0 / (Players.Count + 5); // in percent, i.e. 50 means the chance is 1 in 2. This is true at 15 players.
            //    var barGoers = this.Players.Where(x => !x.IsDead && x.PlayerRole == IRole.Villager && Random.Shared.Next(100) < goToBarChance).ToList();

            //    if (barGoers.Count == 0)
            //    {
            //        // Send(this.GetLocaleString("BarOpenEmpty"), barkeep.Id);
            //        await barkeep.Platform.SendMessageToUser(barkeep.User, new GameMessage(this.GetLocaleString("BarOpenEmpty")));

            //        barkeep.ConsecutiveNoBarVisitors++;

            //        if (this.Players.Count >= 10 && barkeep.ConsecutiveNoBarVisitors >= 3)
            //            await AddAchievement(barkeep, AchievementsReworked.GoingOutOfBusiness);
            //    }
            //    else
            //    {
            //        barkeep.ConsecutiveNoBarVisitors = 0;

            //        if (barGoers.Count >= 3)
            //            await AddAchievement(barkeep, AchievementsReworked.LiquidBusiness);

            //        List<string> newDrunks = new List<string>();

            //        foreach (var barGoer in barGoers)
            //        {
            //            switch (await VisitPlayer(barGoer, barkeep))
            //            {
            //                // should always be success, unless the arsonist set the bar on fire that night, in which case the visitors die.
            //                case VisitResult.Success:
            //                    barGoer.BarVisits++;

            //                    if (barGoer.BarVisits >= Settings.BarVisitsTillDrunk)
            //                    {
            //                        await this.Transform(barGoer, IRole.Drunk, TransformationMethod.VisitBarTooOften);
            //                        // Send(this.GetLocaleString("VillagerVisitBarTurns", barkeep.GetName()), barGoer.Id);
            //                        await barGoer.Platform.SendMessageToUser(barGoer.User, new GameMessage(this.GetLocaleString("VillagerVisitBarTurns", barkeep.GetName())));
            //                        newDrunks.Add(barGoer.GetName());
            //                    }
            //                    else
            //                        // Send(this.GetLocaleString("VillagerVisitBar", barGoer.BarVisits), barGoer.Id);
            //                        await barGoer.Platform.SendMessageToUser(barGoer.User, new GameMessage(this.GetLocaleString("VillagerVisitBar", barGoer.BarVisits)));
            //                    break;

            //                case VisitResult.VisitorDied:
            //                    if (barGoer.DiedByVisitingVictim && barGoer.KilledByRole == IRole.Arsonist)
            //                    {
            //                        await AddAchievement(barGoer, AchievementsReworked.GoingDownWithMyBeer);

            //                        await barGoer.Platform.SendMessageToUser(barGoer.User, new GameMessage(this.GetLocaleString("VillagerVisitBurningBar")) { ImageUrl = GetRandomImage(BurnToDeath), ShowPreview = false });
            //                        //SendGif(this.GetLocaleString("VillagerVisitBurningBar"), GetRandomImage(BurnToDeath), barGoer.Id);
            //                    }
            //                    break;
            //            }
            //        }

            //        string barkeepMsg = this.GetLocaleString("BarOpenFull", barGoers.Count);

            //        if (newDrunks.Any())
            //            barkeepMsg += "\n" + this.GetLocaleString("BarNewDrunks", string.Join(", ", newDrunks));

            //        if (!barkeep.IsDead) // if barkeep died tonight, don't bother telling them what happened in their bar.
            //            // Send(barkeepMsg, barkeep.Id);
            //            await barkeep.Platform.SendMessageToUser(barkeep.User, new GameMessage(barkeepMsg));
            //    }
            //}

            //#endregion

            //#region Harlot Night

            ////let the harlot know
            //var harlot = Players.FirstOrDefault(x => x.PlayerRole == IRole.Harlot & !x.IsDead);

            //if (harlot != null && !harlot.Frozen)
            //{
            //    var target = Players.FirstOrDefault(x => x.PlatformId == harlot.Choice);

            //    if (target != null)
            //    {
            //        if (harlot.LoverId == target.PlatformId)
            //            await AddAchievement(harlot, AchievementsReworked.Affectionate);

            //        if (harlot.PlayersVisited.Contains(target.User.PlatformId))
            //            harlot.HasRepeatedVisit = true;

            //        harlot.PlayersVisited.Add(target.User.PlatformId);
            //    }
            //    else
            //    {
            //        harlot.HasStayedHome = true;
            //    }

            //    switch (await VisitPlayer(harlot, target))
            //    {
            //        case VisitResult.Success:
            //            await harlot.Platform.SendMessageToUser(harlot.User, new GameMessage(
            //                (target.PlayerRole == IRole.Cultist && Random.Shared.Next(100) < Settings.HarlotDiscoverCultChance) ?
            //                    this.GetLocaleString("HarlotDiscoverCult", target.GetName()) :
            //                    this.GetLocaleString("HarlotVisitNonWolf", target.GetName())
            //                    ));
            //            //Send(
            //            //    (target.PlayerRole == IRole.Cultist && Random.Shared.Next(100) < Settings.HarlotDiscoverCultChance) ?
            //            //        this.GetLocaleString("HarlotDiscoverCult", target.GetName()) :
            //            //        this.GetLocaleString("HarlotVisitNonWolf", target.GetName()),
            //            //    harlot.Id);

            //            if (!target.IsDead)
            //            {
            //                // Send(this.GetLocaleString("HarlotVisitYou"), target.Id);
            //                await target.Platform.SendMessageToUser(target.User, new GameMessage(this.GetLocaleString("HarlotVisitYou")));

            //                if (chemist != null && chemist.Choice == target.PlatformId && chemist.ChemistFailed)
            //                    await AddAchievement(target, AchievementsReworked.LuckyNight);
            //            }
            //            break;
            //        case VisitResult.VisitorDied:
            //            if (!target.Burning)
            //            {
            //                switch (target.PlayerRole)
            //                {
            //                    case IRole.Wolf:
            //                    case IRole.AlphaWolf:
            //                    case IRole.WolfCub:
            //                    case IRole.Lycan:
            //                    case IRole.SnowWolf:
            //                        await harlot.Platform.SendMessageToUser(harlot.User, new GameMessage(this.GetLocaleString("HarlotFuckWolf", target.GetName())));
            //                        break;
            //                    case IRole.SerialKiller:
            //                        await harlot.Platform.SendMessageToUser(harlot.User, new GameMessage(this.GetLocaleString("HarlotFuckKiller", target.GetName())));
            //                        break;
            //                    case IRole.GraveDigger:
            //                        await harlot.Platform.SendMessageToUser(harlot.User, new GameMessage(this.GetLocaleString("HarlotFell", target.GetName())));
            //                        break;
            //                }
            //            }

            //            break;
            //        case VisitResult.AlreadyDead:
            //            if (target.DiedLastNight && (RoleHelper.WolfRoles.Contains(target.KilledByRole) || target.KilledByRole == IRole.SerialKiller) && !target.DiedByVisitingKiller && !target.DiedByVisitingVictim)
            //            {
            //                await this.KillPlayer(harlot, Enumerations.KillMethod.VisitVictim, killer: target, diedByVisitingVictim: true, killedByRole: target.KilledByRole);
            //                harlot.RoleModel = target.PlatformId; //store who they visited
            //            }
            //            else
            //            {
            //                // Send(this.GetLocaleString("HarlotVisitNotHome", target.GetName()), harlot.Id);
            //                await harlot.Platform.SendMessageToUser(harlot.User, new GameMessage(this.GetLocaleString("HarlotVisitNotHome", target.GetName())));
            //            }
            //            break;
            //        case VisitResult.Fail:
            //            switch (target.PlayerRole)
            //            {
            //                case IRole.GraveDigger:
            //                    // Send(this.GetLocaleString("HarlotVisitDigger", target.GetName()), harlot.Id);
            //                    await harlot.Platform.SendMessageToUser(harlot.User, new GameMessage(this.GetLocaleString("HarlotVisitDigger", target.GetName())));
            //                    break;
            //                default:
            //                    // Send(this.GetLocaleString("HarlotVisitNotHome", target.GetName()), harlot.Id);
            //                    await harlot.Platform.SendMessageToUser(harlot.User, new GameMessage(this.GetLocaleString("HarlotVisitNotHome", target.GetName())));
            //                    break;
            //            }
            //            break;
            //    }
            //}

            //#endregion

            //#region Seer / Sorcerer / Fool / Oracle

            ////let the seer know
            //var seers = this.Players.Where(x => x.PlayerRole == IRole.Seer && !x.IsDead && !x.Frozen).ToList();

            //if (seers.Any())
            //{
            //    foreach (var seer in seers)
            //    {
            //        var target = this.Players.FirstOrDefault(x => x.PlatformId == seer.Choice);

            //        if (target != null)
            //        {
            //            var role = target.PlayerRole;

            //            switch (role)
            //            {
            //                case IRole.Beholder:
            //                    await AddAchievement(seer, AchievementsReworked.ShouldHaveKnown);
            //                    break;
            //                case IRole.Traitor:
            //                    role = Random.Shared.Next(100) < 50 ? IRole.Wolf : IRole.Villager;
            //                    break;
            //                case IRole.WolfCub: //seer doesn't see wolf type
            //                case IRole.AlphaWolf:
            //                    role = IRole.Wolf;
            //                    break;
            //                case IRole.WolfMan: //poor wolf man, is just a villager!
            //                    role = IRole.Wolf;
            //                    target.Trustworthy = true;
            //                    break;
            //                case IRole.Lycan: //sneaky wuff
            //                    role = IRole.Villager;
            //                    break;
            //            }

            //            // Send(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(role)), seer.Id);
            //            await seer.Platform.SendMessageToUser(seer.User, new GameMessage(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(role))));
            //        }
            //    }
            //}

            //var sorcerer = this.Players.FirstOrDefault(x => x.PlayerRole == IRole.Sorcerer && !x.IsDead);

            //if (sorcerer != null && !sorcerer.Frozen)
            //{
            //    var target = this.Players.FirstOrDefault(x => x.PlatformId == sorcerer.Choice);

            //    if (target != null)
            //    {
            //        var role = target.PlayerRole;

            //        switch (role)
            //        {
            //            case IRole.AlphaWolf:
            //            case IRole.Wolf:
            //            case IRole.WolfCub:
            //                // Send(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(IRole.Wolf)), sorcerer.Id);
            //                await sorcerer.User.Platform.SendMessageToUser(sorcerer.User, new GameMessage(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(IRole.Wolf))));
            //                break;
            //            case IRole.Seer:
            //                // Send(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(IRole.Seer)), sorcerer.Id);
            //                await sorcerer.User.Platform.SendMessageToUser(sorcerer.User, new GameMessage(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(IRole.Seer))));
            //                break;
            //            case IRole.SnowWolf:
            //                // Send(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(IRole.SnowWolf)), sorcerer.Id);
            //                await sorcerer.User.Platform.SendMessageToUser(sorcerer.User, new GameMessage(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(IRole.SnowWolf))));
            //                break;
            //            default:
            //                // Send(this.GetLocaleString("SorcererOther", target.GetName()), sorcerer.Id);
            //                await sorcerer.User.Platform.SendMessageToUser(sorcerer.User, new GameMessage(this.GetLocaleString("SorcererOther", target.GetName())));
            //                break;
            //        }
            //    }

            //}

            //var fool = this.Players.FirstOrDefault(x => x.PlayerRole == IRole.Fool && !x.IsDead);

            //if (fool != null && !fool.Frozen)
            //{
            //    var target = this.Players.FirstOrDefault(x => x.PlatformId == fool.Choice);

            //    if (target != null)
            //    {
            //        var possibleRoles = this.Players.Where(x => !x.IsDead && x.PlatformId != fool.PlatformId && x.PlayerRole != IRole.Seer).Select(x => x.PlayerRole).ToList();

            //        possibleRoles.ShuffleList();
            //        possibleRoles.ShuffleList();

            //        if (possibleRoles.Any())
            //        {
            //            //don't see wolf type!
            //            if (RoleHelper.WolfRoles.Contains(possibleRoles[0]))
            //                possibleRoles[0] = IRole.Wolf;

            //            //check if it's accurate
            //            try
            //            {
            //                if (possibleRoles[0] == target.PlayerRole || (possibleRoles[0] == IRole.Wolf && RoleHelper.WolfRoles.Contains(target.PlayerRole)))
            //                    fool.FoolCorrectSeeCount++;
            //                if (possibleRoles[0] == IRole.Beholder && target.PlayerRole == IRole.Beholder)
            //                    fool.FoolCorrectlySeenBH = true;
            //                if (new[] { IRole.WolfMan, IRole.Traitor }.Contains(possibleRoles[0]))
            //                    fool.HasSeenImpossible = true;
            //            }
            //            catch
            //            {
            //                // ignored
            //            }

            //            // Send(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(possibleRoles[0])), fool.Id);
            //            await fool.User.Platform.SendMessageToUser(fool.User, new GameMessage(this.GetLocaleString("SeerSees", target.GetName(), GetDescription(possibleRoles[0]))));
            //        }
            //    }
            //}

            //var oracle = this.Players.FirstOrDefault(x => x.PlayerRole == IRole.Oracle && !x.IsDead);

            //if (oracle != null && !oracle.Frozen)
            //{
            //    var target = this.Players.FirstOrDefault(x => x.PlatformId == oracle.Choice);

            //    if (target != null)
            //    {
            //        var possibleRoles = this.Players.Where(x => !x.IsDead && x.PlatformId != oracle.PlatformId && x.PlayerRole != target.PlayerRole).Select(x => x.PlayerRole).ToList();

            //        possibleRoles.ShuffleList();
            //        possibleRoles.ShuffleList();

            //        if (possibleRoles.Any())
            //        {
            //            // Send(this.GetLocaleString("NegSeerSees", target.GetName(), GetDescription(possibleRoles[0])), oracle.Id);
            //            await oracle.User.Platform.SendMessageToUser(oracle.User, new GameMessage(this.GetLocaleString("NegSeerSees", target.GetName(), GetDescription(possibleRoles[0]))));
            //        }
            //        else
            //        {
            //            await AddAchievement(oracle, AchievementsReworked.NowImBlind);
            //        }
            //    }
            //}


            //#endregion

            //#region Augur
            //var augur = this.Players.FirstOrDefault(x => !x.IsDead && x.PlayerRole == IRole.Augur);

            //if (augur != null && !augur.Frozen)
            //{
            //    bool isNotInGame(IRole x) => !augur.SawRoles.Contains(x) && !Players.Any(y => (!y.IsDead || y.DiedLastNight) && y.PlayerRole == x);

            //    PossibleRoles.ShuffleList();

            //    if (PossibleRoles.Any(isNotInGame))
            //    {
            //        var roleToSee = PossibleRoles.FirstOrDefault(isNotInGame);
            //        if (roleToSee == IRole.Seer && Players.Any(x => !x.IsDead && x.PlayerRole == IRole.ApprenticeSeer) && !Players.Any(x => x.PlayerRole == IRole.Seer && !x.IsDead)) roleToSee = IRole.ApprenticeSeer;  //replace Seer by AppSeer if they are about to transform
            //        // Send(this.GetLocaleString("AugurSees", GetDescription(roleToSee)), augur.Id);
            //        await augur.Platform.SendMessageToUser(augur.User, new GameMessage(this.GetLocaleString("AugurSees", GetDescription(roleToSee))));
            //        augur.SawRoles.Add(roleToSee);
            //    }
            //    else
            //    {
            //        // Send(this.GetLocaleString("AugurSeesNothing"), augur.Id);
            //        await augur.Platform.SendMessageToUser(augur.User, new GameMessage(this.GetLocaleString("AugurSeesNothing")));
            //    }
            //}
            //#endregion

            //#region GA Night. Only notifies the GA about the impact of his actions, and cleans kerosene. Everything else is handled in the attacker's regions.

            //if (ga != null && !ga.Frozen && (!ga.IsDead || ga.DiedLastNight)) // if the GA died in the current night, their save still happens, so tell them!
            //{
            //    var save = this.Players.FirstOrDefault(x => x.PlatformId == ga.Choice);

            //    switch (await VisitPlayer(ga, save))
            //    {
            //        case VisitResult.AlreadyDead: // The person might have been saved by GA (from wolves/sk/etc.) but then still have died to chemist (or others?)
            //        case VisitResult.Success:
            //            if (RoleHelper.WolfRoles.Contains(save.PlayerRole) && !save.WasSavedLastNight)
            //                ga.GAGuardWolfCount++;

            //            bool cleanedDoused = false;

            //            if (save.WasSavedLastNight)
            //            {
            //                if (save.Doused && arsonist?.Choice == -2) // they were saved from burning
            //                {
            //                    // Send(this.GetLocaleString("GuardSavedFromFire", save.GetName()), ga.Id);
            //                    await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("GuardSavedFromFire", save.GetName())));
            //                    // Send(this.GetLocaleString("GuardSavedYouFromFire"), save.Id);
            //                    await save.Platform.SendMessageToUser(save.User, new GameMessage(this.GetLocaleString("GuardSavedYouFromFire")));
            //                    save.Doused = false;
            //                }
            //                else
            //                {
            //                    // Send(this.GetLocaleString("GuardSaved", save.GetName()), ga.Id);
            //                    await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("GuardSaved", save.GetName())));
            //                    // Send(this.GetLocaleString("GuardSavedYou"), save.Id);
            //                    await save.Platform.SendMessageToUser(save.User, new GameMessage(this.GetLocaleString("GuardSavedYou")));
            //                }
            //            }
            //            else if (save.Doused)
            //            {
            //                // Send(this.GetLocaleString("CleanDoused", save.GetName()), ga.Id);
            //                await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("CleanDoused", save.GetName())));
            //                save.Doused = false;
            //                cleanedDoused = true;
            //                ga.HasCleanedDoused++;

            //                if (ga.HasCleanedDoused == 3)
            //                {
            //                    await AddAchievement(ga, AchievementsReworked.Firefighter);
            //                }
            //            }
            //            if (!save.WasSavedLastNight && !save.DiedLastNight && !cleanedDoused) //only send if save wasn't attacked
            //                // Send(this.GetLocaleString("GuardNoAttack", save.GetName()), ga.Id);
            //                await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("GuardNoAttack", save.GetName())));
            //            break;
            //        case VisitResult.Fail:
            //            // Send(this.GetLocaleString("GuardEmptyHouse", save.GetName()), ga.Id);
            //            await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("GuardEmptyHouse", save.GetName())));
            //            break;
            //        case VisitResult.VisitorDied:
            //            switch (save.PlayerRole)
            //            {
            //                case IRole.AlphaWolf:
            //                case IRole.WolfCub:
            //                case IRole.Wolf:
            //                case IRole.Lycan:
            //                case IRole.SnowWolf:
            //                    // Send(this.GetLocaleString("GuardWolf"), ga.Id);
            //                    await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("GuardWolf")));
            //                    break;
            //                case IRole.SerialKiller:
            //                    // Send(this.GetLocaleString("GuardKiller"), ga.Id);
            //                    await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("GuardKiller")));
            //                    break;
            //                case IRole.GraveDigger:
            //                    // Send(this.GetLocaleString("GAFell", save.GetName()), ga.Id);
            //                    await ga.Platform.SendMessageToUser(ga.User, new GameMessage(this.GetLocaleString("GAFell", save.GetName())));
            //                    break;
            //            }
            //            break;
            //    }
            //}

            //#endregion

            //await CheckRoleChanges();

            //// we determine the OLD chef here, so even if thief steals, the previous chef takes priority
            //// i.e. technically, by role order: Thief is last.
            //var chef = Players.FirstOrDefault(x => x.PlayerRole == IRole.Chef & !x.IsDead);
            //var chefTarget = Players.FirstOrDefault(x => x.IsActionTracked && (!x.IsDead || x.DiedLastNight));
            //// Special cases: a grave digger digging graves, an arsonist sparking, and a wolf in a pack trying to eat someone
            //// do not *visit* anyone, but still leave their house!
            //bool chefTargetLeft = chefTarget != null &&
            //                      ((chefTarget.PlayerRole == IRole.GraveDigger && chefTarget.DugGravesLastNight > 0) ||
            //                       (chefTarget.PlayerRole == IRole.Arsonist && chefTarget.Choice == -2) ||
            //                       (voteWolves.Contains(chefTarget) && wolfChoices.Any(x => x != 0 && x != 1)));

            //#region Thief Night
            //var thief = Players.FirstOrDefault(x => x.PlayerRole == IRole.Thief && !x.IsDead);

            //if (thief != null)
            //{
            //    if (!ThiefFull) // Not full thief, steal no matter if frozen or not
            //    {
            //        if (GameDay == 1)
            //        {
            //            var target = Players.FirstOrDefault(x => x.PlatformId == thief.Choice);
            //            int tries = 0;

            //            while (target == null && tries < 10)
            //            {
            //                tries++;
            //                try
            //                {
            //                    var choiceid = await ChooseRandomPlayerId(thief, false);
            //                    target = Players.FirstOrDefault(x => x.PlatformId == choiceid);
            //                }
            //                catch (Exception e)
            //                {
            //                    await LogAllExceptions(e);
            //                }
            //            }
            //            // if (tries > 0) Send(this.GetLocaleString("ThiefStealChosen", target.GetName()), thief.Id);
            //            if (tries > 0)
            //                await thief.Platform.SendMessageToUser(thief.User, new GameMessage(this.GetLocaleString("ThiefStealChosen", target.GetName())));

            //            switch (await VisitPlayer(thief, target))
            //            {
            //                case VisitResult.Success:
            //                    await StealRole(thief, target);
            //                    break;
            //                case VisitResult.VisitorDied:
            //                    // don't steal from SKs :P
            //                    break;
            //            }
            //        }
            //    }
            //    else if (!thief.Frozen)
            //    {
            //        var target = Players.FirstOrDefault(x => x.PlatformId == thief.Choice);

            //        switch (await VisitPlayer(thief, target))
            //        {
            //            case VisitResult.Success:
            //                if (Random.Shared.Next(100) < Settings.ThiefStealChance && !RoleHelper.WolfRoles.Contains(target.PlayerRole) && target.PlayerRole != IRole.Cultist && target.PlayerRole != IRole.SnowWolf)
            //                    await StealRole(thief, target);
            //                else goto fail;
            //                break;
            //            case VisitResult.VisitorDied:
            //                // if (!target.Burning && target.PlayerRole == IRole.GraveDigger) Send(this.GetLocaleString("ThiefFell", target.GetName()), thief.Id);
            //                if (!target.Burning && target.PlayerRole == IRole.GraveDigger)
            //                    await thief.Platform.SendMessageToUser(thief.User, new GameMessage(this.GetLocaleString("ThiefFell", target.GetName())));
            //                // else if (target.PlayerRole == IRole.SerialKiller) Send(this.GetLocaleString("StealKiller"), thief.Id);
            //                else if (target.PlayerRole == IRole.SerialKiller)
            //                    await thief.Platform.SendMessageToUser(thief.User, new GameMessage(this.GetLocaleString("StealKiller")));

            //                break;
            //            case VisitResult.Fail:
            //            fail:
            //                // Send(this.GetLocaleString("ThiefStealFailed", target.GetName()), thief.Id);
            //                await thief.Platform.SendMessageToUser(thief.User, new GameMessage(this.GetLocaleString("ThiefStealFailed", target.GetName())));
            //                break;
            //            case VisitResult.AlreadyDead:
            //                // Send(this.GetLocaleString("ThiefStealDead", target.GetName()), thief.Id);
            //                await thief.Platform.SendMessageToUser(thief.User, new GameMessage(this.GetLocaleString("ThiefStealDead", target.GetName())));
            //                break;
            //        }
            //    }
            //}
            //#endregion

            //#region Chef Night (By role order: Thief is last! If stolen, old chef still takes priority!)
            //if (chef != null && !chef.Frozen)
            //{
            //    if (chefTarget != null) // send action tracking result to chef regardless of whether the target is already dead by now or not.
            //    {
            //        bool leftHouse = chefTargetLeft || chefTarget.VisitingSameNightCount > 0;
            //        int visitors = chefTarget.BeingVisitedSameNightCount;

            //        string actionTracked;
            //        if (leftHouse)
            //        {
            //            if (visitors > 1)
            //                actionTracked = this.GetLocaleString("ActionTrackNotHomeVisitedByMul", chefTarget.GetName(), visitors);
            //            else if (visitors == 1)
            //                actionTracked = this.GetLocaleString("ActionTrackNotHomeVisitedByOne", chefTarget.GetName());
            //            else
            //                actionTracked = this.GetLocaleString("ActionTrackNotHomeNotVisited", chefTarget.GetName());
            //        }
            //        else
            //        {
            //            if (visitors > 1)
            //                actionTracked = this.GetLocaleString("ActionTrackHomeVisitedByMul", chefTarget.GetName(), visitors);
            //            else if (visitors == 1)
            //                actionTracked = this.GetLocaleString("ActionTrackHomeVisitedByOne", chefTarget.GetName());
            //            else
            //            {
            //                actionTracked = this.GetLocaleString("ActionTrackHomeNotVisited", chefTarget.GetName());

            //                chef.FoodWastedOnPlayers.Add(chefTarget.PlatformId);
            //                if (chef.FoodWastedOnPlayers.Count >= 3)
            //                    await AddAchievement(chef, AchievementsReworked.FoodWaste);
            //            }
            //        }

            //        // Send(actionTracked, chef.Id);
            //        await chef.Platform.SendMessageToUser(chef.User, new GameMessage(actionTracked));

            //        if (visitors >= 3)
            //            await AddAchievement(chef, AchievementsReworked.TrafficControl);

            //        if (chefTarget.DiedLastNight)
            //            await AddAchievement(chef, AchievementsReworked.DefinitelyDead);
            //    }

            //}
            //#endregion
            #endregion

            #region Night Death Notifications to Group
            var hunterFinalShot = new Dictionary<IPlayer, Enumerations.KillMethod>();
            var secret = !DbGroup.HasFlag(GroupConfig.ShowRolesDeath);

            if (Players.Any(x => x.DiedLastNight))
            {
                if (!secret && Players.Any(x => x.DiedLastNight && !x.DiedByVisitingVictim && x.KilledByRole == IRole.Arsonist))
                {
                    var burnDeaths = Players.Where(x => x.DiedLastNight && !x.DiedByVisitingVictim && x.KilledByRole == IRole.Arsonist);
                    SendWithQueue(this.GetLocaleString("Burning", string.Join("\n", burnDeaths.Select(x => $"{x.GetName()} {this.GetLocaleString("Was")} {GetDescription(x.PlayerRole)}"))));

                    foreach (var p in burnDeaths.Where(x => x.InLove && !burnDeaths.Any(y => y.PlatformId == x.LoverId) && Players.Any(y => !string.IsNullOrEmpty(y.LoverMsg) && y.PlatformId == x.LoverId)))
                    {
                        var lover = Players.First(x => x.PlatformId == p.LoverId);
                        SendWithQueue(lover.LoverMsg);

                        if (lover.PlayerRole == IRole.Hunter)
                            hunterFinalShot.Add(lover, Enumerations.KillMethod.LoverDied);
                    }

                    foreach (var p in burnDeaths.Where(x => x.FinalShotDelay.HasValue))
                    {
                        hunterFinalShot.Add(p, p.FinalShotDelay.Value);
                    }
                }

                //notify of arsonist victims separately, if mode is not secret
                foreach (var p in Players.Where(x => x.DiedLastNight && (secret || !(!x.DiedByVisitingVictim && x.KilledByRole == IRole.Arsonist))))
                {
                    var msg = "";
                    var msg2 = "";
                    if (secret)
                    {
                        SendWithQueue(this.GetLocaleString("GenericDeathNoReveal", p.GetName()));
                    }
                    else
                    {
                        //Killed by wolf
                        if (p.KilledByRole == IRole.Wolf && !p.DiedByVisitingKiller && !p.DiedByVisitingVictim)
                        {
                            switch (p.PlayerRole)
                            {
                                case IRole.ApprenticeSeer:
                                case IRole.Detective:
                                case IRole.Drunk:
                                case IRole.Fool:
                                case IRole.Gunner:
                                case IRole.Harlot:
                                case IRole.Mason:
                                case IRole.Seer:
                                case IRole.Sorcerer:
                                case IRole.WildChild:
                                    msg = this.GetLocaleString(p.PlayerRole.ToString() + "Eaten", p.GetName());
                                    break;
                                case IRole.GuardianAngel:
                                    msg = this.GetLocaleString("GuardianEaten", p.GetName());
                                    break;
                                default:
                                    msg = this.GetLocaleString("DefaultEaten", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");
                                    break;
                            }
                        }
                        //killed by SK
                        else if (p.KilledByRole == IRole.SerialKiller && !p.DiedByVisitingKiller && !p.DiedByVisitingVictim)
                        {
                            switch (p.PlayerRole)
                            {
                                case IRole.Blacksmith:
                                case IRole.Cultist:
                                case IRole.Cupid:
                                case IRole.Drunk:
                                case IRole.GuardianAngel:
                                case IRole.Gunner:
                                case IRole.Mayor:
                                case IRole.Prince:
                                case IRole.Seer:
                                    msg = this.GetLocaleString(p.PlayerRole.ToString() + "Killed", p.GetName());
                                    break;
                                default:
                                    msg = this.GetLocaleString("DefaultKilled", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");
                                    break;
                            }
                        }
                        else if (p.KilledByRole == IRole.Chemist) //killed by chemist
                        {
                            if (p.ChemistFailed) // player is chemist and accidentally suicided
                            {
                                msg = this.GetLocaleString("ChemistFailPublic", p.GetName());
                            }
                            else // player was successfully killed by chemist
                            {
                                msg = this.GetLocaleString("ChemistSuccessPublic", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");

                                if (p.PlayerRole == IRole.WiseElder)
                                {
                                    var chemist = Players.FirstOrDefault(o => !o.IsDead && o.PlayerRole == IRole.Chemist);

                                    if (chemist != null)
                                    {
                                        chemist.PlayerRole = IRole.Villager;
                                        chemist.ChangedRolesCount++;
                                        msg2 = this.GetLocaleString("ChemistKillWiseElder");
                                    }
                                }
                            }
                        }
                        //killed by visiting grave digger
                        else if (p.KilledByRole == IRole.GraveDigger)
                        {
                            switch (p.PlayerRole)
                            {
                                case IRole.Wolf:
                                case IRole.AlphaWolf:
                                case IRole.Lycan:
                                case IRole.WolfCub:
                                    msg = this.GetLocaleString("WolfFellPublic", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");
                                    break;
                                case IRole.Harlot:
                                case IRole.Cultist:
                                case IRole.Thief:
                                    msg = this.GetLocaleString(p.PlayerRole.ToString() + "FellPublic", p.GetName());
                                    break;
                                default:
                                    msg = this.GetLocaleString("DefaultFellPublic", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");
                                    break;
                            }
                        }
                        //killed by arsonist
                        else if (p.KilledByRole == IRole.Arsonist && p.DiedByVisitingVictim)
                        {
                            switch (p.PlayerRole)
                            {
                                case IRole.AlphaWolf:
                                case IRole.Lycan:
                                case IRole.WolfCub:
                                case IRole.Wolf:
                                    msg = this.GetLocaleString("WolfVisitBurn", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");
                                    break;
                                case IRole.Villager:
                                    // only way a villager can "visit" someone is by going to the bar.
                                    msg = this.GetLocaleString("BarVisitorBurn", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");
                                    break;
                                default:
                                    msg = this.GetLocaleString("DefaultVisitBurn", p.GetName(), $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");
                                    break;
                            }
                        }
                        //died by visiting
                        else
                        {
                            switch (p.PlayerRole)
                            {
                                case IRole.WolfCub:
                                case IRole.AlphaWolf:
                                case IRole.Lycan:
                                case IRole.Wolf: //sk and hunter can kill
                                    if (p.KilledByRole == IRole.SerialKiller)
                                        msg = this.GetLocaleString("SerialKillerKilledWolf", p.GetName());
                                    else //died from hunter
                                        msg = this.GetLocaleString(Players.Any(o => !o.IsDead && RoleHelper.WolfRoles.Contains(o.PlayerRole))
                                            ? "HunterShotWolfMulti" 
                                            : "HunterShotWolf", p.GetName()) + " " + this.GetLocaleString("PlayerRoleWas", p.GetName(), GetDescription(p.PlayerRole));
                                    break;
                                case IRole.CultistHunter: //killed by sk
                                    msg = this.GetLocaleString("SerialKillerKilledCH", p.GetName());
                                    break;
                                case IRole.Cultist:
                                    switch (p.KilledByRole)
                                    {
                                        case IRole.CultistHunter:
                                            msg = this.GetLocaleString("HunterKilledCultist", p.GetName());
                                            break;
                                        case IRole.Hunter:
                                            msg = this.GetLocaleString("HunterKilledVisiter", p.GetName(), $"{GetDescription(p.PlayerRole)} {this.GetLocaleString("IsDead")}");
                                            break;
                                        case IRole.Wolf:
                                            msg = this.GetLocaleString("CultConvertWolfPublic", p.GetName());
                                            break;
                                        case IRole.SerialKiller:
                                            msg = this.GetLocaleString("CultConvertKillerPublic", p.GetName());
                                            break;
                                    }
                                    break;
                                case IRole.Harlot:
                                    switch (p.KilledByRole)
                                    {
                                        case IRole.Wolf:
                                            if (p.DiedByVisitingKiller)
                                                msg = this.GetLocaleString("HarlotFuckedWolfPublic", p.GetName());
                                            else if (p.DiedByVisitingVictim)
                                                msg = this.GetLocaleString("HarlotFuckedVictimPublic", p.GetName(), Players.FirstOrDefault(x => x.PlatformId == p.RoleModel).GetName());
                                            break;
                                        case IRole.SerialKiller:
                                            if (p.DiedByVisitingKiller)
                                                msg = this.GetLocaleString("HarlotFuckKillerPublic", p.GetName());
                                            else if (p.DiedByVisitingVictim)
                                                msg = this.GetLocaleString("HarlotFuckedKilledPublic", p.GetName(), Players.FirstOrDefault(x => x.PlatformId == p.RoleModel).GetName());
                                            break;
                                    }
                                    break;
                                case IRole.GuardianAngel:
                                    if (p.KilledByRole == IRole.Wolf)
                                        msg = this.GetLocaleString("GAGuardedWolf", p.GetName());
                                    else if (p.KilledByRole == IRole.SerialKiller)
                                        msg = this.GetLocaleString("GAGuardedKiller", p.GetName());
                                    break;
                                case IRole.Thief:
                                    if (p.KilledByRole == IRole.SerialKiller)
                                        msg = this.GetLocaleString("ThiefStoleKiller", p.GetName());
                                    break;
                                case IRole.Chemist:
                                    if (p.KilledByRole == IRole.SerialKiller)
                                        msg = this.GetLocaleString("ChemistSKPublic", p.GetName());
                                    break;
                                case IRole.SnowWolf:
                                    if (p.KilledByRole == IRole.SerialKiller)
                                        msg = this.GetLocaleString("SnowFrozeKiller", p.GetName());
                                    else // died from hunter
                                        msg = this.GetLocaleString("SnowFrozeHunter", p.GetName());
                                    break;
                                case IRole.Arsonist:
                                    //can only die by visiting sk
                                    msg = this.GetLocaleString("ArsonistVisitKiller", p.GetName());
                                    break;
                                case IRole.GraveDigger:
                                    if (p.KilledByRole == IRole.SerialKiller)
                                        msg = this.GetLocaleString("KillerSpottedDiggerPublic", p.GetName());
                                    else
                                        msg = this.GetLocaleString("WolvesSpottedDiggerPublic", p.GetName());
                                    break;
                            }
                        }

                        foreach (var pl in Players)
                        {
                            if ((RoleHelper.WolfRoles.Contains(pl.PlayerRole) || pl.PlayerRole == IRole.SerialKiller) && pl.KilledLastNight >= 3)
                                await AddAchievement(pl, AchievementsReworked.TripleKill);
                        }
                    }

                    if (!String.IsNullOrEmpty(msg))
                        SendWithQueue(msg);

                    if (!String.IsNullOrEmpty(msg2))
                        SendWithQueue(msg2);

                    var lover = Players.FirstOrDefault(x => x.PlatformId == p.LoverId && !string.IsNullOrEmpty(x.LoverMsg));

                    if (lover != null)
                        SendWithQueue(lover.LoverMsg);

                    if (p.FinalShotDelay.HasValue)
                        hunterFinalShot.Add(p, p.FinalShotDelay.Value);

                    if (lover?.FinalShotDelay.HasValue ?? false) 
                        hunterFinalShot.Add(lover, lover.FinalShotDelay.Value);
                }

                foreach (var h in hunterFinalShot)
                {
                    await HunterFinalShot(h.Key, h.Value);
                }

                var deathCount = Players.Where(x => x.TimeDied > nightStart && x.IsDead);

                if (deathCount.Count() >= 4)
                {
                    foreach (var p in deathCount)
                    {
                        await AddAchievement(p, AchievementsReworked.BloodyNight);
                    }
                }
            }
            else
            {
                if (this.State != GameState.Active)
                    SendWithQueue(this.GetLocaleString("NoAttack"));
            }

            #endregion

            if (await CheckForGameEnd()) 
                return;

            //reset everything
            foreach (var p in Players)
            {
                p.Reset();
                p.IsActionTracked = false;

                if (p.Bitten & !p.IsDead)
                    await p.Platform.SendMessageToUser(p.User, new GameMessage(this.GetLocaleString("PlayerBitten")));
            }
        }

        internal Int32 CountCultistsAlive()
        {
            Int32 cultists = 0;
            // check for alive cultists
            cultists += Players.Count(x => x.PlayerRole == IRole.Cultist && !x.IsDead);
            // check for dg about to transform
            cultists += Players.Count(x => x.PlayerRole == IRole.Doppelgänger && !x.IsDead && Players.FirstOrDefault(rm => rm.PlatformId == x.RoleModel && rm.IsDead)?.PlayerRole == IRole.Cultist);
            // return the sum
            return cultists;
        }

        private async Task<Boolean> CheckForGameEnd(Boolean checkbitten = false)
        {
            if (this.Players == null)
                return true;

            if (this.State != GameState.Active)
                return true;

            var alivePlayers = this.Players.Where(x => !x.IsDead);

            //first of all, check for traitor!
            if (alivePlayers.All(x => !RoleHelper.WolfRoles.Contains(x.PlayerRole)))
            {
                var snowwolf = alivePlayers.FirstOrDefault(x => x.PlayerRole == IRole.SnowWolf);

                if (snowwolf != null)
                {
                    if (!checkbitten || alivePlayers.All(x => !x.Bitten)) //snowwolf should not turn wolf if bitten is about to turn
                    {
                        //snowwolf becomes normal wolf!
                        snowwolf.PlayerRole = IRole.Wolf;
                        snowwolf.ChangedRolesCount++;
                        // Send(this.GetLocaleString("SnowWolfTurnWolf"), snowwolf.Id);
                        await snowwolf.Platform.SendMessageToUser(snowwolf.User, new GameMessage(this.GetLocaleString("SnowWolfTurnWolf")));
                    }
                    else return false; //bitten is turning wolf! game doesn't end
                }
                else
                {
                    var traitor = alivePlayers.FirstOrDefault(x => x.PlayerRole == IRole.Traitor);
                    if (traitor != null)
                    {
                        if (!checkbitten || alivePlayers.All(x => !x.Bitten)) //traitor should not turn wolf if bitten is about to turn
                        {
                            //traitor turns wolf!
                            await this.Transform(traitor, IRole.Wolf, TransformationMethod.Traitor);
                        }
                        else return false; //bitten is turning wolf! game doesn't end
                    }
                }
            }

            switch (alivePlayers?.Count())
            {
                case 0:
                    return await DoGameEnd(Team.NoOne);
                case 1:
                    var p = alivePlayers.FirstOrDefault();
                    if (p.PlayerRole == IRole.Tanner || p.PlayerRole == IRole.Sorcerer || p.PlayerRole == IRole.Thief || p.PlayerRole == IRole.Doppelgänger)
                        return await DoGameEnd(Team.NoOne);
                    else
                        return await DoGameEnd(p.Team);
                case 2:
                    //check for lovers
                    if (alivePlayers.All(x => x.InLove))
                        return await DoGameEnd(Team.Lovers);
                    //check for Tanner + Sorcerer + Thief + Doppelgänger
                    if (alivePlayers.Select(x => x.PlayerRole).All(x => new IRole[] { IRole.Sorcerer, IRole.Tanner, IRole.Thief, IRole.Doppelgänger }.Contains(x)))
                        return await DoGameEnd(Team.NoOne);
                    //check for Hunter + SK / Wolf
                    if (alivePlayers.Any(x => x.PlayerRole == IRole.Hunter))
                    {
                        var other = alivePlayers.FirstOrDefault(x => x.PlayerRole != IRole.Hunter);
                        if (other == null)
                            return await DoGameEnd(Team.Village);
                        if (other.PlayerRole == IRole.SerialKiller)
                            return await DoGameEnd(Team.SKHunter);
                        if (RoleHelper.WolfRoles.Contains(other.PlayerRole) || other.PlayerRole == IRole.SnowWolf)
                        {
                            var hunter = alivePlayers.First(x => x.PlayerRole == IRole.Hunter);

                            if (Random.Shared.Next(100) < Settings.HunterKillWolfChanceBase)
                            {
                                SendWithQueue(this.GetLocaleString("HunterKillsWolfEnd", hunter.GetName(), other.GetName()));
                                await this.KillPlayer(other, Enumerations.KillMethod.HunterShot, killer: hunter, isNight: false);
                                return await DoGameEnd(Team.Village);
                            }
                            else
                            {
                                SendWithQueue(this.GetLocaleString("WolfKillsHunterEnd", hunter.GetName(), other.GetName()));
                                await this.KillPlayer(hunter, Enumerations.KillMethod.Eat, killer: other, isNight: false, hunterFinalShot: false);
                                return await DoGameEnd(Team.Wolf);
                            }
                        }
                    }
                    //check for SK
                    if (alivePlayers.Any(x => x.PlayerRole == IRole.SerialKiller))
                        return await DoGameEnd(Team.SerialKiller);
                    //check for Arso
                    if (alivePlayers.Any(x => x.PlayerRole == IRole.Arsonist) && !alivePlayers.Any(x => x.PlayerRole == IRole.Gunner && x.Bullet > 0))
                        return await DoGameEnd(Team.Arsonist);
                    //check for cult
                    if (alivePlayers.Any(x => x.PlayerRole == IRole.Cultist))
                    {
                        var other = alivePlayers.FirstOrDefault(x => x.PlayerRole != IRole.Cultist);

                        if (other == null) //two cults
                            return await DoGameEnd(Team.Cult);

                        switch (other.PlayerRole)
                        {
                            case IRole.Wolf:
                            case IRole.WolfCub:
                            case IRole.AlphaWolf:
                            case IRole.Lycan:
                            case IRole.SnowWolf: // shouldn't happen but well
                                return await DoGameEnd(Team.Wolf);
                            case IRole.CultistHunter:
                                var cultist = alivePlayers.FirstOrDefault(x => x.PlayerRole == IRole.Cultist);
                                SendWithQueue(this.GetLocaleString("CHKillsCultistEnd", cultist.GetName(), other.GetName()));
                                await this.DBKill(other, cultist, Enumerations.KillMethod.Hunt);
                                return await DoGameEnd(Team.Village);
                            default:
                                //autoconvert the other
                                if (other.PlayerRole != IRole.Doppelgänger && other.PlayerRole != IRole.Thief)
                                {
                                    await this.Transform(other, IRole.Cultist, TransformationMethod.AutoConvertToCult);
                                }
                                return await DoGameEnd(Team.Cult);
                        }
                    }
                    break;
                case 3:
                    if (alivePlayers.Select(x => x.PlayerRole).All(x => new IRole[] { IRole.Sorcerer, IRole.Thief, IRole.Doppelgänger }.Contains(x)))
                        return await DoGameEnd(Team.NoOne);
                    break;
                default:
                    break;
            }


            if (alivePlayers.Any(x => x.Team == Team.SerialKiller)) //there is still SK alive, do nothing (surely more than two players)
                return false;

            if (alivePlayers.Any(x => x.Team == Team.Arsonist)) //there is still Arsonist alive, do nothing (surely more than two players)
                return false;
            //is everyone left a cultist?
            if (alivePlayers.All(x => x.Team == Team.Cult))
                return await DoGameEnd(Team.Cult);

            //do the wolves outnumber the others?
            if (alivePlayers.Count(x => RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf) >= alivePlayers.Count(x => !RoleHelper.WolfRoles.Contains(x.PlayerRole) && x.PlayerRole != IRole.SnowWolf))
            {
                if (alivePlayers.Any(x => x.PlayerRole == IRole.Gunner && x.Bullet > 0))
                {
                    var wolves = alivePlayers.Where(x => RoleHelper.WolfRoles.Contains(x.PlayerRole) || x.PlayerRole == IRole.SnowWolf);
                    var others = alivePlayers.Where(x => !RoleHelper.WolfRoles.Contains(x.PlayerRole) && x.PlayerRole != IRole.SnowWolf);
                    // gunner makes the difference only if wolves are exactly as many as the others, or two wolves are in love and the gunner can kill two of them at once
                    var gunnermakesthedifference = (wolves.Count() == others.Count()) || (wolves.Count() == others.Count() + 1 && wolves.Count(x => x.InLove) == 2);
                    if (gunnermakesthedifference)
                    {
                        // do nothing, gunner can still make VGs win
                        foreach (var p in alivePlayers.Where(x => x.Team == Team.Village))
                            await AddAchievement(p, AchievementsReworked.GunnerSaves);
                        return false;
                    }
                }
                return await DoGameEnd(Team.Wolf);
            }

            if (alivePlayers.All(x => !RoleHelper.WolfRoles.Contains(x.PlayerRole) && x.PlayerRole != IRole.SnowWolf && x.PlayerRole != IRole.Cultist && x.PlayerRole != IRole.SerialKiller && x.PlayerRole != IRole.Arsonist)) //checks for SK and snow wolf are actually useless...
                //no wolf, no cult, no SK, no Arsonist... VG wins!
                if (!checkbitten || alivePlayers.All(x => !x.Bitten)) //unless bitten is about to turn into a wolf
                    return await DoGameEnd(Team.Village);


            return false;
        }

        private async Task<Boolean> DoGameEnd(Team team)
        {
            using (var db = new WWCoreContext())
            {
                //Log.WriteLine($"Doing game end.  IsRunning: {IsRunning}");

                if (this.State != GameState.Active)
                    return true;

                this.State = GameState.Finished;

                await CheckLongHaul();
                var msg = "";

                var game = db.Games.FirstOrDefault(x => x.Id == DatabaseId) ?? new Database.Game();
                game.TimeEnded = DateTime.Now;

                if (team == Team.Lovers)
                {
                    var lovers = Players.Where(x => x.InLove);
                    var forbidden = lovers.Any(x => RoleHelper.WolfRoles.Contains(x.PlayerRole)) && lovers.Any(x => x.PlayerRole == IRole.Villager);
                    foreach (var w in lovers)
                    {
                        if (forbidden)
                            await AddAchievement(w, AchievementsReworked.ForbiddenLove);
                        if (GameBalancing.IsDateAnywhere(14, 02, 2020))
                            await AddAchievement(w, AchievementsReworked.TodaysSpecial);
                        w.Won = true;
                        var p = db.GetDBGamePlayer(this.DatabaseId, w);
                        p.Won = true;
                    }
                }
                else
                {
                    foreach (var w in Players.Where(x => x.Team == team))
                    {
                        //for sk and arsonist, only let the one that is alive win
                        if ((team == Team.SerialKiller || team == Team.Arsonist) && w.IsDead)
                            continue;

                        //the winning tanner is the only one with DiedLastNight == true
                        if (team == Team.Tanner && !w.DiedLastNight)
                            continue;

                        w.Won = true;
                        var p = db.GetDBGamePlayer(this.DatabaseId, w);
                        p.Won = true;
                        if (w.InLove)
                        {
                            //find lover
                            var lover = Players.FirstOrDefault(x => x.PlatformId == w.LoverId);
                            if (lover != null)
                            {
                                lover.Won = true;
                                db.GetDBGamePlayer(this.DatabaseId, lover).Won = true;
                            }
                        }
                    }
                }
                switch (team)
                {
                    case Team.NoOne:
                        var alives = Players.Where(x => !x.IsDead);
                        var deathmessage = "";
                        switch (alives.Count())
                        {
                            case 3:
                                // Thief, Doppelganger, Sorcerer
                                if (new[] { IRole.Sorcerer, IRole.Thief, IRole.Doppelgänger }.All(x => alives.Any(y => y.PlayerRole == x)))
                                {
                                    var doppelganger = alives.FirstOrDefault(x => x.PlayerRole == IRole.Doppelgänger);
                                    var thief = alives.FirstOrDefault(x => x.PlayerRole == IRole.Thief);
                                    var sorc = alives.FirstOrDefault(x => x.PlayerRole == IRole.Sorcerer);

                                    if (doppelganger != null && thief != null && sorc != null)
                                    {
                                        await AddAchievement(sorc, AchievementsReworked.TimeToRetire);
                                        deathmessage = this.GetLocaleString("SorcererEnd", sorc.GetName()) + Environment.NewLine;
                                        deathmessage += Environment.NewLine + this.GetLocaleString("DoppelgangerEnd", doppelganger.GetName()) + Environment.NewLine;
                                        deathmessage += Environment.NewLine + this.GetLocaleString("ThiefEnd", thief.GetName());
                                    }
                                }
                                break;
                            case 2:
                                // Tanner and sorcerer/thief/doppelgänger, let first sorcerer/thief/doppelgänger, then tanner die.
                                if (alives.Any(x => x.PlayerRole == IRole.Tanner) && new IRole[] { IRole.Sorcerer, IRole.Thief, IRole.Doppelgänger }.Contains(alives.First(x => x.PlayerRole != IRole.Tanner).PlayerRole))
                                {
                                    var sorcOrThiefOrDG = alives.FirstOrDefault(x => x.PlayerRole == IRole.Sorcerer || x.PlayerRole == IRole.Thief || x.PlayerRole == IRole.Doppelgänger);
                                    var tann = alives.FirstOrDefault(x => x.PlayerRole == IRole.Tanner);

                                    if (sorcOrThiefOrDG != null && tann != null)
                                    {
                                        await this.KillPlayer(tann, Enumerations.KillMethod.Suicide, killer: tann, isNight: false);
                                        deathmessage = this.GetLocaleString("TannerEnd", tann.GetName()) + Environment.NewLine;

                                        //check if the tanner is role model of doppelganger or not. If yes, also kill the doppelganger after his transform
                                        if (sorcOrThiefOrDG.PlayerRole == IRole.Doppelgänger)
                                        {
                                            await CheckDoppelganger();

                                            if (sorcOrThiefOrDG.PlayerRole == IRole.Tanner)
                                            {
                                                await this.KillPlayer(sorcOrThiefOrDG, Enumerations.KillMethod.Suicide, killer: sorcOrThiefOrDG, isNight: false);
                                                deathmessage += Environment.NewLine + this.GetLocaleString("TannerEnd", sorcOrThiefOrDG.GetName());
                                            }
                                            else
                                            {
                                                deathmessage += Environment.NewLine + this.GetLocaleString("DoppelgangerEnd", sorcOrThiefOrDG.GetName());
                                            }
                                        }
                                        else
                                        {
                                            deathmessage += Environment.NewLine + this.GetLocaleString($"{sorcOrThiefOrDG.PlayerRole}End", sorcOrThiefOrDG.GetName());
                                        }

                                        if (sorcOrThiefOrDG.PlayerRole == IRole.Sorcerer)
                                        {
                                            await AddAchievement(sorcOrThiefOrDG, AchievementsReworked.TimeToRetire);
                                        }
                                    }
                                }
                                // thief/doppelganger and sorcerer
                                else if (alives.Any(x => x.PlayerRole == IRole.Sorcerer) && (alives.First(x => x.PlayerRole != IRole.Sorcerer).PlayerRole == IRole.Thief || alives.First(x => x.PlayerRole != IRole.Sorcerer).PlayerRole == IRole.Doppelgänger))
                                {
                                    var sorcerer = alives.FirstOrDefault(x => x.PlayerRole == IRole.Sorcerer);
                                    var thiefOrDG = alives.FirstOrDefault(x => x.PlayerRole == IRole.Thief || x.PlayerRole == IRole.Doppelgänger);

                                    if (sorcerer != null && thiefOrDG != null)
                                    {
                                        deathmessage = this.GetLocaleString("SorcererEnd", sorcerer.GetName()) + Environment.NewLine;
                                        await AddAchievement(sorcerer, AchievementsReworked.TimeToRetire);
                                        if (thiefOrDG.PlayerRole == IRole.Doppelgänger)
                                        {
                                            deathmessage += Environment.NewLine + this.GetLocaleString("DoppelgangerEnd", thiefOrDG.GetName());
                                        }
                                        else
                                        {
                                            deathmessage += Environment.NewLine + this.GetLocaleString("ThiefEnd", thiefOrDG.GetName());
                                        }
                                    }
                                }
                                //thief and doppelganger
                                else if (alives.Any(x => x.PlayerRole == IRole.Thief) && alives.First(x => x.PlayerRole != IRole.Thief).PlayerRole == IRole.Doppelgänger)
                                {
                                    var theThief = alives.FirstOrDefault(x => x.PlayerRole == IRole.Thief);
                                    var DG = alives.FirstOrDefault(x => x.PlayerRole == IRole.Doppelgänger);

                                    if (theThief != null && DG != null)
                                    {
                                        deathmessage = this.GetLocaleString("ThiefEnd", theThief.GetName()) + Environment.NewLine;
                                        deathmessage += Environment.NewLine + this.GetLocaleString("DoppelgangerEnd", DG.GetName());
                                    }
                                }
                                break;

                            case 1: // Tanner or sorcerer or thief or doppelgänger
                                var lastone = alives.FirstOrDefault(x => x.PlayerRole == IRole.Sorcerer || x.PlayerRole == IRole.Thief || x.PlayerRole == IRole.Doppelgänger);
                                if (lastone != null)
                                {
                                    if (lastone.PlayerRole == IRole.Tanner)
                                        await this.KillPlayer(lastone, Enumerations.KillMethod.Suicide, killer: lastone, isNight: false);
                                    else if (lastone.PlayerRole == IRole.Sorcerer)
                                        await AddAchievement(lastone, AchievementsReworked.TimeToRetire);

                                    if (lastone.PlayerRole == IRole.Doppelgänger)
                                        deathmessage = this.GetLocaleString("DoppelgangerEnd", lastone.GetName());
                                    else
                                        deathmessage = this.GetLocaleString($"{lastone.PlayerRole}End", lastone.GetName());
                                }
                                break;

                            default:
                                break;
                        }

                        if (!string.IsNullOrEmpty(deathmessage)) SendWithQueue(deathmessage);

                        msg += this.GetLocaleString("NoWinner");
                        game.Winner = "NoOne";
                        SendWithQueue(msg, GetRandomImage(NoWinner));
                        break;

                    case Team.Wolf:
                        if (Players.Count(x => !x.IsDead && (RoleHelper.WolfRoles.Contains(x.PlayerRole)) || x.PlayerRole == IRole.SnowWolf) > 1)
                        {
                            msg += this.GetLocaleString("WolvesWin");
                            game.Winner = "Wolves";
                            SendWithQueue(msg, GetRandomImage(WolvesWin));
                        }
                        else
                        {
                            msg += this.GetLocaleString("WolfWins");
                            game.Winner = "Wolf";
                            SendWithQueue(msg, GetRandomImage(WolfWin));
                        }
                        break;
                    case Team.Tanner:
                        msg += this.GetLocaleString("TannerWins");
                        game.Winner = "Tanner";
                        SendWithQueue(msg, GetRandomImage(TannerWin));
                        break;
                    case Team.Arsonist:
                        if (Players.Count(x => !x.IsDead) > 1)
                        {
                            var alive = Players.Where(x => !x.IsDead);
                            var otherPerson = alive.FirstOrDefault(x => x.PlayerRole != IRole.Arsonist);
                            var arsonist = alive.FirstOrDefault(x => x.PlayerRole == IRole.Arsonist);
                            SendWithQueue(this.GetLocaleString("ArsonistWinsOverpower", arsonist.GetName(), otherPerson.GetName()));
                            await this.DBKill(arsonist, otherPerson, Enumerations.KillMethod.Burn);
                            if (otherPerson != null)
                            {
                                otherPerson.IsDead = true;
                                otherPerson.TimeDied = DateTime.Now;
                            }
                        }
                        msg += this.GetLocaleString("ArsonistWins");
                        game.Winner = "Arsonist";
                        SendWithQueue(msg, GetRandomImage(ArsonistWins));
                        break;
                    case Team.Cult:
                        msg += this.GetLocaleString("CultWins");
                        game.Winner = "Cult";
                        SendWithQueue(msg, GetRandomImage(CultWins)); //, GetRandomImage(Program.VillagersWin));
                        break;
                    case Team.SerialKiller:
                        if (Players.Count(x => !x.IsDead) > 1)
                        {
                            var alive = Players.Where(x => !x.IsDead);
                            var otherPerson = alive.FirstOrDefault(x => x.PlayerRole != IRole.SerialKiller);
                            var sk = alive.FirstOrDefault(x => x.PlayerRole == IRole.SerialKiller);
                            SendWithQueue(this.GetLocaleString("SerialKillerWinsOverpower", sk.GetName(), otherPerson.GetName()));
                            if (otherPerson != null)
                            {
                                await this.KillPlayer(otherPerson, Enumerations.KillMethod.SerialKilled, killer: sk, isNight: false, hunterFinalShot: false);
                            }
                        }
                        msg += this.GetLocaleString("SerialKillerWins");
                        game.Winner = "SerialKiller";
                        SendWithQueue(msg, GetRandomImage(SerialKillerWins));
                        break;
                    case Team.Lovers:
                        msg += this.GetLocaleString("LoversWin");
                        game.Winner = "Lovers";
                        if (GameBalancing.IsDateAnywhere(14, 2, 2021))
                            LoversWin = new List<string> { "CgACAgQAAxkBY4AFS2Am26QAAVRzfm3kG7wxS9Mq7PFpsAACnQIAAkAwtVI_dFDRMF2c_h4E" };
                        SendWithQueue(msg, GetRandomImage(LoversWin));
                        break;
                    case Team.SKHunter:
                        var skhunter = Players.Where(x => !x.IsDead);
                        var hunter = skhunter.FirstOrDefault(x => x.PlayerRole != IRole.SerialKiller);
                        var skh = skhunter.FirstOrDefault(x => x.PlayerRole == IRole.SerialKiller);
                        msg += this.GetLocaleString("NoWinner");
                        game.Winner = "NoOne";
                        await AddAchievement(skh, AchievementsReworked.DoubleKill);
                        await AddAchievement(hunter, AchievementsReworked.DoubleKill);
                        if (skh != null)
                        {
                            await this.KillPlayer(skh, Enumerations.KillMethod.HunterShot, killer: hunter, isNight: false);

                            if (hunter != null)
                            {
                                await this.KillPlayer(hunter, Enumerations.KillMethod.SerialKilled, killer: skh, isNight: false, hunterFinalShot: false);
                                SendWithQueue(this.GetLocaleString("SKHunterEnd", skh.GetName(), hunter.GetName()));
                            }
                        }
                        SendWithQueue(msg, GetRandomImage(NoWinner));
                        break;
                    default: //village
                        msg += this.GetLocaleString("VillageWins");
                        game.Winner = "Village";
                        SendWithQueue(msg, GetRandomImage(VillagersWin));
                        break;
                }
                db.SaveChanges();
                switch (DbGroup.ShowRolesEnd)
                {
                    case "None":
                        msg = $"{this.GetLocaleString("PlayersAlive")}: {Players.Count(x => !x.IsDead)} / {Players.Count}\n" + Players.OrderBy(x => x.TimeDied).Aggregate(msg, (current, p) => current + $"\n{p.GetName()}");
                        break;
                    case "All":
                        msg = $"{this.GetLocaleString("PlayersAlive")}: {Players.Count(x => !x.IsDead)} / {Players.Count}\n" + Players.OrderBy(x => x.TimeDied).Aggregate("", (current, p) => current + ($"{p.GetName()}: {(p.IsDead ? (p.Fled ? this.GetLocaleString("RanAway") : this.GetLocaleString("Dead")) : this.GetLocaleString("Alive")) + " - " + GetDescription(p.PlayerRole) + (p.InLove ? "❤️" : "")} {(p.Won ? this.GetLocaleString("Won") : this.GetLocaleString("Lost"))}\n"));
                        break;
                    default:
                        msg = this.GetLocaleString("RemainingPlayersEnd") + Environment.NewLine;
                        msg = Players.Where(x => !x.IsDead).OrderBy(x => x.Team).Aggregate(msg, (current, p) => current + $"\n{p.GetName()}: {GetDescription(p.PlayerRole)} {this.GetLocaleString(p.Team + "TeamEnd")} {(p.InLove ? "❤️" : "")} {this.GetLocaleString(p.Won ? "Won" : "Lost")}");
                        break;
                }
                if (game.TimeStarted.HasValue)
                {
                    _timePlayed = game.TimeEnded.Value - game.TimeStarted.Value;
                    msg += "\n" + this.GetLocaleString("EndTime", _timePlayed.Value.ToString(@"hh\:mm\:ss"));
                }
                SendWithQueue(msg);
                var customwins = CustomWinMessages.Where(x => Players.Any(y => y.PlatformId == x.Key && y.Won));
                if (customwins.Any())
                    SendWithQueue(customwins.ElementAt(Random.Shared.Next(customwins.Count())).Value);
                //Program.Bot.SendTextMessage(ChatId, "[Enjoy playing? Support the developers and get some swag!](https://teespring.com/stores/werewolf-for-telegram)", parseMode: ParseMode.Markdown, disableWebPagePreview: true);
                await UpdateAchievements();
                UpdateGroupRanking();
                //if (ChatId == -1001094614730)
                //{
                //    foreach (var p in Players.Where(x => x.IsDead))
                //    {
                //        Program.Bot.RestrictChatMemberAsync(-1001094614730, p.Id, default(DateTime), true, true, true, true);
                //    }
                //}

                Thread.Sleep(10000);
                Node.RemoveGame(this);
                return true;
            }
        }
        #endregion

        #region Send Menus
        private async Task SendLynchMenu()
        {
            if (this.Players == null)
                return;

            NoOneCastLynch = true;

            foreach (var player in this.Players.Where(x => !x.IsDead).OrderBy(x => x.Name))
            {
                player.CurrentQuestion = null;
                player.Choice = 0;

                var possibleChoices = this.Players.Where(x => !x.IsDead && x.PlatformId != player.PlatformId).ToList();

                if (ShufflePlayerList)
                    possibleChoices.ShuffleList();

                var lynchAction = new LynchActionRequest(possibleChoices.Select(o => new Option(o.User.PlatformId.ToString(), o.User.Name)));

                var message = await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("AskLynch"))
                {
                    Actions = [lynchAction]
                });

                player.CurrentQuestion = new(message, lynchAction);

                await Task.Delay(100);
            }
        }

        private async Task SendDayActions()
        {
            if (this.Players == null)
                return;

            await Task.Delay(1000); //sleep to let any clear keyboard messages go through....

            if (this.GameDay == 1)
            {
                foreach (var player in Players.Where(x => !x.IsDead))
                {
                    await player.Role.SendFirstDayAction(this, player, this.ShufflePlayerList ? this.Players.Shuffle() : this.Players); // This will shuffle the playerlist again and again for every player. This avoids making under the table agreements to always vote the first/last/etc ... player.
                }
            }

            foreach (var player in Players.Where(x => !x.IsDead))
            {
                player.CurrentQuestion = null;
                player.Choice = 0;

                await player.Role.SendDayAction(this, player, this.ShufflePlayerList ? this.Players.Shuffle() : this.Players); // This will shuffle the playerlist again and again for every player. This avoids making under the table agreements to always vote the first/last/etc ... player.
            }
        }

        private async Task SendNightActions()
        {
            if (this.Players == null)
                return;

            await Task.Delay(1000); //sleep to let any clear keyboard messages go through....

            if (this.GameDay == 1)
            {
                foreach (var player in Players.Where(x => !x.IsDead))
                {
                    await player.Role.SendFirstNightAction(this, player, this.ShufflePlayerList ? this.Players.Shuffle() : this.Players); // This will shuffle the playerlist again and again for every player. This avoids making under the table agreements to always vote the first/last/etc ... player.
                }
            }

            foreach (var player in Players.Where(x => !x.IsDead))
            {
                player.CurrentQuestion = null;

                if (player.Drunk)
                {
                    player.Choice = -1;
                    continue;
                }

                player.Choice = 0;

                await player.Role.SendNightAction(this, player, this.ShufflePlayerList ? this.Players.Shuffle() : this.Players); // This will shuffle the playerlist again and again for every player. This avoids making under the table agreements to always vote the first/last/etc ... player.
            } // alive players foreach

            this.SilverSpread = false;

            foreach (var p in Players)
            {
                //reset drunk, frozen and burning status
                p.Drunk = false;
                p.Frozen = false;
                p.Burning = false;
            }
        }
        #endregion

        #region Helpers
        internal TResponse RehydrateActionResponse<TRequest, TResponse>(NodeActionResponseMessage<TRequest, TResponse> callback)
            where TRequest : ActionRequest
            where TResponse : GameCommand, IActionResponse, new()
        {
            var player = callback.User == null
                ? null
                : this.Players.FirstOrDefault(x => x.User.Equals(callback.User));

            return callback.ToResponse(this.ServiceProvider, player?.User, this.Channel);
        }

        /// <summary>
        /// Perform a basic voting/target selection without any special mechanics
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="response"></param>
        /// <param name="roles"></param>
        /// <returns></returns>
        private async Task PerformBasicTargetSelection<TRequest, TMessage>(ActionResponse<TRequest, TMessage> response, params IRole[] roles)
            where TRequest : ActionRequest
            where TMessage : NodeActionResponseMessage<TRequest>
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            // Verify the player has the right role
            if (!roles.Contains(player.PlayerRole))
                return;

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            IPlayer target = null;

            if (!String.IsNullOrWhiteSpace(response.Value))
            {
                // Get the target
                var targetId = Convert.ToInt64(response.Value);
                target = this.Players.FirstOrDefault(x => x.PlatformId == targetId);

                if (target == null)
                {
                    // Invalid target

                    // Confirm the choice of the player. This property will be used on night end.
                    player.Choice = -1;

                    await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("NoPlayerName"))
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });
                }
                else
                {
                    // Confirm the choice of the player. This property will be used on night end.
                    player.Choice = target.PlatformId;

                    await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + $" - {target.GetName(true)}")
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });
                }
            }
            else
            {
                // Confirm the choice of the player. This property will be used on night end.
                player.Choice = -1;

                await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + $" - {this.GetLocaleString("Skip")}")
                {
                    ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                });
            }

            player.CurrentQuestion = null;
        }

        /// <summary>
        /// Removes all the messages that have a 'Join' button. Called when the game starts (or gets canceled?).
        /// </summary>
        /// <returns></returns>
        public async Task RemoveJoinMessages()
        {
            this.GameStartMessage.Actions = [];

            // Remove the join button from the player list
            await this.Platform.ModifyMessage(this.Channel, this.PlayerListMessage);

            // Remove all follow up messages
            foreach (var message in this.JoinMessages)
            {
                await this.Platform.DeleteMessageFromChannel(this.Channel, message);
                Thread.Sleep(500);
            }

            this.JoinMessages.Clear();
        }

        public async Task FleePlayer(IUser user, ICallbackSource source)
        {
            if (this.State == GameState.Initializing)
            {
                SendWithQueue("Cannot flee while game is initializing.  Try again once game is done starting.");
                return;
            }

            var p = Players?.FirstOrDefault(x => x.PlatformId == user.PlatformId);

            if (p != null)
            {
                if (p.IsDead)
                    return;

                SendWithQueue(this.GetLocaleString("Flee", p.GetName()));

                if (this.State == GameState.Active)
                {
                    //kill the player
                    await this.KillPlayer(p, Enumerations.KillMethod.Flee, killer: p, isNight: false, hunterFinalShot: false);

                    p.Fled = true;

                    if (DbGroup.HasFlag(GroupConfig.ShowRolesDeath))
                        SendWithQueue(this.GetLocaleString("PlayerRoleWas", p.GetName(), GetDescription(p.PlayerRole)));

                    await CheckRoleChanges();
                    await CheckForGameEnd();
                }
                else if (this.State == GameState.Joining)
                {
                    this._playerListChanged = true;
                    this.Players.Remove(p);
                }
            }
        }

        internal String GetRandomImage(List<String> input)
        {
            return input[Random.Shared.Next(0, input.Count)];
        }

        public async Task HunterFinalShot(IPlayer hunter, Enumerations.KillMethod method, bool delay = false)
        {
            await CheckRoleChanges();

            if (delay)
            {
                hunter.FinalShotDelay = method;
                return;
            }

            //send a menu to the hunter, asking who he wants to kill as he is hung....
            var targets = this.Players.Where(x => !x.IsDead).ToList();

            if (ShufflePlayerList)
                targets.ShuffleList();

            var action = new HunterLastShotRequest()
            {
                Options = targets.Select(o => new Option(o.User.PlatformId.ToString(), o.User.Name)).Append(new(null, "Skip")).ToList()
            };

            var message = await hunter.Platform.SendMessageToUser(hunter.User, new GameMessage(this.GetLocaleString(method == Enumerations.KillMethod.Lynch ? "HunterLynchedChoice" : "HunterShotChoice"))
            {
                Actions = [action]
            });

            hunter.CurrentQuestion = new QuestionAsked(message, action);

            //raise hunter from dead long enough to shoot
            hunter.IsDead = false;
            hunter.Choice = 0;

            //hunter gets 30 seconds to choose
            for (int i = 0; i < 30; i++)
            {
                if (hunter.Choice != 0)
                {
                    i = 30;
                }

                await Task.Delay(1000);
            }

            hunter.IsDead = true;

            if (hunter.Choice == 0)
            {
                this.SendWithQueue(this.GetLocaleString(method == Enumerations.KillMethod.Lynch ? "HunterNoChoiceLynched" : "HunterNoChoiceShot", hunter.GetName()));

                hunter.CurrentQuestion.Message.Text = this.GetLocaleString("TimesUp");
                hunter.CurrentQuestion.Message.Actions = [];

                await hunter.Platform.ModifyPlayerMessage(hunter.User, hunter.CurrentQuestion.Message);
            }
            else
            {
                if (hunter.Choice == -1)
                {
                    this.SendWithQueue(this.GetLocaleString(method == Enumerations.KillMethod.Lynch ? "HunterSkipChoiceLynched" : "HunterSkipChoiceShot", hunter.GetName()));
                }
                else
                {
                    //someone has been killed.....
                    var killed = Players.FirstOrDefault(x => x.PlatformId == hunter.Choice);

                    if (killed != null)
                    {
                        this.SendWithQueue(this.GetLocaleString(method == Enumerations.KillMethod.Lynch ? "HunterKilledFinalLynched" : "HunterKilledFinalShot", hunter.GetName(), killed.GetName(), !this.DbGroup.HasFlag(GroupConfig.ShowRolesDeath) ? "" : $"{killed.GetName()} {this.GetLocaleString("Was")} {this.GetDescription(killed.PlayerRole)}"));

                        if (killed.PlayerRole == IRole.WiseElder)
                        {
                            SendWithQueue(this.GetLocaleString("HunterKilledWiseElder", hunter.GetName(), killed.GetName()));
                            await this.Transform(hunter, IRole.Villager, TransformationMethod.KillElder);
                            await AddAchievement(hunter, AchievementsReworked.DemotedByTheDeath);
                        }

                        if (killed.PlayerRole == IRole.Wolf || killed.PlayerRole == IRole.AlphaWolf || killed.PlayerRole == IRole.WolfCub || killed.PlayerRole == IRole.SerialKiller || killed.PlayerRole == IRole.Lycan || killed.PlayerRole == IRole.SnowWolf)
                            await AddAchievement(hunter, AchievementsReworked.HeyManNiceShot);

                        await CheckRoleChanges(); // In case the hunter shot their own doppelgänger, they should die as hunter too

                        if (killed.PlayerRole == IRole.Hunter)
                            await AddAchievement(hunter, AchievementsReworked.Domino);

                        await this.KillPlayer(killed, Enumerations.KillMethod.HunterShot, killer: hunter, isNight: false);

                        await CheckRoleChanges(); // In case the hunter shot someone's role model / the seer / ...
                    }
                }
            }
        }

        public void Dispose()
        {
            this.Players?.Clear();
            //this.Players = null;
            this.MessageQueueing = false;
        }

        internal async Task<Int64> ChooseRandomPlayerId(IPlayer exclude, bool all = true)
        {
            try
            {
                var possible = Players.Where(x => x.PlatformId != exclude?.PlatformId).ToList();

                if (!all)
                    possible = possible.Where(x => !x.IsDead).ToList();

                possible.ShuffleList();
                possible.ShuffleList();

                return possible[0].PlatformId;
            }
            catch (Exception ex)
            {
                this.Log.LogError(ex, "Error selecting random player ID");
                //Console.ForegroundColor = ConsoleColor.Red;
                //Console.WriteLine(ex.Message);
                //Console.ForegroundColor = ConsoleColor.Gray;

                // Send("Unable to choose random player\n" + Program.Version.FileVersion + $"\nGroup: {ChatId} ({ChatGroup})\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{ex.Message}\n{ex.StackTrace}", Program.ErrorGroup);
                await this.Platform.SendMessageToChannel(this.Platform.ErrorChannel,
                    new GameMessage("Unable to choose random player\n" + Program.Version.FileVersion + $"\nGroup: {this.Channel.Id} ({this.Channel.Name}))\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{ex.Message}\n{ex.StackTrace}"));

                return -1;
            }
        }

        internal async Task LogException(AggregateException ae)
        {
            foreach (var e in ae.InnerExceptions)
                await LogAllExceptions(e);
        }

        internal async Task LogAllExceptions(Exception e)
        {
            do
            {
                await LogException(e);
                e = e.InnerException;
            } while (e != null);

            return;
        }

        internal async Task LogException(Exception e)
        {
            if (this.Platform.ErrorChannel == null)
                return;

            // Send(Program.Version.FileVersion + $"\nGroup: {ChatId} ({ChatGroup})\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{e.Message}\n{e.StackTrace}", Program.ErrorGroup);
            await this.Platform.SendMessageToChannel(this.Platform.ErrorChannel, new GameMessage(Program.Version.FileVersion + $"\nGroup: {this.Channel.Id} ({this.Channel.Name}))\nLanguage: {DbGroup?.Language ?? "null"}\n{Program.ClientId}\n{e.Message}\n{e.StackTrace}"));
        }

        internal async Task KillPlayer(IPlayer p, Enumerations.KillMethod? killMethod, IPlayer killer = null, bool isNight = true, bool diedByVisitingVictim = false, bool diedByVisitingKiller = false, IRole? killedByRole = null, bool hunterFinalShot = true, List<IPlayer> dyingSimultaneously = null)
            => await KillPlayer(p, killMethod, killers: [killer], isNight: isNight, diedByVisitingVictim: diedByVisitingVictim, diedByVisitingKiller: diedByVisitingKiller, killedByRole: killedByRole ?? killer?.PlayerRole, hunterFinalShot: hunterFinalShot, dyingSimultaneously: dyingSimultaneously);

        internal async Task KillPlayer(IPlayer p, Enumerations.KillMethod? killMethod, IEnumerable<IPlayer> killers = null, bool isNight = true, bool diedByVisitingVictim = false, bool diedByVisitingKiller = false, IRole? killedByRole = null, bool hunterFinalShot = true, List<IPlayer> dyingSimultaneously = null)
        {
            // if it was a death by love, don't handle it separately
            p.DiedLastNight = isNight && killMethod != Enumerations.KillMethod.LoverDied;
            p.TimeDied = DateTime.Now;

            if (killedByRole.HasValue)
                p.KilledByRole = killedByRole.Value;

            p.DiedByVisitingKiller = diedByVisitingKiller;
            p.DiedByVisitingVictim = diedByVisitingVictim;
            p.IsDead = true;

            if (killers != null && killMethod.HasValue)
            {
                await DBKill(killers, p, killMethod.Value);

                if (isNight)
                {
                    foreach (var k in killers)
                    {
                        k.KilledLastNight++;
                    }
                }
            }

            // if it was an idle kill or flee, all further consequences will be skipped
            if (killMethod == Enumerations.KillMethod.Idle || killMethod == Enumerations.KillMethod.Flee)
            {
                p.DiedByFleeOrIdle = true;
                return;
            }

            // Only kill the lover if they are not already dying at the very same time (that is, when both of them are burnt by arsonist).
            if (p.InLove && Players.Any(x => x.PlatformId == p.LoverId && !x.IsDead && !(dyingSimultaneously?.Contains(x) ?? false)))
            {
                if (killMethod.HasValue
                    && (new[] { Enumerations.KillMethod.HunterShot, Enumerations.KillMethod.Shoot }).Contains(killMethod.Value)
                    && killers.Count() == 1
                    && !(new[] { p, this.Players.First(x => x.PlatformId == p.LoverId) }).Any(x => (new[] { Team.Village, Team.Neutral, Team.Thief }).Contains(x.Team)))
                {
                    await this.AddAchievement(killers.First(), AchievementsReworked.DoubleShot);
                    await this.KillLover(p, sendNoMessage: isNight);
                }
            }

            switch (p.PlayerRole)
            {
                case IRole.WolfCub:
                    WolfCubKilled = true;
                    break;
                case IRole.Hunter:
                    if (killMethod.HasValue && hunterFinalShot)
                        await HunterFinalShot(p, killMethod.Value, delay: isNight);
                    break;
            }
        }
        #endregion

        #region Database Helpers
        private async Task DBKill(IPlayer killer, IPlayer victim, Enumerations.KillMethod method)
        {
            _playerListChanged = true;

            using (var db = new WWCoreContext())
            {
                try
                {
                    var killerid = killer.DBPlayerId;

                    if (killerid == 0)
                    {
                        var dbpKiller = GetDBPlayer(killer, db);
                        killerid = dbpKiller.Id;
                    }

                    Player dbpVictim = null;

                    var victimid = victim.DBPlayerId;

                    if (victimid == 0)
                    {
                        dbpVictim = GetDBPlayer(victim, db);
                        victimid = dbpVictim.Id;
                    }

                    if (this.DatabaseId == 0)
                        this.DatabaseId = db.Games.FirstOrDefault(x => x.Id == this.DatabaseId)?.Id ?? 0;

                    var dbgp = dbpVictim == null ? db.GetDBGamePlayer(this.DatabaseId, victim) : db.GetDBGamePlayer(this.DatabaseId, dbpVictim);

                    dbgp.Survived = false;
                    db.SaveChanges();

                    var gk = new GameKill
                    {
                        Day = this.GameDay,
                        GameId = this.DatabaseId,
                        KillMethodId = (Int32)method,
                        KillerId = killerid,
                        TimeStamp = DateTime.Now,
                        VictimId = victimid
                    };
                    db.GameKills.Add(gk);

                    db.SaveChanges();
                }
                catch (Exception)
                {
                    //Log.WriteLine(e.Message + "\n" + e.StackTrace, LogLevel.Error, fileName: "error.log");
                }

                try
                {
                    //if (ChatId == Settings.VeteranChatId) //vets group
                    //{
                    //    //let's try this out, shall we?
                    //    var status = Program.Bot.GetChatMemberAsync(Settings.VeteranChatId, victim.Id).Result;
                    //    if (status.Status != ChatMemberStatus.Administrator && status.Status != ChatMemberStatus.Creator)
                    //    {
                    //        Program.Bot.RestrictChatMemberAsync(Settings.VeteranChatId, victim.Id, DateTime.Now.AddHours(1), false, false, false, false);
                    //    }
                    //}
                }
                catch
                {

                }
            }

            if (victim.LoverId == killer.PlatformId && this.Time == GameTime.Night && method != Enumerations.KillMethod.LoverDied)
            {
                if (this.GameDay == 1) //killed lover on first night
                    await this.AddAchievement(killer, AchievementsReworked.OhShi);
                else if (RoleHelper.WolfRoles.Contains(killer.PlayerRole)) //wolf pack killed lover, not on first night
                    await this.AddAchievement(killer, AchievementsReworked.ShouldveMentioned);
            }

        }

        private async Task KillLover(IPlayer victim, bool sendNoMessage = false)
        {
            var p = Players.FirstOrDefault(x => x.PlatformId == victim.LoverId && !x.IsDead);

            if (p != null)
            {
                if (!sendNoMessage)
                    SendWithQueue(this.GetLocaleString("LoverDied", victim.GetName(), p.GetName(), !DbGroup.HasFlag(GroupConfig.ShowRolesDeath) ? "" : $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}"));
                else
                    p.LoverMsg = this.GetLocaleString("LoverDied", victim.GetName(), p.GetName(), !DbGroup.HasFlag(GroupConfig.ShowRolesDeath) ? "" : $"{p.GetName()} {this.GetLocaleString("Was")} {GetDescription(p.PlayerRole)}");

                await this.KillPlayer(p, Enumerations.KillMethod.LoverDied, killer: victim, isNight: sendNoMessage);
            }

            await CheckRoleChanges();
        }

        private async Task CheckLongHaul()
        {
            if (Players == null)
                return;

            if ((DateTime.Now - _timeStarted).Hours >= 1 & !LongHaulReached)
            {
                foreach (var p in Players.Where(x => !x.IsDead && !x.Fled))
                {
                    await AddAchievement(p, AchievementsReworked.LongHaul);
                }

                LongHaulReached = true;
            }
        }

        private async Task DBKill(IEnumerable<IPlayer> killers, IPlayer victim, Enumerations.KillMethod method)
        {
            foreach (var killer in killers)
                await DBKill(killer, victim, method);
        }

        private Player GetDBPlayer(IPlayer player, WWCoreContext db)
        {
            if (player.DBPlayerId == 0)
            {
                var p = db.Players.FirstOrDefault(x => x.PlatformId == player.PlatformId);
                player.DBPlayerId = p?.Id ?? 0;
                return p;
            }
            try
            {
                return db.Players.Find(player.DBPlayerId);
            }
            catch
            {
                return null;
            }
        }

        private void UpdateGroupRanking()
        {
            using (var db = new WWCoreContext())
            {
                var dbRefreshDate = db.RefreshDates.FirstOrDefault();

                if (dbRefreshDate == null)
                {
                    dbRefreshDate = new()
                    {
                        Lock = "X"
                    };
                    db.Add(dbRefreshDate);
                }

                if (DateTime.Now.Date - dbRefreshDate.Date >= TimeSpan.FromDays(7))
                {
                    dbRefreshDate.Date = DateTime.Now.Date;
                    //db.RefreshDate.FirstOrDefault().Date = refreshdate;
                    db.SaveChanges();
                }

                var curRanking = db.GroupRanking.FirstOrDefault(x => x.GroupId == DbGroup.Id && x.Language == Language.Name);

                if (curRanking == null)
                {
                    curRanking = new GroupRanking { GroupId = DbGroup.Id, Language = Language.Name, LastRefresh = dbRefreshDate.Date };
                    db.GroupRanking.Add(curRanking);
                    db.SaveChanges();
                }

                var allVarRanking = db.GroupRanking.FirstOrDefault(x => x.GroupId == DbGroup.Id && x.Language == Language.Base + "BaseAllVariants");

                if (allVarRanking == null && !string.IsNullOrEmpty(Language.Base)) // Locale.Base shouldn't be empty but better be careful...
                {
                    allVarRanking = new GroupRanking { GroupId = DbGroup.Id, Language = Language.Base + "BaseAllVariants", LastRefresh = dbRefreshDate.Date };
                    db.GroupRanking.Add(allVarRanking);
                    db.SaveChanges();
                }

                var rankings = db.GroupRanking.Where(x => x.GroupId == DbGroup.Id && x.LastRefresh < dbRefreshDate.Date && x.GamesPlayed != 0); //games played should always be != 0, but you never know..

                foreach (var grpranking in rankings)
                {
                    var daysspan = (dbRefreshDate.Date - grpranking.LastRefresh).Days; //well really this should be 7
                    daysspan = daysspan == 0 ? 1 : daysspan;

                    var avgPlayersPerGame = (decimal)grpranking.PlayersCount / grpranking.GamesPlayed;
                    var avgGameLength = grpranking.MinutesPlayed / grpranking.GamesPlayed;
                    var avgMinutesPerDay = grpranking.MinutesPlayed / daysspan;

                    // PPGFactor: Quadratic. PPGFactor(PPG) = -(2/45)PPG^2 + (16/9)PPG - (70/9)
                    // This means that PPGFactor(5) = 0, PPGFactor(20) = 10 and PPGFactor(35) = 0
                    var PPGFactor = -((decimal)2 / 45) * avgPlayersPerGame * avgPlayersPerGame + ((decimal)16 / 9) * avgPlayersPerGame - ((decimal)70 / 9);

                    // GLFactor: Quadratic. GLFactor(GL) = -(1/90)GL^2 + (2/3)GL
                    // This means that GLFactor(0) = 0, GLFactor(10) = 5.55, GLFactor(30) = 10, GLFactor(50) = 5.55 and GLFactor(60) = 0
                    var GLFactor = -((decimal)1 / 90) * avgGameLength * avgGameLength + ((decimal)2 / 3) * avgGameLength;

                    // PlayerFactor: Sum of PPGFactor and GLFactor. This is between 0 and 20.
                    // Best value is if both PPGFactor and GLFactor are 10, meaning there are 20 average players per game
                    // and the average game length is 30 minutes.
                    var PlayerFactor = PPGFactor + GLFactor;

                    // TimeFactor: Linear. TimeFactor(MinutesPerDay) = MinutesPerDay / 54
                    // This means that TimeFactor(0) = 0, TimeFactor(120) = 2.222, TimeFactor(1080) = 20 and TimeFactor(1440) = 26.666
                    // Games running 24 hours a day is unrealistic, so 1080 minutes = 18 hours get a factor of 20.
                    // Generally: The more time of the day played, the better.
                    var TimeFactor = avgMinutesPerDay / 54;

                    // Malus: If they play really few with a lot players, or really much with few players, give a small malus
                    // The worst malus would be if the difference between PlayerFactor and TimeFactor was 20
                    // That would mean the malus is 20^2 / 20 = 20
                    var malus = (PlayerFactor - TimeFactor) * (PlayerFactor - TimeFactor) / 20;

                    var ranking = Math.Round(PlayerFactor + TimeFactor - malus, 10);

                    grpranking.Ranking = ranking;
                    grpranking.PlayersCount = 0;
                    grpranking.MinutesPlayed = 0;
                    grpranking.GamesPlayed = 0;
                    grpranking.LastRefresh = dbRefreshDate.Date;
                }

                if (_timePlayed.HasValue)
                {
                    curRanking.GamesPlayed++;
                    curRanking.PlayersCount += Players.Count();
                    curRanking.MinutesPlayed += Math.Round((decimal)_timePlayed.Value.TotalMinutes, 10);

                    if (allVarRanking != null)
                    {
                        allVarRanking.GamesPlayed++;
                        allVarRanking.PlayersCount += Players.Count();
                        allVarRanking.MinutesPlayed += Math.Round((decimal)_timePlayed.Value.TotalMinutes, 10);
                    }
                }

                db.SaveChanges();
            }
        }

        private async Task UpdateAchievements()
        {
            if (Players == null)
                return;

            using (var db = new WWCoreContext())
            {
                //check for convention
                var convention = Players.Count(x => x.PlayerRole == IRole.Cultist && !x.IsDead) >= 10;
                var beastResisted = new[] { IRole.WildChild, IRole.Cursed, IRole.Traitor }.Count(r => Players.Any(x => x.Won && x.PlayerRole == r)) == 3;

                foreach (var player in Players.Where(x => !x.Fled)) //flee / afk? no achievements for you.
                {
                    var p = GetDBPlayer(player, db);

                    if (p != null)
                    {
                        //
                        //
                        // new achievements system
                        //
                        //

                        // saving new achvs
                        BitArray newAch2 = new BitArray(200);

                        // existing achvs
                        var ach2 = p.NewAchievements == null ? new BitArray(200) : new BitArray(p.NewAchievements);

                        //calculate achievements
                        //automatically get welcome to hell
                        if (!ach2.HasFlag(AchievementsReworked.WelcomeToHell))
                            newAch2.Set(AchievementsReworked.WelcomeToHell);
                        if (!ach2.HasFlag(AchievementsReworked.WelcomeToAsylum) && GameMode == GameMode.Chaos)
                            newAch2.Set(AchievementsReworked.WelcomeToAsylum);
                        if (!ach2.HasFlag(AchievementsReworked.AlzheimerPatient) && this.Language.Name.Contains("Amnesia"))
                            newAch2.Set(AchievementsReworked.AlzheimerPatient);
                        //if (!ach2.HasFlag(AchievementsReworked.OHAIDER) && Players.Any(x => x.TeleUser.Id == Program.Para))
                        //    newAch2.Set(AchievementsReworked.OHAIDER);
                        if (!ach2.HasFlag(AchievementsReworked.SpyVsSpy) & !DbGroup.HasFlag(GroupConfig.ShowRolesDeath))
                            newAch2.Set(AchievementsReworked.SpyVsSpy);
                        if (!ach2.HasFlag(AchievementsReworked.NoIdeaWhat) & !DbGroup.HasFlag(GroupConfig.ShowRolesDeath) && this.Language.Name.Contains("Amnesia"))
                            newAch2.Set(AchievementsReworked.NoIdeaWhat);
                        if (!ach2.HasFlag(AchievementsReworked.Enochlophobia) && Players.Count == 35)
                            newAch2.Set(AchievementsReworked.Enochlophobia);
                        if (!ach2.HasFlag(AchievementsReworked.Introvert) && Players.Count == 5)
                            newAch2.Set(AchievementsReworked.Introvert);
                        if (!ach2.HasFlag(AchievementsReworked.Naughty) && this.Language.Name.Contains("NSFW"))
                            newAch2.Set(AchievementsReworked.Naughty);
                        if (!ach2.HasFlag(AchievementsReworked.Dedicated) && p.GamePlayers.Count >= 100)
                            newAch2.Set(AchievementsReworked.Dedicated);
                        if (!ach2.HasFlag(AchievementsReworked.Obsessed) && p.GamePlayers.Count >= 1000)
                            newAch2.Set(AchievementsReworked.Obsessed);
                        if (!ach2.HasFlag(AchievementsReworked.Veteran) && p.GamePlayers.Count >= 500)
                            newAch2.Set(AchievementsReworked.Veteran);
                        if (!ach2.HasFlag(AchievementsReworked.Masochist) && player.Won && player.PlayerRole == IRole.Tanner)
                            newAch2.Set(AchievementsReworked.Masochist);
                        if (!ach2.HasFlag(AchievementsReworked.Wobble) && !player.IsDead && player.PlayerRole == IRole.Drunk && Players.Count >= 10)
                            newAch2.Set(AchievementsReworked.Wobble);
                        if (!ach2.HasFlag(AchievementsReworked.Survivalist) && p.GamePlayers.Count(x => x.Survived) >= 100)
                            newAch2.Set(AchievementsReworked.Survivalist);
                        if (!ach2.HasFlag(AchievementsReworked.MasonBrother) && player.PlayerRole == IRole.Mason && !player.IsDead && Players.Count(x => x.PlayerRole == IRole.Mason && !x.IsDead) >= 2)
                            newAch2.Set(AchievementsReworked.MasonBrother);
                        if (!ach2.HasFlag(AchievementsReworked.ChangingSides) && player.ChangedRolesCount > 0 && player.Won)
                            newAch2.Set(AchievementsReworked.ChangingSides);
                        if (!ach2.HasFlag(AchievementsReworked.LoneWolf) && GameMode == GameMode.Chaos && Players.Count >= 10 && RoleHelper.WolfRoles.Contains(player.PlayerRole) && Players.GetPlayersForRoles(RoleHelper.WolfRoles, false).Count() == 1 && player.Won)
                            newAch2.Set(AchievementsReworked.LoneWolf);
                        if (!ach2.HasFlag(AchievementsReworked.Inconspicuous) && !player.HasBeenVoted & !player.IsDead)
                            newAch2.Set(AchievementsReworked.Inconspicuous);
                        if (!ach2.HasFlag(AchievementsReworked.Promiscuous) && !player.HasStayedHome & !player.HasRepeatedVisit && player.PlayersVisited.Count >= 5)
                            newAch2.Set(AchievementsReworked.Promiscuous);
                        if (!ach2.HasFlag(AchievementsReworked.DoubleShifter) && player.ChangedRolesCount - (player.ConvertedToCult ? 1 : 0) >= 2)
                            newAch2.Set(AchievementsReworked.DoubleShifter);
                        if (!ach2.HasFlag(AchievementsReworked.BrokenClock) && player.FoolCorrectSeeCount >= 2)
                            newAch2.Set(AchievementsReworked.BrokenClock);
                        if (!ach2.HasFlag(AchievementsReworked.SmartGunner) && player.PlayerRole == IRole.Gunner & player.BulletHitBaddies >= 2)
                            newAch2.Set(AchievementsReworked.SmartGunner);
                        if (!ach2.HasFlag(AchievementsReworked.CultCon) && player.PlayerRole == IRole.Cultist && !player.IsDead && convention)
                            newAch2.Set(AchievementsReworked.CultCon);
                        if (!ach2.HasFlag(AchievementsReworked.SerialSamaritan) && player.PlayerRole == IRole.SerialKiller && player.SerialKilledWolvesCount >= 3)
                            newAch2.Set(AchievementsReworked.SerialSamaritan);
                        if (!ach2.HasFlag(AchievementsReworked.CultistTracker) && player.PlayerRole == IRole.CultistHunter && player.CHHuntedCultCount >= 3)
                            newAch2.Set(AchievementsReworked.CultistTracker);
                        if (!ach2.HasFlag(AchievementsReworked.ImNotDrunk) && player.PlayerRole == IRole.ClumsyGuy && player.ClumsyCorrectLynchCount >= 3)
                            newAch2.Set(AchievementsReworked.ImNotDrunk);
                        if (!ach2.HasFlag(AchievementsReworked.WuffieCult) && player.PlayerRole == IRole.AlphaWolf && player.AlphaConvertCount >= 3)
                            newAch2.Set(AchievementsReworked.WuffieCult);
                        if (!ach2.HasFlag(AchievementsReworked.DidYouGuardYourself) && player.PlayerRole == IRole.GuardianAngel && player.GAGuardWolfCount >= 3)
                            newAch2.Set(AchievementsReworked.DidYouGuardYourself);
                        if (!ach2.HasFlag(AchievementsReworked.ThreeLittleWolves) && player.PlayerRole == IRole.Sorcerer && !player.IsDead && Players.GetPlayersForRoles(RoleHelper.WolfRoles, true).Count() >= 3)
                            newAch2.Set(AchievementsReworked.ThreeLittleWolves);
                        if (!ach2.HasFlag(AchievementsReworked.President) && player.PlayerRole == IRole.Mayor && player.MayorLynchAfterRevealCount >= 3)
                            newAch2.Set(AchievementsReworked.President);
                        if (!ach2.HasFlag(AchievementsReworked.ItWasABusyNight) && player.BusyNight)
                            newAch2.Set(AchievementsReworked.ItWasABusyNight);
                        if (!ach2.HasFlag(AchievementsReworked.StrongestAlpha) && player.StrongestAlpha)
                            newAch2.Set(AchievementsReworked.StrongestAlpha);
                        if (!ach2.HasFlag(AchievementsReworked.AmIYourSeer) && player.FoolCorrectlySeenBH)
                            newAch2.Set(AchievementsReworked.AmIYourSeer);
                        if (!ach2.HasFlag(AchievementsReworked.Trustworthy) && player.Trustworthy && !player.IsDead && player.Won)
                            newAch2.Set(AchievementsReworked.Trustworthy);
                        if (!ach2.HasFlag(AchievementsReworked.CultLeader) && player.CultLeader && !player.IsDead && player.Won)
                            newAch2.Set(AchievementsReworked.CultLeader);
                        if (!ach2.HasFlag(AchievementsReworked.DeathVillage) && Players.Count(x => x.Won) == 0)
                            newAch2.Set(AchievementsReworked.DeathVillage);
                        if (!ach2.HasFlag(AchievementsReworked.PsychopathKiller) && Players.Count >= 35 && player.PlayerRole == IRole.SerialKiller && player.Won)
                            newAch2.Set(AchievementsReworked.PsychopathKiller);
                        if (!ach2.HasFlag(AchievementsReworked.ColdAsIce) && player.FrozeHarlot)
                            newAch2.Set(AchievementsReworked.ColdAsIce);
                        if (!ach2.HasFlag(AchievementsReworked.ResistTheBeast) && beastResisted && player.Won && new[] { IRole.WildChild, IRole.Cursed, IRole.Traitor }.Contains(player.PlayerRole))
                            newAch2.Set(AchievementsReworked.ResistTheBeast);
                        if (!ach2.HasFlag(AchievementsReworked.AmIHallucinating) && player.HasSeenImpossible)
                            newAch2.Set(AchievementsReworked.AmIHallucinating);
                        if (!ach2.HasFlag(AchievementsReworked.InTheMiddleOfTheTrouble) && player.InMiddleOfTrouble)
                            newAch2.Set(AchievementsReworked.InTheMiddleOfTheTrouble);
                        if (!ach2.HasFlag(AchievementsReworked.AlcoholicsAnonymous) && player.PlayerRole == IRole.Drunk && Players.Count(x => x.PlayerRole == IRole.Drunk) >= 3)
                            newAch2.Set(AchievementsReworked.AlcoholicsAnonymous);

                        //now save
                        p.NewAchievements = ach2.Or(newAch2).ToByteArray();
                        db.SaveChanges();

                        //notify
                        var newFlags2 = newAch2.GetUniqueFlags().ToList();
                        if (newAch2.Cast<bool>().All(x => x == false)) continue;
                        var msg2 = "New Unlocks!".ToBold(TextMode.Markdown) + Environment.NewLine;
                        msg2 = newFlags2.Aggregate(msg2, (current, a) => current + $"{a.GetName().ToBold(TextMode.Markdown)}\n{a.GetDescription()}\n\n");

                        await player.Platform.SendMessageToUser(player.User, new GameMessage(msg2));
                        //Send(msg2, p.TelegramId);
                    }
                }
            }
        }

        internal async Task AddAchievement(IPlayer player, AchievementsReworked a)
        {
            using (var db = new WWCoreContext())
            {
                var p = GetDBPlayer(player, db);
                if (p != null)
                {
                    var ach = p.NewAchievements == null ? new BitArray(200) : new BitArray(p.NewAchievements);
                    if (ach.HasFlag(a)) return; //no point making another db call if they already have it
                    ach = ach.Set(a);
                    p.NewAchievements = ach.ToByteArray();
                    db.SaveChanges();

                    // Send($"Achievement Unlocked!\n{a.GetName().ToBold()}\n{a.GetDescription()}", player.Id);
                    await player.Platform.SendMessageToUser(player.User, new GameMessage($"Achievement Unlocked!\n{a.GetName().ToBold(TextMode.Markdown)}\n{a.GetDescription()}"));
                }
            }
        }
        #endregion
    }
}