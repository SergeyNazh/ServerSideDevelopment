using WebApp.Dtos.Comments;
using WebApp.Shared;

namespace WebApp.Queries.Comments
{
    public sealed record GetCommentsForModerationQuery(
        int UserId) 
        : IQuery<DataResult<IReadOnlyCollection<CommentDto>>>;
}
