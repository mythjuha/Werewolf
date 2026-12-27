using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Prince : PlayerRole
    {
        public override IRole RoleValue => IRole.Prince;
        public override Team Team => Team.Village;
    }
}
