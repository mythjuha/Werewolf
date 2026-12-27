using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Wolves
{
    public class Sorcerer : PlayerRole
    {
        public override IRole RoleValue => IRole.Sorcerer;
        public override Team Team => Team.Wolf;
    }
}
