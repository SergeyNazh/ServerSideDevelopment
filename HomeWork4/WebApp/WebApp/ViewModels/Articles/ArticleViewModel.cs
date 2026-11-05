namespace WebApp.ViewModels.Articles
{
    internal sealed class ArticleViewModel
    {
        internal int Id { get; init; }
        internal string PreviewUrl { get; init; } = default!;
        internal string Title { get; init; } = default!;
        internal DateTime CreatedAt { get; init; }
    }
}
