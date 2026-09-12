namespace WebApp.ViewModels.Articles
{
    internal sealed class ArticleDetailsViewModel
    {
        internal int Id { get; init; }
        internal string Title { get; init; } = default!;
        internal string Content { get; init; } = default!;
        internal DateTime CreatedAt { get; init; }
    }
}
