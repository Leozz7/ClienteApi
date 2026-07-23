using ClienteApi.Domain.Common;

namespace ClienteApi.Domain.Entities;

public class Client : BaseEntity
{
    public string NomeFantasia { get; private set; }
    public string CNPJ { get; private set; }
    public bool IsActive { get; private set; }

    // Construtor Ef
    protected Client()
    {
        NomeFantasia = null!;
        CNPJ = null!;
    }

    public Client(string nomeFantasia, string cnpj)
    {
        if (string.IsNullOrWhiteSpace(nomeFantasia))
        {
            throw new DomainException("O Nome Fantasia é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(cnpj))
        {
            throw new DomainException("O CNPJ é obrigatório.");
        }

        NomeFantasia = nomeFantasia;
        CNPJ = cnpj;
        IsActive = true;
    }

    public void UpdateNomeFantasia(string novoNomeFantasia)
    {
        if (string.IsNullOrWhiteSpace(novoNomeFantasia))
        {
            throw new DomainException("O Nome Fantasia é obrigatório.");
        }

        NomeFantasia = novoNomeFantasia;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
