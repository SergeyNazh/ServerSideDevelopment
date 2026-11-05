using WebApp.Shared;

namespace WebApp.Commands.Comments
{
    public sealed record DeleteCommentCommand(
        int UserId,
        int CommentId)
        : ICommand<Result>;
}
