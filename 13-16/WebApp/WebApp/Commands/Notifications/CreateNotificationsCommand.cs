using WebApp.Shared;

namespace WebApp.Commands.Notifications
{
    public sealed record CreateNotificationsCommand(
        int FromUserId,
        string Text,
        string? Link)
        : ICommand<Result>;
}
