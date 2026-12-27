using Werewolf.Models.Roles;

namespace Werewolf.Node.Models.Roles
{
    internal class TannerNodeGameTole : GameRole<Tanner>
    {
        public override DayActionOrder? DayActionOrder => null;
        public override NightActionOrder? NightActionOrder => null;
    }
}
