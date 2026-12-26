using static Werewolf.Bot.Platform.Hosting;

namespace Werewolf.Bot.Platform.Extensions
{
    public static class DevPlatformExtensions
    {
        private static Int32 ControlPort = 51111;
        private static Int32 NodePort = 51112;
        private static Int32 BotPort = 51113;

        public static Int32 GetReceivePort(this DevPlatformSource platformSource)
        {
            switch (platformSource)
            {
                case DevPlatformSource.Control:
                    return ControlPort;
                case DevPlatformSource.Node:
                    return NodePort;
                default:
                    return BotPort;
            }
        }

        public static Int32 GetDestinationPort(this DevPlatformSource platformSource)
        {
            switch (platformSource)
            {
                case DevPlatformSource.Control:
                    return BotPort;
                case DevPlatformSource.Node:
                    return BotPort;
                default:
                    return ControlPort;
            }
        }
    }
}
