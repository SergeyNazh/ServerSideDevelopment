using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using WebApp.Extensions;
using WebApp.Hubs.Notification.Contracts;
using WebApp.Services.Notification;

namespace WebApp.Hubs.Notification
{
    [Authorize]
    public class NotificationHub(
        IConnectionsTracker connectionsTracker) 
        : Hub<INotificationHubClient>
    {
        private readonly IConnectionsTracker _connectionTracker = connectionsTracker;

        public override async Task OnConnectedAsync()
        {
            var userId = int.Parse(Context.User!.FindFirstValue(ClaimTypes.UserId)!);
            await _connectionTracker.AddConnectionForUserAsync(
                userId, 
                Context.ConnectionId, 
                Context.ConnectionAborted);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = int.Parse(Context.User!.FindFirstValue(ClaimTypes.UserId)!);
            await _connectionTracker.RemoveConnectionForUserAsync(
                userId,
                Context.ConnectionId,
                CancellationToken.None);
        }
    }

    public interface INotificationHubClient
    {
        Task ReceiveNotificationAsync(Contracts.NotificationDto notification);
    }
}
