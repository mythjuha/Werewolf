using Werewolf.Enumerations;
using Werewolf.Models.Roles.Wolves;
using Werewolf.Node.Enumerations;

namespace Werewolf.Node.Models.Roles.Wolves
{
    internal class WolfCubGameRole : WolfBaseRole<WolfCub>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Wolves;
    }
}
