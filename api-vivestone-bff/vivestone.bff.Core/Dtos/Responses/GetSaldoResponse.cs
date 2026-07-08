using System;
using System.Collections.Generic;
using System.Text;

namespace vivestone.bff.Core.Dtos.Responses
{
    public class SaldoData
    {
        public string? Cpf { get; set; }
        public int? CodigoEmpresa { get; set; }
        public int? RegistroEmpregado { get; set; }
        public string? PeriodoReferencia { get; set; }
        public decimal? SaldoTotal { get; set; }

        public Bsps? Bsps { get; set; }
        public Bd? Bd { get; set; }
        public Cv? Cv { get; set; }

        public decimal? ReservaMatematicaBsps { get; set; }
        public Beneficio? Beneficio { get; set; }
        public Rentabilidade? Rentabilidade { get; set; }
    }

    public class Bsps
    {
        public decimal SaldoConsolidado { get; set; }
        public decimal Saldo { get; set; }
        public decimal Rentabilidade { get; set; }
    }

    public class Bd
    {
        public decimal SaldoConsolidado { get; set; }
        public decimal Saldo { get; set; }
        public decimal Contribuicoes { get; set; }
        public decimal Rentabilidade { get; set; }
    }

    public class Cv
    {
        public decimal SaldoConsolidado { get; set; }
        public decimal Saldo { get; set; }
        public decimal Contribuicoes { get; set; }
        public decimal Rentabilidade { get; set; }

        public DetalheSaldo? ObrigatoriaParticipante { get; set; }
        public DetalheSaldo? ObrigatoriaPatrocinador { get; set; }
        public DetalheSaldo? VoluntariaParticipante { get; set; }
        public DetalheSaldo? VoluntariaPatrocinador { get; set; }

        public decimal PortabilidadeTotal { get; set; }
        public Portabilidade? Portabilidade { get; set; }

        public decimal ContribuicaoEsporadica { get; set; }
    }

    public class DetalheSaldo
    {
        public decimal SaldoAnterior { get; set; }
        public decimal Contribuicao { get; set; }
        public decimal Rentabilidade { get; set; }
        public decimal SaldoAtual { get; set; }
    }

    public class Portabilidade
    {
        public decimal EntidadeAberta { get; set; }
        public decimal EntidadeFechada { get; set; }
    }

    public class Beneficio
    {
        public DateTime DataAposentadoria { get; set; }
        public decimal EstimadoBruto { get; set; }
        public decimal ContribuicaoAssistido { get; set; }
        public decimal EstimadoLiquido { get; set; }
    }

    public class Rentabilidade
    {
        public decimal Mes { get; set; }
        public decimal IndexadorMes { get; set; }
    }
}
