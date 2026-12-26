using Werewolf.Commands.DevCommands;
using Werewolf.Interfaces;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Werewolf.Control
{
    partial class Control: IGameCommandListener<StartNodesCommand>
    {
		public async Task ProcessCommand(StartNodesCommand command, IGamePlatform platform)
		{
            var nodeCount = Math.Min(command.NodeCount, 5);

            var message = await platform.SendMessageToChannel(command.Channel, new GameMessage($"Starting {nodeCount} new nodes...")
            {
                ReplySource = command.Source
            });

            try
            {
                this.StartNodes(nodeCount);
            }
            catch(ApplicationException ex)
            {
                message.Text = $"Starting new nodes failed: {ex.Message}";
                await platform.ModifyMessage(command.Channel, message);
            }
        }
    }
}
