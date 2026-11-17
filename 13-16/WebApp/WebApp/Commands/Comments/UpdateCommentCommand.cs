using WebApp.Shared;

namespace WebApp.Commands.Comments
{
    public sealed record UpdateCommentCommand(
        int UserId,
        int CommentId,
        string Text)
        : ICommand<Result>;
}
