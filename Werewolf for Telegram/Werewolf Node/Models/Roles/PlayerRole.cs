using System.Collections.Generic;
using System.Threading.Tasks;

using Werewolf.Enumerations;

using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Models.Roles
{
    /// <summary>
    /// Not in use yet, still working on this
    /// </summary>
    internal abstract class PlayerRole
    {
        protected static string Description { get; set; }
        protected static string RoleInfo { get; set; }

        internal abstract IRole RoleValue { get; }
        internal IPlayer Player { get; set; }
        internal abstract Team Team { get; set; }
        internal abstract DayActionOrder? DayActionOrder { get; }
        internal abstract NightActionOrder? NightActionOrder { get; }

        internal virtual Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task NightInitialization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        internal virtual Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        internal virtual Task NightFinalization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        internal virtual Task SendFirstDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task PerformDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }
    }
}
