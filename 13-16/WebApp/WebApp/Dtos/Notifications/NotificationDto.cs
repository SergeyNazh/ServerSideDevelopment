namespace WebApp.Dtos.Notifications
{
    public sealed class NotificationDto
    {
        public int Id { get; init; }
        public int UserId { get; init; }

        public string Text { get; init; } = default!;

        public string? Link { get; init; }

        public DateTime SentAt { get; init; }

        public bool IsReaded { get; init; }
    }
}
