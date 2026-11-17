using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WebApp.Commands;
using WebApp.Data.Enums;
using WebApp.Extensions;
using WebApp.Options;
using WebApp.Queries;
using WebApp.Shared;

namespace WebApp.Services
{
    internal sealed class UserService(
        IMediator mediator,
        IHttpContextAccessor httpContextAccessor,
        IOptions<JwtOptions> jwtOptions) 
        : IUserService
    {
        private readonly IMediator _mediator = mediator;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly JwtOptions _jwtOptions = jwtOptions.Value;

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

        public async Task<DataResult<string>> TokenAsync(
            string email, 
            string password, 
            CancellationToken cancellationToken = default)
        {
            var getUserByCreditnailsQuery = new GetUserByCredintailsQuery(email, password);
            var getUserByCreditnailsResult = await _mediator.Send(getUserByCreditnailsQuery, cancellationToken);

            if (!getUserByCreditnailsResult)
                return DataResult<string>.Failure(getUserByCreditnailsResult.ErrorMessage!);

            var user = getUserByCreditnailsResult.Data!;
            var roles = user.Roles
                .OrderByDescending(r => r.Priority)
                .Select(r => r.Name)
                .ToArray();

            var claims = GetClaims(user.Id, user.Name, roles);

            var jwtToken = new JwtSecurityToken(
                _jwtOptions.Issuer,
                _jwtOptions.Audience,
                claims,
                signingCredentials: new SigningCredentials(_jwtOptions.SecurityKey, _jwtOptions.Algorithm));

            return new JwtSecurityTokenHandler()
                .WriteToken(jwtToken);
        }

        public Task ExitAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext!;
            return httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private IReadOnlyCollection<Claim> GetClaims(int userId, string name, params IReadOnlyCollection<string> roles)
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

            return claims;
        }

        private Task EnterAsync(int userId, string name, params IReadOnlyCollection<string> roles)
        {
            var claims = GetClaims(userId, name, roles);

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            var httpContext = _httpContextAccessor.HttpContext!;

            return httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);
        }
    }
}
