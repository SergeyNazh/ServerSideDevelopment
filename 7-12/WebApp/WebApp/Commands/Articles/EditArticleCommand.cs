using WebApp.Contracts.Articles;
using WebApp.Shared;

namespace WebApp.Commands.Articles
{
    public sealed record EditArticleCommand(
        int Id,
        string Title,
        string Content,
        PreviewImage? PreviewImage = null)
        : ICommand<Result>;
}
