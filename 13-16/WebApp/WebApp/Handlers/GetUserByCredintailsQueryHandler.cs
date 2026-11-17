using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Queries;
using WebApp.Services.Hash;
using WebApp.Shared;

namespace WebApp.Handlers
{
    public sealed class GetUserByCredintailsQueryHandler(
        AppDbContext appDbContext,
        IHashService hashService,
        ILogger<GetUserByCredintailsQueryHandler> logger)
        : IQueryHandler<GetUserByCredintailsQuery, DataResult<User>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IHashService _hashService = hashService;
        private readonly ILogger<GetUserByCredintailsQueryHandler> _logger = logger;

        public async Task<DataResult<User>> Handle(
            GetUserByCredintailsQuery request, 
            CancellationToken cancellationToken)
        {
            try
            {
                var passwordHash = _hashService.ComputeHash(request.Password);

                var user = await _appDbContext.Users
                    .AsNoTracking()
                    .Include(static u => u.Roles)
                    .FirstOrDefaultAsync(
                        u => u.Email == request.Email
                            && u.PasswordHash == passwordHash,
                        cancellationToken);

                return user is not null
                    ? DataResult<User>.Success(user)
                    : DataResult<User>.Failure("Неверный логин или пароль");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return DataResult<User>.Failure("Не удалось произвести проверку");
            }
        }
    }
}
