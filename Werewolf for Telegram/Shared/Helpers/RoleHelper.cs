using Werewolf.Enumerations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Werewolf.Helpers
{
    public class RoleHelper
    {
        public static readonly IRole[] WolfRoles = { IRole.Wolf, IRole.AlphaWolf, IRole.WolfCub, IRole.Lycan }; // Do not add snowwolf!
        public static readonly IRole[] SeerRoles = { IRole.Seer, IRole.Fool, IRole.Sorcerer, IRole.Oracle };
    }
}
