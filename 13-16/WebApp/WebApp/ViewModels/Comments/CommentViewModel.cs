namespace WebApp.ViewModels.Comments
{
    internal sealed class CommentViewModel
    {
        internal int Id { get; init; }
        internal int ArticleId { get; init; }
        internal int UserId { get; init; }
        internal string UserName { get; init; } = null!;
        internal string Text { get; init; } = null!;
        internal DateTime CreatedAt { get; init; }
        internal DateTime UpdatedAt { get; init; }
    }
}
