using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class WildChild : PlayerRole
    {
        public override IRole RoleValue => IRole.WildChild;
        public override Team Team => Team.Village;
    }
}
