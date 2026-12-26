using Werewolf.Enumerations;
using System;
using System.Linq;

namespace Werewolf.Extensions
{
    public static class StringExtensions
    {
        public static String FormatHTML(this String str)
        {
            return str.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
        }

        public static String ToBold(this Object str, TextMode mode = TextMode.Html)
        {
            if (str == null)
                return null;

            if (mode == TextMode.Markdown)
                return $"**{str}**";

            return $"<b>{str.ToString().FormatHTML()}</b>";
        }

        public static String ToItalic(this Object str, TextMode mode = TextMode.Html)
        {
            if (str == null)
                return null;

            if (mode == TextMode.Markdown)
                return $"*{str}*";

            return $"<i>{str.ToString().FormatHTML()}</i>";
        }
        public static string TrimEnd(this string str, bool removeWhitespaces = true, params string[] trim)
        {
            if (removeWhitespaces && str.Length > 0 && char.IsWhiteSpace(str.Last())) 
                return str.Remove(str.Length - 1).TrimEnd(removeWhitespaces, trim);

            foreach (var s in trim)
            {
                if (str.EndsWith(s)) 
                    return str.Remove(str.LastIndexOf(s)).TrimEnd(removeWhitespaces, trim);
            }

            return str;
        }
    }
}
