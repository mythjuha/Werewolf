using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Cursed : PlayerRole
    {
        public override IRole RoleValue => IRole.Cursed;
        public override Team Team => Team.Village;
    }
}
