using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Pumkin : PlayerRole
    {
        public override IRole RoleValue => IRole.Spumpkin;
        public override Team Team => Team.Village;
    }
}
