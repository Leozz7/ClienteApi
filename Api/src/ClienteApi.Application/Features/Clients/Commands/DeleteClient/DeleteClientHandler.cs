using System.Threading;
using System.Threading.Tasks;
using MediatR;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using ClienteApi.Domain.Common.Exceptions;

namespace ClienteApi.Application.Features.Clients.Commands.DeleteClient;

public class DeleteClientHandler : IRequestHandler<DeleteClientCommand, Unit>
{
    private readonly IClientRepository _repository;

    public DeleteClientHandler(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteClientCommand request, CancellationToken cancellationToken)
    {
        var client = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (client == null || !client.IsActive)
        {
            throw new NotFoundException(nameof(Client), request.Id);
        }

        client.Deactivate();

        await _repository.UpdateAsync(client, cancellationToken);

        return Unit.Value;
    }
}