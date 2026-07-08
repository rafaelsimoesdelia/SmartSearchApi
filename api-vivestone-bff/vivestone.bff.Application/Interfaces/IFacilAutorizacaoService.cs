using System.Net;
using vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Requests.FacilAutorizacao.vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.FacilAutorizacao.vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Interfaces
{
    public interface IFacilAutorizacaoService
    {
        Task<DemonstrativoUtilizacaoResponse> DemonstrativoUtilizacao(
            DemonstrativoUtilizacaoRequest request
        );

        Task<DemonstrativoUtilizacaoResponse> DemonstrativoIr(DemonstrativoIrRequest request);
    }
}
