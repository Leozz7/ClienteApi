using System;
using MediatR;

namespace ClienteApi.Application.Features.Clients.Commands.UpdateClient;

public class UpdateClientCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public required string NomeFantasia { get; set; }
}
