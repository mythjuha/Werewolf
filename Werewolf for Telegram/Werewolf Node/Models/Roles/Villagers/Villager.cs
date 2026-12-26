using Werewolf.Enumerations;
using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class Villager : PlayerRole
    {
        internal override IRole RoleValue => IRole.Villager;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;
    }
}
