using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Chef : PlayerRole
    {
        public override IRole RoleValue => IRole.Chef;
        public override Team Team => Team.Village;
    }
}
