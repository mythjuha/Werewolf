using Werewolf.Discord.Model;
using Werewolf.Interfaces;
using System.Text.Json;

namespace Werewolf.Discord.Factories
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
