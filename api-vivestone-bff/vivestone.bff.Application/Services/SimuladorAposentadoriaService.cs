using System.Globalization;
using System.Text.Json;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Entities;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Cálculo mês a mês do simulador de aposentadoria. A validação de entrada fica no FluentValidation.
/// </summary>
public sealed class SimuladorAposentadoriaService : ISimuladorAposentadoriaService
{
    public CalcularInvestimentoResultado CalcularInvestimento(CalcularInvestimentoRequest request)
    {
        var basicaParticipante = request.BasicaParticipante ?? request.PmtBp!.Value;
        var basicaEmpresa = request.BasicaEmpresa ?? request.PmtBs!.Value;
        var voluntariaParticipante = request.VoluntariaParticipante ?? request.PmtVp!.Value;
        var voluntariaEmpresa = request.VoluntariaEmpresa ?? request.PmtVs!.Value;
        var vp = request.Vp ?? 0m;
        var rAnual = request.RAnual!.Value;
        var pmtExtra = request.PmtExtra ?? 0m;
        var freqExtra = string.IsNullOrWhiteSpace(request.FreqExtra)
            ? "Nenhum"
            : request.FreqExtra!;
        var considerarDecimo = ParseConsiderarDecimo(request.ConsiderarDecimo);

        if (
            !TryParseDate(request.DataInicio!, out var dataInicio)
            || !TryParseDate(request.DataFim!, out var dataFim)
        )
        {
            return CalcularInvestimentoResultado.ComErro(
                "Formato de data inválido. Use YYYY-MM-DD."
            );
        }

        var mesesCompletos = GetCompletedMonths(dataInicio, dataFim);
        var anosCompletos = GetCompletedYears(dataInicio, dataFim);

        if (mesesCompletos <= 0)
        {
            var respostaSemMeses = BuildRespostaSemMeses(
                vp,
                basicaParticipante,
                basicaEmpresa,
                voluntariaParticipante,
                voluntariaEmpresa,
                rAnual,
                request.DataInicio!,
                request.DataFim!,
                pmtExtra,
                freqExtra,
                considerarDecimo,
                anosCompletos,
                mesesCompletos
            );

            return CalcularInvestimentoResultado.ComSucesso(respostaSemMeses);
        }

        var taxaMensal =
            rAnual > 0
                ? Convert.ToDecimal(Math.Pow(Convert.ToDouble(1m + rAnual), 1d / 12d) - 1d)
                : 0m;
        var fatorMensal = 1m + taxaMensal;

        var vfVp = vp;
        var vfBasicaParticipante = 0m;
        var vfBasicaEmpresa = 0m;
        var vfVoluntariaParticipante = 0m;
        var vfVoluntariaEmpresa = 0m;
        var vfAportesExtras = 0m;

        var totalBasicaParticipante = 0m;
        var totalBasicaEmpresa = 0m;
        var totalVoluntariaParticipante = 0m;
        var totalVoluntariaEmpresa = 0m;
        var totalAportesExtras = 0m;
        var decimosAplicados = 0;

        for (var mesIndex = 0; mesIndex < mesesCompletos; mesIndex++)
        {
            vfVp *= fatorMensal;
            vfBasicaParticipante *= fatorMensal;
            vfBasicaEmpresa *= fatorMensal;
            vfVoluntariaParticipante *= fatorMensal;
            vfVoluntariaEmpresa *= fatorMensal;
            vfAportesExtras *= fatorMensal;

            vfBasicaParticipante += basicaParticipante;
            vfBasicaEmpresa += basicaEmpresa;
            vfVoluntariaParticipante += voluntariaParticipante;
            vfVoluntariaEmpresa += voluntariaEmpresa;

            totalBasicaParticipante += basicaParticipante;
            totalBasicaEmpresa += basicaEmpresa;
            totalVoluntariaParticipante += voluntariaParticipante;
            totalVoluntariaEmpresa += voluntariaEmpresa;

            var dataCiclo = dataInicio.AddMonths(mesIndex);
            if (considerarDecimo && dataCiclo.Month == 12)
            {
                vfBasicaParticipante += basicaParticipante;
                vfBasicaEmpresa += basicaEmpresa;
                vfVoluntariaParticipante += voluntariaParticipante;
                vfVoluntariaEmpresa += voluntariaEmpresa;

                totalBasicaParticipante += basicaParticipante;
                totalBasicaEmpresa += basicaEmpresa;
                totalVoluntariaParticipante += voluntariaParticipante;
                totalVoluntariaEmpresa += voluntariaEmpresa;

                decimosAplicados++;
            }

            if (pmtExtra <= 0)
            {
                continue;
            }

            var mesesCompletosAteAgora = mesIndex + 1;
            if (freqExtra == "12 meses" && mesesCompletosAteAgora % 12 == 0)
            {
                vfAportesExtras += pmtExtra;
                totalAportesExtras += pmtExtra;
            }
            else if (freqExtra == "6 meses" && mesesCompletosAteAgora % 6 == 0)
            {
                vfAportesExtras += pmtExtra;
                totalAportesExtras += pmtExtra;
            }
        }

        var vfTotal =
            vfVp
            + vfBasicaParticipante
            + vfBasicaEmpresa
            + vfVoluntariaParticipante
            + vfVoluntariaEmpresa
            + vfAportesExtras;

        var totalAportadoSemRentabilidade =
            vp
            + totalBasicaParticipante
            + totalBasicaEmpresa
            + totalVoluntariaParticipante
            + totalVoluntariaEmpresa
            + totalAportesExtras;

        var valorRendimento = vfTotal - totalAportadoSemRentabilidade;
        var percentualSobreAportado =
            totalAportadoSemRentabilidade > 0
                ? (valorRendimento / totalAportadoSemRentabilidade) * 100m
                : 0m;

        var resposta = new CalcularInvestimentoSuccessResponse
        {
            ValorFuturoTotal = Round(vfTotal, 2),
            Detalhes = new DetalhesInvestimentoResponse
            {
                VfAporteInicial = Round(vfVp, 2),
                VfBasicaParticipante = Round(vfBasicaParticipante, 2),
                VfBasicaEmpresa = Round(vfBasicaEmpresa, 2),
                VfVoluntariaParticipante = Round(vfVoluntariaParticipante, 2),
                VfVoluntariaEmpresa = Round(vfVoluntariaEmpresa, 2),
                VfAportesExtrasOpcionais = Round(vfAportesExtras, 2),
            },
            TotaisAportes = new TotaisAportesResponse
            {
                AporteInicial = Round(vp, 2),
                TotalBasicaParticipante = Round(totalBasicaParticipante, 2),
                TotalBasicaEmpresa = Round(totalBasicaEmpresa, 2),
                TotalVoluntariaParticipante = Round(totalVoluntariaParticipante, 2),
                TotalVoluntariaEmpresa = Round(totalVoluntariaEmpresa, 2),
                TotalAportesExtrasOpcionais = Round(totalAportesExtras, 2),
                TotalAportadoSemRentabilidade = Round(totalAportadoSemRentabilidade, 2),
            },
            Rentabilidade = new RentabilidadeResponse
            {
                ValorRendimento = Round(valorRendimento, 2),
                PercentualSobreAportado = Round(percentualSobreAportado, 4),
            },
            ParametrosEntrada = new ParametrosEntradaInvestimentoResponse
            {
                Vp = vp,
                BasicaParticipante = basicaParticipante,
                BasicaEmpresa = basicaEmpresa,
                VoluntariaParticipante = voluntariaParticipante,
                VoluntariaEmpresa = voluntariaEmpresa,
                RAnual = rAnual,
                DataInicio = request.DataInicio!,
                DataFim = request.DataFim!,
                PmtExtra = pmtExtra,
                FreqExtra = freqExtra,
                ConsiderarDecimo = considerarDecimo,
            },
            PeriodosCalculados = new PeriodosCalculadosResponse
            {
                AnosCompletos = anosCompletos,
                MesesCompletos = mesesCompletos,
                DecimosAplicados = decimosAplicados,
            },
        };

        return CalcularInvestimentoResultado.ComSucesso(resposta);
    }

    private static CalcularInvestimentoSuccessResponse BuildRespostaSemMeses(
        decimal vp,
        decimal basicaParticipante,
        decimal basicaEmpresa,
        decimal voluntariaParticipante,
        decimal voluntariaEmpresa,
        decimal rAnual,
        string dataInicio,
        string dataFim,
        decimal pmtExtra,
        string freqExtra,
        bool considerarDecimo,
        int anosCompletos,
        int mesesCompletos
    ) =>
        new()
        {
            ValorFuturoTotal = Round(vp, 2),
            Detalhes = new DetalhesInvestimentoResponse
            {
                VfAporteInicial = Round(vp, 2),
                VfBasicaParticipante = 0m,
                VfBasicaEmpresa = 0m,
                VfVoluntariaParticipante = 0m,
                VfVoluntariaEmpresa = 0m,
                VfAportesExtrasOpcionais = 0m,
            },
            TotaisAportes = new TotaisAportesResponse
            {
                AporteInicial = Round(vp, 2),
                TotalBasicaParticipante = 0m,
                TotalBasicaEmpresa = 0m,
                TotalVoluntariaParticipante = 0m,
                TotalVoluntariaEmpresa = 0m,
                TotalAportesExtrasOpcionais = 0m,
                TotalAportadoSemRentabilidade = Round(vp, 2),
            },
            Rentabilidade = new RentabilidadeResponse
            {
                ValorRendimento = 0m,
                PercentualSobreAportado = 0m,
            },
            ParametrosEntrada = new ParametrosEntradaInvestimentoResponse
            {
                Vp = vp,
                BasicaParticipante = basicaParticipante,
                BasicaEmpresa = basicaEmpresa,
                VoluntariaParticipante = voluntariaParticipante,
                VoluntariaEmpresa = voluntariaEmpresa,
                RAnual = rAnual,
                DataInicio = dataInicio,
                DataFim = dataFim,
                PmtExtra = pmtExtra,
                FreqExtra = freqExtra,
                ConsiderarDecimo = considerarDecimo,
            },
            PeriodosCalculados = new PeriodosCalculadosResponse
            {
                AnosCompletos = anosCompletos,
                MesesCompletos = mesesCompletos,
                DecimosAplicados = 0,
            },
        };

    private static bool ParseConsiderarDecimo(JsonElement? value)
    {
        if (value is null || value.Value.ValueKind == JsonValueKind.Undefined)
        {
            return true;
        }

        var raw = value.Value;
        if (raw.ValueKind == JsonValueKind.True)
        {
            return true;
        }

        if (raw.ValueKind == JsonValueKind.False)
        {
            return false;
        }

        if (raw.ValueKind != JsonValueKind.String)
        {
            return true;
        }

        var normalized = raw.GetString()?.Trim();
        if (string.Equals(normalized, "true", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Equals(normalized, "false", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    private static bool TryParseDate(string value, out DateTime date) =>
        DateTime.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date
        );

    private static int GetCompletedMonths(DateTime start, DateTime end)
    {
        var months = (end.Year - start.Year) * 12 + end.Month - start.Month;
        if (end.Day < start.Day)
        {
            months--;
        }

        return months;
    }

    private static int GetCompletedYears(DateTime start, DateTime end)
    {
        var years = end.Year - start.Year;
        if (end.Month < start.Month || (end.Month == start.Month && end.Day < start.Day))
        {
            years--;
        }

        return years;
    }

    private static decimal Round(decimal value, int precision) =>
        decimal.Round(value, precision, MidpointRounding.AwayFromZero);
}
