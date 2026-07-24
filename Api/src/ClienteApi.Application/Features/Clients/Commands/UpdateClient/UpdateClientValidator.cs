using FluentValidation;

namespace ClienteApi.Application.Features.Clients.Commands.UpdateClient;

public class UpdateClientValidator : AbstractValidator<UpdateClientCommand>
{
    public UpdateClientValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O Id do cliente é obrigatório.");

        RuleFor(x => x.NomeFantasia)
            .NotEmpty().WithMessage("O Nome Fantasia é obrigatório.")
            .MinimumLength(2).WithMessage("O Nome Fantasia deve ter pelo menos 2 caracteres.")
            .MaximumLength(200).WithMessage("O Nome Fantasia deve ter no máximo 200 caracteres.");
    }
}
