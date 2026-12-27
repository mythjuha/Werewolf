using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class ApprenticeSeer : PlayerRole
    {
        public override IRole RoleValue => IRole.ApprenticeSeer;
        public override Team Team => Team.Village;
    }
}
