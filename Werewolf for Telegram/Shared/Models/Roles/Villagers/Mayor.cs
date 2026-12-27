using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Mayor : PlayerRole
    {
        public override IRole RoleValue => IRole.Mayor;
        public override Team Team => Team.Village;
    }
}
