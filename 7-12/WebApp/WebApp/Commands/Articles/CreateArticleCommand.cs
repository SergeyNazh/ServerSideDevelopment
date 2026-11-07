using WebApp.Contracts.Articles;
using WebApp.Data.Entities;
using WebApp.Shared;

namespace WebApp.Commands.Articles
{
    public sealed record CreateArticleCommand(
        string Title,
        string Content,
        PreviewImage PreviewImage)
        : ICommand<DataResult<Article>>;
}
