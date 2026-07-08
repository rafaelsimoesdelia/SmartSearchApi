using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses
{
    public class SalarioData
    {
        [JsonPropertyName("salarioAnoMes")]
        [JsonPropertyOrder(1)]
        public List<SalarioAnoMes> SalarioAnoMes { get; set; } = [];

        [JsonPropertyName("mediaSalarios")]
        [JsonPropertyOrder(2)]
        public decimal MediaSalarios { get; set; }
    }

    public class SalarioAnoMes
    {
        [JsonPropertyName("salario")]
        [JsonPropertyOrder(1)]
        public decimal Salario { get; set; }

        [JsonPropertyName("anoMes")]
        [JsonPropertyOrder(2)]
        public string? AnoMes { get; set; }
    }
}
