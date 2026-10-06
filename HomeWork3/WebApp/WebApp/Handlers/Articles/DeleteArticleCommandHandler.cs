using Microsoft.EntityFrameworkCore;
using WebApp.Commands.Articles;
using WebApp.Data;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class DeleteArticleCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<DeleteArticleCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<Result> Handle(
            DeleteArticleCommand request, 
            CancellationToken cancellationToken)
        {
            var count = await _appDbContext.Articles
                .Where(a => a.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return count == 0
                ? Result.Failure("Статья не найдена")
                : Result.Success();
        }
    }
}
