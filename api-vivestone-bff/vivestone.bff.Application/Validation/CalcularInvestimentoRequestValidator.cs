using System.Globalization;
using FluentValidation;
using vivestone.bff.Core.Entities;

namespace vivestone.bff.Application.Validation;

/// <summary>
/// Validação de entrada do simulador (FluentValidation), alinhada às mensagens do serviço legado.
/// </summary>
public sealed class CalcularInvestimentoRequestValidator
    : AbstractValidator<CalcularInvestimentoRequest>
{
    private static readonly HashSet<string> FrequenciasPermitidas =
    [
        "6 meses",
        "12 meses",
        "Nenhum",
    ];

    public CalcularInvestimentoRequestValidator()
    {
        RuleFor(x => x)
            .Must(HaveRequiredContributionFields)
            .WithMessage(
                "Parâmetros obrigatórios ausentes: basicaParticipante, basicaEmpresa, voluntariaParticipante, voluntariaEmpresa, r_anual, dataInicio, dataFim"
            );

        RuleFor(x => x.DataInicio)
            .NotEmpty()
            .Must(BeValidDate)
            .WithMessage("Formato de data inválido. Use YYYY-MM-DD.");

        RuleFor(x => x.DataFim)
            .NotEmpty()
            .Must(BeValidDate)
            .WithMessage("Formato de data inválido. Use YYYY-MM-DD.");

        RuleFor(x => x)
            .Must(HaveStartBeforeEnd)
            .When(x => BeValidDate(x.DataInicio) && BeValidDate(x.DataFim))
            .WithMessage("A data de fim deve ser posterior à data de início.");

        RuleFor(x => x)
            .Must(AllNumericInputsNonNegative)
            .When(HaveRequiredContributionFields)
            .WithMessage("Valores de entrada numéricos inválidos ou negativos não permitidos.");

        RuleFor(x => x.FreqExtra)
            .Must(freq =>
                FrequenciasPermitidas.Contains(string.IsNullOrWhiteSpace(freq) ? "Nenhum" : freq)
            )
            .WithMessage(
                "Frequência do aporte extra inválida. Use '6 meses', '12 meses' ou 'Nenhum'."
            );
    }

    private static bool HaveRequiredContributionFields(CalcularInvestimentoRequest request) =>
        (request.BasicaParticipante.HasValue || request.PmtBp.HasValue)
        && (request.BasicaEmpresa.HasValue || request.PmtBs.HasValue)
        && (request.VoluntariaParticipante.HasValue || request.PmtVp.HasValue)
        && (request.VoluntariaEmpresa.HasValue || request.PmtVs.HasValue)
        && request.RAnual.HasValue
        && !string.IsNullOrWhiteSpace(request.DataInicio)
        && !string.IsNullOrWhiteSpace(request.DataFim);

    private static bool BeValidDate(string? value) =>
        !string.IsNullOrWhiteSpace(value)
        && DateTime.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _
        );

    private static bool HaveStartBeforeEnd(CalcularInvestimentoRequest request)
    {
        if (
            !DateTime.TryParseExact(
                request.DataInicio!,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var start
            )
            || !DateTime.TryParseExact(
                request.DataFim!,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var end
            )
        )
        {
            return true;
        }

        return start < end;
    }

    private static bool AllNumericInputsNonNegative(CalcularInvestimentoRequest request)
    {
        var vp = request.Vp ?? 0;
        var r = request.RAnual ?? 0;
        var pmtExtra = request.PmtExtra ?? 0;
        var bp = request.BasicaParticipante ?? request.PmtBp ?? 0;
        var bs = request.BasicaEmpresa ?? request.PmtBs ?? 0;
        var vpmt = request.VoluntariaParticipante ?? request.PmtVp ?? 0;
        var vs = request.VoluntariaEmpresa ?? request.PmtVs ?? 0;
        return vp >= 0 && r >= 0 && pmtExtra >= 0 && bp >= 0 && bs >= 0 && vpmt >= 0 && vs >= 0;
    }
}
