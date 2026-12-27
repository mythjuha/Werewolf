using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Wolfman : PlayerRole
    {
        public override IRole RoleValue => IRole.WolfMan;
        public override Team Team => Team.Village;
    }
}
