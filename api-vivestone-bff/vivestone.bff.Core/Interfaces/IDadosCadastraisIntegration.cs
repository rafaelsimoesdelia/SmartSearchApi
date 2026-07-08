using vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Requests.DadosCadastrais;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.DadosCadastrais;

namespace vivestone.bff.Core.Interfaces;

public interface IDadosCadastraisIntegration
{
    Task<GetDadosCadastraisResponse<SalarioData>> ObterSalarioAsync(int empresa, double matricula);
    Task<GetDadosCadastraisResponse<VivestoneHomeDataDto>> ObterVivestoneHomeAsync(string cpf);
    Task<GetDadosCadastraisResponse<List<VivestOneCarteirinhaDigitalDataDto>>> ObterVivestOneCarteirinhaDigitalAsync(GetVivestOneCarteirinhaDigitalRequest request);
    Task AtualizaEmailAsync(UpdateEmailParticipanteRequest request);
    Task AtualizaTelefoneAsync(UpdateTelefoneParticipanteRequest request);
    Task<GetDadosCadastraisResponse<SaldoData>?> ObterSaldoAsync(SaldoRequest request);
    Task<ConsultaGrupoFamiliarVM> ConsultaGrupoFamiliarFacilAsync(decimal cpf);
    Task<GetDadosCadastraisResponse<ParticipanteVMReponse>> GetParticipanteAsync(BeneficiarioRequest request);    
    Task<IEnumerable<GetDadosCarteirinhaUnimedResponse>> GetDadosCarteirinha(GetUnimedCarteirinhaRequest request);    
    Task DeleteCredenciadoFavorito(string cpf, string providerId, string healthPlanId);
    Task<GetDadosCadastraisResponse<PagedResult<CredenciadoFavoritoResponse>>> GetCredenciadoPaged(GetCredenciadoFavoritoRequest request);
    Task PostCredenciadoFavorito(PostCredenciadoFavoritoRequest request);
}
