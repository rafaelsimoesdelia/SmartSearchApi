using vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Emite JWT assinado para abertura de WebViews externas (kits, empréstimo, IRPF etc.).
/// </summary>
public interface IWebViewTokenService
{
    Task<WebViewTokenResponse> CreateTokenAsync(
        string tipo,
        DadosParticipanteRequest request,
        CancellationToken cancellationToken = default
    );
}
