using System;
using System.Linq;
using System.Threading.Tasks;

using Database;
using Shared.Commands.Actions.GameActions.NightActions;
using Shared.Enumerations;
using Shared.Helpers;
using Shared.Interfaces;

using Werewolf_Node.Helpers;
using Werewolf_Node.Models;
using static Shared.Commands.SelectionActionRequest;

using Werewolf_Node.Extensions;

namespace Werewolf_Node
{
    internal partial class Werewolf
    {
        /// <summary>
        /// An arsonist voted to burn a house
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task ArsonistBurn(ArsonistActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            if (player.PlayerRole != IRole.Arsonist)
                return;

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            if (response.Value == "Spark")
            {
                player.Choice = -2;

                await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + $" - {this.GetLocaleString("Spark")}")
                {
                    ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                });

                //if (choice == "-2" && qtype == QuestionType.Douse && player.PlayerRole == IRole.Arsonist && player.CurrentQuestion.QType == QuestionType.Douse)
                //{
                //    //Program.MessagesSent++;
                //    ReplyToCallback(query, GetLocaleString("ChoiceAccepted") + $" - {GetLocaleString("Spark")}");
                //    player.CurrentQuestion = null;
                //    return;
                //}
            }
            else
            {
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

                        await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + " - " + target.GetName(true))
                        {
                            ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                        });

                        // Let other wolves know of the players choice
                        var others = this.Players.GetPlayersForRoles(RoleHelper.WolfRoles, exceptPlayer: player);

                        foreach (var w in others)
                        {
                            await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("WolfVotedKill", player.GetName(), target.GetName())));
                        }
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
            }

            player.CurrentQuestion = null;
        }

        public async Task Chemist(ChemistActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.Chemist);
        }

        public async Task CultistConvert(CultistConvertActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            if (player.PlayerRole != IRole.Cultist)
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

                    await player.Platform.SendMessageToUser(player.Platform.UserFactory.GetUser(response.User.PlatformId, null), new GameMessage(this.GetLocaleString("NoPlayerName"))
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });
                }
                else
                {
                    // Confirm the choice of the player. This property will be used on night end.
                    player.Choice = target.PlatformId;

                    await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + " - " + target.GetName(true))
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });

                    // Let other cultists know of the players choice
                    var others = this.Players.Where(x => !x.IsDead && x.PlayerRole == IRole.Cultist && x != player);

                    foreach (var w in others)
                    {
                        await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("CultistVotedConvert", player.GetName(), target.GetName())));
                    }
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

        public async Task CultistHunt(CultistHuntActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.CultistHunter);
        }

        /// <summary>
        /// A wolf voted to eat a player
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task Eat(EatActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            // Verify the player is a wolf
            if (!RoleHelper.WolfRoles.Contains(player.PlayerRole))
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

                    await player.Platform.SendMessageToUser(player.Platform.UserFactory.GetUser(response.User.PlatformId, null), new GameMessage(this.GetLocaleString("NoPlayerName"))
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });
                }
                else
                {
                    // Confirm the choice of the player. This property will be used on night end.
                    player.Choice = target.PlatformId;

                    await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + " - " + target.GetName(true))
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });

                    // Let other wolves know of the players choice
                    var others = this.Players.GetPlayersForRoles(RoleHelper.WolfRoles, exceptPlayer: player);

                    foreach (var w in others)
                    {
                        await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("WolfVotedKill", player.GetName(), target.GetName())));
                    }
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

            // The wolf cub was killed. This night the wolves can eat 2 players.
            if (this.WolfCubKilled)
            {
                var targets = Players.Where(x => !RoleHelper.WolfRoles.Contains(x.PlayerRole) & x.PlayerRole != IRole.SnowWolf & !x.IsDead && x != player).ToList();

                var msg = this.GetLocaleString("AskEat");

                await player.Platform.SendMessageToUser(player.User, new GameMessage(msg)
                {
                    Actions = [new EatMoreActionRequest
                        {
                            Options = targets.Select(o => new Option(o.User.PlatformId.ToString(), o.User.Name)).ToList()
                        }]
                });
            }

            player.CurrentQuestion = null;
        }

        /// <summary>
        /// A wolf voted to eat a 2nd player (because the wolf cub was killed)
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task EatMore(EatMoreActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            // Verify the player is a wolf
            if (!RoleHelper.WolfRoles.Contains(player.PlayerRole))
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

                    // Let other wolves know of the players choice
                    var others = this.Players.GetPlayersForRoles(RoleHelper.WolfRoles, exceptPlayer: player);

                    foreach (var w in others)
                    {
                        await w.Platform.SendMessageToUser(w.User, new GameMessage(this.GetLocaleString("WolfVotedKill", player.GetName(), target.GetName())));
                    }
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

        public async Task GuardianAngelGuard(GuardActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.GuardianAngel);
        }

        /// <summary>
        /// The harlot chose to visit another illagers house
        /// </summary>
        /// <param name="callback"></param>
        /// <returns></returns>
        public async Task HarlotVisit(HarlotVisitActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.Harlot);
        }

        /// <summary>
        /// A seer (Seer, fool, sorcerer, oracle, ...?) chose a player to see their role
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task See(SeeActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, RoleHelper.SeerRoles);
        }

        /// <summary>
        /// The serial killer chose to kill a villager
        /// </summary>
        /// <param name="callback"></param>
        /// <returns></returns>
        public async Task SerialKiller(SerialKillerActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.SerialKiller);
        }

        public async Task SnowWolfFreeze(SnowWolfFreezeActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.SnowWolf);
        }

        public async Task Thief(ThiefActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.Thief);
        }
    }
}
