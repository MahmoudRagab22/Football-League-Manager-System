using MediatR;

namespace LeagueManager.Application.Abstractions
{
    public interface ICommand : IRequest { }

    public interface ICommand<out TResponse> : IRequest<TResponse> { }
}
