using Shared;
using Shared.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace Werewolf_Node
{
    internal partial class Werewolf
    {
        /// <summary>
        /// Resets all player questions and choices so the game can go into the next round
        /// </summary>
        public void SkipVote()
        {
            foreach (var p in Players.Where(x => x.Choice == 0))
            {
                p.CurrentQuestion = null;
                p.Choice = -1;
            }
        }

        public async Task Kill()
        {
            //forces game to exit
            try
            {
                if (this.State == GameState.Joining) //try to remove the joining button...
                {
                    await this.RemoveJoinMessages();
                }
            }
            catch
            {
                //ignored
            }

            Node.RemoveGame(this);
            await this.Platform.SendMessageToChannel(this.Channel, new GameMessage("Game removed"));
        }
    }
}
