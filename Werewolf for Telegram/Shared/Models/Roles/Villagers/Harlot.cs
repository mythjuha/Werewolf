using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Harlot : PlayerRole
    {
        public override IRole RoleValue => IRole.Harlot;
        public override Team Team => Team.Village;    
    }
}
