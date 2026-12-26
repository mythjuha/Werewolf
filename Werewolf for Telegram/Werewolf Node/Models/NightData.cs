using System;
using System.Collections.Generic;

namespace Werewolf.Node.Models
{
    internal class NightData
    {
        public IPlayer GuardianAngel { get; set; }
        public List<Int64> WolfChoices { get; set; }

        public IPlayer Chef { get; set; }
        public IPlayer ChefTarget { get; set; }
        public Boolean ChefTargetLeftHouse { get; set; }
    }
}
