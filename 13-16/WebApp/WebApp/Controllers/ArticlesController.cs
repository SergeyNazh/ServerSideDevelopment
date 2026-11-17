using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WebApp.Commands.Articles;
using WebApp.Contracts.Articles;
using WebApp.Filters;
using WebApp.Models.Articles;
using WebApp.Queries.Articles;
using WebApp.Services.Notification;
using WebApp.ViewModels.Articles;
using WebApp.ViewModels.Comments;

namespace WebApp.Controllers
{
    [Route("[controller]")]
    public sealed class ArticlesController(
        IMediator mediator) 
        : Controller
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        [Route("")]
        [Route("/")]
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

        [TypeFilter<ArticleRequestFilter>]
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
                Comments = article.Comments
                    .Select(static c => new CommentViewModel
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

        [Authorize(Policy = "ModeratorOnly")]
        [HttpGet("[action]")]
        [ActionName("Add")]
        public IActionResult Add() => View("Add");

        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ModeratorOnly")]
        [HttpPost("[action]")]
        [ActionName("Add")]
        public async Task<IActionResult> AddAsync(
            [FromForm] AddArticleModel addArticleModel,
            [FromServices] INotificationService notificationService,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View();

            var previewImageStream = addArticleModel.PreviewImage.OpenReadStream();

            var previewImage = new PreviewImage(
                previewImageStream,
                Path.GetExtension(addArticleModel.PreviewImage.FileName)?.ToLower()!,
                addArticleModel.PreviewImage.ContentType,
                addArticleModel.PreviewImage.Length);

            var createArticleCommand = new CreateArticleCommand(
                addArticleModel.Title,
                addArticleModel.Content,
                previewImage);

            var createArticleResult = await _mediator.Send(createArticleCommand, cancellationToken);

            if (!createArticleResult)
            {
                ModelState.AddModelError(string.Empty, createArticleResult.ErrorMessage!);
                return View();
            }

            var routeValues = new Dictionary<string, string>
            {
                { "id", createArticleResult.Data!.Id.ToString() }
            };

            await notificationService.NotifyAsync(
                "ArticleCreated",
                new()
                {
                    Text = $"Вышла новая статья с заголовком '{createArticleResult.Data.Title}'",
                    Url = Url.ActionLink(
                        "Details",
                        "Articles",
                        routeValues)
                },
                cancellationToken);

            return RedirectToAction("Details", routeValues);
        }

        [HttpGet("{id:int}/edit")]
        [Authorize(Policy = "ModeratorOnly")]
        [ActionName("Edit")]
        public async Task<IActionResult> EditAsync(
            int id, 
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var getArticleByIdQuery = new GetArticleByIdQuery(id);
            var getArticleByIdResult = await _mediator.Send(getArticleByIdQuery, cancellationToken);

            if (!getArticleByIdResult)
                return NotFound();

            var article = getArticleByIdResult.Data!;

            return View("Edit", new EditArticleModel
            {
                Title = article.Title,
                Content = article.Content
            });
        }

        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ModeratorOnly")]
        [HttpPost("{id:int}/edit")]
        [ActionName("Edit")]
        public async Task<IActionResult> EditAsync(
            int id,
            EditArticleModel editArticleModel,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            Stream? previewImageStream = null;
            PreviewImage? previewImage = null;

            if (editArticleModel.PreviewImage is not null)
            {
                previewImageStream = editArticleModel.PreviewImage.OpenReadStream();
                previewImage = new PreviewImage(
                    previewImageStream,
                    Path.GetExtension(editArticleModel.PreviewImage.FileName)?.ToLower()!,
                    editArticleModel.PreviewImage.ContentType,
                    editArticleModel.PreviewImage.Length);
            }

            var editArticleCommand = new EditArticleCommand(
                id,
                editArticleModel.Title,
                editArticleModel.Content,
                previewImage);

            var editArticleResult = await _mediator.Send(editArticleCommand, cancellationToken);

            if (!editArticleResult)
            {
                ModelState.AddModelError(string.Empty, editArticleResult.ErrorMessage!);
                return View();
            }

            return RedirectToAction("Details", new Dictionary<string, string>
            {
                { "id", id.ToString() }
            });
        }

        [ValidateAntiForgeryToken]
        [Authorize(Policy = "ModeratorOnly")]
        [HttpPost("{id:int}/delete")]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteAsync(
            int id,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View();

            var deleteArticleCommand = new DeleteArticleCommand(id);
            var deleteArticleResult = await _mediator.Send(deleteArticleCommand, cancellationToken);

            if (!deleteArticleResult)
                return BadRequest();

            return RedirectToAction("Index");
        }
    }
}
