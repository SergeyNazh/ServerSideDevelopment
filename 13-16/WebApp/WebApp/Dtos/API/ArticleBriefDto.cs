namespace WebApp.Dtos.API
{
    public sealed class ArticleBriefDto
    {
        public int Id { get; init; }
        public string PreviewUrl { get; init; } = default!;
        public string Title { get; init; } = default!;
        public DateTime CreatedAt { get; init; }
    }
}
