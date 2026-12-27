using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Seer : PlayerRole
    {
        public override IRole RoleValue => IRole.Seer;
        public override Team Team => Team.Village;
    }
}
