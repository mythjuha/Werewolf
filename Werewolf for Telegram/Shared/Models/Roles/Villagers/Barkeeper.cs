using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Barkeeper : PlayerRole
    {
        public override IRole RoleValue => IRole.Barkeep;
        public override Team Team => Team.Village;
    }
}
