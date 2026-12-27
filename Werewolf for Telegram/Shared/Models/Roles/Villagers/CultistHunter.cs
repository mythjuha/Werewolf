using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class CultistHunter : PlayerRole
    {
        public override IRole RoleValue => IRole.CultistHunter;
        public override Team Team => Team.Village;     
    }
}
