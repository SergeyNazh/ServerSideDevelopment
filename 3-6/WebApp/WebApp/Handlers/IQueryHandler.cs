using MediatR;
using WebApp.Queries;

namespace WebApp.Handlers
{
    public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    { }
}
