using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Werewolf.Enumerations;
using Werewolf.Helpers;
using Werewolf.Models;

namespace Werewolf.Node.Models.Roles
{
    /// <summary>
    /// Interface only implemented by the GameRole<T> class, but to allows the 
    /// classes to be used by methods without needing to know the generic parameter
    /// </summary>
    internal interface IGameRole
    {
        IRole RoleValue { get; }

        Team Team { get; set; }

        IPlayer Player { get; set; }

        DayActionOrder? DayActionOrder { get; }
        NightActionOrder? NightActionOrder { get; }

        String GetRoleInfo(Game game);

        Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players);

        Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players);

        Task NightInitialization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData);

        Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData);

        Task NightFinalization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData);

        Task SendFirstDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players);

        Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players);

        Task PerformDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players);
    }

    /// <summary>
    /// Wraps the default GameRole classes with game specific functions
    /// </summary>
    /// <typeparam name="T"></typeparam>
    internal abstract class GameRole<T>: IGameRole
        where T : PlayerRole, new()
    {
        private static readonly T BaseRole = new();

        public IRole RoleValue => BaseRole.RoleValue;

        public Team Team { get; set; } = BaseRole.Team;

        public IPlayer Player { get; set; }

        public virtual String GetRoleInfo(Game game)
        {
            return LanguageHelper.GetLocaleString($"RoleInfo{BaseRole.GetType().Name}", game.Language, game.FallbackLanguage);
        }

        public abstract DayActionOrder? DayActionOrder { get; }
        public abstract NightActionOrder? NightActionOrder { get; }

        public virtual Task SendFirstNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        public virtual Task SendNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        public virtual Task NightInitialization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        public virtual Task PerformNightAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        public virtual Task NightFinalization(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players, NightData nightData)
        {
            return Task.CompletedTask;
        }

        public virtual Task SendFirstDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        public virtual Task SendDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }

        public virtual Task PerformDayAction(Game game, IPlayer currentPlayer, IEnumerable<IPlayer> players)
        {
            return Task.CompletedTask;
        }
    }
}
