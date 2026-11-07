using WebApp.Shared;

namespace WebApp.Commands.Notifications
{
    public sealed record ConfirmReadNotificationCommand(
        int UserId,
        int NotificationId)
        : ICommand<Result>;
}
