using WebApp.Shared;

namespace WebApp.Commands.Articles
{
    public sealed record DeleteArticleCommand(int Id) : ICommand<Result>;
}
