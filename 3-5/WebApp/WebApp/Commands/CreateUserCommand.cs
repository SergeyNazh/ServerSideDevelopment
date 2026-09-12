using WebApp.Shared;

namespace WebApp.Commands
{
    public sealed record CreateUserCommand(
        string Name,
        string Email,
        string Password)
        : ICommand<DataResult<int>>;
}
