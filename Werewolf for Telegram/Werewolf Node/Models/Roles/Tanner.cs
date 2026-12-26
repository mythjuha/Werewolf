using Werewolf.Enumerations;
using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Models.Roles
{
    internal class Tanner : PlayerRole
    {
        internal override IRole RoleValue => IRole.Tanner;
        internal override Team Team { get; set; } = Team.Tanner;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;
    }
}
