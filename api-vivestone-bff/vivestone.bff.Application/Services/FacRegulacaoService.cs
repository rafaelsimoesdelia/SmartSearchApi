using Newtonsoft.Json.Linq;
using vivestone.bff.Core.Dtos.Requests.FacRegulacao;
using vivestone.bff.Core.Dtos.Responses.FacRegulacao;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations;

namespace vivestone.bff.Application.Services
{
    public class FacRegulacaoService(IFacRegulacaointegration integration) : IFacRegulacaoService
    {
        private readonly IFacRegulacaointegration _integration = integration;

        public async Task<FacRegulacaoResponse> ExecutarAsync(FacRegulacaoRequest request)
        {
            return await _integration.ExecuteAsync(request);            
        }
    }
}
