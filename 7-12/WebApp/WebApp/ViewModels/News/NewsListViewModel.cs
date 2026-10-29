namespace WebApp.ViewModels.News
{
    internal sealed class NewsListViewModel
    {
        internal IReadOnlyCollection<NewsViewModel> News { get; init; } = default!;
    }
}
