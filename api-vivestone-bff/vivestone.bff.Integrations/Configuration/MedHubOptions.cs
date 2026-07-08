namespace vivestone.bff.Integrations.Configuration;

/// <summary>
/// Parâmetros de conexão com a API MedHub (Facil Informática).
/// </summary>
public sealed class MedHubOptions
{
    /// <summary>
    /// URL base da API (ex.: <c>https://api.medhub.facilinformatica.com.br</c>), sem barra final obrigatória.
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;
}
