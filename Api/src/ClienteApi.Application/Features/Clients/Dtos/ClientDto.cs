using System;

namespace ClienteApi.Application.Features.Clients.Dtos;

public class ClientDto
{
    public Guid Id { get; set; }
    public string NomeFantasia { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
