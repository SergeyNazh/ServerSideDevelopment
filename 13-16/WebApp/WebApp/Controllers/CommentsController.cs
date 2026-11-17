using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Commands.Comments;
using WebApp.Extensions;
using WebApp.Models.Comments;
using WebApp.Queries.Comments;
using WebApp.ViewModels.Comments;

namespace WebApp.Controllers
{
    public class CommentsController(IMediator mediator) : Controller
    {
        private readonly IMediator _mediator = mediator;

        [Authorize(Policy = "ModeratorOnly")]
        [HttpGet]
        [Route("/[controller]/moderate-comments")]
        [ActionName("ModerateComments")]
        public async Task<ActionResult> ModerateCommentsAsync(CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.UserId)!);

            var getCommentsForModerationQuery = new GetCommentsForModerationQuery(userId);
            var getCommentsForModerationResult = await _mediator.Send(getCommentsForModerationQuery, cancellationToken);

            if (!getCommentsForModerationResult)
                return BadRequest();

            return View(new ModerateCommentsViewModel
            {
                Comments = getCommentsForModerationResult.Data!
                    .Select(static c => new CommentViewModel
                    {
                        Id = c.Id,
                        ArticleId = c.ArticleId,
                        UserId = c.UserId,
                        UserName = c.UserName,
                        Text = c.Text,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt
                    })
                    .ToArray()
            });
        }

        [HttpGet]
        [Route("/[controller]/{commentId:int}")]
        public async Task<IActionResult> GetAsync(
            int commentId,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var getCommentQuery = new GetCommentQuery(commentId);
            var getCommentResult = await _mediator.Send(getCommentQuery, cancellationToken);

            if (!getCommentResult)
                return NotFound();

            return Ok(getCommentResult.Data);
        }

        [Authorize]
        [HttpPost]
        [Route("/articles/{articleId:int}/[controller]/add")]
        public async Task<IActionResult> AddAsync(
            int articleId,
            [FromBody] AddCommentModel addCommentModel,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.UserId)!);

            var createCommentCommand = new CreateCommentCommand(
                articleId,
                userId,
                addCommentModel.Text);

            var createCommentResult =  await _mediator.Send(createCommentCommand, cancellationToken);

            if (!createCommentResult)
                return BadRequest(createCommentResult.ErrorMessage);

            return Ok(createCommentResult.Data);
        }

        [Authorize]
        [HttpPost]
        [Route("/[controller]/{commentId:int}/update")]
        public async Task<IActionResult> UpdateAsync(
            int commentId,
            [FromBody] UpdateCommentModel updateCommentModel,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.UserId)!);

            var updateCommentCommand = new UpdateCommentCommand(
                userId,
                commentId,
                updateCommentModel.Text);

            var updateCommentResult = await _mediator.Send(updateCommentCommand, cancellationToken);

            if (!updateCommentResult)
                return BadRequest(updateCommentResult.ErrorMessage);

            return Ok();
        }

        [Authorize]
        [HttpPost]
        [Route("/[controller]/{commentId:int}/delete")]
        public async Task<IActionResult> DeleteAsync(
            int commentId,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.UserId)!);

            var deleteCommentCommand = new DeleteCommentCommand(
                userId,
                commentId);

            var deleteCommentResult = await _mediator.Send(deleteCommentCommand, cancellationToken);

            if (!deleteCommentResult)
                return BadRequest(deleteCommentResult.ErrorMessage);

            return Ok();
        }

        [Authorize(Policy = "ModeratorOnly")]
        [HttpPost]
        [Route("/[controller]/{commentId:int}/moderate")]
        public async Task<IActionResult> ModerateAsync(
            int commentId,
            [FromBody] ModerateCommentModel moderateCommentModel,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.UserId)!);

            var moderateCommentCommand = new ModerateCommentCommand(
                userId,
                commentId,
                moderateCommentModel.ModerateStatus);

            var moderateCommentResult = await _mediator.Send(moderateCommentCommand, cancellationToken);

            if (!moderateCommentResult)
                return BadRequest(moderateCommentResult.ErrorMessage);

            return Ok();
        }
    }
}
