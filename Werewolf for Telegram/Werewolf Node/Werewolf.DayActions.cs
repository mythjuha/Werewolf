using System.Linq;
using System.Threading.Tasks;

using Database;
using Shared.Commands.Actions.GameActions.DayActions;
using Shared.Enumerations;
using Shared.Interfaces;
using Werewolf_Node.Extensions;
using Werewolf_Node.Helpers;

namespace Werewolf_Node
{
    internal partial class Werewolf
    {

        public async Task BlacksmithSpreadSilver(BlackSmithActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            if (player.PlayerRole != IRole.Blacksmith)
                return;

            if (player.HasUsedAbility)
                return; // Player has already used his ability before

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            if (response.Value == "yes")
            {
                player.HasUsedAbility = true;
                this.SilverSpread = true;
                SendWithQueue(this.GetLocaleString("BlacksmithSpreadSilver", player.GetName()));
            }

            player.CurrentQuestion = null;

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted"))
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });
        }

        public async Task Chef(ChefActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.Chef);
        }

        public async Task Detective(DetectiveActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.Detective);
        }

        public async Task Gunner(GunnerActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.Gunner);
        }

        public async Task Pumpkin(PumpkinActionResponseCallback response)
        {
            await this.PerformBasicTargetSelection(response, IRole.Spumpkin);
        }

        public async Task Sandman(SandmanActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            if (player.PlayerRole != IRole.Sandman)
                return;

            if (player.HasUsedAbility)
                return; // Player has already used his ability before

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            if (response.Value == "yes")
            {
                player.HasUsedAbility = true;
                this.SandmanSleep = true;
                SendWithQueue(this.GetLocaleString("SandmanSleepAll", player.GetName()));
            }

            player.CurrentQuestion = null;

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted"))
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });          
        }

        public async Task TroubleMaker(TroubleMakerActionResponseCallback response)
        {
            var player = this.Players.FirstOrDefault(x => x.User.Equals(response.User) && !x.IsDead);

            if (player == null)
                return;

            if (player.PlayerRole != IRole.Troublemaker)
                return;

            if (player.HasUsedAbility)
                return; // Player has already used his ability before

            if (player?.CurrentQuestion?.Action?.GetType() != response.RequestType)
                return; // Player has no current action or the action does not match the response

            if (response.Value == "yes")
            {
                player.HasUsedAbility = true;
                this.DoubleLynch = true;
                this.PacifistUsed = false; // trouble overrides peace
                SendWithQueue(this.GetLocaleString("TroublemakerDoubleLynch", player.GetName()));
            }

            player.CurrentQuestion = null;

            await player.Platform.SendMessageToUser(player.User, new GameMessage(this.GetLocaleString("ChoiceAccepted"))
            {
                ReplySource = this.Platform.CallbackSourceFactory.DeserializeSource(response.Source)
            });
        }
    }
}
