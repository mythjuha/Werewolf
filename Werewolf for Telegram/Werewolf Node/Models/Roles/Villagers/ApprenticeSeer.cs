using Shared.Enumerations;
using Werewolf_Node.Enumerations;

namespace Werewolf_Node.Models.Roles.Villagers
{
    internal class ApprenticeSeer : PlayerRole
    {
        internal override IRole RoleValue => IRole.ApprenticeSeer;
        internal override Team Team { get; set; } = Team.Village;

        internal override DayActionOrder? DayActionOrder => null;
        internal override NightActionOrder? NightActionOrder => null;
    }
}
