using MediatR;
using Microsoft.AspNetCore.Mvc.Filters;
using WebApp.Commands;

namespace WebApp.Filters
{
    public sealed class ArticleRequestFilter(IMediator mediator) : IAsyncResourceFilter
    {
        private readonly IMediator _mediator = mediator;

        public async Task OnResourceExecutionAsync(
            ResourceExecutingContext context, 
            ResourceExecutionDelegate next)
        {
            var logArticleRequestCommand = new LogArticleRequestCommand(context.HttpContext.Request.Path);
            await _mediator.Send(logArticleRequestCommand, context.HttpContext.RequestAborted);
            await next();
        }
    }
}
