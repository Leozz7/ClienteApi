using FluentValidation;
using System.Linq;
using ClienteApi.Domain.ValueObjects;

namespace ClienteApi.Application.Features.Clients.Commands.CreateClient;

public class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator()
    {
        RuleFor(x => x.NomeFantasia)
            .NotEmpty().WithMessage("O Nome Fantasia é obrigatório.")
            .MinimumLength(2).WithMessage("O Nome Fantasia deve ter pelo menos 2 caracteres.")
            .MaximumLength(200).WithMessage("O Nome Fantasia deve ter no máximo 200 caracteres.");

        RuleFor(x => x.CNPJ)
            .NotEmpty().WithMessage("O CNPJ é obrigatório.")
            .Must(c => !string.IsNullOrWhiteSpace(c)).WithMessage("O CNPJ não pode ser vazio.")
            .Must(c => c.All(char.IsDigit)).WithMessage("O CNPJ deve conter apenas dígitos.")
            .Must(c => c.Length == 14).WithMessage("O CNPJ deve ter 14 dígitos.")
            .Must(c => !c.All(d => d == c[0])).WithMessage("O CNPJ não pode ser uma sequência de dígitos iguais.")
            .Must(c => Cnpj.ValidarCnpj(c)).WithMessage("O CNPJ é inválido.");
    }
}
