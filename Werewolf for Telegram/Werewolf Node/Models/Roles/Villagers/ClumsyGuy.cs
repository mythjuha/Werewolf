using Werewolf.Models.Roles.Villagers;

namespace Werewolf.Node.Models.Roles.Villagers
{
    internal class ClumsyGuyGameRole : GameRole<ClumsyGuy>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;
    }
}
