using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses.DadosCadastrais
{
    public class ConsultaGrupoFamiliarVM
    {
        [JsonPropertyName("dados")]
        public List<DadosSegItem> Dados { get; init; } = [];

        public class DadosSegItem
        {
            [JsonPropertyName("cpF_ENT")]
            public string CpfEnt { get; set; } = "";

            [JsonPropertyName("cpf")]
            public string Cpf { get; set; } = "";

            [JsonPropertyName("nome")]
            public string Nome { get; set; } = "";

            [JsonPropertyName("tipo")]
            public string Tipo { get; set; } = "";
        }
    }
}
