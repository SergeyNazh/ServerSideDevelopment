namespace WebApp.ViewModels.Comments
{
    internal sealed class CommentViewModel
    {
        internal int Id { get; init; }
        internal int ArticleId { get; init; }
        internal string UserName { get; init; } = null!;
        internal string Text { get; init; } = null!;
        internal DateTime CreatedAt { get; init; }
        internal bool IsModerated { get; init; }
    }
}
