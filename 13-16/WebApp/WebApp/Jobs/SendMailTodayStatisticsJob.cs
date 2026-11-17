using MediatR;
using Quartz;
using WebApp.Commands;

namespace WebApp.Jobs
{
    [DisallowConcurrentExecution]
    public sealed class SendMailTodayStatisticsJob(
        IMediator mediator,
        ILogger<SendMailTodayStatisticsJob> logger) 
        : IJob
    {
        private readonly IMediator _mediator = mediator;
        private readonly ILogger<SendMailTodayStatisticsJob> _logger = logger;

        public async ValueTask Execute(
            IJobExecutionContext context, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var sendMailTodayStatistics = new SendTodayStatisticsCommand();
                await _mediator.Send(sendMailTodayStatistics, cancellationToken);
            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
