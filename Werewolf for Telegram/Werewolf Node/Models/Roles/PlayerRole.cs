using System.Collections.Generic;
using System.Threading.Tasks;

using Shared.Enumerations;

using Werewolf_Node.Enumerations;

namespace Werewolf_Node.Models.Roles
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

        internal virtual Task SendFirstNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task SendNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task NightInitialization(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        internal virtual Task PerformNightAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        internal virtual Task NightFinalization(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        internal virtual Task SendFirstDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task SendDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        internal virtual Task PerformDayAction(Werewolf game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }
    }
}
