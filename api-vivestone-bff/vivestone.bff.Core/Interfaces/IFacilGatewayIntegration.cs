using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Proxy POST para a API Fácil exposta no API Gateway (<c>apis/facil/…</c>), com sufixo variável (catch-all no APIM).
/// Repassa os cabeçalhos da requisição ao BFF (exceto hop-by-hop e <c>Ocp-Apim-Subscription-Key</c>, definida pelo servidor),
/// incluindo cabeçalhos exigidos por operações específicas (ex.: <c>OtherData</c> em <c>Api/Relatorio/ExtratoDespesasReembolsos</c>).
/// </summary>
public interface IFacilGatewayIntegration
{
    /// <summary>
    /// Encaminha um POST para <c>{ApiGateWay}/apis/facil/{pathRelativeToFacilRoot}</c>.
    /// </summary>
    /// <param name="pathRelativeToFacilRoot">Sufixo após <c>apis/facil</c>, ex. <c>Api/Beneficiario/Carencias</c>.</param>
    /// <param name="requestBody">Corpo da requisição recebida pelo BFF.</param>
    /// <param name="contentType">Valor de <c>Content-Type</c> do cliente (pode ser nulo).</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Resposta bruta do APIM/backend para repasse ao cliente.</returns>
    Task<HttpResponseMessage> PostAsync(
        string pathRelativeToFacilRoot,
        Stream requestBody,
        string? contentType,
        CancellationToken cancellationToken
    );
}
