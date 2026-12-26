using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Werewolf.Database;
using ScottPlot;
using Plot = ScottPlot.Plot;
using Telegram.Bot;
using Telegram.Bot.Types;
using Werewolf.Control.Handler;
using Werewolf.Control.Models;
using Color = ScottPlot.Color;

namespace Werewolf.Control.Helpers
{
    public static class Charting
    {
        public static void TeamWinChart(string input, Update u)
        {
            //first we need to get the start date / timespan, otherwise default.
            var start = new DateTime(2016, 5, 15);
            var mode = "";
            if (!String.IsNullOrWhiteSpace(input))
            {
                var args = input.Split(' ');
                int amount = 0;
                if (int.TryParse(args[0], out amount) && args.Length >= 2)
                {
                    //get the interval
                    switch (args[1])
                    {
                        case "weeks":
                        case "week":
                            start = DateTime.UtcNow.AddDays(-(amount * 7));
                            break;
                        case "day":
                        case "days":
                            start = DateTime.UtcNow.AddDays(-amount);
                            break;
                        case "hour":
                        case "hours":
                            start = DateTime.UtcNow.AddHours(-amount);
                            break;
                        default:
                            StaticBot.Api.SendTextMessageAsync(chatId: u.Message.Chat.Id, text: "Acceptable intervals are: hour(s), day(s), week(s)", messageThreadId: u.Message.MessageThreadId);
                            break;
                    }
                }
                
                if (args.Length == 3)
                    mode = $"AND gm.MODE = '{args[2]}'";

                if (args.Length == 1)
                    mode = $"AND gm.MODE = '{args[0]}'";
            }
            
            var query = $@"SELECT x.Players,
 Round((COUNT (x.GameId) * 100.0 / sum (count(x.GameId)) OVER (PARTITION BY Players)), 2) AS Wins,
sum(count(x.Gameid)) over (partition by players) as Games
 , X.Winner AS Team
 FROM
 (SELECT count (gp.PlayerId) AS Players, gp.GameId, CASE WHEN gm.Winner = 'Wolves' THEN 'Wolf' ELSE gm.Winner END AS Winner
 FROM Game AS gm
 INNER JOIN GamePlayer AS gp ON gp.GameId = gm.Id
 WHERE gm.Winner is not null AND gm.TimeStarted > '{ start.ToString("yyyy-MM-dd HH:mm:ss")}' {mode}
 GROUP BY gp.GameId, gm.Winner
 HAVING COUNT (gp.PlayerId)> = 5)
 AS x 
 GROUP BY x.Winner, x.Players
 ORDER BY x.Players, Wins DESC";

            var result = new List<TeamWinResult>();
            using (var db = new WWCoreContext())
            {
                result = db.ExecuteQuery<TeamWinResult>(query);
            }

            var chart = new Plot();
            chart.Title("Team win percentage by player count");
            chart.XLabel("Players");
            chart.YLabel("Wins (%)");

            foreach (var team in new[] { "Wolf", "Village", "Tanner", "Cult", "SerialKiller", "Arsonist", "Lovers" })
            {
                var color = team switch
                {
                    "Wolf" => Color.FromHex("#8B4513"),
                    "Village" => Color.FromHex("#008000"),
                    "Tanner" => Color.FromHex("#FF0000"),
                    "Cult" => Color.FromHex("#0000FF"),
                    "SerialKiller" => Color.FromHex("#000000"),
                    "Arsonist" => Color.FromHex("#FFA500"),
                    "Lovers" => Color.FromHex("#FFC0CB"),
                    _ => Color.FromHex("#808080")
                };
                var teamResults = result.Where(x => x.Team == team).OrderBy(x => x.Players).ToList();
                var players = teamResults.Select(x => (double)x.Players).ToArray();
                var wins = teamResults.Select(x => (double)x.Wins).ToArray();
                if (players.Length > 0)
                {
                    var scatter = chart.Add.Scatter(players, wins);
                    scatter.Color = color;
                    scatter.LegendText = team;
                    scatter.LineWidth = 2;
                    scatter.MarkerSize = 5;
                }
            }
            chart.ShowLegend();
            chart.Legend.Alignment = Alignment.UpperRight;
            var path = Path.Combine(StaticBot.RootDirectory, "myChart.png");
            chart.SavePng(path, 1000, 400);
            SendImage(path, u.Message.Chat.Id);
            UpdateHandler.Send(result.Select(x => new { x.Players, x.Games}).Distinct().Aggregate("", (a, b) => $"{a}\n{b.Players}: {b.Games}"), u.Message.Chat.Id);
        }

        private static void SendImage(string path, long id)
        {
            var fs = new FileStream(path, FileMode.Open);
            //Bot.Api.SendPhotoAsync(id, new FileToSend("chart.png", fs));
        }
    }

    class TeamWinResult
    {

        public int Players { get; set; }
        public Decimal Wins { get; set; }
        public int Games { get; set; }
        public string Team { get; set; }
        
    }
}

