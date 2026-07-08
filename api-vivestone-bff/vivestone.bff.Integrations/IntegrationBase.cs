using Microsoft.AspNetCore.Http;

namespace vivestone.bff.Integrations
{
    /// <summary>
    /// Classe base que será usada para criação das integrações
    /// </summary>
    /// <param name="httpClient"></param>
    /// <param name="httpContextAccessor">Usado para pegar a claim 'cpf' do payload do token do aplicativo</param>
    public abstract class IntegrationBase(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor
    )
    {
        protected readonly HttpClient _httpClient = httpClient;
        protected readonly IHttpContextAccessor HttpContextAccessor = httpContextAccessor;

        protected static readonly HttpRequestOptionsKey<string> IntegrationNameKey = new("IntegrationName");
        protected static readonly HttpRequestOptionsKey<bool> SkipAuthKey = new("SkipAuth");
        protected static readonly HttpRequestOptionsKey<IDictionary<string, string>> DataKey = new(
            "Data"
        );

        protected string GetCpf()
        {
            var cpf = HttpContextAccessor.HttpContext?.User?.FindFirst("cpf")?.Value;
            if (string.IsNullOrWhiteSpace(cpf))
            {
                throw new UnauthorizedAccessException(
                    "A claim 'cpf' não está presente no contexto de autenticação da sessão."
                );
            }

            return cpf;
        }

        /// <summary>
        /// Payload mínimo para criação de qualquer token que integre os microsserviços da Vivest
        /// </summary>
        /// <returns></returns>
        protected Dictionary<string, string> CreateBaseData()
        {
            var cpf = GetCpf();

            return new Dictionary<string, string> { { "cpf", cpf } };
        }
    }
}
