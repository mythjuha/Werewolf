using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Cupid : PlayerRole
    {
        public override IRole RoleValue => IRole.Cupid;
        public override Team Team => Team.Village;
    }
}
