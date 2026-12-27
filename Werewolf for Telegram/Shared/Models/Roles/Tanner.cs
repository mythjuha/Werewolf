using Werewolf.Enumerations;

namespace Werewolf.Models.Roles
{
    public class Tanner : PlayerRole
    {
        public override IRole RoleValue => IRole.Tanner;
        public override Team Team => Team.Tanner;
    }
}
