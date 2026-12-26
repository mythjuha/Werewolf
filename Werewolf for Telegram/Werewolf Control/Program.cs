using Werewolf.Database;
using Werewolf.Bot.Platform;
using Werewolf.Discord;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Werewolf.Helpers;
using Werewolf.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Werewolf.Telegram;
using Werewolf.Control.Helpers;
using System.IO;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace Werewolf.Control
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
            //#if !DEBUG
            AppDomain.CurrentDomain.UnhandledException += (sender, eventArgs) =>
            {
                //drop the error to log file and exit
                using (var sw = new StreamWriter(Path.Combine(DirectoryHelper.RootDirectory, "..", "Logs", "error.log"), true))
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
            //#endif


            //Make sure another instance isn't already running
            if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length > 1)
            {
                Environment.Exit(2);
                return;
            }

            if (OperatingSystem.IsWindows())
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

                  using (var db = new WWCoreContext())
                  {
                      var pendingMigrations = db.Database.GetPendingMigrations().ToArray();
                      if (pendingMigrations.Length > 0)
                      {
                          var databaseCreator = db.Database.GetService<IRelationalDatabaseCreator>();
                          if (databaseCreator.Exists())
                          {
                              var appliedMigrations = db.Database.GetAppliedMigrations().Any();
                              var hasTables = databaseCreator.HasTables();
                              if (!appliedMigrations && hasTables)
                              {
                                  throw new InvalidOperationException(
                                      "The database already contains tables but has no EF Core migration history. " +
                                      "Refusing to apply the initial migration to an existing schema. Create and verify a baseline migration first.");
                              }
                          }

                          Console.WriteLine($"Applying pending database migrations: {string.Join(", ", pendingMigrations)}");
                          db.Database.Migrate();
                      }
                  }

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
                  services.AddHostedService(sp => sp.GetRequiredService<Control>());

                  services.UseDevPlayerPlatform(Werewolf.Bot.Platform.Hosting.DevPlatformSource.Control);
              });

            var host = builder.Build();
            Werewolf.Discord.Hosting.Initialize(host);
            await host.RunAsync();
        }
    }
}