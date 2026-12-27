using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Augur : PlayerRole
    {
        public override IRole RoleValue => IRole.Augur;
        public override Team Team => Team.Village;     
    }
}
