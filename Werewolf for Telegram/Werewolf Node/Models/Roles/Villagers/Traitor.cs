using Werewolf.Enumerations;
using Werewolf.Models.Roles.Villagers;
using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class TraitorGameRole : GameRole<Traitor>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;
    }
}
