namespace WebApp.Hubs.Notification.Contracts
{
    public sealed class NotificationDto
    {
        public required string Type { get; init; } = default!;
        public object? Data { get; init; }
    }
}
