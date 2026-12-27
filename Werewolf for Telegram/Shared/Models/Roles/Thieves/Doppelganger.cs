using Werewolf.Enumerations;

namespace Werewolf.Models.Roles.Thieves
{
    public class Doppelganger : PlayerRole
    {
        public override IRole RoleValue => IRole.Doppelgänger;
        public override Team Team => Team.Thief;
    }
}
