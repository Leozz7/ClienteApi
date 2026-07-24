using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Application.Features.Clients.Dtos;
using ClienteApi.Domain.Common.Exceptions;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using MediatR;

namespace ClienteApi.Application.Features.Clients.Queries.GetClientById;

public class GetClientByIdHandler : IRequestHandler<GetClientByIdQuery, ClientDto>
{
    private readonly IClientRepository _repository;

    public GetClientByIdHandler(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<ClientDto> Handle(GetClientByIdQuery request, CancellationToken cancellationToken)
    {
        var client = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (client == null || !client.IsActive)
        {
            throw new NotFoundException(nameof(Client), request.Id);
        }

        return new ClientDto
        {
            Id = client.Id,
            NomeFantasia = client.NomeFantasia,
            CNPJ = client.CNPJ.Numero,
            IsActive = client.IsActive
        };
    }
}
