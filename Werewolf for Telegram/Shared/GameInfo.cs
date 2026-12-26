using Werewolf.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Werewolf
{
    public class GameInfo
    {
        public Guid Id { get; set; }

        //[JsonIgnore]
        //public IGamePlatform Platform { get; set; }

        public String PlatformName { get; set; }

        //[JsonIgnore]
        //public IChannel Channel { get; set; }

        public Int64 ChannelId { get; set; }

        public HashSet<Int64> Users { get; set; } = new HashSet<Int64>();  //update this to users alive
        public String Language { get; set; }
        public String ChannelName { get; set; }
        public GameState State { get; set; }
        public String NodeId { get; set; } 
        public IEnumerable<dynamic> Players { get; set; }
        public Int32 PlayerCount { get; set; }
        public GameTime Cycle { get; set; }

        public GameInfo()
        {
        }

        public GameInfo(Guid id, IGamePlatform platform, IChannel channel, String nodeId)
        {
            this.Id = id;

            //this.Platform = platform;
            this.PlatformName = platform.PlatformName;

            //this.Channel = channel;
            this.ChannelId = channel.Id;

            this.NodeId = nodeId;
        }
    }

    public enum GameState
    {
        Joining,
        Initializing,
        Active,
        Finished
    }

    //public enum GameState
    //{
    //    Joining, Running, Dead
    //}

    public enum GameTime
    {
        Day,
        Lynch,
        Night
    }
}
