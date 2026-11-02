using Database;
using DevPlayerPlatform;
using DiscordPlatform;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Helpers;
using Shared.Interfaces;
using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using TelegramPlatform;
using Werewolf_Control.Helpers;

namespace Werewolf_Control
{
    class Program
    {
        public static String UpdateId { get; private set; }

        internal static FileVersionInfo Version
        {
            get
            {
                Assembly assembly = Assembly.GetExecutingAssembly();
                FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(assembly.Location);
                return fvi;
            }
        }

        static async Task Main(string[] args)
        {
#if !DEBUG
                    AppDomain.CurrentDomain.UnhandledException += (sender, eventArgs) =>
                    {
                        //drop the error to log file and exit
                        using (var sw = new StreamWriter(Path.Combine(Bot.RootDirectory, "..\\Logs\\error.log"), true))
                        {
                            var e = (eventArgs.ExceptionObject as Exception);
                            sw.WriteLine("\n\nCONTROL: UNHANDLED EXCEPTION");
                            sw.WriteLine(DateTime.UtcNow);
                            do
                            {
                            sw.WriteLine(e.Message);
                                sw.WriteLine(e.StackTrace);
                                sw.WriteLine("\nInner Exception:");
                                e = e.InnerException;
                            }
                            while (e != null);
                            sw.WriteLine("NULL");
                        }

                            if (eventArgs.IsTerminating)
                                Environment.Exit(5);
                    };
#endif


            //Make sure another instance isn't already running
            if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length > 1)
            {
                Environment.Exit(2);
                return;
            }

            Console.Title = $"Werewolf Moderator {Version.FileVersion}";

            //attempt to get id from update
            if (args.Length > 0)
                UpdateId = args[0];

            var builder = Host.CreateDefaultBuilder(args)
              .ConfigureAppConfiguration((hostingContext, config) =>
              {
                  config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                  config.AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true);
                  config.AddJsonFile("appsettings.user.json", optional: false, reloadOnChange: true);
                  config.AddEnvironmentVariables();
              })
              .ConfigureServices((hostContext, services) =>
              {
                  var connectionString = hostContext.Configuration.GetConnectionString("BotConnectionString");

                  if (string.IsNullOrWhiteSpace(connectionString))
                  {
                      throw new InvalidOperationException("ConnectionStrings:BotConnectionString is required.");
                  }

                  WWCoreContext.Configure(connectionString);

                  var platforms = hostContext.Configuration.GetSection("Platforms").GetChildren();

                  foreach (var platform in platforms)
                  {
                      switch (platform.Key.ToLower())
                      {
                          case "telegram":
                              var telegramBotToken = platform.GetValue<String>("BotToken");

                              if (!String.IsNullOrWhiteSpace(telegramBotToken))
                                  services.UseTelegram(telegramBotToken);
                              break;
                          case "discord":
                              var discordBotToken = platform.GetValue<String>("BotToken");

                              if (!String.IsNullOrWhiteSpace(discordBotToken))
                                  services.UseDiscord(discordBotToken, true);
                              break;
                      }
                      // Do something with item.Key and item.Value
                      // You can access lower sections with item.GetChildren() and repeat the process
                  }

                  services.AddSingleton<Control>();
                  services.AddSingleton<Bot>();
                  services.AddSingleton<TCP>();
                  services.AddInterfaceHandlers(typeof(IGameCommandListener<>), Assembly.GetExecutingAssembly());
                  //services.AddSingleton<IGameCommandListener<StartGameCommand>, Bot>(sp => sp.GetRequiredService<Bot>());
                  //services.AddSingleton<IGameCommandListener<StartChaosCommand>, Bot>(sp => sp.GetRequiredService<Bot>());
                  //services.AddSingleton<IGameCommandListener<ForceStartCommand>, Bot>(sp => sp.GetRequiredService<Bot>());
                  //services.AddSingleton<IGameCommandListener<JoinGameCommand>, Bot>(sp => sp.GetRequiredService<Bot>());
                  //services.AddSingleton<IGameCommandListener<StartNodesCommand>, Control>(sp => sp.GetRequiredService<Control>());
                  services.AddHostedService(sp => sp.GetRequiredService<Control>());

                  services.UseDevPlayerPlatform(DevPlayerPlatform.Hosting.DevPlatformSource.Control);
              });

            var host = builder.Build();
            DiscordPlatform.Hosting.Initialize(host);
            await host.RunAsync();
        }
    }    
}