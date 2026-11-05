using MediatR;
using Quartz;
using WebApp.Commands;

namespace WebApp.Jobs
{
    [DisallowConcurrentExecution]
    public sealed class SendMailNotificationsJob(
        IMediator mediator,
        ILogger<SendMailNotificationsJob> logger) : IJob
    {
        private readonly IMediator _mediator = mediator;
        private readonly ILogger<SendMailNotificationsJob> _logger = logger;

        public async ValueTask Execute(
            IJobExecutionContext context, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var command = new SendArticleCreatedNotificationCommand();
                await _mediator.Send(command, cancellationToken);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
        }
    }
}
