using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Wolves
{
    public class SnowWolf : PlayerRole
    {
        public override IRole RoleValue => IRole.SnowWolf;
        public override Team Team => Team.Wolf;
    }
}
