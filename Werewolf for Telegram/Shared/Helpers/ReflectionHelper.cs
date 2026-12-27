using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Werewolf.Helpers
{
    public static class ReflectionHelper
    {
        public static IEnumerable<Type> GetTypesImplementingInterface<TInterface>(Assembly assembly)
        {
            var interfaceType = typeof(TInterface);

            if (!interfaceType.IsInterface)
                throw new ArgumentException($"{interfaceType.Name} is not an interface.");

            return assembly
                .GetTypes()
                .Where(t =>
                    !t.IsInterface &&
                    !t.IsAbstract &&
                    interfaceType.IsAssignableFrom(t));
        }

        public static IEnumerable<Type> GetTypesImplementingAbstract<TAbstract>()
        {
            return GetTypesImplementingAbstract(typeof(TAbstract), typeof(TAbstract).Assembly);
        }

        public static IEnumerable<Type> GetTypesImplementingAbstract<TAbstract>(Assembly assembly)
        {
            return GetTypesImplementingAbstract(typeof(TAbstract), assembly);
        }

        public static IEnumerable<Type> GetTypesImplementingAbstract(Type abstractType, Assembly assembly)
        {
            if (!abstractType.IsAbstract)
                throw new ArgumentException($"{abstractType.Name} is not an abstract class.");

            return assembly
                .GetTypes()
                .Where(t =>
                    !t.IsInterface &&
                    !t.IsAbstract &&
                    abstractType.IsAssignableFrom(t));
        }

        public static IServiceCollection AddInterfaceHandlers(this IServiceCollection services, Type interfaceType, params Assembly[] assemblies)
        {
            if (!interfaceType.IsInterface)
                throw new ArgumentException($"{interfaceType.Name} is not an interface.");

            if (!interfaceType.IsGenericType)
                throw new ArgumentException($"{interfaceType.Name} is not a generic interface.");

            foreach (var type in assemblies
                .SelectMany(a => a.GetTypes())
                .Where(t => t is { IsClass: true, IsAbstract: false }))
            {
                var callbackInterfaces = type.GetInterfaces()
                    .Where(i =>
                        i.IsGenericType &&
                        i.GetGenericTypeDefinition() == interfaceType)
                    .ToList();

                if (callbackInterfaces.Count == 0)
                    continue;

                foreach (var callbackInterface in callbackInterfaces)
                {
                    services.AddSingleton(callbackInterface, sp => sp.GetRequiredService(type));
                }
            }

            return services;
        }
        public static Type CreateGenericType(Type interfaceType, params Type[] genericTypes)
        {
            if (!interfaceType.IsInterface)
                throw new ArgumentException($"{interfaceType.Name} is not an interface.");

            if (!interfaceType.IsGenericType)
                throw new ArgumentException($"{interfaceType.Name} is not a generic interface.");

            if (interfaceType.GetGenericArguments().Count() != genericTypes.Count())
                throw new ArgumentException($"{interfaceType.Name} requires {interfaceType.GetGenericArguments().Count()} generic types.");

            return interfaceType.MakeGenericType(genericTypes);
        }
    }
}
