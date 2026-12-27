using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Oracle : PlayerRole
    {
        public override IRole RoleValue => IRole.Oracle;
        public override Team Team => Team.Village;
    }
}
