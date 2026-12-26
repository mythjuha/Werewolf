using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace Werewolf.Hosting
{
    public abstract class WorkerService : BackgroundService
    {
        protected Int32 WorkerInterval { get; set; } = 1000;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await this.Execute();

                if (this.WorkerInterval != 0)
                    await Task.Delay(this.WorkerInterval, stoppingToken);
            }
        }

        protected abstract Task Execute();
    }
}
