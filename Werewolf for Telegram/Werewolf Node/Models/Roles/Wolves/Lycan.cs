using Shared.Enumerations;
using Werewolf_Node.Enumerations;

namespace Werewolf_Node.Models.Roles.Wolves
{
    internal class Lycan : WolfBaseRole
    {
        internal override IRole RoleValue => IRole.Lycan;
        internal override Team Team { get; set; } = Team.Wolf;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Wolves;
    }
}
