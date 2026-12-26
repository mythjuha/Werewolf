using Werewolf.Database;
using System;
using System.Linq;
using Werewolf.Node.Models;

namespace Werewolf.Node.Extensions
{
    public static class WWCoreContextExtensions
    {
        internal static Player GetPlayer(this WWCoreContext db, Int64 id, String platformName)
        { 
            return db.Players.FirstOrDefault(x => x.PlatformName == platformName && x.PlatformId == id);
        }

        internal static GamePlayer GetDBGamePlayer(this WWCoreContext db, Int32 gameId, Player player)
        {
            if (player == null)
                return null;

            db.Entry(player).Collection(o => o.GamePlayers).Load();
            return player?.GamePlayers.FirstOrDefault(x => x.GameId == gameId);
        }

        internal static GamePlayer GetDBGamePlayer(this WWCoreContext db, Int32 gameId, IPlayer player)
        {
            if (player.DBGamePlayerId == 0)
            {
                var p = db.GetDBGamePlayer(gameId, db.GetPlayer(player.PlatformId, player.PlatformName));
                player.DBGamePlayerId = p?.Id ?? 0;
                return p;
            }

            try
            {
                return db.GamePlayers.Find(player.DBGamePlayerId);
            }
            catch
            {
                return null;
            }
        }
    }
}
