using Database;
using Shared.Commands.Actions.GameActions;
using Shared.Enumerations;
using Shared.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using Werewolf_Node.Extensions;
using Werewolf_Node.Helpers;
using Werewolf_Node.Models;
using static Shared.Commands.SelectionActionRequest;

namespace Werewolf_Node
{
    internal partial class Werewolf
    {
        /// <summary>
        /// Votes to lynch a player
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public async Task Lynch(LynchActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            IPlayer target = null;

            if (String.IsNullOrWhiteSpace(response.Value))
                return; // Lynch does not have a skip option?

            // Get the target
            var targetId = Convert.ToInt64(response.Value);

            if (player.PlayerRole == IRole.ClumsyGuy)
            {
                if (Random.Shared.Next(100) < 50)
                {
                    //pick a random target
                    var clumsy = await ChooseRandomPlayerId(player, false);

                    if (targetId == clumsy)
                        player.ClumsyCorrectLynchCount++;

                    targetId = clumsy;
                }
                else
                {
                    player.ClumsyCorrectLynchCount++;
                }
            }

            target = this.Players.FirstOrDefault(x => x.PlatformId == targetId);

            if (target == null)
                return; // TODO: Set choice to -1 to ignore idle? Target should lever be null though.

            player.CurrentQuestion = null;
            player.Choice = targetId;

            if (!this.DbGroup.HasFlag(GroupConfig.EnableSecretLynch))
            {
                var msg = this.GetLocaleString("PlayerVotedLynch", player.GetName(), target.GetName());
                SendWithQueue(msg);
            }
            else
            {
                var msg = this.GetLocaleString("PlayerVoteCounts", Players.Count(x => !x.IsDead && x.Choice != 0), Players.Count(x => !x.IsDead));
                SendWithQueue(msg);
            }

            if (this.NoOneCastLynch)
            {
                player.FirstStone++;
                this.NoOneCastLynch = false;
            }

            if (player.FirstStone == 5)
                await AddAchievement(player, AchievementsReworked.FirstStone);

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + " - " + target.GetName(true))
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });
        }

        public async Task CupidFirstPick(CupidFirstPickActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            // Verify the player is a seer type role
            if (player.PlayerRole != IRole.Cupid)
                return;

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            // Get the target
            var targetId = Convert.ToInt64(response.Value);
            IPlayer target = this.Players.FirstOrDefault(x => x.PlatformId == targetId);

            if (target == null)
            {
                // Invalid target

                await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("NoPlayerName"))
                {
                    ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                });

                return;
            }

            target.InLove = true;

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + $" - {target.GetName(true)}")
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });

            if (target == player)
                await AddAchievement(player, AchievementsReworked.SelfLoving);

            var targets = this.Players.Where(x => !x.IsDead && x != target).ToList();

            var msg = this.GetLocaleString("AskCupid2");

            var followupMessage = await player.Platform.SendMessageToUser(player.User, new GameMessage(msg)
            {
                Actions = [new CupidSecondPickActionRequest
                {
                    Options = targets.Select(o => new Option(o.User.PlatformId.ToString(), o.User.Name)).ToList()
                }]
            });

            player.Choice = -1;
            player.CurrentQuestion = new(followupMessage);
        }

        public async Task CupidSecondPick(CupidSecondPickActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            // Verify the player is a seer type role
            if (player.PlayerRole != IRole.Cupid)
                return;

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            // Get the target
            var targetId = Convert.ToInt64(response.Value);
            IPlayer target = this.Players.FirstOrDefault(x => x.PlatformId == targetId);

            if (target == null)
            {
                // Invalid target

                await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("NoPlayerName"))
                {
                    ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                });

                return;
            }

            var firstLover = this.Players.FirstOrDefault(x => x.InLove);

            if (firstLover == null)
                return;

            firstLover.LoverId = target.PlatformId;
            target.InLove = true;
            target.LoverId = firstLover.PlatformId;

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted") + $" - {target.GetName(true)}")
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });

            player.Choice = -1;
            player.CurrentQuestion = null;

            if (target == player)
                await AddAchievement(player, AchievementsReworked.SelfLoving);
        }

        public async Task DoppelGangerRoleModel(DoppelgangerActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            // Verify the player is a seer type role
            if (player.PlayerRole != IRole.Doppelgänger)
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

                    await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("NoPlayerName"))
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });
                }
                else
                {
                    // Confirm the choice of the player. This property will be used on night end.
                    player.RoleModel = target.PlatformId;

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

            player.Choice = -1; // Choice property not used wild childs
            player.CurrentQuestion = null;
        }

        public async Task MayorReveal(MayorRevealActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            if (player.PlayerRole != IRole.Mayor)
                return;

            if (player.HasUsedAbility)
                return; // Player has already revealed himself before

            if (response.Value != "reveal")
                return; // Shouldn't happen?

            player.HasUsedAbility = true;

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted"))
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });

            SendWithQueue(this.GetLocaleString("MayorReveal", player.GetName()));
        }

        public async Task PacifistPeace(PacifistPeaceActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            if (player.PlayerRole != IRole.Pacifist)
                return;

            if (player.HasUsedAbility)
                return; // Player has already used his ability before

            if (response.Value != "peace")
                return; // Shouldn't happen?

            player.HasUsedAbility = true;
            this.PacifistUsed = true;
            this.DoubleLynch = false; // peace overrides trouble

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted"))
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });

            SendWithQueue(this.GetLocaleString("PacifistNoLynch", player.GetName()));
        }

        public async Task WildChildRoleModel(WildChildRoleModelActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            // Verify the player is a seer type role
            if (player.PlayerRole != IRole.WildChild)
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

                    await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("NoPlayerName"))
                    {
                        ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
                    });
                }
                else
                {
                    // Confirm the choice of the player. This property will be used on night end.
                    player.RoleModel = target.PlatformId;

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

            player.Choice = -1; // Choice property not used wild childs
            player.CurrentQuestion = null;
        }
    }
}
