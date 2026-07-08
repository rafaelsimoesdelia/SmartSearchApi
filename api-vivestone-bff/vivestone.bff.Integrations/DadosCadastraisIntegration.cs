using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Requests.DadosCadastrais;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.DadosCadastrais;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations;

public class DadosCadastraisIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor
) : IntegrationBase(httpClient, httpContextAccessor), IDadosCadastraisIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services["ApiDadosCadastrais"];

    public async Task<GetDadosCadastraisResponse<SalarioData>> ObterSalarioAsync(
        int empresa,
        double matricula
    )
    {
        var pathTemplate = ApiDadosCadastrais.Salario;

        var path = pathTemplate
            .Replace("{empresa}", empresa.ToString())
            .Replace("{matricula}", matricula.ToString());

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        request.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(request);

        return (await response.Content.ReadFromJsonAsync<GetDadosCadastraisResponse<SalarioData>>())!;
    }

    public async Task<GetDadosCadastraisResponse<VivestoneHomeDataDto>> ObterVivestoneHomeAsync(
        string cpf
    )
    {
        var pathTemplate = ApiDadosCadastrais.VivestoneHome;
        var path = pathTemplate.Replace("{cpf}", Uri.EscapeDataString(cpf));

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        request.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(request);

        return (
            await response.Content.ReadFromJsonAsync<
                GetDadosCadastraisResponse<VivestoneHomeDataDto>
            >()
        )!;
    }

    public async Task<
        GetDadosCadastraisResponse<List<VivestOneCarteirinhaDigitalDataDto>>
    > ObterVivestOneCarteirinhaDigitalAsync(GetVivestOneCarteirinhaDigitalRequest request)
    {
        var pathTemplate = ApiDadosCadastrais.VivestOneCarteirinhaDigital;

        var path = pathTemplate.Replace("{cpf}", Uri.EscapeDataString(request.Cpf));

        var httpRequest = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        httpRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(httpRequest);

        return (
            await response.Content.ReadFromJsonAsync<
                GetDadosCadastraisResponse<List<VivestOneCarteirinhaDigitalDataDto>>
            >()
        )!;
    }

    public async Task AtualizaTelefoneAsync(UpdateTelefoneParticipanteRequest request)
    {
        var path = ApiDadosCadastrais.AtualizaTelefone;

        var httpRequest = new HttpRequestMessage(HttpMethod.Put, path);

        var data = CreateBaseData();

        httpRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var json = JsonSerializer.Serialize(request);
        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(httpRequest);

        response.EnsureSuccessStatusCode();
    }

    public async Task AtualizaEmailAsync(UpdateEmailParticipanteRequest request)
    {
        var path = ApiDadosCadastrais.AtualizaEmail;

        var httpRequest = new HttpRequestMessage(HttpMethod.Put, path);

        var data = CreateBaseData();

        httpRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var json = JsonSerializer.Serialize(request);
        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.SendAsync(httpRequest);

        response.EnsureSuccessStatusCode();
    }

    public async Task<GetDadosCadastraisResponse<SaldoData>?> ObterSaldoAsync(SaldoRequest request)
    {
        var path = ApiDadosCadastrais.Saldo;

        if (request.DataReferencia != null)
        {
            path += $"?dataReferencia={request.DataReferencia.Value:yyyy-MM-dd}";
        }

        var clientRequest = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();
        data.Add("Organization", request.Organization);
        data.Add("Registration", request.Registration);
        data.Add("numPlano", request.NumPlano);

        clientRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastraisParticipant");
        clientRequest.Options.Set(SkipAuthKey, false);
        clientRequest.Options.Set(DataKey, data);

        clientRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(clientRequest);

        if (response.StatusCode == HttpStatusCode.NoContent || response.Content == null)
        {
            return null;
        }

        return (await response.Content.ReadFromJsonAsync<GetDadosCadastraisResponse<SaldoData>>())!;
    }

    public async Task<GetDadosCadastraisResponse<ParticipanteVMReponse>> GetParticipanteAsync(BeneficiarioRequest request)
    {
        var path = ApiDadosCadastrais.GetParticipante;

        var clientRequest = new HttpRequestMessage(HttpMethod.Post, path);

        var data = CreateBaseData();

        clientRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        clientRequest.Options.Set(SkipAuthKey, false);
        clientRequest.Options.Set(DataKey, data);

        clientRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var json = JsonSerializer.Serialize(request);

        clientRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var result = await _httpClient.SendAsync(clientRequest);

        var response = await result.Content.ReadFromJsonAsync<GetDadosCadastraisResponse<ParticipanteVMReponse>>();

        return response!;
    }

    public async Task<ConsultaGrupoFamiliarVM> ConsultaGrupoFamiliarFacilAsync(decimal cpf)
    {
        var path = ApiDadosCadastrais.ConsultaGrupoFamiliarFacil;

        path = path.Replace("{cpf}", cpf.ToString());

        var clientRequest = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        clientRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        clientRequest.Options.Set(SkipAuthKey, false);
        clientRequest.Options.Set(DataKey, data);

        clientRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var result = await _httpClient.SendAsync(clientRequest);

        var response = await result.Content.ReadFromJsonAsync<ConsultaGrupoFamiliarVM>();

        return response!;
    }

    public async Task<IEnumerable<GetDadosCarteirinhaUnimedResponse>> GetDadosCarteirinha(GetUnimedCarteirinhaRequest request)
    {
        var queryParams = new Dictionary<string, string?>();

        if (request.Cpf != null) queryParams.Add("Cpf", request.Cpf);
        if (request.NumeroBeneficiario != null) queryParams.Add("numeroBeneficiario", request.NumeroBeneficiario);
        if (request.NomeBeneficiario != null) queryParams.Add("nomeBeneficiario", request.NomeBeneficiario);
        if (request.Situacao != null) queryParams.Add("situacao", request.Situacao);

        var url = QueryHelpers.AddQueryString(ApiDadosCadastrais.DadosCarteirinhaUnimed, queryParams);

        var clientRequest = new HttpRequestMessage(HttpMethod.Get, url);

        var data = CreateBaseData();

        clientRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        clientRequest.Options.Set(SkipAuthKey, false);
        clientRequest.Options.Set(DataKey, data);

        clientRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var result = await _httpClient.SendAsync(clientRequest);

        var response = await result.Content.ReadFromJsonAsync<IEnumerable<GetDadosCarteirinhaUnimedResponse>>();

        return response!;
    }

    public async Task<GetDadosCadastraisResponse<PagedResult<CredenciadoFavoritoResponse>>> GetCredenciadoPaged(GetCredenciadoFavoritoRequest request)
    {
        var queryParams = new Dictionary<string, string?>
        {
            { "cpf", request.Cpf },
            { "page", request.Page.ToString() },
            { "pageSize", request.PageSize.ToString() }
        };

        var path = QueryHelpers.AddQueryString(ApiDadosCadastrais.GetCredenciados, queryParams);

        var httpRequest = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        httpRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(httpRequest);

        return (await response.Content.ReadFromJsonAsync<GetDadosCadastraisResponse<PagedResult<CredenciadoFavoritoResponse>>>())!;
    }

    public async Task PostCredenciadoFavorito(PostCredenciadoFavoritoRequest request)
    {
        var path = ApiDadosCadastrais.PostCredenciadoFavorito;        
        
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, path);

        var data = CreateBaseData();

        httpRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var json = JsonSerializer.Serialize(request);
        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        await _httpClient.SendAsync(httpRequest);
    }

    public async Task DeleteCredenciadoFavorito(string cpf, string providerId, string healthPlanId)
    {
        var queryParams = new Dictionary<string, string?>
        {
            { "cpf", cpf },
            { "providerId", providerId },
            { "healthPlanId", healthPlanId }
        };

        var path = QueryHelpers.AddQueryString(ApiDadosCadastrais.DeleteCredenciadoFavorito, queryParams);

        var httpRequest = new HttpRequestMessage(HttpMethod.Delete, path);

        var data = CreateBaseData();

        httpRequest.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        await _httpClient.SendAsync(httpRequest);        
    }
}
