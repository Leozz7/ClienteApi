using MediatR;

namespace ClienteApi.Application.Features.Clients.Commands.CreateClient;

public class CreateClientCommand : IRequest<Guid>
{
    public required string NomeFantasia { get; set; }
    public required string CNPJ { get; set; }
}
