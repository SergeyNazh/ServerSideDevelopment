namespace WebApp.Services.Notification
{
    public interface INotificationService
    {
        Task NotifyAsync(
            string type,
            NotificationDto data, 
            CancellationToken cancellationToken = default);
    }

    public class NotificationDto
    {
        public string Text { get; init; } = default!;
        public string? Url { get; init; }
    }
}
