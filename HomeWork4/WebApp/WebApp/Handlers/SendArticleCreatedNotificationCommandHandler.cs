using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebApp.Commands;
using WebApp.Data;
using WebApp.Data.Enums;
using WebApp.Dtos.Articles;
using WebApp.Services.Mail;

namespace WebApp.Handlers
{
    public sealed class SendArticleCreatedNotificationCommandHandler(
        AppDbContext appDbContext,
        IMailService mailService) 
        : ICommandHandler<SendArticleCreatedNotificationCommand>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMailService _mailService = mailService;

        public async Task Handle(
            SendArticleCreatedNotificationCommand request, 
            CancellationToken cancellationToken)
        {
            var outboxMessages = _appDbContext.OutboxMessages
                .Where(om => om.Type == "ArticleCreated"
                    && om.Status == OutboxMessageStatusType.Wait)
                .OrderBy(om => om.CreatedAt)
                .Take(50)
                .AsAsyncEnumerable();

            var emails = await _appDbContext.Users
                .Select(u => u.Email)
                .ToListAsync(cancellationToken);

            await foreach (var outboxMessage in outboxMessages.WithCancellation(cancellationToken))
            {
                try
                {
                    var articleCreatedPayload = JsonSerializer.Deserialize<ArticleCreatedPayloadDto>(outboxMessage.Payload);
                    ArgumentNullException.ThrowIfNull(articleCreatedPayload);

                    var messageSubject = "Опубликована новая статья";
                    var messageBody = $"Опубликована новая статья с заголовком \"{articleCreatedPayload.Title}\".\nВы можете с ней ознакомится по ссылке: https://localhost:7065/articles/{articleCreatedPayload.Id}";

                    var sendTasks = emails
                        .Select(e => _mailService.SendMessageAsync(
                            e,
                            messageSubject,
                            messageBody,
                            cancellationToken));

                    await Task.WhenAll(sendTasks);

                    outboxMessage.Status = OutboxMessageStatusType.Processed;
                }
                catch(TaskCanceledException)
                {
                    throw;
                }
                catch
                {
                    outboxMessage.Status = OutboxMessageStatusType.Failed;
                }
            }

            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
