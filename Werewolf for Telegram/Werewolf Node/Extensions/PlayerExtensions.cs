using Werewolf.Interfaces;
using Werewolf.Node.Models;

namespace Werewolf.Node.Extensions
{
    internal static class PlayerExtensions
    {
        internal static void Reset(this IPlayer player)
        {
            if (player.BeingVisitedSameNightCount >= 3)
                player.BusyNight = true;

            player.Choice = 0;
            player.Choice2 = 0;
            player.CurrentQuestion = null;
            player.ActionCompleted = false;
            player.Votes = 0;
            player.DiedLastNight = false;
            player.KilledLastNight = 0;
            player.VisitingSameNightCount = 0;
            player.WasSavedLastNight = false;
            player.BeingVisitedSameNightCount = 0;
            player.HasShotHunterAttackerThisNight = false;
        }
    }
}
