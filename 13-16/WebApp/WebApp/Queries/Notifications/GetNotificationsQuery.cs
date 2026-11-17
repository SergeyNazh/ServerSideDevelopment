using WebApp.Commands;
using WebApp.Dtos.Notifications;
using WebApp.Shared;

namespace WebApp.Queries.Notifications
{
    public sealed record GetNotificationsQuery(
        int UserId)
        : ICommand<DataResult<IReadOnlyCollection<NotificationDto>>>;
}
