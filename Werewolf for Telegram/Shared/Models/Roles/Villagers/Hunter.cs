using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Hunter : PlayerRole
    {
        public override IRole RoleValue => IRole.Hunter;
        public override Team Team => Team.Village;
    }
}
