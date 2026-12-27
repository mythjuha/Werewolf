using Werewolf.Enumerations;

namespace Werewolf.Models.Roles
{
    public class Arsonist : PlayerRole
    {
        public override IRole RoleValue => IRole.Arsonist;
        public override Team Team => Team.Arsonist;
    }
}
