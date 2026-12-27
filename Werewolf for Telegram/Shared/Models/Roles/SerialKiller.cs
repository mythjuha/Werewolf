using Werewolf.Enumerations;

namespace Werewolf.Models.Roles
{
    public class SerialKiller : PlayerRole
    {
        public override IRole RoleValue => IRole.SerialKiller;
        public override Team Team => Team.SerialKiller;   
    }
}
