using System.Net.Http;

namespace vivestone.bff.Application.Models;

/// <summary>
/// Tipo de resultado após processar um POST no gateway Fácil.
/// </summary>
public enum FacilGatewayPostKind
{
    /// <summary>Path inválido ou argumento rejeitado pela integração; mensagem em <see cref="FacilGatewayPostResult.ValidationMessage"/>.</summary>
    ValidationError,

    /// <summary>HTTP 404 do backend; detalhe para <c>ProblemDetails</c> em <see cref="FacilGatewayPostResult.NotFoundDetail"/>.</summary>
    NotFound,

    /// <summary>Resposta bruta a repassar ao cliente em <see cref="FacilGatewayPostResult.Downstream"/>.</summary>
    Downstream,
}

/// <summary>
/// Resultado do POST catch-all Fácil: erro de validação, 404 mapeado para ProblemDetails no controller, ou resposta bruta a repassar.
/// </summary>
public sealed class FacilGatewayPostResult
{
    /// <summary>Discriminante do resultado.</summary>
    public FacilGatewayPostKind Kind { get; private init; }

    /// <summary>Mensagem de erro quando <see cref="Kind"/> é <see cref="FacilGatewayPostKind.ValidationError"/>.</summary>
    public string? ValidationMessage { get; private init; }

    /// <summary>Texto de detalhe quando <see cref="Kind"/> é <see cref="FacilGatewayPostKind.NotFound"/>.</summary>
    public string? NotFoundDetail { get; private init; }

    /// <summary>Resposta HTTP quando <see cref="Kind"/> é <see cref="FacilGatewayPostKind.Downstream"/>; o chamador deve dispor o conteúdo após repasse.</summary>
    public HttpResponseMessage? Downstream { get; private init; }

    /// <summary>Cria resultado de validação (HTTP 400 no controller).</summary>
    /// <param name="message">Mensagem exibida ao cliente.</param>
    public static FacilGatewayPostResult FromValidation(string message) =>
        new() { Kind = FacilGatewayPostKind.ValidationError, ValidationMessage = message };

    /// <summary>Cria resultado de não encontrado (HTTP 404 ProblemDetails no controller).</summary>
    /// <param name="detail">Corpo do campo <c>Detail</c> do problema.</param>
    public static FacilGatewayPostResult FromNotFound(string detail) =>
        new() { Kind = FacilGatewayPostKind.NotFound, NotFoundDetail = detail };

    /// <summary>Cria resultado com resposta downstream a copiar para a resposta HTTP.</summary>
    /// <param name="response">Resposta do APIM/backend; não nula.</param>
    public static FacilGatewayPostResult FromDownstream(HttpResponseMessage response) =>
        new() { Kind = FacilGatewayPostKind.Downstream, Downstream = response };
}
