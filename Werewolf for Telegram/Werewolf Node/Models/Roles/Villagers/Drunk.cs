using Shared.Enumerations;
using Werewolf_Node.Enumerations;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class Drunk : PlayerRole
    {
        internal override IRole RoleValue => IRole.Drunk;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;
    }
}
