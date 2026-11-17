using Microsoft.EntityFrameworkCore;
using WebApp.Commands;
using WebApp.Data;
using WebApp.Data.Enums;
using WebApp.Services.Mail;
using WebApp.Shared;

namespace WebApp.Handlers
{
    public sealed class SendTodayStatisticsCommandHandler(
        AppDbContext appDbContext,
        IMailService mailService)
        : ICommandHandler<SendTodayStatisticsCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMailService _mailService = mailService;

        public async Task<Result> Handle(
            SendTodayStatisticsCommand request, 
            CancellationToken cancellationToken)
        {
            var viewsCount = await _appDbContext.ArticleRequests
                .Where(ar => ar.RequestedAt.Date == DateTime.Today)
                .CountAsync(cancellationToken);

            var commentsCount = await _appDbContext.Comments
                .Where(c => c.UpdatedAt.Date == DateTime.Today)
                .CountAsync(cancellationToken);

            var getModeratorEmails = await _appDbContext.Users
                .Where(u => u.Roles
                    .Any(r => r.Name == Roles.ModeartorRoleName))
                .Select(u => u.Email)
                .ToArrayAsync(cancellationToken);

            try
            {
                var subject = $"Статистика за {DateTime.Today:dd.MM.yyyy}";
                var text = $"Просмотры: {viewsCount}\nКомментарии: {commentsCount}";

                var tasks = getModeratorEmails
                    .Select(e => _mailService.SendMessageAsync(e, subject, text, cancellationToken));

                await Task.WhenAll(tasks);
            }
            catch(TaskCanceledException)
            {
                throw;
            }
            catch { }

            return Result.Success();
        }
    }
}
