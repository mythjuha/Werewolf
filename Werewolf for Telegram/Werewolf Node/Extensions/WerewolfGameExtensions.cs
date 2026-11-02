using Shared.Helpers;
using System;

namespace Werewolf_Node.Extensions
{
    internal static class WerewolfGameExtensions
    {
        public static String GetLocaleString(this Werewolf game, String key, params Object[] args)
        {
            return LanguageHelper.GetLocaleString(key, game.Language, game.FallbackLanguage, args);
        }
    }
}
