namespace WebApp.Data.Entities
{
    public sealed class Article : BaseEntity
    {
        public string PreviewUrl { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Content { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = default;

        public List<Comment> Comments { get; set; }
    }
}
