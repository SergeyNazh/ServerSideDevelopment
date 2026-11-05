using WebApp.Dtos.Comments;
using WebApp.Shared;

namespace WebApp.Queries.Comments
{
    public sealed record GetCommentQuery(int CommentId) : IQuery<DataResult<CommentDto>>;
}
