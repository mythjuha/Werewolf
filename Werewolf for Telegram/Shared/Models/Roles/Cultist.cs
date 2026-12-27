using Werewolf.Enumerations;

namespace Werewolf.Models.Roles
{
    public class Cultist : PlayerRole
    {
        public override IRole RoleValue => IRole.Cultist;
        public override Team Team => Team.Cult;
    }
}
