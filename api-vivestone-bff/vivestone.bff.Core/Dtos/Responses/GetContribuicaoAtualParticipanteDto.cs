using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// Item retornado por <c>Contribuicao/basica/atual</c> e <c>Contribuicao/voluntaria/atual</c> (contribuição-previdencia-api).
/// </summary>
public sealed class GetContribuicaoAtualParticipanteDto
{
    [JsonPropertyName("num-matricula-partf")]
    [JsonPropertyOrder(1)]
    public int NumMatriculaParticipante { get; set; }

    [JsonPropertyName("num-plano")]
    [JsonPropertyOrder(2)]
    public short NumPlano { get; set; }

    [JsonPropertyName("percent-contrib-pctipr")]
    [JsonPropertyOrder(3)]
    public decimal PercentContribPctipr { get; set; }
}
