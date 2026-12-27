using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Traitor : PlayerRole
    {
        public override IRole RoleValue => IRole.Traitor;
        public override Team Team => Team.Village;
    }
}
