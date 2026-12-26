using NetCord;
using NetCord.Services.ComponentInteractions;

using Werewolf.Discord.Factories;
using Werewolf.Commands.Actions.GameActions.NightActions;

namespace Werewolf.Discord.Commands.Actions
{
    public class NightActionsComponent : BaseOptionsComponent
    {
        public NightActionsComponent(IServiceProvider serviceProvider, Platform platform, DiscordChannelFactory channelFactory, DiscordUserFactory userFactory) : base(serviceProvider, platform, channelFactory, userFactory)
        {
        }

        [ComponentInteraction(ArsonistActionRequest.ActionId)]
        public async Task Arsonist()
        {
            await this.ProccessResponse<ArsonistActionResponse>();
        }

        [ComponentInteraction(ChemistActionRequest.ActionId)]
        public async Task Chemist()
        {
            await this.ProccessResponse<ChemistActionResponse>();
        }

        [ComponentInteraction(CultistConvertActionRequest.ActionId)]
        public async Task Cultist()
        {
            await this.ProccessResponse<CultistConvertActionResponse>();
        }

        [ComponentInteraction(EatActionRequest.ActionId)]
        public async Task Eat()
        {
            await this.ProccessResponse<EatActionResponse>();
        }

        [ComponentInteraction(EatMoreActionRequest.ActionId)]
        public async Task EatMore()
        {
            await this.ProccessResponse<EatMoreActionResponse>();
        }

        [ComponentInteraction(GuardActionRequest.ActionId)]
        public async Task Guardian()
        {
            await this.ProccessResponse<GuardActionResponse>();
        }

        [ComponentInteraction(HarlotVisitActionRequest.ActionId)]
        public async Task HarlotVisit()
        {
            await this.ProccessResponse<HarlotVisitActionResponse>();
        }

        [ComponentInteraction(CultistHuntActionRequest.ActionId)]
        public async Task Hunter()
        {
            await this.ProccessResponse<CultistHuntActionResponse>();
        }

        [ComponentInteraction(SeeActionRequest.ActionId)]
        public async Task See()
        {
            await this.ProccessResponse<SeeActionResponse>();
        }

        [ComponentInteraction(SerialKillerActionRequest.ActionId)]
        public async Task SerialKiller()
        {
            await this.ProccessResponse<SerialKillerActionResponse>();
        }

        [ComponentInteraction(SnowWolfFreezeActionRequest.ActionId)]
        public async Task SnowWolf()
        {
            await this.ProccessResponse<SnowWolfFreezeActionResponse>();
        }

        [ComponentInteraction(ThiefActionRequest.ActionId)]
        public async Task Thief()
        {
            await this.ProccessResponse<ThiefActionResponse>();
        }
    }
}
