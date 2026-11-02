using static DevPlayerPlatform.Hosting;

namespace DevPlayerPlatform.Extensions
{
    public static class DevPlatformExtensions
    {
        public static Int32 GetReceivePort(this DevPlatformSource platformSource)
        {
            Int32 port;

            switch (platformSource)
            {
                case DevPlatformSource.Control:
                    port = 51111;
                    break;
                case DevPlatformSource.Node:
                    port = 51112;
                    break;
                default:
                    port = 51113;
                    break;
            }

            return port;
        }

        public static Int32 GetDestinationPort(this DevPlatformSource platformSource)
        {
            Int32 port;

            switch (platformSource)
            {
                case DevPlatformSource.Control:
                    port = 51113;
                    break;
                case DevPlatformSource.Node:
                    port = 51113;
                    break;
                default:
                    port = 51111;
                    break;
            }

            return port;
        }
    }
}
