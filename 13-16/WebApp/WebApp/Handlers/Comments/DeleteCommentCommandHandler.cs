using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Commands.Comments;
using WebApp.Data;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class DeleteCommentCommandHandler(
        AppDbContext appDbContext,
        IMemoryCache memoryCache)
        : ICommandHandler<DeleteCommentCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMemoryCache _memoryCache = memoryCache;

        public async Task<Result> Handle(
            DeleteCommentCommand request, 
            CancellationToken cancellationToken)
        {
            var rowsDeleted = await _appDbContext.Comments
                .Where(c => c.Id == request.CommentId
                    && c.UserId == request.UserId)
                .ExecuteDeleteAsync(cancellationToken);

            _memoryCache.Remove($"comment_{request.CommentId}");
            _memoryCache.Remove("commentsForModeration");

            return rowsDeleted != 0
                ? Result.Success()
                : Result.Failure("Ошибка валидации");
        }
    }
}
