using Microsoft.EntityFrameworkCore;
using WebApp.Commands.Notifications;
using WebApp.Data;
using WebApp.Shared;

namespace WebApp.Handlers.Notifications
{
    public sealed class ConfirmReadNotificationCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<ConfirmReadNotificationCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<Result> Handle(
            ConfirmReadNotificationCommand request, 
            CancellationToken cancellationToken)
        {
            var notification = await _appDbContext.Notifications
                .SingleOrDefaultAsync(
                    n => n.Id == request.NotificationId
                        && n.UserId == request.UserId,
                    cancellationToken);

            if (notification is null)
                return Result.Failure("Ошибка валидации");

            notification.IsReaded = true;

            await _appDbContext.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
