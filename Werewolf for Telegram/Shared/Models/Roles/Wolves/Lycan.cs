using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Wolves
{
    public class Lycan : PlayerRole
    {
        public override IRole RoleValue => IRole.Lycan;
        public override Team Team => Team.Wolf;
    }
}
