using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Application.Common.Models;
using ClienteApi.Application.Features.Clients.Dtos;
using ClienteApi.Domain.Interfaces;
using MediatR;

namespace ClienteApi.Application.Features.Clients.Queries.GetClients;

public class GetClientsHandler : IRequestHandler<GetClientsQuery, PagedResult<ClientDto>>
{
    private readonly IClientRepository _repository;

    public GetClientsHandler(IClientRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<ClientDto>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize <= 0 ? 10 : (request.PageSize > 100 ? 100 : request.PageSize);

        var (items, totalCount) = await _repository.GetPagedAsync(
            pageNumber,
            pageSize,
            request.NomeFantasia,
            request.CNPJ,
            cancellationToken);

        var dtos = items.Select(c => new ClientDto
        {
            Id = c.Id,
            NomeFantasia = c.NomeFantasia,
            CNPJ = c.CNPJ.Numero,
            IsActive = c.IsActive
        });

        return new PagedResult<ClientDto>(dtos, totalCount, pageNumber, pageSize);
    }
}
