using NetCord;
using NetCord.Services.ComponentInteractions;

using Werewolf.Discord.Factories;
using Werewolf.Commands.Actions.GameActions.DayActions;

namespace Werewolf.Discord.Commands.Actions
{
    public class DayCommandActionsComponent : BaseButtonActionComponent
    {
        public DayCommandActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(BlacksmithActionRequest.ActionId)]
        public async Task Blacksmith(Int64 channelId, String result)
        {
            await this.ProccessResponse(new BlackSmithActionResponse()
            {
                Channel = this.ChannelFactory.GetChannel(channelId, null),
                Value = result
            });
        }

        [ComponentInteraction(SandmanActionRequest.ActionId)]
        public async Task Sandman(Int64 channelId, String result)
        {
            await this.ProccessResponse(new SandmanActionResponse()
            {
                Channel = this.ChannelFactory.GetChannel(channelId, null),
                Value = result
            });
        }


        [ComponentInteraction(TroubleMakerActionRequest.ActionId)]
        public async Task TroubleMaker(Int64 channelId, String result)
        {
            await this.ProccessResponse(new TroubleMakerActionResponse()
            {
                Channel = this.ChannelFactory.GetChannel(channelId, null),
                Value = result
            });
        }
    }

    public class DayActionsComponent : BaseOptionsComponent
    {
        public DayActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(ChefActionRequest.ActionId)]
        public async Task Chef()
        {
            await this.ProccessResponse<ChefActionResponse>();
        }

        [ComponentInteraction(DetectiveActionRequest.ActionId)]
        public async Task Detective()
        {
            await this.ProccessResponse<DetectiveActionResponse>();
        }

        [ComponentInteraction(GunnerActionRequest.ActionId)]
        public async Task Gunner()
        {
            await this.ProccessResponse<GunnerActionResponse>();
        }

        [ComponentInteraction(PumpkinActionRequest.ActionId)]
        public async Task Pumpkin()
        {
            await this.ProccessResponse<PumpkinActionResponse>();
        }
    }
}
