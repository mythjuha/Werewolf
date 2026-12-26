using System;
using System.IO;
using System.Reflection;

namespace Werewolf.Helpers
{
    public static class DirectoryHelper
    {
        public static string RootDirectory => Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
        internal static String LanguageDirectory { get; }
        internal static String TempLanguageDirectory => Path.GetFullPath(Path.Combine(RootDirectory, "..", "..", "TempLanguageFiles"));

        static DirectoryHelper()
        {
            LanguageDirectory = GetLanguageDirectory(Assembly.GetEntryAssembly().Location);
        }

        private static String GetLanguageDirectory(String startPath)
        {
            var current = new DirectoryInfo(startPath);

            while (current != null)
            {
                var languageDirectory = Path.Combine(current.FullName, "Languages");

                if (Directory.Exists(languageDirectory))
                    return languageDirectory;

                current = current.Parent;
            }

            throw new DirectoryNotFoundException(
                $"Could not find a parent directory containing a 'Languages' folder starting from '{startPath}'.");
        }


    }
}
