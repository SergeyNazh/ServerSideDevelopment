using Microsoft.EntityFrameworkCore;
using WebApp.Commands;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Data.Enums;
using WebApp.Services.Hash;
using WebApp.Shared;

namespace WebApp.Handlers
{
    public sealed class CreateUserCommandHandler(
        AppDbContext appDbContext,
        IHashService hashService,
        ILogger<CreateUserCommandHandler> logger)
        : ICommandHandler<CreateUserCommand, DataResult<int>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IHashService _hashService = hashService;
        private readonly ILogger<CreateUserCommandHandler> _logger = logger;

        public async Task<DataResult<int>> Handle(
            CreateUserCommand request, 
            CancellationToken cancellationToken)
        {
            try
            {
                var emailAlreadyUsed = await _appDbContext.Users
                    .AnyAsync(
                        u => u.Email == request.Email,
                        cancellationToken);

                if (emailAlreadyUsed)
                    return DataResult<int>.Failure("Данная почта уже используется");

                var role = await _appDbContext.Roles
                    .SingleAsync(
                        static r => r.Id == Roles.ReaderRoleId,
                        cancellationToken);

                var user = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    PasswordHash = _hashService.ComputeHash(request.Password),
                    Roles = [role]
                };

                _appDbContext.Users.Add(user);
                await _appDbContext.SaveChangesAsync(cancellationToken);

                return user.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
                return DataResult<int>.Failure("Не удалось зарегистрироваться");
            }
        }
    }
}
