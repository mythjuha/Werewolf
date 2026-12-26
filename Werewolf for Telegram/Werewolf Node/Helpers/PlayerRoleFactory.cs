using Werewolf.Enumerations;
using Werewolf.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Werewolf.Node.Models.Roles;

namespace Werewolf.Node.Helpers
{
    internal class PlayerRoleFactory
    {
        private static readonly Dictionary<IRole, Type> _roleTypes;

        static PlayerRoleFactory()
        {
            var availableRoles = ReflectionHelper.GetTypesImplementingAbstract<PlayerRole>(Assembly.GetCallingAssembly());

            // Better way to get the roles without having to instantiate them first? Maybe use Attributes (on the class) instead
            _roleTypes = availableRoles.ToDictionary(t => ((PlayerRole)Activator.CreateInstance(t)!).RoleValue, t => t);
        }

        public static PlayerRole Create(IRole role)
        {
            if (_roleTypes.TryGetValue(role, out var type))
                return (PlayerRole)Activator.CreateInstance(type)!;

            throw new ArgumentException($"Unknown role: {role}");
        }
    }
}
