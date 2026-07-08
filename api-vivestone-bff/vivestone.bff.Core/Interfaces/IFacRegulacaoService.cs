using vivestone.bff.Core.Dtos.Requests.FacRegulacao;
using vivestone.bff.Core.Dtos.Responses.FacRegulacao;

namespace vivestone.bff.Core.Interfaces
{
    public interface IFacRegulacaoService
    {
        Task<FacRegulacaoResponse> ExecutarAsync(FacRegulacaoRequest request);
    }
}