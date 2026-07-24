using ClienteApi.Domain.Common;
using ClienteApi.Domain.Common.Exceptions;
using ClienteApi.Domain.ValueObjects;

namespace ClienteApi.Domain.Entities;

public class Client : BaseEntity
{
    public string NomeFantasia { get; private set; }
    public Cnpj CNPJ { get; private set; }
    public bool IsActive { get; private set; }

    // Construtor EF Core
    protected Client()
    {
        NomeFantasia = null!;
        CNPJ = null!;
    }

    public Client(string nomeFantasia, Cnpj cnpj)
    {
        ValidateNomeFantasia(nomeFantasia);

        NomeFantasia = nomeFantasia.Trim();
        CNPJ = cnpj ?? throw new DomainException("O CNPJ é obrigatório.");
        IsActive = true;
    }

    public Client(string nomeFantasia, string cnpj)
        : this(nomeFantasia, new Cnpj(cnpj))
    {
    }

    public void UpdateNomeFantasia(string novoNomeFantasia)
    {
        ValidateNomeFantasia(novoNomeFantasia);

        NomeFantasia = novoNomeFantasia.Trim();
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void ValidateNomeFantasia(string nomeFantasia)
    {
        if (string.IsNullOrWhiteSpace(nomeFantasia))
        {
            throw new DomainException("O Nome Fantasia é obrigatório.");
        }

        var trimmed = nomeFantasia.Trim();
        if (trimmed.Length < 2 || trimmed.Length > 200)
        {
            throw new DomainException("O Nome Fantasia deve ter entre 2 e 200 caracteres.");
        }
    }
}
