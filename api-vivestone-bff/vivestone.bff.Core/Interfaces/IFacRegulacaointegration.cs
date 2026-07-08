using vivestone.bff.Core.Dtos.Requests.FacRegulacao;
using vivestone.bff.Core.Dtos.Responses.FacRegulacao;

namespace vivestone.bff.Core.Interfaces
{
    public interface IFacRegulacaointegration
    {           
        Task<FacRegulacaoResponse> ExecuteAsync(FacRegulacaoRequest request);        
        Task<FacRegulacaoTokenResponse> GetTokenAsync();
    }
}