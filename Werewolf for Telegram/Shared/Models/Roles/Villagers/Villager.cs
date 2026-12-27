using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Villager : PlayerRole
    {
        public override IRole RoleValue => IRole.Villager;
        public override Team Team => Team.Village;
    }
}
