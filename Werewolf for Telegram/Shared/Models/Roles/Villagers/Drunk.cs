using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Drunk : PlayerRole
    {
        public override IRole RoleValue => IRole.Drunk;
        public override Team Team => Team.Village;
    }
}
