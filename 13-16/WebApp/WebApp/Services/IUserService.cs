using WebApp.Shared;

namespace WebApp.Services
{
    public interface IUserService
    {
        Task<Result> LoginAsync(
            string email, 
            string password,
            CancellationToken cancellationToken = default);

        Task<Result> RegisterAsync(
            string name, 
            string email, 
            string password,
            CancellationToken cancellationToken = default);

        Task<DataResult<string>> TokenAsync(
            string email,
            string password,
            CancellationToken cancellationToken = default);

        Task ExitAsync();
    }
}
