using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// Espelho enxuto do payload do Home Vivestone na API de dados cadastrais (<c>ResultViewModel.data</c>).
/// </summary>
public sealed class VivestoneHomeDataDto
{
    [JsonPropertyName("saude")]
    public HomePlanoSaudeDto Saude { get; set; } = new();

    [JsonPropertyName("previdencias")]
    public List<HomePrevidenciaPlanoDto> Previdencias { get; set; } = [];
}

public sealed class HomePlanoSaudeDto
{
    [JsonPropertyName("idParticipante")]
    public string IdParticipante { get; set; } = string.Empty;

    [JsonPropertyName("nomeParticipante")]
    public string NomeParticipante { get; set; } = string.Empty;

    [JsonPropertyName("tipoParticipante")]
    public string TipoParticipante { get; set; } = string.Empty;

    [JsonPropertyName("numeroCarteirinha")]
    public string NumeroCarteirinha { get; set; } = string.Empty;

    [JsonPropertyName("codigoBeneficiario")]
    public string CodigoBeneficiario { get; set; } = string.Empty;

    [JsonPropertyName("planos")]
    public List<HomePlanoSaudeItemDto> Planos { get; set; } = [];
}

public sealed class HomePlanoSaudeItemDto
{
    [JsonPropertyName("nomePlano")]
    public string NomePlano { get; set; } = string.Empty;

    [JsonPropertyName("idExterno")]
    public int IdExterno { get; set; }
}

public sealed class HomePrevidenciaPlanoDto
{
    [JsonPropertyName("codigoPlano")]
    public int CodigoPlano { get; set; }

    [JsonPropertyName("nomePlano")]
    public string NomePlano { get; set; } = string.Empty;

    [JsonPropertyName("statusPlano")]
    public string StatusPlano { get; set; } = string.Empty;

    [JsonPropertyName("codigoEmpresa")]
    public int CodigoEmpresa { get; set; }

    [JsonPropertyName("nomeEmpresa")]
    public string NomeEmpresa { get; set; } = string.Empty;

    [JsonPropertyName("matricula")]
    public int Matricula { get; set; }
}
