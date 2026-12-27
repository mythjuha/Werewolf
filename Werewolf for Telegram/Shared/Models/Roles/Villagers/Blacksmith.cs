using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Blacksmith : PlayerRole
    {
        public override IRole RoleValue => IRole.Blacksmith;
        public override Team Team => Team.Village;
    }
}
