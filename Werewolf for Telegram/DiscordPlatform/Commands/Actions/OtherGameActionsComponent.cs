using NetCord;
using NetCord.Services.ComponentInteractions;

using Werewolf.Discord.Factories;
using Werewolf.Commands.Actions.GameActions;

namespace Werewolf.Discord.Commands.Actions
{
    public class OtherGameCommandActionsComponent : BaseButtonActionComponent
    {
        public OtherGameCommandActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(MayorRevealActionRequest.ActionId)]
        public async Task Mayor(Int64 channelId, String result)
        {
            await this.ProccessResponse(new MayorRevealActionResponse()
            {
                Value = result,
                Channel = this.ChannelFactory.GetChannel(channelId, null)
            });
        }

        [ComponentInteraction(PacifistPeaceActionRequest.ActionId)]
        public async Task Pacifist(Int64 channelId, String result)
        {
            await this.ProccessResponse(new PacifistPeaceActionResponse()
            {
                Value = result,
                Channel = this.ChannelFactory.GetChannel(channelId, null)
            });
        }
    }

    public class OtherGameActionsComponent : BaseOptionsComponent
    {
        public OtherGameActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(LynchActionRequest.ActionId)]
        public async Task Lynch()
        {
            await this.ProccessResponse<LynchActionResponse>();
        }

        [ComponentInteraction(CupidFirstPickActionRequest.ActionId)]
        public async Task CupidFirstPick()
        {
            await this.ProccessResponse<CupidFirstPickActionResponse>();
        }

        [ComponentInteraction(CupidSecondPickActionRequest.ActionId)]
        public async Task CupidSecondPick()
        {
            await this.ProccessResponse<CupidSecondPickActionResponse>();
        }

        [ComponentInteraction(DoppelgangerActionRequest.ActionId)]
        public async Task Doppelganger()
        {
            await this.ProccessResponse<DoppelgangerActionResponse>();
        }

        [ComponentInteraction(WildChildRoleModelActionRequest.ActionId)]
        public async Task WildChild()
        {
            await this.ProccessResponse<WildChildRoleModelActionResponse>();
        }
    }
}
