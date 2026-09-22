using WebApp.Shared;

namespace WebApp.Commands
{
    public sealed record DeleteArticleCommand(int Id) : ICommand<Result>;
}
