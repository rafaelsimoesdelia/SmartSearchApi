using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Requests.FacilAutorizacao.vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Responses.FacilAutorizacao.vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services
{
    public class FacilAutorizacaoService(IFacilAutorizacaoIntegration integration)
        : IFacilAutorizacaoService
    {
        private readonly IFacilAutorizacaoIntegration _integration = integration;

        public async Task<DemonstrativoUtilizacaoResponse> DemonstrativoUtilizacao(
            DemonstrativoUtilizacaoRequest request
        )
        {
            return await _integration.DemonstrativoUtilizacao(request);
        }

        public async Task<DemonstrativoUtilizacaoResponse> DemonstrativoIr(
            DemonstrativoIrRequest request
        )
        {
            return await _integration.DemonstrativoIr(request);
        }
    }
}
