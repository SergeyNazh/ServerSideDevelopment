using MediatR;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using WebApp.Commands.Notifications;
using WebApp.Extensions;
using WebApp.Hubs.Notification;

namespace WebApp.Services.Notification
{
    internal sealed class HubAndDbNotificationService(
        IHubContext<NotificationHub, INotificationHubClient> hubContext,
        IMediator mediator,
        IConnectionsTracker connectionsTracker,
        IHttpContextAccessor httpContextAccessor)
        : INotificationService
    {
        private readonly IConnectionsTracker _connectionTracker = connectionsTracker;
        private readonly IMediator _mediator = mediator;
        private readonly IHubContext<NotificationHub, INotificationHubClient> _hubContext = hubContext;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task NotifyAsync(
            string type,
            NotificationDto data,
            CancellationToken cancellationToken = default)
        {
            var httpContext = _httpContextAccessor.HttpContext!;
            var userId = int.Parse(httpContext.User.FindFirstValue(ClaimTypes.UserId)!);

            var createNotificationsCommand = new CreateNotificationsCommand(
                userId,
                data.Text,
                data.Url);

            await _mediator.Send(createNotificationsCommand, cancellationToken);

            var userConnections = await _connectionTracker.GetConnectionsForUserAsync(userId, cancellationToken);

            var notification = new Hubs.Notification.Contracts.NotificationDto
            {
                Type = type,
                Data = data
            };

            await _hubContext.Clients
                .AllExcept(userConnections)
                .ReceiveNotificationAsync(notification);
        }
    }
}
