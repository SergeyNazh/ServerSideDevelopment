using WebApp.Shared;

namespace WebApp.Commands
{
    public sealed record LogArticleRequestCommand(string Url) 
        : ICommand<Result>;
}
