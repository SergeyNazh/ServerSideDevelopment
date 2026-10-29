namespace WebApp.Data.Entities
{
    public sealed class Comment : BaseEntity
    {
        public int UserId { get; set; }
        public int ArticleId { get; set; }
        public string Text { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsModerated { get; set; }

        public User User { get; set; }
    }
}
