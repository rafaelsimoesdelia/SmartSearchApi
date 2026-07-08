using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// Espelho do payload <c>ResultViewModel.data</c> da carteirinha digital na API de dados cadastrais.
/// </summary>
public sealed class VivestOneCarteirinhaDigitalDataDto
{
    [JsonPropertyName("nomePlano")]
    public string NomePlano { get; set; } = string.Empty;

    [JsonPropertyName("numeroCarteira")]
    public string NumeroCarteira { get; set; } = string.Empty;

    [JsonPropertyName("nomeBeneficiario")]
    public string NomeBeneficiario { get; set; } = string.Empty;

    [JsonPropertyName("dataNascimento")]
    public string DataNascimento { get; set; } = string.Empty;

    [JsonPropertyName("inicioVigencia")]
    public string InicioVigencia { get; set; } = string.Empty;

    [JsonPropertyName("registroPlanoAns")]
    public string RegistroPlanoAns { get; set; } = string.Empty;

    [JsonPropertyName("acomodacao")]
    public string Acomodacao { get; set; } = string.Empty;

    [JsonPropertyName("abrangencia")]
    public string Abrangencia { get; set; } = string.Empty;

    [JsonPropertyName("segmentacao")]
    public string Segmentacao { get; set; } = string.Empty;

    [JsonPropertyName("coberturaParcial")]
    public string CoberturaParcial { get; set; } = string.Empty;

    [JsonPropertyName("carenciasResumo")]
    public string CarenciasResumo { get; set; } = string.Empty;

    [JsonPropertyName("carencias")]
    public List<VivestOneCarteirinhaCarenciaItemDataDto> Carencias { get; set; } = [];

    /// <summary>
    /// Origem: API de dados cadastrais — indica se há carência pendente (vigente).
    /// </summary>
    [JsonPropertyName("boolTemCarencia")]
    public bool BoolTemCarencia { get; set; }

    [JsonPropertyName("planoOdontologicoNome")]
    public string? PlanoOdontologicoNome { get; set; }

    [JsonPropertyName("planoOdontologicoRegistroAns")]
    public string? PlanoOdontologicoRegistroAns { get; set; }

    [JsonPropertyName("cns")]
    public string? Cns { get; set; }
}

public sealed class VivestOneCarteirinhaCarenciaItemDataDto
{
    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;

    [JsonPropertyName("dataFim")]
    public string? DataFim { get; set; }

    [JsonPropertyName("id")]
    public int Id { get; set; }
}
