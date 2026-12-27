using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NetCord;
using NetCord.Rest;
using System.Diagnostics;
using System.Text.Json;
using Werewolf.Commands;
using Werewolf.Discord.Commands;
using Werewolf.Discord.Factories;
using Werewolf.Discord.Model;
using Werewolf.Interfaces;

namespace Werewolf.Discord
{
    public class Platform : GamePlatform<DiscordChannel, DiscordMessage, DiscordUser, InteractionCallbackSource>
    {
        public static String Name => "Discord";
        internal static Int64 ErrorChannelId = -1001098399855;
        internal static Int64 DebugChannelId = -1001077134233;

        public override String PlatformName => Name;

        private IServiceProvider ServiceProvider { get; }
        private ILogger Log { get; }

        public override IChannelFactory ChannelFactory { get; }
        public override IMessageFactory MessageFactory { get; }
        public override IUserFactory UserFactory { get; }
        public override ICallbackSourceFactory CallbackSourceFactory { get; }

        private NetCord.Rest.RestClient DiscordClient { get; }
        public override IChannel? ErrorChannel { get; }
        public override IChannel? DebugChannel { get; }

        public Platform(IServiceProvider serviceProvider, RestClient restClient, DiscordChannelFactory channelFactory, DiscordMessageFactory messageFactory, DiscordUserFactory userFactory, InteractionCallbackSourceFactory callbackSourceFactory)
        {
            this.ServiceProvider = serviceProvider;
            this.Log = serviceProvider.GetRequiredService<ILogger<Platform>>();

            this.ChannelFactory = channelFactory;
            this.MessageFactory = messageFactory;
            this.UserFactory = userFactory;
            this.CallbackSourceFactory = callbackSourceFactory;

            this.DiscordClient = restClient;

            //this.ErrorChannel = this.ChannelFactory.GetChannel(ErrorChannelId);
            //this.DebugChannel = this.ChannelFactory.GetChannel(DebugChannelId);
        }

        public override String GetUserHandle(IUser user)
        {
            return $"<@{user.PlatformId}>";
        }

        public override async Task<IUser> GetBotInformation()
        {
            CurrentUser botUser = await this.DiscordClient.GetCurrentUserAsync();
            return new DiscordUser(this, botUser, null);
        }

        protected override async Task<IMessage> SendMessageToChannel(DiscordChannel channel, IMessage message)
        {
            var platformMessage = message as DiscordMessage ?? new DiscordMessage(message);

            var reply = await this.Reply(platformMessage);

            if (reply != null)
                return reply;

            var response = await this.DiscordClient.SendMessageAsync(channel.DiscordId, new MessageProperties()
            {
                Content = message.Text,
                Components = Helpers.Actions.BuildMessageCommands(message.Actions, out IEnumerable<CommandActionRequest>? unsentCommandActions)
            });

            if (response != null)
            {
                platformMessage.Id = Convert.ToInt64(response.Id);
                platformMessage.Message = response;
            }

            return platformMessage;
        }

        protected override async Task<IMessage> SendMessageToUser(DiscordUser user, IMessage message)
        {
            var platformMessage = message as DiscordMessage ?? new DiscordMessage(message);

            var reply = await this.Reply(platformMessage);

            if (reply != null)
                return reply;

            if (user.DMChannel == null)
            {
                if (user.User == null)
                    user.User = await this.DiscordClient.GetUserAsync(user.DiscordId);

                user.DMChannel = await user.User.GetDMChannelAsync();
            }

            var components = Helpers.Actions.BuildMessageCommands(message.Actions, out IEnumerable<CommandActionRequest>? unsentCommandActions);

            try
            {
                var response = await this.DiscordClient.SendMessageAsync(
                    user.DMChannel.Id,
                    new MessageProperties()
                    {
                        Content = message.Text,
                        Components = components
                    }
                );

                if (response != null)
                {
                    platformMessage.Id = Convert.ToInt64(response.Id);
                    platformMessage.Message = response;
                }

                while (unsentCommandActions != null && unsentCommandActions.Any())
                {
                    components = Helpers.Actions.BuildCommandActions(unsentCommandActions, out unsentCommandActions);

                    await this.DiscordClient.SendMessageAsync(
                        user.DMChannel.Id,
                        new MessageProperties()
                            {
                                Components = components
                            }
                        );
                }

                return platformMessage;
            }
            catch (Exception)
            {
                var json = JsonSerializer.Serialize(components);
                Debug.WriteLine(json);

                throw;
            }
        }

        protected override async Task<IMessage> ModifyMessage(DiscordChannel channel, DiscordMessage message)
        {
            if (message?.Message == null)
                throw new ArgumentException("DiscordMessage is null", nameof(message.Message));

            await message.Message.ModifyAsync(options => {
                options.Content = message.Text;
                options.Components = Helpers.Actions.BuildMessageCommands(message.Actions, out IEnumerable<CommandActionRequest>? unsentCommandActions);
            });

            return message;
        }

        protected override async Task<IMessage> ModifyPlayerMessage(DiscordUser user, DiscordMessage message)
        {
            if (message?.Message == null)
                throw new ArgumentException("DiscordMessage is null", nameof(message.Message));

            await message.Message.ModifyAsync(options => {
                options.Content = message.Text;
                options.Components = Helpers.Actions.BuildMessageCommands(message.Actions, out IEnumerable<CommandActionRequest>? unsentCommandActions);
            });

            return message;
        }

        protected override async Task DeleteMessageFromChannel(DiscordChannel channel, DiscordMessage message)
        {
            if (message.Message?.Id == null)
                return;

            await this.DiscordClient.DeleteMessageAsync(channel.DiscordId, message.Message.Id);
        }

        protected override async Task<Int32> GetChannelMemberCount(DiscordChannel channel)
        {
            return 0;

            // Discord does not provide a direct way to get the member count for a text channel, so we need to check the permissions of each member in the guild to see if they can view the channel.
            // As this is a potentially expensive operation, we will return 0 for now and implement this later if needed.

            //foreach (var user in guild.Users.Values)
            //{
            //    // Check if the user has permission to view the text channel
            //    var permissions = guild.GetPermissions(user, channel);
            //    if (permissions.HasFlag(Permissions.ViewChannel))
            //    {
            //        accessibleMemberCount++;
            //    }
            //}
        }

        protected override Task LeaveChannel(DiscordChannel channel)
        {
            // TODO: Implement the method to make the bot leave the channel/guild
            throw new NotImplementedException();
        }

        private async Task<IMessage?> Reply(DiscordMessage message)
        {
            var success = false;

            if (message?.ReplySource == null)
                return null;

            try
            {
                RestMessage? response = null;

                if (message.ReplySource is InteractionCallbackSource callbackSource && callbackSource.ApplicationId != null && !String.IsNullOrWhiteSpace(callbackSource.Token))
                {
                    response = await this.DiscordClient.ExecuteWebhookAsync(callbackSource.ApplicationId.Value, callbackSource.Token,
                        new()
                        {
                            Content = message.Text,
                            Components = Helpers.Actions.BuildMessageCommands(message.Actions, out IEnumerable<CommandActionRequest>? unsentCommandActions)
                        });

                    success = true;
                }
                else if (message.ReplySource is InteractionSource interactionSource && interactionSource.ApplicationId != null && !String.IsNullOrWhiteSpace(interactionSource.Token))
                {
                    response = await this.DiscordClient.ExecuteWebhookAsync(interactionSource.ApplicationId.Value, interactionSource.Token,
                     new()
                     {
                         Content = message.Text,
                         Components = Helpers.Actions.BuildMessageCommands(message.Actions, out IEnumerable<CommandActionRequest>? unsentCommandActions)
                     });

                    success = true;
                }
                else if (message.ReplySource is InteractionModifyMessageSource modifyMessageSource && modifyMessageSource.ApplicationId != null && !String.IsNullOrWhiteSpace(modifyMessageSource.Token) && modifyMessageSource.ChannelId != null && modifyMessageSource.MessageId != null)
                {
                    response = await this.DiscordClient.ModifyInteractionResponseAsync(
                        modifyMessageSource.ApplicationId.Value,
                        modifyMessageSource.Token,
                        o =>
                        {

                            o.Content = message.Text;
                            o.Components = Helpers.Actions.BuildMessageCommands(message.Actions, out IEnumerable<CommandActionRequest>? unsentCommandActions);
                        }
                    );

                    success = true;
                }

                if (response != null)
                {
                    message.Id = Convert.ToInt64(response.Id);
                    message.Message = response;
                }
            }
            catch (Exception ex)
            {
                this.Log.LogError(ex, ex.Message);
            }

            if (success)
                return message; 
            else
                return null;
        }

        public override async Task<Boolean> IsUserChannelAdministrator(DiscordUser user, DiscordChannel channel)
        {
            if (channel.Channel == null)
                channel.Channel = await this.DiscordClient.GetChannelAsync(channel.DiscordId);

            if (channel.Channel is not TextGuildChannel dc)
                return false;

            var guild = await this.DiscordClient.GetGuildAsync(dc.GuildId);

            if (guild == null)
                return false;

            var du = await guild.GetUserAsync(user.DiscordId);

            if (du == null)
                return false;

            var permissions = du.GetChannelPermissions(guild, dc);

            return permissions.HasFlag(Permissions.ManageMessages);
        }
    }
}
