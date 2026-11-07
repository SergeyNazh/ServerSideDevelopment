using Microsoft.EntityFrameworkCore;
using WebApp.Commands.Notifications;
using WebApp.Data;
using WebApp.Dtos.Notifications;
using WebApp.Shared;

namespace WebApp.Handlers.Notifications
{
    public sealed class GetNotificationsCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<GetNotificationsCommand, DataResult<IReadOnlyCollection<NotificationDto>>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<DataResult<IReadOnlyCollection<NotificationDto>>> Handle(
            GetNotificationsCommand request, 
            CancellationToken cancellationToken)
        {
            var result = await _appDbContext.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == request.UserId
                    && !n.IsReaded)
                .OrderByDescending(n => n.SentAt)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    UserId = n.UserId,
                    Text = n.Text,
                    Link = n.Link,
                    SentAt = n.SentAt,
                    IsReaded = n.IsReaded
                })
                .ToArrayAsync(cancellationToken);

            return DataResult<IReadOnlyCollection<NotificationDto>>.Success(result);
        }
    }
}
