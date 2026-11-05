using WebApp.Shared;

namespace WebApp.Commands.Comments
{
    public sealed record ModerateCommentCommand(
        int UserId,
        int CommentId,
        bool ModerateStatus)
        : ICommand<Result>;
}
