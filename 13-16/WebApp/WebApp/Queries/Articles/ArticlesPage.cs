using WebApp.Data.Entities;

namespace WebApp.Queries.Articles
{
    public sealed class ArticlesPage
    {
        public int CurrentPage { get; init; }
        public int TotalPagesCount { get; init; }
        public IReadOnlyCollection<Article> Articles { get; init; } = default!;
    }
}
