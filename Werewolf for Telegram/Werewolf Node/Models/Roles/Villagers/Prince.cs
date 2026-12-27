using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class PrinceGameRole : GameRole<Prince>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;
    }
}
