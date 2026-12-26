using Werewolf.Helpers;
using System;

namespace Werewolf.Node.Extensions
{
    internal static class WerewolfGameExtensions
    {
        public static String GetLocaleString(this Game game, String key, params Object[] args)
        {
            return LanguageHelper.GetLocaleString(key, game.Language, game.FallbackLanguage, args);
        }
    }
}
