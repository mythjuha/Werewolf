using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Beholder : PlayerRole
    {
        public override IRole RoleValue => IRole.Beholder;
        public override Team Team => Team.Village;
    }
}
