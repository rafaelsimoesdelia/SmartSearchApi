using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses
{
    public class GetSaldosTotaisContribuicaoResponse
    {
        [JsonPropertyName("data-final")]
        [JsonPropertyOrder(2)]
        public DateTime Data_Final { get; set; }

        [JsonPropertyName("saldos")]
        [JsonPropertyOrder(3)]
        public SaldosContribuicoes Saldos { get; set; } = new();

        public class SaldosContribuicoes()
        {
            [JsonPropertyName("total-contribuicoes-participante")]
            [JsonPropertyOrder(3)]
            public decimal Total_Contribuicoes_Participante { get; set; } = 0;

            [JsonPropertyName("total-contribuicoes-patrocinadora")]
            [JsonPropertyOrder(4)]
            public decimal Total_Contribuicoes_Patrocinadora { get; set; } = 0;

            [JsonPropertyName("portabilidade")]
            [JsonPropertyOrder(5)]
            public decimal Portabilidade { get; set; } = 0;

            [JsonPropertyName("rendimento")]
            [JsonPropertyOrder(6)]
            public decimal Rendimento { get; set; } = 0;

            [JsonPropertyName("despesas-administrativas")]
            [JsonPropertyOrder(7)]
            public decimal Despesas_Administrativas { get; set; } = 0;

            [JsonPropertyName("reserva-migracao-conversao")]
            [JsonPropertyOrder(8)]
            public decimal Reserva_Migracao_Conversao { get; set; } = 0;

            [JsonPropertyName("saldo-total")]
            [JsonPropertyOrder(9)]
            public decimal Saldo_Total { get; set; } = 0;
        }
    }
}
