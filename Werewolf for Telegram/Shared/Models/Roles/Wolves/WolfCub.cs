using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Wolves
{
    public class WolfCub : PlayerRole
    {
        public override IRole RoleValue => IRole.WolfCub;
        public override Team Team => Team.Wolf;
    }
}
