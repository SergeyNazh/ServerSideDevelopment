using Microsoft.EntityFrameworkCore;
using WebApp.Commands.Comments;
using WebApp.Data;
using WebApp.Data.Enums;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class ModerateCommentCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<ModerateCommentCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<Result> Handle(
            ModerateCommentCommand request, 
            CancellationToken cancellationToken)
        {
            var rowsUpdated = await _appDbContext.Comments
                .Where(c => c.Id == request.CommentId
                    && c.IsModerated == null
                    && _appDbContext.Users
                        .Any(u => u.Id == request.UserId
                            && u.Roles.Any(r => r.Name == Roles.ModeartorRoleName)))
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(
                            e => e.IsModerated,
                            request.ModerateStatus),
                    cancellationToken);

            return rowsUpdated > 0
                ? Result.Success()
                : Result.Failure("Ошибка валидации");
        }
    }
}
