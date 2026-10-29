using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApp.Commands.Comments;
using WebApp.Extensions;
using WebApp.Models.Comments;
using WebApp.Queries.Comments;

namespace WebApp.Controllers
{
    [ApiController]
    public class CommentsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpGet]
        [Route("/articles/{articleId:int}/[controller]")]
        public async Task<IActionResult> GetAllAsync(
            int articleId, 
            CancellationToken cancellationToken)
        {
            var getCommentsForArticleQuery = new GetCommentsForArticleQuery(articleId);
            var getCommentsForArticleResult = await _mediator.Send(getCommentsForArticleQuery, cancellationToken);

            if (!getCommentsForArticleResult)
                return NotFound();

            return Ok(getCommentsForArticleResult.Data!);
        }

        [HttpGet]
        [Route("/[controller]/{commentId:int}")]
        public async Task<IActionResult> GetAsync(
            int commentId,
            CancellationToken cancellationToken)
        {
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
            AddCommentModel addCommentModel,
            CancellationToken cancellationToken)
        {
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
    }
}
