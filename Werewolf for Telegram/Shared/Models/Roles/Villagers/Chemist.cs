using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Chemist : PlayerRole
    {
        public override IRole RoleValue => IRole.Chemist;
        public override Team Team => Team.Village;    
    }
}