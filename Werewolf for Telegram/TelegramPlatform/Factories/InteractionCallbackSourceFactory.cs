using Shared.Interfaces;
using System.Text.Json;

namespace TelegramPlatform.Factories
{
    public class InteractionCallbackSourceFactory : ICallbackSourceFactory<InteractionCallbackSource>
    {
        public ICallbackSource? DeserializeSource(String source)
        {
            if (source == null)
                return null;

            return JsonSerializer.Deserialize<InteractionCallbackSource>(source);
        }
    }
}
