using System;
using System.Linq;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using Werewolf;
using Werewolf.Commands;
using Werewolf.Commands.GameCommands;
using Werewolf.Control.Extensions;
using Werewolf.Control.Helpers;
using Werewolf.Control.Models;
using Werewolf.Database;
using Werewolf.Database.Helpers;
using Werewolf.Extensions;
using Werewolf.Helpers;
using Werewolf.Interfaces;

namespace Werewolf.Control
{
    internal partial class Bot: 
        IGameCommandListener<StartGameCommand>,
        IGameCommandListener<JoinButtonRequestCommand>,
        IGameCommandListener<JoinGameCommand>, 
        IGameCommandListener<ForceStartCommand>,
        IGameCommandListener<ExtendCommand>,
        IGameCommandListener<FleeCommand>,
        IGameCommandListener<PlayerListRequestCommand>,
        IGameCommandListener<NotifyNextGameCommand>
    {
		public async Task ProcessCommand(StartGameCommand command, IGamePlatform platform)
		{
            if (Control.MaintenanceMode)
            {
                await platform.SendMessageToChannel(command.Channel, new GameMessage("Sorry, we are about to start maintenance.  Please check @greywolfdev for more information.")
                {
                    ReplySource = command.Source
                });

                return;
            }

            //if (update.Message.Chat.Type == ChatType.Private)
            //{
            //    //PM....  can't do that here
            //    Send(GetLocaleString("StartFromGroup", GetLanguage(update.Message.From.Id)), update.Message.Chat.Id);
            //    return;
            //}

            Group grp;

            using (var db = new WWCoreContext())
            {
                grp = db.GetChannelGroup(command.Channel, true, "StartGame");
                grp.Name = command.Channel.Name;
                grp.BotInGroup = true;

                if (grp.CreatedBy == "BAN")
                {
                    // Channel/Server is banned from using the bot. Leave it.
                    await platform.LeaveChannel(command.Channel);
                    return;
                }

                // TODO: Telegram specific option? 'Chat usernames' are simple @names that an be used to find a public chat
                /*
                grp.UserName = startedBy.Username;
                // If they have a public link (username), save it
                if (!String.IsNullOrEmpty(update.Message.Chat.Username))
                    grp.GroupLink = "https://t.me/" + update.Message.Chat.Username;

                //if they had a public link (username), but don't anymore, remove it
                else if (grp.GroupLink != null && !grp.GroupLink.Contains("/joinchat/") && !grp.GroupLink.Contains("/+"))
                    grp.GroupLink = null;

                //remove usernames & links from the other groups that have the same username in the db
                if (grp.UserName != null)
                {
                    var sameusername = db.Groups.Where(x => x.UserName == update.Message.Chat.Username && x.GroupId != update.Message.Chat.Id);
                    foreach (var g in sameusername)
                    {
                        g.UserName = null;
                        g.GroupLink = null;
                    }
                }
                */
                db.SaveChanges();

                //check nodes to see if player is in a game
                var game = GetPlayerGame(command.User);

                if (game != null) // && game.GroupId != channel.Id)
                {
                    //player is already in a game, and alive, ignore the start game request
                    await platform.SendMessageToChannel(command.Channel, new GameMessage(LanguageHelper.GetLocaleString("AlreadyInGame", grp?.Language ?? "English", game.ChannelName.ToBold()))
                    {
                        ReplySource = command.Source
                    });

                    return;
                }

                // Check for an existing game in the channel
                game = GetChannelGame(command.Channel);

                if (game != null)
                {
                    // Already an active game in the current channel, show the join button instead
                    var buttonRequestCommand = new JoinButtonRequestCommand()
                    {
                        Channel = command.Channel,
                        Platform = command.Platform,
                        User = command.User,
                        Source = command.Source
                    };

                    await this.ProcessActionResponse(buttonRequestCommand, buttonRequestCommand.GetMessage());

                    return;
                }

                //no game found, start one
                var node = this.GetBestAvailableNode();

                if (node != null)
                {
                    node.StartGame(command, platform); //, channel, createdBy, gameMode, callback, source);

                    //notify waiting players
                    var groupName = command.Channel.Name.ToBold();

                    /*
                    // TODO: Telegram specific option? 'Chat usernames' are simple @names that an be used to find a public chat
                    if (update.Message.Chat.Username != null)
                        groupName += $" @{update.Message.Chat.Username}";
                    else if (grp.GroupLink != null)
                        groupName = $"<a href=\"{grp.GroupLink}\">{update.Message.Chat.Title}</a>";
                    */

                    await db.Entry(grp).Collection(o => o.NotifyPlayers).LoadAsync();

                    foreach (var p in grp.NotifyPlayers.ToList())
                    {
                        await platform.SendMessageToUser(platform.UserFactory.GetUser(p.PlatformId, null), new GameMessage(LanguageHelper.GetLocaleString("NotifyNewGame", grp.Language, groupName)));
                        await Task.Delay(500);
                    }

                    // We'll clear on actual start, not on creation, so that if the game fails to start, they can still be notified of the next game
                    //grp.NotifyPlayers.Clear(); // Clear the list after notifying all players

                    db.SaveChanges();
                }
                else
                {
                    await platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("NoNodes", grp.Language))
                    {
                        ReplySource = command.Source
                    });
                }
            }
        }

        public async Task ProcessCommand(JoinGameCommand command, IGamePlatform platform)
        {
            //if (u.Message.Chat.Type == ChatType.Private && u.Message.From != null)
            //{
            using (var db = new WWCoreContext())
            {
                var p = db.GetPlayer(command.User);

                if (p == null)
                {
                    p = new Player
                    {
                        UserName = command.User.Name,
                        Name = command.User.Name, // (usr.FirstName + " " + usr.LastName).Trim(), // TODO: What about the differences between username, name, firstname, lastname, displayname, etc ... ?
                        Platform = platform.PlatformName,
                        PlatformId = command.User.PlatformId,
                        Language = "English"
                    };

                    db.Players.Add(p);
                    db.SaveChanges();
                    //p = GetDBPlayer(u.Message.From.Id, db, platform); // Why is this needed?
                }
#if RELEASE
                        p.HasPM = true;
#elif RELEASE2
                        p.HasPM2 = true;
#elif BETA
                        p.HasDebugPM = true;
#endif
                db.SaveChanges();

                //if (String.IsNullOrEmpty(args[1]))
                //{
                //    var msg = $"Hi there! I'm @{StaticBot.Me.Username}, and I moderate games of Werewolf." +
                //              $"\nJoin the main group @werewolfgame, or to find a group to play in, you can use /grouplist." +
                //              $"\nFor role information, use /rolelist." +
                //              $"\nIf you want to set your default language, use /setlang." +
                //              $"\nBe sure to stop by <a href=\"https://telegram.me/greywolfsupport\">Werewolf Support</a> for any questions, and subscribe to @greywolfdev for updates from the developer." +
                //              $"\nMore infomation can be found <a href=\"https://www.tgwerewolf.com/?referrer=start\">here</a>!";
                //    StaticBot.SendMessageToChannel(msg, u.Message.Chat.Id);
                //    return;
                //}

                //if (args[1] == "donatetg")
                //{
                //    GetDonationInfo(m: u.Message);
                //    return;
                //}

                //if (args[1] == "donatetgnew")
                //{
                //    GetDonationInfoNew(m: u.Message);
                //    return;
                //}

                //if (args[1] == "xsolla")
                //{
                //    GetXsollaLink(m: u.Message);
                //    return;
                //}

                //if (args[1].StartsWith("join") && args[1].Length == 48) // 4 "join" + 22 node id + 22 game id
                //{
                //okay, they are joining a game.
                //string nodeid = "";
                //string gameid = "";


                // make sure they are member and are able to play (not muted/restricted/...)
                // TODO: Layout the different possiblities and checks that need to happen on both Telegram and Discord, and put these in a platform independent call
                //try
                //{
                //    chatmember = StaticBot.Api.GetChatMemberAsync(game.ChannelId, u.Message.From.Id).Result;
                //}
                //catch
                //{
                //    return;
                //}
                //if (chatmember == null) // if we fail to determine their chatmember status, just let them try again
                //    return;

                //if ((chatmember is ChatMemberAdministrator cma && cma.IsAnonymous) || (chatmember is ChatMemberOwner cmo && cmo.IsAnonymous))
                //{
                //    StaticBot.SendMessageToChannel(GetLocaleString("ExitAnonymousMode", GetLanguage(u.Message.From.Id)), u.Message.Chat.Id);
                //    return;
                //}

                //var canSend = (chatmember as ChatMemberRestricted)?.CanSendMessages;

                //if (chatmember.Status == ChatMemberStatus.Left || chatmember.Status == ChatMemberStatus.Kicked || (chatmember.Status == ChatMemberStatus.Restricted && !(canSend ?? true)))
                //{
                //    StaticBot.SendMessageToChannel(
                //        GetLocaleString("NotMember", GetLanguage(u.Message.From.Id), game.ChatGroup.ToBold()),
                //        u.Message.Chat.Id);
                //    return;
                //}

                Node node = null;
                GameInfo game = null;
                ChatMember chatmember = null;

                try
                {
                    lock (this.Nodes)
                    {
                        game = this.GetChannelGame(command.Channel);

                        if (game == null)
                        {
                            // No game active

                            //Bot.Send($"{u.Message.From.Id} (@{u.Message.From.Username ?? ""}) found node with guid {n.ToString()} but not the game {g.ToString()}", -1001098399855);

                            return;
                        }

                        var playerGame = this.GetPlayerGame(command.User);

                        if (playerGame != null)
                        {
                            if (playerGame == game)
                            {
                                // do nothing, they are in the game, they are just being spammy
                                return;
                            }

                            // they are in game in another group, can't join here
                            // Do not wait for the task to complete. Release the lock ASAP.
                            command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("AlreadyInGame", p.Language ?? "English", game.ChannelName.ToBold()))
                            {
                                ReplySource = command.Source
                            });

                            return;
                        }

                        node = this.GetGameNode(game);

                        if (node == null)
                        {
                            // Game not connected to a node

                            //Bot.Send($"{u.Message.From.Id} (@{u.Message.From.Username ?? ""}) didn't find node with guid {n.ToString()} while attempting to play in {g.ToString()}", -1001098399855);

                            return;
                        }

                        game.Users.Add(command.User.PlatformId);
                    }

                    // Forward the message to the node
                    await this.ProcessActionResponse(command, command.GetMessage());

                    //var json = JsonSerializer.Serialize(new JoinGameCommandMessage(gameId: game.Guid, source: command.Source).Configure(command.User, command.Channel));
                    //node.Broadcast(json);
                }
                catch (AggregateException e)
                {
                    var ex = e.InnerExceptions[0];

                    while (ex.InnerException != null)
                        ex = ex.InnerException;

                    var errorMessage = $"Error in START:\n" +
                         //$"{u.Message.Text}\n" +
                         $"Node: {node.ClientId}\n" +
                         $"Game: {game.Id}\n" +
                         $"Found Node: {node?.ClientId}\n" +
                         $"Found Game: {game?.Id}\n" +
                         $"Chat Member Status: {chatmember?.Status.ToString() ?? "NULL"}\n" +
                         $"{ex.Message}\n{ex.StackTrace}";

                    await platform.SendMessageToChannel(command.Channel, new GameMessage(ex.Message));
                    await platform.SendMessageToChannel(platform.ErrorChannel, new GameMessage(errorMessage));

                }
                catch (Exception ex)
                {
                    while (ex.InnerException != null)
                        ex = ex.InnerException;

                    var errorMessage = $"Error in START:\n" +
                         //$"{u.Message.Text}\n" +
                         $"Node: {node.ClientId}\n" +
                         $"Game: {game.Id}\n" +
                         $"Found Node: {node?.ClientId}\n" +
                         $"Found Game: {game?.Id}\n" +
                         $"Chat Member Status: {chatmember?.Status.ToString() ?? "NULL"}\n" +
                         $"{ex.Message}\n{ex.StackTrace}";

                    await platform.SendMessageToChannel(command.Channel, new GameMessage(ex.Message));
                    await platform.SendMessageToChannel(platform.ErrorChannel, new GameMessage(errorMessage));
                }
            }
            //}
            //}
        }

        public Task ProcessCommand(ForceStartCommand command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public async Task ProcessCommand(ExtendCommand command, IGamePlatform platform)
        {
            var isadmin = await UpdateHelper.IsChannelAdmin(command.User, command.Channel) || UpdateHelper.IsGlobalAdmin(command.User);

            if (command.Seconds == null)
                command.Seconds = 30;

            using (var db = new WWCoreContext())
            {
                var grp = db.GetChannelGroup(command.Channel);

                if (!isadmin && (!grp.HasFlag(GroupConfig.AllowExtend) || command.Seconds < 0))
                {
                    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("GroupAdminOnly"))
                    {
                        ReplySource = command.Source
                    });

                    return;
                }

                Int32 maxextend = grp.MaxExtend ?? Settings.MaxExtend;
                command.Seconds = Math.Abs(command.Seconds.Value) > maxextend ? maxextend * Math.Sign(command.Seconds.Value) : command.Seconds.Value;
            }

            var callback = command.GetMessage();
            callback.IsAdmin = isadmin;

            await this.ProcessActionResponse(command, callback);
        }

        public Task ProcessCommand(FleeCommand command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());

            //var id = update.Message.Chat.Id;

            ////check nodes to see if player is in a game
            //var node = GetPlayerNode(update.Message.From.Id);
            //var game = GetGroupNodeAndGame(update.Message.Chat.Id);

            //if (game != null || node != null)
            //{
            //    //try grabbing the game again...
            //    if (node != null)
            //        game = node.Games.FirstOrDefault(x => x.Users.Contains(update.Message.From.Id));

            //    if (game?.Users.Contains(update.Message.From.Id) ?? false)
            //    {
            //        game?.RemovePlayer(update);

            //        return;
            //    }
            //    if (node != null)
            //    {
            //        //there is a game, but this player is not in it
            //        Send(GetLocaleString("NotPlaying", GetLanguage(id)), id);
            //    }
            //}
            //else
            //{
            //    Send(GetLocaleString("NoGame", GetLanguage(id)), id);
            //}
        }

        public Task ProcessCommand(JoinButtonRequestCommand command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public Task ProcessCommand(PlayerListRequestCommand command, IGamePlatform platform)
        {
            return this.ProcessActionResponse(command, command.GetMessage());
        }

        public async Task ProcessCommand(NotifyNextGameCommand command, IGamePlatform platform)
        {
            using (var db = new WWCoreContext())
            {
                var grp = db.GetChannelGroup(command.Channel);
                var player = db.GetPlayer(command.User);

                if (grp == null)
                {
                    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("GroupNotFound", player.Language))
                    {
                        ReplySource = command.Source
                    });

                    return;
                }

                grp.Name = command.Channel.Name;
                grp.BotInGroup = true;

                if (grp.CreatedBy == "BAN")
                {
                    // Channel/Server is banned from using the bot. Leave it.
                    await platform.LeaveChannel(command.Channel);
                    return;
                }

                if (command.Cancel)
                {
                    grp.NotifyPlayers.Remove(player);
                    db.SaveChanges();

                    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("DeletedFromWaitList", player.Language, grp.Name.ToBold()))
                    {
                        ReplySource = command.Source
                    });

                    return;
                }

                //check nodes to see if player is in a game
                var game = GetChannelGame(command.Channel);

                if (game != null && game.Users.Contains(command.User.PlatformId))
                {
                    //player is already in a game, and alive
                    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("AlreadyInGame"))
                    {
                        ReplySource = command.Source
                    });

                    return;
                }

                var stopNotifyButton = new NotifyNextGameAction(LanguageHelper.GetLocaleString("Cancel", grp.Language), "❌")
                {
                    Parameters = [command.Channel.Id, "cancel"]
                };

                await db.Entry(player).Collection(o => o.NotifyGroups).LoadAsync();

                if (player.NotifyGroups.Contains(grp))
                {
                    await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("AlreadyOnWaitList", grp.Language, grp.Name.ToBold()))
                    {
                        ReplySource = command.Source,
                        Actions = [stopNotifyButton]
                    });

                    return;

                    //Send(GetLocaleString("AlreadyOnWaitList", grp.Language, grp.Name.ToBold()),
                    //    update.Message.From.Id, customMenu: button);
                }

                player.NotifyGroups.Add(grp);

                //db.ExecuteSql(
                //    $"INSERT INTO NotifyGame VALUES ({update.Message.From.Id}, {id})");
                db.SaveChanges();
                //Send(GetLocaleString("AddedToWaitList", grp.Language, grp.Name.ToBold()),
                //    update.Message.From.Id, customMenu: button);

                await command.User.Platform.SendMessageToUser(command.User, new GameMessage(LanguageHelper.GetLocaleString("AddedToWaitList", grp.Language, grp.Name.ToBold()))
                {
                    ReplySource = command.Source,
                    Actions = [stopNotifyButton]
                });

                return;
            }
        }
    }
}
