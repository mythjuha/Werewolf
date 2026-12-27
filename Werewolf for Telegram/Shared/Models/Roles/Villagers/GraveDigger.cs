using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class GraveDigger : PlayerRole
    {
        public override IRole RoleValue => IRole.GraveDigger;
        public override Team Team => Team.Village;
    }
}
