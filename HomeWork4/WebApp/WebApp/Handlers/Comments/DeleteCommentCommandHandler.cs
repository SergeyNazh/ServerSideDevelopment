using Microsoft.EntityFrameworkCore;
using WebApp.Commands.Comments;
using WebApp.Data;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class DeleteCommentCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<DeleteCommentCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<Result> Handle(
            DeleteCommentCommand request, 
            CancellationToken cancellationToken)
        {
            var rowsDeleted = await _appDbContext.Comments
                .Where(c => c.Id == request.CommentId
                    && c.UserId == request.UserId)
                .ExecuteDeleteAsync(cancellationToken);

            return rowsDeleted != 0
                ? Result.Success()
                : Result.Failure("Ошибка валидации");
        }
    }
}
