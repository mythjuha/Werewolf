using Werewolf.Enumerations;
using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Models.Roles.Wolves
{
    internal class WolfCub : WolfBaseRole
    {
        internal override IRole RoleValue => IRole.WolfCub;
        internal override Team Team { get; set; } = Team.Wolf;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Wolves;
    }
}
