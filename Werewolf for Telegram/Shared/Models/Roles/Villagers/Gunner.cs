using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Gunner : PlayerRole
    {
        public override IRole RoleValue => IRole.Gunner;
        public override Team Team => Team.Village;
    }
}
