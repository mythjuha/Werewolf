using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Werewolf.Database;
using Microsoft.Extensions.Logging;
using Microsoft.TeamFoundation.Build.WebApi;
using Microsoft.VisualStudio.Services.Common;
using Onova;
using Onova.Services;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Werewolf.Control.Helpers
{
    public static class Updater
    {
#if BETA
        private const string ControlPackagePattern = "Werewolf Control Beta-v*.zip";
#elif RELEASE2
        private const string ControlPackagePattern = "Werewolf Control 2-v*.zip";
#else
        private const string ControlPackagePattern = "Werewolf Control-v*.zip";
#endif

        private static BuildConfiguration[] Builds = new[]
        {
            new BuildConfiguration
            {
                BotDirSuffix = "Beta",
                BuildName = "Beta",
                ControlExeName = "Werewolf Control Beta"
            },
            new BuildConfiguration
            {
                BotDirSuffix = "Bot 1",
                BuildName = "Release",
                ControlExeName = "Werewolf Control"
            },
            //new BuildConfiguration
            //{
            //    BotDirSuffix = "Bot 2",
            //    BuildName = "Release 2",
            //    ControlExeName = "Werewolf Control 2"
            //},
        };


        public static void DoBuild(CallbackQuery query)
        {
            var msg = query.Message.Text + $"\n\nBeginning build...\n";

            StaticBot.ReplyToCallback(query, msg);
            //determine what we are building
            var updateType = query.Data.Split('|')[1];
            var beta = updateType.StartsWith("beta");
            var control = updateType.Contains("control");
            var node = updateType.Contains("node");
            var website = updateType.Contains("website");

            msg += "Build Definition(s) to Use:";
            var definitions = new List<string>();
            var env = beta ? "Beta" : "Release";
            //var what = control ? node ? "Both" : "Control" : "Node";
            if (website)
                definitions.Add("Website");
            if (control)
                definitions.Add($"{env} Control");
            if (node)
                definitions.Add($"{env} Node");



            msg = definitions.Aggregate(msg, (current, a) => current + "\n" + a);
            Thread.Sleep(500);

            StaticBot.Edit(query, msg);
            Thread.Sleep(500);
            //now let's actually kick off that build
            msg = definitions.Aggregate(msg, (current, def) => current + ("\n" + QueueBuild(def).Result));
            StaticBot.Edit(query, msg);
        }


        public static void DoUpdate(CallbackQuery query)
        {
            _ = DoUpdateAsync(query);
        }

        private static async Task DoUpdateAsync(CallbackQuery query)
        {
            var msg = query.Message.Text + "\n\nBeginning update...";
            try
            {
                if (!OperatingSystem.IsWindows())
                {
                    StaticBot.ReplyToCallback(query, "File-based updates are only supported on Windows.");
                    return;
                }

                var updateType = query.Data.Split('|')[1];
                StaticBot.ReplyToCallback(query, msg);

                if (updateType.Contains("node"))
                {
                    var nodeDir = "c:\\build\\Werewolf Node\\bin\\";
                    var botBaseDir = "c:\\BOT\\Werewolf 4.0 ";
                    var copied = false;

                    foreach (var build in Builds)
                    {
                        if (!updateType.StartsWith(build.BuildName.ToLower())) continue;

                        foreach (var directory in Directory.GetDirectories(botBaseDir + build.BotDirSuffix, "*Node*"))
                        {
                            foreach (var file in Directory.GetFiles(nodeDir + build.BuildName))
                            {
                                var fileName = Path.GetFileName(file);
                                copied = true;

                                try
                                {
                                    File.Copy(file, Path.Combine(directory, fileName), true);
                                }
                                catch (Exception e)
                                {
                                    if (e.Message.Contains("because it is being used by another process"))
                                    {
                                        copied = false;
                                        break;
                                    }
                                    throw;
                                }
                            }

                            if (copied)
                            {
                                msg += $"\nCopied {build.BuildName} Node files to " + directory.Substring(directory.LastIndexOf("\\") + 1);
                                StaticBot.ReplyToCallback(query, msg);
                                break;
                            }
                        }

                        if (!copied)
                            throw new Exception("Unable to copy Node files to a directory.");
                    }
                }

                if (updateType.Contains("control"))
                {
                    await CheckAndApplyControlUpdateAsync(query.Message.Chat.Id, query, true);
                    return;
                }

                msg += "\n\nCompleted Node file staging.";
                StaticBot.ReplyToCallback(query, msg);
            }
            catch (Exception e)
            {
                Control.Log.LogError("Failed to stage an update.", e);
                StaticBot.ReplyToCallback(query, msg + "\n" + e.Message);
            }
        }


        public static async Task<string> QueueBuild(string buildDefinitionName)
        {
            try
            {
                var url = "https://greywolfdev.visualstudio.com/DefaultCollection/";
                var build = new BuildHttpClient(new Uri(url), new VssCredentials(new VssBasicCredential("", Control.Configuration["VSTSToken"])));

                // First we get project's GUID and buildDefinition's ID.
                // Get the list of build definitions.
                var definitions = await build.GetDefinitionsAsync(project: "Werewolf");

                // Get the specified name of build definition.
                var target = definitions.First(d => d.Name == buildDefinitionName);

                // Build class has many properties, hoqever we can set only these properties.
                //ref: https://www.visualstudio.com/integrate/api/build/builds#queueabuild
                //In this nuget librari, we should set Project property.
                //It requires project's GUID, so we're compelled to get GUID by API.
                try
                {
                    var res = await build.QueueBuildAsync(new Build
                    {
                        Definition = new DefinitionReference
                        {
                            Id = target.Id
                        },
                        Project = target.Project
                    });
                    return $"Queued build with id: {res.Id}";
                }
                catch (VssServiceException e)
                {
                    return $"{e.Message}";
                }
            }
            catch (Exception e)
            {
                var t = e.GetType();
                while (e.InnerException != null)
                    e = e.InnerException;
                return $"{e.Message}\n{e.StackTrace}";
            }
        }


        internal static async void MonitorUpdates()
        {
            if (!OperatingSystem.IsWindows())
            {
                Control.Log.LogWarning("Automatic file updates are only supported on Windows; the update monitor will not start.");
                return;
            }

            var baseDirectory = Path.Combine(StaticBot.RootDirectory, "..");
            Version currentVersion = null;

            while (true)
            {
                try
                {
                    if (StaticBot.Nodes.Count > 0)
                    {
                        if (currentVersion == null)
                            currentVersion = StaticBot.Nodes.Max(x => Version.Parse(x.Version));

                        var currentChoice = new NodeChoice();
                        foreach (var directory in Directory.GetDirectories(baseDirectory, "*Node*"))
                        {
                            var file = Directory.GetFiles(directory, "Werewolf Node.exe").FirstOrDefault();
                            if (file == null)
                                continue;

                            var version = Version.Parse(FileVersionInfo.GetVersionInfo(file).FileVersion);
                            if (version > currentChoice.Version)
                            {
                                currentChoice.Path = file;
                                currentChoice.Version = version;
                            }
                        }

                        if (currentChoice.Version > currentVersion)
                        {
                            currentVersion = currentChoice.Version;
                            StaticBot.SendMessageToChannel(
                                $"New node with version {currentVersion} found. Stopping old nodes.",
                                -1001077134233);

                            foreach (var node in StaticBot.Nodes)
                                node.ShutDown();

                            await Task.Delay(500);

                            foreach (var node in StaticBot.Nodes)
                                node.ShutDown();
                        }
                    }

                    await CheckAndApplyControlUpdateAsync(-1001077134233, null, false);
                }
                catch (Exception e)
                {
                    Control.Log.LogError("Error in update monitor.", e);
                }

                await Task.Delay(TimeSpan.FromSeconds(30));
            }
        }

        public static void RequestControlUpdate(long notificationChatId)
        {
            _ = CheckAndApplyControlUpdateAsync(notificationChatId, null, true);
        }

        private static async Task CheckAndApplyControlUpdateAsync(
            long notificationChatId,
            CallbackQuery callback,
            bool notifyWhenUnavailable)
        {
            try
            {
                if (!OperatingSystem.IsWindows())
                    throw new PlatformNotSupportedException("Onova updates are only supported on Windows.");

                var updateDirectory = Path.Combine(StaticBot.RootDirectory, "Update");
                using var manager = new UpdateManager(
                    new LocalPackageResolver(updateDirectory, ControlPackagePattern),
                    new ZipPackageExtractor());

                var result = await manager.CheckForUpdatesAsync();
                if (!result.CanUpdate)
                {
                    if (notifyWhenUnavailable)
                    {
                        var message = $"No newer Control package was found in {updateDirectory}. Expected a ZIP named {ControlPackagePattern.Replace("*", "<version>")}.";
                        if (callback != null)
                            StaticBot.ReplyToCallback(callback, message);
                        else
                            StaticBot.SendMessageToChannel(message, notificationChatId);
                    }
                    return;
                }

                var version = result.LastVersion;
                if (callback != null)
                    StaticBot.ReplyToCallback(callback, $"Preparing Control update {version}...");
                else
                    StaticBot.SendMessageToChannel($"Preparing Control update {version}...", notificationChatId);

                await manager.PrepareUpdateAsync(version);

//#if !DEBUG
                int bot;
#if BETA
                bot = 3;
#elif RELEASE2
                bot = 2;
#else
                bot = 1;
#endif
                using (var db = new WWCoreContext())
                {
                    var status = await db.Bots.FindAsync(bot);

                    if (status == null)
                        throw new InvalidOperationException($"No bot status record exists for bot {bot}.");

                    status.BotStatus = "Updating";
                    await db.SaveChangesAsync();
                }
//#endif

                manager.LaunchUpdater(version, true, notificationChatId.ToString());
                StaticBot.Running = false;
                Control.Running = false;
                Environment.Exit(0);
            }
            catch (Exception e)
            {
                Control.Log.LogError("Control update check or application failed.", e);
                var message = $"Control update failed: {e.Message}";
                if (callback != null)
                    StaticBot.ReplyToCallback(callback, message);
                else if (notifyWhenUnavailable)
                    StaticBot.SendMessageToChannel(message, notificationChatId);
            }
        }

    }

    class BuildConfiguration
    {
        public string BuildName { get; set; }
        public string BotDirSuffix { get; set; }
        public string ControlExeName { get; set; }
    }
}

