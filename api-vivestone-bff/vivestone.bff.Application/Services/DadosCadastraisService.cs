using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Requests.DadosCadastrais;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.DadosCadastrais;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

public class DadosCadastraisService(IDadosCadastraisIntegration integration, IDadosTokenIntegration dadosIntegration) : IDadosCadastraisService
{
    private readonly IDadosCadastraisIntegration _integration = integration;
    private readonly IDadosTokenIntegration _dadosIntegration = dadosIntegration;

    public async Task<GetDadosCadastraisResponse<SalarioData>> ObterSalarioAsync(int empresa, double matricula)
    {
        return await _integration.ObterSalarioAsync(empresa, matricula);
    }

    public async Task<GetDadosCadastraisResponse<GetDadosTokenDataResponse>> GetDadosParticipanteAsync(DadosParticipanteRequest request)
    {
        return await _dadosIntegration.ObterDadosTokenAsync(
            empresa: request.Organization,
            matricula: request.Registration,
            numPlano: request.NumPlano
        );
    }

    public async Task<
        GetDadosCadastraisResponse<GetSimuladorAposentadoriaDataResponse>
    > GetDadosSimuladorAposentadoriaAsync(int codEmpresa, double numRegistro, int numPlano)
    {
        return await _dadosIntegration.GetDadosSimuladorAposentadoriaAsync(
            codEmpresa,
            numRegistro,
            numPlano
        );
    }

    public Task<GetDadosCadastraisResponse<VivestoneHomeDataDto>> ObterVivestoneHomeAsync(
        string cpf
    )
    {
        return _integration.ObterVivestoneHomeAsync(cpf);
    }

    public Task<
        GetDadosCadastraisResponse<List<VivestOneCarteirinhaDigitalDataDto>>
    > ObterVivestOneCarteirinhaDigitalAsync(GetVivestOneCarteirinhaDigitalRequest request)
    {
        return _integration.ObterVivestOneCarteirinhaDigitalAsync(request);
    }

    public async Task AtualizaEmailAsync(UpdateEmailParticipanteRequest request)
    {
        await _integration.AtualizaEmailAsync(request);
    }

    public async Task AtualizaTelefoneAsync(UpdateTelefoneParticipanteRequest request)
    {
        await _integration.AtualizaTelefoneAsync(request);
    }

    public async Task<GetDadosCadastraisResponse<SaldoData>?> ObterSaldoAsync(SaldoRequest request)
    {
        return await _integration.ObterSaldoAsync(request);
    }

    public async Task<ConsultaGrupoFamiliarVM> ConsultaGrupoFamiliarFacilAsync(decimal cpf)
    {
        return await _integration.ConsultaGrupoFamiliarFacilAsync(cpf);
    }

    public async Task<GetDadosCadastraisResponse<ParticipanteVMReponse>> GetParticipanteAsync(BeneficiarioRequest request)
    {
        return await _integration.GetParticipanteAsync(request);
    }

    public async Task<IEnumerable<GetDadosCarteirinhaUnimedResponse>> GetDadosCarteirinhaUnimed(GetUnimedCarteirinhaRequest request)
    {
        return await _integration.GetDadosCarteirinha(request);
    }

    public async Task<GetDadosCadastraisResponse<PagedResult<CredenciadoFavoritoResponse>>> GetCredenciadoFavoritoPaged(GetCredenciadoFavoritoRequest request)
    {
        return await _integration.GetCredenciadoPaged(request);
    }

    public async Task DeleteCredenciadoFavorito(string cpf, string providerId, string healthPlanId)
    {
        await _integration.DeleteCredenciadoFavorito(cpf, providerId, healthPlanId);
    }

    public async Task PostCredenciadoFavorito(PostCredenciadoFavoritoRequest request)
    {
         await _integration.PostCredenciadoFavorito(request);
    }
}
