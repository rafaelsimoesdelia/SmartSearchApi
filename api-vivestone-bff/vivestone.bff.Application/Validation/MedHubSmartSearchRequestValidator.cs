using FluentValidation;
using vivestone.bff.Core.Dtos.Requests.MedHub;

namespace vivestone.bff.Application.Validation;

/// <summary>
/// Valida o body de <c>POST /medhub/smart-search</c>.
/// </summary>
public sealed class MedHubSmartSearchRequestValidator : AbstractValidator<MedHubSmartSearchRequest>
{
    /// <summary>
    /// Define regras mínimas do contrato da busca inteligente.
    /// </summary>
    public MedHubSmartSearchRequestValidator()
    {
        RuleFor(static request => request.Keyword)
            .MinimumLength(2)
            .WithMessage("keyword deve ter ao menos 2 caracteres.")
            .When(static request => !string.IsNullOrWhiteSpace(request.Keyword));

        RuleFor(static request => request.HealthPlanId)
            .NotEmpty()
            .WithMessage("healthPlanId é obrigatório.");

        RuleFor(static request => request.Page)
            .GreaterThan(0)
            .WithMessage("page é obrigatório e deve ser maior que 0.");

        RuleFor(static request => request.PerPage)
            .InclusiveBetween(1, 100)
            .WithMessage("perPage é obrigatório e deve estar entre 1 e 100.");
    }
}
