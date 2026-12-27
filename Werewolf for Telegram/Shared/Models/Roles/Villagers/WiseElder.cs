using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class WiseElder : PlayerRole
    {
        public override IRole RoleValue => IRole.WiseElder;
        public override Team Team => Team.Village;
    }
}
