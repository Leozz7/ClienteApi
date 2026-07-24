using System;
using ClienteApi.Application.Features.Clients.Dtos;
using MediatR;

namespace ClienteApi.Application.Features.Clients.Queries.GetClientById;

public class GetClientByIdQuery(Guid id) : IRequest<ClientDto>
{
    public Guid Id { get; set; } = id;
}
