namespace WebApp.ViewModels.Articles
{
    internal sealed class ArticlesListViewModel
    {
        internal IReadOnlyCollection<ArticleViewModel> Articles { get; init; } = default!;
        internal int CurrentPage { get; init; }
        internal int TotalPagesCount { get; init; }
    }
}
