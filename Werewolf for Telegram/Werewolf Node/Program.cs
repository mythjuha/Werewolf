using Werewolf.Database;
using Werewolf.Bot.Platform;
using Werewolf.Discord;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Werewolf.Telegram;
using Werewolf.Node.Interfaces;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace Werewolf.Node
{
    class Program
    {
        internal static string ClientId { get; private set; }

        internal static FileVersionInfo Version
        {
            get
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
                return fvi;
            }
        }

        internal static String RootDirectory => AppContext.BaseDirectory;

        static async Task Main(string[] args)
        {
            //set up exception logging.  It appears nodes are crashing and I'm not getting any output
            AppDomain.CurrentDomain.UnhandledException += (sender, eventArgs) =>
            {
                var ex = eventArgs.ExceptionObject as Exception;
                using (var sw = new StreamWriter(Path.Combine(RootDirectory, "..", "Logs", "NodeFatalError.log"), true))
                {

                    sw.WriteLine($"{DateTime.Now} - {Version} - {ex.Message}");
                    sw.WriteLine(ex.StackTrace);
                    while (ex.InnerException != null)
                    {
                        ex = ex.InnerException;
                        sw.WriteLine($"{ex.Message}");
                        sw.WriteLine(ex.StackTrace);
                    }
                    sw.WriteLine("--------------------------------------------------------");
                }
            };

            var defaultPlatform = args.ElementAtOrDefault(0) ?? Werewolf.Discord.Platform.Name;

            do
            {
                ClientId = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Substring(0, 22); // Since a GUID is always 128 bits, we can omit the "==" that we know will always be present at the end
            }
            while (!ClientId.All(x => "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789".Contains(x)));

            if (OperatingSystem.IsWindows())
                Console.Title = $"Node - {defaultPlatform} - {ClientId} - {Version.FileVersion}";

            var builder = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                    config.AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true);
                    config.AddJsonFile("appsettings.user.json", optional: false, reloadOnChange: true);
                    config.AddEnvironmentVariables();
                })
              .ConfigureLogging((context, logging) =>
              {
                  // Remove the default logging providers
                  logging.ClearProviders();

                  // Allow NLog to handle filtering
                  logging.SetMinimumLevel(LogLevel.Trace);

                  // Register NLog using appsettings.json
                  logging.AddNLog(context.Configuration);
              })
                .ConfigureServices((hostContext, services) =>
                {
                    var connectionString = hostContext.Configuration.GetConnectionString("BotConnectionString");

                    if (string.IsNullOrWhiteSpace(connectionString))
                    {
                        throw new InvalidOperationException("ConnectionStrings:BotConnectionString is required.");
                    }

                    WWCoreContext.Configure(connectionString, hostContext.Configuration["DatabaseProvider"]);

                    var platforms = hostContext.Configuration.GetSection("Platforms").GetChildren();

                    foreach (var platform in platforms)
                    {
                        switch(platform.Key.ToLower())
                        {
                            case "telegram":
                                var telegramBotToken = platform.GetValue<String>("BotToken");

                                if (!String.IsNullOrWhiteSpace(telegramBotToken))
                                    services.UseTelegram(telegramBotToken);
                                break;
                            case "discord":
                                var discordBotToken = platform.GetValue<String>("BotToken");

                                if (!String.IsNullOrWhiteSpace(discordBotToken))
                                    services.UseDiscord(discordBotToken);
                                break;
                        }
                    }

                    services.UseDevPlayerPlatform(Werewolf.Bot.Platform.Hosting.DevPlatformSource.Node);
                    services.AddSingleton(sp => sp.GetRequiredKeyedService<IGamePlatform>(defaultPlatform));

                    services.AddInterfaceHandlers(typeof(INodeMessageHandler<>), Assembly.GetExecutingAssembly());
                    services.AddInterfaceHandlers(typeof(IGameMessageHandler<>), Assembly.GetExecutingAssembly());
                    services.AddSingleton<Node>();
                    services.AddHostedService(sp => sp.GetRequiredService<Node>());
                });

            await builder.Build().RunAsync();
        }
    }
}
