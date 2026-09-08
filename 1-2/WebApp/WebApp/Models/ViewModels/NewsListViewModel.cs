namespace WebApp.Models.ViewModels
{
    internal sealed class NewsListViewModel
    {
        internal IReadOnlyCollection<NewsModel> News { get; init; } = default!;
    }
}
