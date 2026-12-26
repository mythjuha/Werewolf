using Werewolf.Bot.Platform.Factories;
using Werewolf.Bot.Platform.TcpData;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Werewolf.Commands;
using Werewolf.Helpers;
using Werewolf.Hosting;
using Werewolf.Interfaces;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using static Werewolf.Commands.SelectionActionRequest;

namespace Werewolf.Bot.Platform
{
    public class Platform : WorkerService, IGamePlatform<IChannel, IMessage, BotUser, InteractionCallbackSource>
    {
        public static String Name => "DEV";
        public String PlatformName => Platform.Name;

        internal static Int64 ErrorChannelId { get; } = -1001098399855;
        internal static Int64 DebugChannelId { get; } = -1001077134233;

        public Int32 MessagesSent => 0;

        public IServiceProvider ServiceProvider { get; }
        public ILogger<Platform> Log { get; }
        public IChannelFactory? ChannelFactory { get; }
        public IMessageFactory? MessageFactory { get; }
        public IUserFactory UserFactory { get; }
        public ICallbackSourceFactory CallbackSourceFactory { get; }
        public IChannel? ErrorChannel { get; }
        public IChannel? DebugChannel { get; }

        private UdpClient Connection { get; set; }

        private IPEndPoint Receiver { get; set; }
        private IPEndPoint Destination { get; set; }

        private Dictionary<Type, Type> SupportedActions { get; } = [];

        public Platform(IServiceProvider serviceProvider, Int32 receivePort, Int32 destinationPort, BotUserFactory userFactory, InteractionCallbackSourceFactory callbackSourceFactory)
        {
            this.ServiceProvider = serviceProvider;
            this.Log = serviceProvider.GetRequiredService<ILogger<Platform>>();

            this.UserFactory = userFactory;
            this.CallbackSourceFactory = callbackSourceFactory;

            this.Receiver = new(IPAddress.Parse("127.0.0.1"), receivePort);
            this.Destination = new(IPAddress.Parse("127.0.0.1"), destinationPort);

            this.Connection = new UdpClient(this.Receiver);
            this.Connection.Client.ReceiveBufferSize = 10 * 1204; // 10kb
            this.WorkerInterval = 0;

            var reponseTypes = ReflectionHelper.GetTypesImplementingInterface<IActionResponse>(typeof(IActionResponse).Assembly); // typeof(ActionResponse<,>),

            foreach (var responseType in reponseTypes)
            {
                var baseType = responseType.BaseType;

                while(baseType != null && !baseType.IsGenericType)
                {
                    baseType = baseType.BaseType;
                }

                if (baseType == null || !baseType.IsGenericType)
                    continue;

                var requestType = baseType.GetGenericArguments().First();
                this.SupportedActions.Add(requestType, responseType);
            }
        }

        protected async override Task Execute()
        {
            //Console.WriteLine($"DEV PLAYER server started on port {this.Port}.");

            IPEndPoint? ep = null;

            // Store received data from client
            Byte[] receivedData = this.Connection.Receive(ref ep);

#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            Task.Run(async () =>
            {
                String json = Encoding.Default.GetString(receivedData);

                var message = System.Text.Json.JsonSerializer.Deserialize<TcpMessage>(json);

                if (message?.User == null)
                    return;

                this.Log.LogInformation($"{message.User.Name}: {message.Text}");

                if (message is TcpMessageRequest request)
                {
                    await this.ProcessRequest(request);
                }
                else if (message is TcpMessageResponse response)
                {
                    await this.ProcessResponse(response);
                }
            });
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        }

        private async Task ProcessResponse(TcpMessageResponse message)
        {
            foreach (var action in message.Responses)
            {
                if (action?.Request == null)
                    continue;

                if (action.Request.JType == null || action.Request.Data == null)
                    continue;

                var type = Type.GetType(action.Request.JType);

                if (type == null)
                    continue;

                var actionRequest = (ActionRequest?)JsonSerializer.Deserialize(action.Request.Data, type);

                if (actionRequest == null)
                    continue;

                if (this.SupportedActions.TryGetValue(actionRequest.GetType(), out var actionResponseType))
                {
                    var response = Activator.CreateInstance(actionResponseType);

                    if (response == null)
                        continue;
                                       
                    if (response is GameCommand gameCommand)
                    {
                        gameCommand.Platform = this;

                        if (message.User != null)
                            gameCommand.User = this.UserFactory.GetUser(message.User.PlatformId, message.User.Name);
                    }
                    
                    if (response is IActionResponse actionResponse)
                    {
                        actionResponse.Value = action.Response;
                    }

                    var handlerType = typeof(IGameCommandListener<>).MakeGenericType(response.GetType());
                    var service = this.ServiceProvider.GetService(handlerType);

                    if (service != null)
                    {
                        var method = handlerType.GetMethod(nameof(IGameCommandListener<>.ProcessCommand) ??
                              throw new InvalidOperationException($"ProcessCommand not found on {handlerType.Name}"));

                        if (method == null)
                            continue;

                        await (Task)method.Invoke(service, [response, this])!;

                        continue;
                    }
                    else
                    {
                        continue;
                    }
                }
                else
                {
                    continue;
                }
            }
        }

        private async Task ProcessRequest(TcpMessageRequest message)
        {
            if (message.Actions == null || message.Actions.Count == 0)
                return;

            var response = new TcpMessageResponse()
            {
                User = message.User
            };

            foreach (var action in message.Actions)
            {
                if (action?.JType == null || action?.Data == null)
                    continue;

                var type = Type.GetType(action.JType);

                if (type == null)
                    continue;

                var actionRequest = (ActionRequest?)JsonSerializer.Deserialize(action.Data, type);

                if (actionRequest is SelectionActionRequest optionsActionRequest)
                {
                    var result = await this.SelectValue(optionsActionRequest);

                    if (result != null)
                    {
                        response.Responses.Add(new()
                        {
                            Request = action,
                            Response = result.Value.Value
                        });
                    }
                }
            }

            this.SendData(response);
        }

        private async Task<Option?> SelectValue(SelectionActionRequest optionsActionRequest)
        {
            var options = optionsActionRequest.Options.ToArray();
            this.Log.LogInformation($"Available options: {String.Join(", ", options.Select((o, i) => $"{i}: {o.Label} ({o.Value})"))}");

            if (options.Length == 0)
                return null;

            await Task.Delay(Random.Shared.Next(15, 50) * 1000);

            return options[Random.Shared.Next(options.Length)];

            //Int32 selection = -1;

            //while (selection == -1)
            //{
            //    var input = Console.ReadLine();

            //    Int32.TryParse(input, out selection);
            //}

            //return options[selection];
        }

        public String GetUserHandle(IUser user)
        {
            return user.Name;
        }

        public async Task<IUser> GetBotInformation()
        {
            throw new NotSupportedException("This platform is for dev testing and should not need this method");
        }

        public async Task<IMessage> SendMessageToChannel(IChannel channel, IMessage message)
        {
            if (message.ReplySource != null)
            {

            }
            throw new NotSupportedException("This platform is for BOT players only and should not need to send messages to a channel");
        }

        public async Task<IMessage> SendMessageToUser(IUser user, IMessage message)
        {
            var tcpMessage = new TcpMessageRequest()
            {
                User = UserInfo.Create(user),
                Text = message.Text
            };

            if (message.Actions.Length != 0)
            {
                tcpMessage.Actions = message.Actions.Select(o => new TcpMessageRequestAction()
                {
                    JType = o.GetType().AssemblyQualifiedName,
                    Data = System.Text.Json.JsonSerializer.Serialize(o, o.GetType())
                }).ToList();
            }

            this.SendData(tcpMessage);

            return message;
        }

        private void SendData(TcpMessage tcpMessage)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(tcpMessage);
            var bytes = Encoding.Default.GetBytes(json);

            this.Connection.Send(bytes, bytes.Length, this.Destination);
        }

        public async Task<IMessage> ModifyMessage(IChannel channel, IMessage message)
        {
            return message;
        }

        public async Task<IMessage> ModifyPlayerMessage(IUser user, IMessage message)
        {
            return message;
        }

        public async Task DeleteMessageFromChannel(IChannel channel, IMessage message)
        {

        }

        public async Task<Int32> GetChannelMemberCount(IChannel channel)
        {
            return 0;
        }

        public Task LeaveChannel(IChannel channel)
        {
            // TODO: Implement the method to make the bot leave the channel/guild
            throw new NotImplementedException();
        }

        public async Task<Boolean> IsUserChannelAdministrator(IUser user, IChannel channel)
        {
            return await ValueTask.FromResult(true);
        }

        public Task SendDocumentToChannel(IChannel channel, String fileName, Stream fileStream, ICallbackSource source)
        {
            throw new NotImplementedException();
        }
    }
}
