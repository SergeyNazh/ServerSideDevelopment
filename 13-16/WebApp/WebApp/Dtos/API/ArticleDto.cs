namespace WebApp.Dtos.API
{
    public sealed class ArticleDto
    {
        public int Id { get; init; }
        public string PreviewUrl { get; init; } = default!;
        public string Title { get; init; } = default!;
        public string Content { get; init; } = default!;
        public DateTime CreatedAt { get; init; }
        public IReadOnlyCollection<CommentDto> Comments { get; init; } = null!;
    }
}
