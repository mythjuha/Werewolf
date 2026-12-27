using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Fool : PlayerRole
    {
        public override IRole RoleValue => IRole.Fool;
        public override Team Team => Team.Village;
    }
}
