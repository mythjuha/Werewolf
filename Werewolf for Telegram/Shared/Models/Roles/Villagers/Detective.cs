using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Detective : PlayerRole
    {
        public override IRole RoleValue => IRole.Detective;
        public override Team Team => Team.Village;
    }
}
