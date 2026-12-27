using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Troublemaker : PlayerRole
    {
        public override IRole RoleValue => IRole.Troublemaker;
        public override Team Team => Team.Village;
    }
}
