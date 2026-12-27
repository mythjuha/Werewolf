using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Wolves
{
    public class AlphaWolf : PlayerRole
    {
        public override IRole RoleValue => IRole.AlphaWolf;
        public override Team Team => Team.Wolf;
    }
}
