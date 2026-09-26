using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using WebApp.Commands;
using WebApp.Extensions;
using WebApp.Queries;
using WebApp.Shared;

namespace WebApp.Services
{
    internal sealed class UserService(
        IMediator mediator,
        IHttpContextAccessor httpContextAccessor) 
        : IUserService
    {
        private readonly IMediator _mediator = mediator;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public async Task<Result> LoginAsync(
            string email, 
            string password, 
            CancellationToken cancellationToken = default)
        {
            var getUserByCreditnailsQuery = new GetUserByCredintailsQuery(email, password);
            var getUserByCreditnailsResult = await _mediator.Send(getUserByCreditnailsQuery, cancellationToken);

            if (!getUserByCreditnailsResult)
                return Result.Failure(getUserByCreditnailsResult.ErrorMessage!);

            var user = getUserByCreditnailsResult.Data!;

            await EnterAsync(user.Id, user.Name);

            return Result.Success();
        }

        public async Task<Result> RegisterAsync(
            string name, 
            string email, 
            string password, 
            CancellationToken cancellationToken = default)
        {
            var createUserCommand = new CreateUserCommand(
                name,
                email,
                password);

            var createUserResult = await _mediator.Send(createUserCommand, cancellationToken);

            if (!createUserResult)
                return Result.Failure(createUserResult.ErrorMessage!);

            await EnterAsync(createUserResult.Data, name);

            return Result.Success();
        }

        public Task ExitAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext!;
            return httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private Task EnterAsync(int userId, string name)
        {
            var claims = new Claim[]
            {
                new(ClaimTypes.UserId, userId.ToString()),
                new(ClaimTypes.Name, name)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            var httpContext = _httpContextAccessor.HttpContext!;

            return httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
        }
    }
}
