namespace WebApp.ViewModels.Comments
{
    internal sealed class ModerateCommentsViewModel
    {
        internal IReadOnlyCollection<CommentViewModel> Comments { get; init; } = default!;
    }
}
