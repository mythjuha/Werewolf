using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Villagers
{
    public class Mason : PlayerRole
    {
        public override IRole RoleValue => IRole.Mason;
        public override Team Team => Team.Village;
    }
}
