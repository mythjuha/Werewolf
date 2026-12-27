using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Thieves
{
    public class Thief : PlayerRole
    {
        public override IRole RoleValue => IRole.Thief;
        public override Team Team => Team.Thief;        
    }
}
