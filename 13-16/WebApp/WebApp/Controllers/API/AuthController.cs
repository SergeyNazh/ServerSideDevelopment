using Microsoft.AspNetCore.Mvc;
using WebApp.Models.API;
using WebApp.Services;

namespace WebApp.Controllers.API
{
    [Route("/api/[controller]")]
    [ApiController]
    public sealed class AuthController(IUserService userService) : ControllerBase
    {
        private readonly IUserService _userService = userService;

        [Route("token")]
        [HttpPost]
        public async Task<ActionResult> TokenAsync(
            GetTokenRequest getTokenRequest,
            CancellationToken cancellationToken = default)
        {
            var tokenResult = await _userService.TokenAsync(
                getTokenRequest.Email,
                getTokenRequest.Password,
                cancellationToken);

            if (!tokenResult)
                return Problem(
                    tokenResult.ErrorMessage,
                    HttpContext.TraceIdentifier,
                    StatusCodes.Status400BadRequest);

            return Ok(tokenResult.Data!);
        }
    }
}
