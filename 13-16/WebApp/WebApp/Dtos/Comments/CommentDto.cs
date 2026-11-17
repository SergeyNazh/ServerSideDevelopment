namespace WebApp.Dtos.Comments
{
    public sealed class CommentDto
    {
        public int Id { get; init; }
        public int ArticleId { get; init; }
        public int UserId { get; init; }
        public string UserName { get; init; } = null!;
        public string Text { get; init; } = null!;
        public DateTime CreatedAt { get; init; }
        public DateTime UpdatedAt { get; init; }
        public bool? IsModerated { get; init; }
    }
}
