using ClienteApi.Application.Common.Models;
using ClienteApi.Application.Features.Clients.Dtos;
using MediatR;

namespace ClienteApi.Application.Features.Clients.Queries.GetClients;

public class GetClientsQuery : PagedRequest, IRequest<PagedResult<ClientDto>>
{
    public string? NomeFantasia { get; set; }
    public string? CNPJ { get; set; }
}
