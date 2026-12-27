using Werewolf.Enumerations;
using Werewolf.Models.Roles.Wolves;
using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Models.Roles.Wolves
{
    internal class WolfGameRole : WolfBaseRole<Wolf>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Wolves;
    }
}
