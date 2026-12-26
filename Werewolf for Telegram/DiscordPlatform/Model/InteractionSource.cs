using NetCord;
using Werewolf.Interfaces;

namespace Werewolf.Discord.Model
{
    public class InteractionSource : ICallbackSource
    {
        //public Interaction Interaction { get; }
        public UInt64? ApplicationId { get; set; }
        public String? Token { get; set; }

        public InteractionSource()
        {
        }

        public InteractionSource(Interaction interaction)
        {
            this.ApplicationId = interaction.ApplicationId;
            this.Token = interaction.Token;
        }
    }
}
