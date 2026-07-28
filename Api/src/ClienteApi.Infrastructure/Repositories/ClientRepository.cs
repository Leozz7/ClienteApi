using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using ClienteApi.Domain.ValueObjects;
using ClienteApi.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ClienteApi.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Client client, CancellationToken cancellationToken)
    {
        await _context.Clients.AddAsync(client, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCnpjAsync(string cnpj, CancellationToken cancellationToken)
    {
        var apenasDigitos = new string(cnpj.Where(char.IsDigit).ToArray());
        if (apenasDigitos.Length != 14 || !Cnpj.ValidarCnpj(apenasDigitos))
            return false;
            
        var cnpjVo = new Cnpj(apenasDigitos);
        return await _context.Clients.AnyAsync(c => c.CNPJ == cnpjVo, cancellationToken);
    }

    public async Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Clients.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Client client, CancellationToken cancellationToken)
    {
        _context.Clients.Update(client);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Client> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? nomeFantasia,
        string? cnpj,
        CancellationToken cancellationToken)
    {
        var query = _context.Clients.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nomeFantasia))
        {
            query = query.Where(c => EF.Functions.Like(c.NomeFantasia, $"%{nomeFantasia}%"));
        }

        if (!string.IsNullOrWhiteSpace(cnpj))
        {
            var apenasDigitos = new string(cnpj.Where(char.IsDigit).ToArray());
            query = query.Where(c => c.CNPJ.Numero.Contains(apenasDigitos));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.NomeFantasia)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
