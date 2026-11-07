using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Commands.Notifications;
using WebApp.Extensions;

namespace WebApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class NotificationsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        [Route("{notificationId:int}/confirm-read")]
        public async Task<IActionResult> ConfirmReadAsync(
            int notificationId,
            CancellationToken cancellationToken = default)
        {
            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.UserId)!);
            var confirmReadNotificationCommand = new ConfirmReadNotificationCommand(userId, notificationId);

            var confirmReadNotificationResult = await _mediator.Send(confirmReadNotificationCommand, cancellationToken);

            if (!confirmReadNotificationResult)
                return BadRequest(confirmReadNotificationResult.ErrorMessage);

            return Ok();
        }
    }
}
