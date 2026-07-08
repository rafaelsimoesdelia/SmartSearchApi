using vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Requests.DadosCadastrais;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.DadosCadastrais;

namespace vivestone.bff.Application.Interfaces;

public interface IDadosCadastraisService
{
    Task<GetDadosCadastraisResponse<GetDadosTokenDataResponse>> GetDadosParticipanteAsync(
        DadosParticipanteRequest request
    );
    Task<GetDadosCadastraisResponse<GetSimuladorAposentadoriaDataResponse>> GetDadosSimuladorAposentadoriaAsync(
        int codEmpresa,
        double numRegistro,
        int numPlano
    );
    Task<GetDadosCadastraisResponse<SalarioData>> ObterSalarioAsync(int empresa, double matricula);

    Task<GetDadosCadastraisResponse<VivestoneHomeDataDto>> ObterVivestoneHomeAsync(string cpf);

    Task<GetDadosCadastraisResponse<List<VivestOneCarteirinhaDigitalDataDto>>> ObterVivestOneCarteirinhaDigitalAsync(
        GetVivestOneCarteirinhaDigitalRequest request
    );
    Task AtualizaTelefoneAsync(UpdateTelefoneParticipanteRequest request);
    Task AtualizaEmailAsync(UpdateEmailParticipanteRequest request);

    Task<GetDadosCadastraisResponse<SaldoData>?> ObterSaldoAsync(SaldoRequest request);
    Task<ConsultaGrupoFamiliarVM> ConsultaGrupoFamiliarFacilAsync(decimal cpf);
    Task<GetDadosCadastraisResponse<ParticipanteVMReponse>> GetParticipanteAsync(BeneficiarioRequest request);
    Task<IEnumerable<GetDadosCarteirinhaUnimedResponse>> GetDadosCarteirinhaUnimed(GetUnimedCarteirinhaRequest request);    
    Task DeleteCredenciadoFavorito(string cpf, string providerId, string healthPlanId);
    Task PostCredenciadoFavorito(PostCredenciadoFavoritoRequest request);    
    Task<GetDadosCadastraisResponse<PagedResult<CredenciadoFavoritoResponse>>> GetCredenciadoFavoritoPaged(GetCredenciadoFavoritoRequest request);    
}
