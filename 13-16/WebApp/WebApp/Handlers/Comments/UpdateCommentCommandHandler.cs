using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Commands.Comments;
using WebApp.Data;
using WebApp.Data.Enums;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class UpdateCommentCommandHandler(
        AppDbContext appDbContext,
        IMemoryCache memoryCache)
        : ICommandHandler<UpdateCommentCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMemoryCache _memoryCache = memoryCache;

        public async Task<Result> Handle(
            UpdateCommentCommand request, 
            CancellationToken cancellationToken)
        {
            var comment = await _appDbContext.Comments
                .SingleOrDefaultAsync(
                    c => c.Id == request.CommentId
                        && c.UserId == request.UserId,
                    cancellationToken);

            if (comment is null)
                return Result.Failure("Ошибка валидации");

            var isModerator = await _appDbContext.Users
                .AnyAsync(
                    u => u.Id == request.UserId
                        && u.Roles.Any(r => r.Name == Roles.ModeartorRoleName),
                    cancellationToken);

            comment.Text = request.Text;
            comment.UpdatedAt = DateTime.UtcNow;
            comment.IsModerated = isModerator;

            try
            {
                await _appDbContext.SaveChangesAsync(cancellationToken);
                _memoryCache.Remove($"comment_{comment.Id}");
                _memoryCache.Remove("commentsForModeration");
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result.Failure("Состояние комментария было изменено конкурентно");
            }

            return Result.Success();
        }
    }
}
