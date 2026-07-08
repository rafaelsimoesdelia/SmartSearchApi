using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses
{
    public class GetBoletosResponse
    {
        [JsonPropertyName("objects")]
        public List<Boleto>? Objects { get; set; }


        public class Boleto
        {

            [JsonPropertyName("data_competencia")]
            public string? DataCompetencia { get; set; }

            [JsonPropertyName("valor")]
            public decimal Valor { get; set; }

            [JsonPropertyName("data_vencimento")]
            public string? DataVencimento { get; set; }

            [JsonPropertyName("codigo_barras")]
            public string? CodigoBarras { get; set; }

        }

    }
}
