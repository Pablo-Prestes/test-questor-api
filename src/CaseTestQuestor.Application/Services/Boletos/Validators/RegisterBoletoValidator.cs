using CaseTestQuestor.Application.DTOs.Requests;
using FluentValidation;

namespace CaseTestQuestor.Application.Services.Boletos.Validators;

public class RegisterBoletoValidator : AbstractValidator<RequestRegisterBoletoJson>
{
    public RegisterBoletoValidator()
    {
        RuleFor(b => b.NomePagador)
            .NotEmpty().WithMessage("Nome do pagador é obrigatório.");

        RuleFor(b => b.DocumentoPagador)
            .NotEmpty().WithMessage("CPF/CNPJ do pagador é obrigatório.");

        RuleFor(b => b.NomeBeneficiario)
            .NotEmpty().WithMessage("Nome do beneficiário é obrigatório.");

        RuleFor(b => b.DocumentoBeneficiario)
            .NotEmpty().WithMessage("CPF/CNPJ do beneficiário é obrigatório.");

        RuleFor(b => b.Valor)
            .GreaterThan(0).WithMessage("Valor deve ser maior que zero.");

        RuleFor(b => b.DataVencimento)
            .NotEmpty().WithMessage("Data de vencimento é obrigatória.");

        RuleFor(b => b.BancoId)
            .GreaterThan(0).WithMessage("BancoId é obrigatório.");
    }
}
