using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Domain.Entities;

namespace ClienteApi.Domain.Interfaces;

public interface IClientRepository
{
    Task AddAsync(Client client, CancellationToken cancellationToken);
    Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken cancellationToken);
    Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task UpdateAsync(Client client, CancellationToken cancellationToken);
    Task<(IEnumerable<Client> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, 
        int pageSize, 
        string? nomeFantasia, 
        string? cnpj, 
        CancellationToken cancellationToken);
}