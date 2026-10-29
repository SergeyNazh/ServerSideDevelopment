using MediatR;

namespace WebApp.Commands
{
    public interface ICommand : IRequest
    { }

    public interface ICommand<out TData> : IRequest<TData>
    { }
}
