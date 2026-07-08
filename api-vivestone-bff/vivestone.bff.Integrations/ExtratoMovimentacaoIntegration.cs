using System.Globalization;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Integrations;

/// <summary>
/// Implementação HTTP do cliente para <c>ApiExtratoMovimentacao</c> no API Gateway.
/// As requisições usam apenas <c>Ocp-Apim-Subscription-Key</c> (sem Bearer de integração — ver <c>SkipAuth</c> no pipeline).
/// </summary>
/// <param name="integrationsOptions">Opções de integração (base do gateway, chaves APIM).</param>
/// <param name="httpClient"><see cref="HttpClient"/> nomeado/configurado para o gateway.</param>
/// <param name="httpContextAccessor">Acesso ao contexto HTTP (claim <c>cpf</c> reservado para evoluções; não obrigatório nas rotas atuais com <c>SkipAuth</c>).</param>
public sealed class ExtratoMovimentacaoIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor
) : IntegrationBase(httpClient, httpContextAccessor), IExtratoMovimentacaoIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services[
        "ApiExtratoMovimentacao"
    ];

    /// <inheritdoc />
    public async Task<GetSaldosTotaisContribuicaoResponse> ObterSaldoTotalAsync(
        int empresa,
        long matricula,
        short plano,
        DateTime? dataRef = null,
        int? codigoRepresentante = null
    )
    {
        var pathTemplate = IntegrationApiPaths.ApiExtratoMovimentacao.ExtratoSaldoTotal;

        var path = pathTemplate
            .Replace("{empresa}", empresa.ToString(CultureInfo.InvariantCulture))
            .Replace("{matricula}", matricula.ToString(CultureInfo.InvariantCulture))
            .Replace("{plano}", plano.ToString(CultureInfo.InvariantCulture));

        var query = new List<string>();

        if (dataRef.HasValue)
        {
            query.Add($"data_ref={dataRef:yyyy-MM-dd}");
        }

        if (codigoRepresentante.HasValue)
        {
            query.Add($"codigo_representante={codigoRepresentante}");
        }

        if (query.Count != 0)
        {
            path = $"{path}?{string.Join("&", query)}";
        }

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        request.Options.Set(SkipAuthKey, true);
        request.Options.Set(IntegrationNameKey, "ApiExtratoMovimentacao");
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(request);

        return (await response.Content.ReadFromJsonAsync<GetSaldosTotaisContribuicaoResponse>())!;
    }

    /// <inheritdoc />
    public async Task<GetPlanoParticipanteResponse> ObterDadosPlanoAsync(
        int empresa,
        long matricula,
        int plano
    )
    {
        var pathTemplate = IntegrationApiPaths.ApiExtratoMovimentacao.ExtratoPlanos;

        var path = pathTemplate
            .Replace("{empresa}", empresa.ToString(CultureInfo.InvariantCulture))
            .Replace("{matricula}", matricula.ToString(CultureInfo.InvariantCulture))
            .Replace("{plano}", plano.ToString(CultureInfo.InvariantCulture));

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        request.Options.Set(SkipAuthKey, true);
        request.Options.Set(IntegrationNameKey, "ApiExtratoMovimentacao");
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(request);

        return (await response.Content.ReadFromJsonAsync<GetPlanoParticipanteResponse>())!;
    }
}
