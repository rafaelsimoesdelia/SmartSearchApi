using System.Net.Http.Headers;

namespace vivestone.bff.Application.Security
{
    /// <summary>
    /// Delegate 
    /// </summary>
    /// <param name="tokenProvider"></param>
    public sealed class IntegrationAuthorizationHandler(IIntegrationTokenProvider tokenProvider) : DelegatingHandler
    {
        private static readonly HttpRequestOptionsKey<bool> SkipAuthKey =new("SkipAuth");
        private static readonly HttpRequestOptionsKey<string> IntegrationNameKey = new("IntegrationName");
        private static readonly HttpRequestOptionsKey<IDictionary<string, string>> Data = new("Data");

        private readonly IIntegrationTokenProvider _tokenProvider = tokenProvider;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // Integração sem token
            if (request.Options.TryGetValue(SkipAuthKey, out var skipAuth) && skipAuth)
            {
                return await base.SendAsync(request, cancellationToken);
            }

            // Integrações autenticadas
            if (!request.Options.TryGetValue(IntegrationNameKey, out var integrationName))
                throw new InvalidOperationException("IntegrationName não informado para integração autenticada.");

            if (!request.Options.TryGetValue(Data, out var data))
                throw new InvalidOperationException("Payload 'Data' não informado");

            var token = await _tokenProvider.GetToken(integrationName, data);

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
