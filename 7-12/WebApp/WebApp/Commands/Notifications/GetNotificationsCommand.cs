using WebApp.Dtos.Notifications;
using WebApp.Shared;

namespace WebApp.Commands.Notifications
{
    public sealed record GetNotificationsCommand(
        int UserId)
        : ICommand<DataResult<IReadOnlyCollection<NotificationDto>>>;
}
