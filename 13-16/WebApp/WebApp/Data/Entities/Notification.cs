namespace WebApp.Data.Entities
{
    public sealed class Notification : BaseEntity
    {
        public int UserId { get; set; }

        public string Text { get; set; } = default!;

        public string? Link { get; set; }

        public DateTime SentAt { get; set; } 

        public bool IsReaded { get; set; }
    }
}
