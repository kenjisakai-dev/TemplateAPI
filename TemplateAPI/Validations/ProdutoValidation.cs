using FluentValidation;
using TemplateDomain.Request;

namespace TemplateAPI.Validations;

internal sealed class ProdutoValidation : AbstractValidator<ProdutoRequest>
{
    public ProdutoValidation()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do produto é obrigatório.")
            .MaximumLength(255).WithMessage("O nome do produto não pode exceder 255 caracteres.");

        RuleFor(x => x.Valor)
            .GreaterThanOrEqualTo(0).WithMessage("O valor do produto deve ser maior ou igual a zero.");

        RuleFor(x => x.Quantidade)
            .GreaterThanOrEqualTo(0).WithMessage("A quantidade do produto deve ser maior ou igual a zero.");
    }
}