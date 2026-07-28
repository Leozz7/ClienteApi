using System;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Domain.Common.Exceptions;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using MediatR;

namespace ClienteApi.Application.Features.Clients.Commands.CreateClient;

public class CreateClientHandler : IRequestHandler<CreateClientCommand, Guid>
{
    private readonly IClientRepository _repository;

    public CreateClientHandler(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.ExistsByCnpjAsync(request.CNPJ, cancellationToken);
        if (exists)
            throw new ConflictException($"O CNPJ '{request.CNPJ}' já está cadastrado no sistema.");

        var client = new Client(request.NomeFantasia, request.CNPJ);

        await _repository.AddAsync(client, cancellationToken);

        return client.Id;
    }
}
