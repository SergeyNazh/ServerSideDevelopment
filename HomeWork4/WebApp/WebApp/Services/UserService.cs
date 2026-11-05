using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using WebApp.Commands;
using WebApp.Data.Enums;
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
            var roles = user.Roles
                .OrderByDescending(r => r.Priority)
                .Select(r => r.Name)
                .ToArray();

            await EnterAsync(user.Id, user.Name, roles);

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

            await EnterAsync(createUserResult.Data, name, Roles.ReaderRoleName);

            return Result.Success();
        }

        public Task ExitAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext!;
            return httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private Task EnterAsync(int userId, string name, params IReadOnlyCollection<string> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.UserId, userId.ToString()),
                new(ClaimTypes.Name, name)
            };

            if (roles is not null && roles.Count > 0)
            {
                foreach (var role in roles)
                    claims.Add(new(ClaimTypes.Role, role));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            var httpContext = _httpContextAccessor.HttpContext!;

            return httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
        }
    }
}
