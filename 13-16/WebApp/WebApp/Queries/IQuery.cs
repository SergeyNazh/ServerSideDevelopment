using MediatR;

namespace WebApp.Queries
{
    public interface IQuery<out TData> : IRequest<TData>
    { }
}
