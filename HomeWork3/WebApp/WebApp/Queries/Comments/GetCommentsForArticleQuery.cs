using WebApp.Dtos.Comments;
using WebApp.Shared;

namespace WebApp.Queries.Comments
{
    public sealed record GetCommentsForArticleQuery(
        int ArticleId,
        bool? Moderated = null) 
        : IQuery<DataResult<IReadOnlyCollection<CommentDto>>>;
}
