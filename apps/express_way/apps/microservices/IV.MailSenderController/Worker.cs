using System;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Reactive.Linq;
using System.Reactive.Disposables;
using Quartz;
using Quartz.Impl;

namespace IV.MailSenderController
{
    internal class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly AppSettings _settings;

        private readonly CompositeDisposable _disposer = new();

        public Worker(ILogger<Worker> logger, AppSettings settings)
        {
            _logger = logger;
            _settings = settings;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.Log(LogLevel.Information, "Service Start");

            try
            {
                // Grab the Scheduler instance from the Factory
                StdSchedulerFactory factory = new StdSchedulerFactory();
                IScheduler scheduler = await factory.GetScheduler();

                // and start it off
                await scheduler.Start();

                IJobDetail job = JobBuilder.Create<MailSendingJob>()
                 .WithIdentity("EmailSender", "Group1")
                 .Build();

                var trigger = TriggerBuilder.Create()
                    .WithIdentity("EmailSenderTrigger", "Group1")
                    .StartNow()
                    .WithCronSchedule(_settings.Schedule)
                    //.WithSimpleSchedule(x => x
                    //    .WithIntervalInSeconds(40)
                    //    .RepeatForever())
                    .Build();

                await scheduler.ScheduleJob(job, trigger);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {

            _disposer.Dispose();

            await base.StopAsync(cancellationToken);
            _logger.LogInformation("Service Stop");
        }

        public override void Dispose()
        {
            base.Dispose();
        }

    }
}
