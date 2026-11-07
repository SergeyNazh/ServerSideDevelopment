using Microsoft.EntityFrameworkCore;
using WebApp.Commands.Notifications;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Shared;

namespace WebApp.Handlers.Notifications
{
    public sealed class CreateNotificationsCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<CreateNotificationsCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<Result> Handle(
            CreateNotificationsCommand request, 
            CancellationToken cancellationToken)
        {
            var usersIds = _appDbContext.Users
                .AsNoTracking()
                .Where(u => u.Id != request.FromUserId)
                .Select(u => u.Id)
                .AsAsyncEnumerable();

            await foreach (var userId in usersIds.WithCancellation(cancellationToken))
            {
                var notification = new Notification
                {
                    UserId = userId,
                    Text = request.Text,
                    Link = request.Link,
                    SentAt = DateTime.UtcNow,
                    IsReaded = false
                };

                _appDbContext.Notifications.Add(notification);
            }

            await _appDbContext.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
