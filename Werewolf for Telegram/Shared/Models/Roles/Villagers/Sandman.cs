using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Sandman : PlayerRole
    {
        public override IRole RoleValue => IRole.Sandman;
        public override Team Team => Team.Village;
    }
}
