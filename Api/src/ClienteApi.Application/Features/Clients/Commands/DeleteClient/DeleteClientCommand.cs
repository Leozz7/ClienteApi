using MediatR;

namespace ClienteApi.Application.Features.Clients.Commands.DeleteClient;

public class DeleteClientCommand(Guid id) : IRequest<Unit>
{
    public Guid Id { get; set; } = id;
}

