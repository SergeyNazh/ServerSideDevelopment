using WebApp.Shared;

namespace WebApp.Queries.Articles
{
    public sealed record GetArticlesPageQuery(
        int Page = 1) 
        : IQuery<DataResult<ArticlesPage>>;
}
