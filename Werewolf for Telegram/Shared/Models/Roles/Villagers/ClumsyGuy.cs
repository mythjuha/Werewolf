using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class ClumsyGuy : PlayerRole
    {
        public override IRole RoleValue => IRole.ClumsyGuy;
        public override Team Team => Team.Village;
    }
}
