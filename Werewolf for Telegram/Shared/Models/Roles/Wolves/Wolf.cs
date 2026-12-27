using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Wolves
{
    public class Wolf : PlayerRole
    {
        public override IRole RoleValue => IRole.Wolf;
        public override Team Team => Team.Wolf;
    }
}
