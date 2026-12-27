using Werewolf.Enumerations;
using Werewolf.Node.Enumerations;
using Werewolf.Models.Roles.Wolves;

namespace Werewolf.Node.Models.Roles.Wolves
{
    internal class AlphaWolfGameRole : WolfBaseRole<AlphaWolf>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => Roles.NightActionOrder.Wolves;
    }
}
