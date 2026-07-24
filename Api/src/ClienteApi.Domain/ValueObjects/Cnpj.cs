using System.Collections.Generic;
using System.Linq;
using ClienteApi.Domain.Common;
using ClienteApi.Domain.Common.Exceptions;

namespace ClienteApi.Domain.ValueObjects;

public class Cnpj : ValueObject
{
    public string Numero { get; }

    // Construtor vazio para o EF Core
    protected Cnpj() { Numero = string.Empty; }

    public Cnpj(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new DomainException("CNPJ não pode ser vazio.");

        var apenasDigitos = new string(numero.Where(char.IsDigit).ToArray());

        if (!ValidarCnpj(apenasDigitos))
            throw new DomainException("O CNPJ fornecido é inválido.");

        Numero = apenasDigitos;
    }

    public static bool ValidarCnpj(string cnpj)
    {
        // O cnpj deve ter 14 dígitos
        if (string.IsNullOrWhiteSpace(cnpj) || cnpj.Length != 14)
            return false;

        // Verifica se todos os dígitos são iguais
        if (cnpj.All(c => c == cnpj[0]))
            return false;

        int[] peso1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] peso2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        int soma = 0;

        for (int i = 0; i < 12; i++)
            soma += (cnpj[i] - '0') * peso1[i];

        int resto = soma % 11;
        int dv1 = resto < 2 ? 0 : 11 - resto;

        soma = 0;

        for (int i = 0; i < 13; i++)
        {
            int numero = i == 12 ? dv1 : cnpj[i] - '0';
            soma += numero * peso2[i];
        }

        resto = soma % 11;
        int dv2 = resto < 2 ? 0 : 11 - resto;

        return cnpj[12] - '0' == dv1 &&
               cnpj[13] - '0' == dv2;
    }

    public static implicit operator string(Cnpj cnpj) => cnpj?.Numero!;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Numero;
    }

    public override string ToString()
    {
        return Numero;
    }
}