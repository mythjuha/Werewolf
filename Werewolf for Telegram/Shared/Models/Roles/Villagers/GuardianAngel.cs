using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class GuardianAngel : PlayerRole
    {
        public override IRole RoleValue => IRole.GuardianAngel;
        public override Team Team => Team.Village;
    }
}
