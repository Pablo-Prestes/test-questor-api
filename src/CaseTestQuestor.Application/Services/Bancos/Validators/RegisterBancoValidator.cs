using CaseTestQuestor.Application.DTOs.Requests;
using FluentValidation;

namespace CaseTestQuestor.Application.Services.Bancos.Validators;

public class RegisterBancoValidator : AbstractValidator<RequestRegisterBancoJson>
{
    public RegisterBancoValidator()
    {
        RuleFor(b => b.Nome)
            .NotEmpty().WithMessage("Nome do banco é obrigatório.")
            .MaximumLength(150).WithMessage("Nome do banco deve ter no máximo 150 caracteres.");

        RuleFor(b => b.Codigo)
            .NotEmpty().WithMessage("Código do banco é obrigatório.")
            .MaximumLength(10).WithMessage("Código do banco deve ter no máximo 10 caracteres.");

        RuleFor(b => b.PercentualJuros)
            .GreaterThanOrEqualTo(0).WithMessage("Percentual de juros não pode ser negativo.");
    }
}
