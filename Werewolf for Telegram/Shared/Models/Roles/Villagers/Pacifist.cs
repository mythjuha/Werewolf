using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Pacifist : PlayerRole
    {
        public override IRole RoleValue => IRole.Pacifist;
        public override Team Team => Team.Village;
    }
}
