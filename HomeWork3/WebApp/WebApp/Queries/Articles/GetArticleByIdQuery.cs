using WebApp.Data.Entities;
using WebApp.Shared;

namespace WebApp.Queries.Articles
{
    public sealed record GetArticleByIdQuery(int Id) : IQuery<DataResult<Article>>;
}
