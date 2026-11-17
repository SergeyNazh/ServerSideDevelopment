using WebApp.Dtos.Comments;
using WebApp.Shared;

namespace WebApp.Commands.Comments
{
    public sealed record CreateCommentCommand(
        int ArticleId,
        int UserId,
        string Text) : ICommand<DataResult<CommentDto>>;
}
