using System.IO;
using System.Threading;
using System.Threading.Tasks;
using vivestone.bff.Application.Models;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Orquestra validação, chamada ao gateway Fácil e telemetria (path, identidade, tempo).
/// </summary>
public interface IFacilGatewayService
{
    /// <summary>
    /// Valida o sufixo <paramref name="path"/>, encaminha POST ao APIM Fácil e devolve o resultado para o controller repassar ao cliente.
    /// </summary>
    /// <param name="path">Sufixo após <c>/facil/</c> (ex.: <c>Api/Beneficiario/Carencias</c>).</param>
    /// <param name="requestBody">Corpo bruto da requisição recebida pelo BFF.</param>
    /// <param name="contentType">Valor de <c>Content-Type</c> do cliente; pode ser nulo.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Discriminante de resultado: validação, 404 tratado ou resposta downstream a repassar.</returns>
    Task<FacilGatewayPostResult> ExecutePostAsync(
        string path,
        Stream requestBody,
        string? contentType,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Serializa <paramref name="body"/> em JSON (camelCase) e encaminha ao mesmo fluxo de <see cref="ExecutePostAsync"/>.
    /// </summary>
    Task<FacilGatewayPostResult> ExecutePostJsonAsync<T>(
        string path,
        T body,
        CancellationToken cancellationToken
    );
}
