using WebApp.Commands;
using WebApp.Data.Entities;
using WebApp.Shared;

namespace WebApp.Queries
{
    public sealed record GetUserByCredintailsQuery(
        string Email,
        string Password)
        : IQuery<DataResult<User>>;
}
