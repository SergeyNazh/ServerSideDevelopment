using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WebApp.Queries.Articles;
using WebApp.ViewModels.Articles;

namespace WebApp.Controllers
{
    [Route("[controller]")]
    [Route("/")]
    public sealed class ArticlesController(
        IMediator mediator) 
        : Controller
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        [ActionName("Index")]
        public async Task<IActionResult> IndexAsync(
            [Range(1, int.MaxValue)] int page = 1,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var getArticlesPageQuery = new GetArticlesPageQuery(page);
            var getArticlesPageResult = await _mediator.Send(getArticlesPageQuery, cancellationToken);

            if (!getArticlesPageResult)
                return BadRequest();

            var articlesPage = getArticlesPageResult.Data!;

            return View("Index", new ArticlesListViewModel
            {
                CurrentPage = articlesPage.CurrentPage,
                TotalPagesCount = articlesPage.TotalPagesCount,
                Articles = articlesPage.Articles
                    .Select(static a => new ArticleViewModel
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
        [ActionName("Details")]
        public async Task<IActionResult> DetailsAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var getArticleByIdQuery = new GetArticleByIdQuery(id);
            var getArticleByIdResult = await _mediator.Send(getArticleByIdQuery, cancellationToken);

            if (!getArticleByIdResult)
                return NotFound();

            var article = getArticleByIdResult.Data!;

            return View("Details", new ArticleDetailsViewModel
            {
                Id = article.Id,
                Title = article.Title,
                Content = article.Content,
                PreviewUrl = article.PreviewUrl,
                CreatedAt = article.CreatedAt
            });
        }
    }
}
