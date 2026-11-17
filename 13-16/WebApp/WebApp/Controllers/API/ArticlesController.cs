using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WebApp.Dtos.API;
using WebApp.Queries.Articles;

namespace WebApp.Controllers.API
{
    [Route("/api/[controller]")]
    [ApiController]
    public sealed class ArticlesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        public async Task<ActionResult> GetPageAsync(
            [Range(1, int.MaxValue)] int page = 1,
            CancellationToken cancellationToken = default)
        {
            var getArticlesPageQuery = new GetArticlesPageQuery(page);
            var getArticlesPageResult = await _mediator.Send(getArticlesPageQuery, cancellationToken);

            if (!getArticlesPageResult)
                return BadRequest(getArticlesPageResult.ErrorMessage);

            var articlesPage = getArticlesPageResult.Data!;

            return Ok(new ArticlesPageDto
            {
                CurrentPage = articlesPage.CurrentPage,
                TotalPagesCount = articlesPage.TotalPagesCount,
                Articles = articlesPage.Articles
                    .Select(static a => new ArticleBriefDto
                    {
                        Id = a.Id,
                        Title = a.Title,
                        PreviewUrl = a.PreviewUrl,
                        CreatedAt = a.CreatedAt,
                    })
                    .ToArray()
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> GetAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var getArticleByIdQuery = new GetArticleByIdQuery(id);
            var getArticleByIdResult = await _mediator.Send(getArticleByIdQuery, cancellationToken);

            if (!getArticleByIdResult)
                return NotFound(getArticleByIdResult.ErrorMessage);

            var article = getArticleByIdResult.Data!;

            return Ok(new ArticleDto
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                PreviewUrl = article.PreviewUrl,
                Comments = article.Comments
                    .Select(static c => new CommentDto
                    {
                        Id = c.Id,
                        ArticleId = c.ArticleId,
                        UserId = c.UserId,
                        UserName = c.User.Name,
                        Text = c.Text,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt
                    })
                    .ToArray(),
                CreatedAt = article.CreatedAt
            });
        }
    }
}
